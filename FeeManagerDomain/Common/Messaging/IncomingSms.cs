namespace FeeManagerDomain.Common.Messaging;

public sealed class IncomingSms
{
    public required string From { get; init; }
    public required string Message { get; init; }
    public DateTime ReceivedAtUtc { get; init; } = DateTime.UtcNow;
}
