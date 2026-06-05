using FeeManagerDomain.Common.Messaging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FeeManagerInfrastructure.Messaging;

public class SmsQueueProcessorService : BackgroundService
{
    private readonly IServiceProvider _services;
    private readonly ILogger<SmsQueueProcessorService> _logger;
    private readonly GsmModemOptions _options;

    public SmsQueueProcessorService(
        IServiceProvider services,
        IOptions<GsmModemOptions> options,
        ILogger<SmsQueueProcessorService> logger)
    {
        _services = services;
        _logger = logger;
        _options = options.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_options.Enabled)
        {
            _logger.LogInformation("SMS queue processor disabled (modem not enabled).");
            return;
        }

        _logger.LogInformation("SMS queue processor started.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessBatchAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing SMS queue batch");
            }

            await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
        }

        _logger.LogInformation("SMS queue processor stopped.");
    }

    private async Task ProcessBatchAsync(CancellationToken ct)
    {
        using var scope = _services.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<ISmsRepository>();
        var serialProvider = scope.ServiceProvider.GetRequiredService<SerialGsmSmsProvider>();

        var pending = await repository.GetPendingOutgoingAsync(batchSize: 5);
        if (pending.Count == 0)
            return;

        _logger.LogInformation("Processing {Count} pending SMS messages", pending.Count);

        foreach (var msg in pending)
        {
            if (ct.IsCancellationRequested)
                break;

            msg.Status = SmsQueueStatus.Sending;
            await repository.UpdateOutgoingAsync(msg);

            try
            {
                var success = await serialProvider.SendAsync(msg.ToPhone, msg.MessageText, ct);
                if (success)
                {
                    msg.Status = SmsQueueStatus.Sent;
                    msg.SentAtUtc = DateTime.UtcNow;
                    _logger.LogInformation("SMS {Id} sent to {Phone}", msg.Id, msg.ToPhone);
                }
                else
                {
                    throw new Exception("SerialGsmSmsProvider returned false");
                }
            }
            catch (Exception ex)
            {
                msg.RetryCount++;
                msg.ErrorMessage = ex.Message;

                if (msg.RetryCount >= msg.MaxRetries)
                {
                    msg.Status = SmsQueueStatus.Failed;
                    _logger.LogError("SMS {Id} failed after {Retries} retries: {Error}",
                        msg.Id, msg.RetryCount, ex.Message);
                }
                else
                {
                    msg.Status = SmsQueueStatus.Pending;
                    // Exponential backoff: 1min, 5min, 15min
                    var delayMinutes = msg.RetryCount switch
                    {
                        1 => 1,
                        2 => 5,
                        _ => 15
                    };
                    msg.NextRetryAtUtc = DateTime.UtcNow.AddMinutes(delayMinutes);
                    _logger.LogWarning("SMS {Id} retry {Retry}/{Max} scheduled for {NextRetry}",
                        msg.Id, msg.RetryCount, msg.MaxRetries, msg.NextRetryAtUtc);
                }
            }

            await repository.UpdateOutgoingAsync(msg);
        }
    }
}
