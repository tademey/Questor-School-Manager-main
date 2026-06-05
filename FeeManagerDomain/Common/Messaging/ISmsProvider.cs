namespace FeeManagerDomain.Common.Messaging;

public interface ISmsProvider
{
    Task<bool> SendAsync(string toPhone, string message, CancellationToken ct = default);
}
