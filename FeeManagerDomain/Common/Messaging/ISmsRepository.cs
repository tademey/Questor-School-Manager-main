namespace FeeManagerDomain.Common.Messaging;

public interface ISmsRepository
{
    // Outgoing
    Task<OutgoingSmsMessage> CreateOutgoingAsync(OutgoingSmsMessage message);
    Task<OutgoingSmsMessage?> GetOutgoingByIdAsync(Guid id);
    Task<List<OutgoingSmsMessage>> GetPendingOutgoingAsync(int batchSize = 10);
    Task UpdateOutgoingAsync(OutgoingSmsMessage message);
    Task<List<OutgoingSmsMessage>> GetRecentOutgoingAsync(int tenantId, int count = 50);
    
    // Incoming
    Task<IncomingSmsMessage> CreateIncomingAsync(IncomingSmsMessage message);
    Task<IncomingSmsMessage?> GetIncomingByIdAsync(Guid id);
    Task<List<IncomingSmsMessage>> GetRecentIncomingAsync(int tenantId, int count = 50);
    Task UpdateIncomingAsync(IncomingSmsMessage message);
}
