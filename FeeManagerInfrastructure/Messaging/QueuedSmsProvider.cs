using FeeManagerDomain.Common.Messaging;
using Microsoft.AspNetCore.Http;

namespace FeeManagerInfrastructure.Messaging;

public class QueuedSmsProvider : ISmsProvider
{
    private readonly ISmsRepository _repository;
    private readonly string? _createdBy;

    public QueuedSmsProvider(ISmsRepository repository, IHttpContextAccessor? httpContextAccessor = null)
    {
        _repository = repository;
        _createdBy = httpContextAccessor?.HttpContext?.User?.Identity?.Name;
    }

    public async Task<bool> SendAsync(string toPhone, string message, CancellationToken ct = default)
    {
        var outgoing = new OutgoingSmsMessage
        {
            ToPhone = toPhone,
            MessageText = message,
            Status = SmsQueueStatus.Pending,
            CreatedBy = _createdBy,
            MaxRetries = 3
        };

        await _repository.CreateOutgoingAsync(outgoing);
        return true; // Queued successfully
    }
}
