namespace FeeManagerDomain.Common.Messaging;

public interface IMessagingService
{
    Task<bool> SendFeeReminderAsync(string toPhone, string message, CancellationToken ct = default);
}
