using FeeManagerDomain.Common.Messaging;

namespace FeeManagerInfrastructure.Messaging;

public sealed class MessagingService : IMessagingService
{
    private readonly ISmsProvider _sms;
    public MessagingService(ISmsProvider sms)
    {
        _sms = sms;
    }

    public Task<bool> SendFeeReminderAsync(string toPhone, string message, CancellationToken ct = default)
        => _sms.SendAsync(toPhone, message, ct);
}
