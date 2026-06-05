using System.IO.Ports;
using System.Text;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FeeManagerInfrastructure.Messaging;

public sealed class GsmIncomingSmsHostedService : BackgroundService
{
    private readonly ILogger<GsmIncomingSmsHostedService> _logger;
    private readonly GsmModemOptions _options;
    private SerialPort? _port;

    public GsmIncomingSmsHostedService(IOptions<GsmModemOptions> options, ILogger<GsmIncomingSmsHostedService> logger)
    {
        _logger = logger;
        _options = options.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_options.Enabled)
        {
            _logger.LogInformation("GSM incoming listener disabled. Skipping startup.");
            return;
        }
        if (string.IsNullOrWhiteSpace(_options.PortName))
        {
            _logger.LogWarning("GSM incoming listener: PortName not configured.");
            return;
        }

        try
        {
            _port = new SerialPort(_options.PortName!, _options.BaudRate)
            {
                Encoding = Encoding.ASCII,
                NewLine = "\r\n",
                ReadTimeout = _options.ReadTimeoutMs,
                WriteTimeout = _options.WriteTimeoutMs,
                DtrEnable = true,
                RtsEnable = true
            };
            _port.Open();

            // Initialize for new message indications: +CMTI: "SM", index
            WriteCommand("AT");
            WriteCommand("ATE0");
            WriteCommand("AT+CMGF=1");
            WriteCommand("AT+CNMI=2,1,0,0,0");

            _logger.LogInformation("GSM incoming listener started on {Port}", _options.PortName);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var line = _port.ReadLine();
                    if (string.IsNullOrWhiteSpace(line))
                        continue;
                    _logger.LogDebug("<- {Line}", line.Trim());
                    if (line.StartsWith("+CMTI:"))
                    {
                        // Example: +CMTI: "SM",3
                        var parts = line.Split(',');
                        if (parts.Length >= 2 && int.TryParse(parts[^1].Trim(), out var index))
                        {
                            // Read the message
                            WriteCommand($"AT+CMGR={index}");
                            // Try to read a few lines that typically follow
                            var header = SafeReadLine();
                            var body = SafeReadLine();
                            _logger.LogInformation("Incoming SMS (index {Index}): {Header} | {Body}", index, header, body);
                        }
                    }
                }
                catch (TimeoutException)
                {
                    // idle, loop
                }
                await Task.Delay(50, stoppingToken);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "GSM incoming listener failed to start on {Port}", _options.PortName);
        }
        finally
        {
            try { _port?.Dispose(); } catch { }
        }
    }

    private string? SafeReadLine()
    {
        try { return _port?.ReadLine(); } catch { return null; }
    }

    private void WriteCommand(string cmd)
    {
        if (_port == null) return;
        _logger.LogDebug("-> {Cmd}", cmd);
        _port.Write(cmd + "\r");
    }
}
