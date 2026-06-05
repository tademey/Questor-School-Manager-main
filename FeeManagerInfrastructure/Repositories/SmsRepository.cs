using FeeManagerDomain.Common.Messaging;
using FeeManagerInfrastructure.Data;
using FeeManagerInfrastructure.Tenancy;
using Microsoft.EntityFrameworkCore;

namespace FeeManagerInfrastructure.Repositories;

public class SmsRepository : ISmsRepository
{
    private readonly FeeManagerDbContext _context;
    private readonly ITenantContext _tenantContext;

    public SmsRepository(FeeManagerDbContext context, ITenantContext tenantContext)
    {
        _context = context;
        _tenantContext = tenantContext;
    }

    private int CurrentTenantId => _tenantContext.CurrentTenantId ?? throw new InvalidOperationException("No tenant context");

    // Outgoing
    public async Task<OutgoingSmsMessage> CreateOutgoingAsync(OutgoingSmsMessage message)
    {
        message.TenantId = CurrentTenantId;
        _context.OutgoingSmsMessages.Add(message);
        await _context.SaveChangesAsync();
        return message;
    }

    public async Task<OutgoingSmsMessage?> GetOutgoingByIdAsync(Guid id)
    {
        return await _context.OutgoingSmsMessages
            .FirstOrDefaultAsync(m => m.Id == id && m.TenantId == CurrentTenantId);
    }

    public async Task<List<OutgoingSmsMessage>> GetPendingOutgoingAsync(int batchSize = 10)
    {
        var now = DateTime.UtcNow;
        return await _context.OutgoingSmsMessages
            .Where(m => m.TenantId == CurrentTenantId
                && m.Status == SmsQueueStatus.Pending
                && m.RetryCount < m.MaxRetries
                && (m.NextRetryAtUtc == null || m.NextRetryAtUtc <= now))
            .OrderBy(m => m.CreatedAtUtc)
            .Take(batchSize)
            .ToListAsync();
    }

    public async Task UpdateOutgoingAsync(OutgoingSmsMessage message)
    {
        _context.OutgoingSmsMessages.Update(message);
        await _context.SaveChangesAsync();
    }

    public async Task<List<OutgoingSmsMessage>> GetRecentOutgoingAsync(int tenantId, int count = 50)
    {
        return await _context.OutgoingSmsMessages
            .Where(m => m.TenantId == tenantId)
            .OrderByDescending(m => m.CreatedAtUtc)
            .Take(count)
            .ToListAsync();
    }

    // Incoming
    public async Task<IncomingSmsMessage> CreateIncomingAsync(IncomingSmsMessage message)
    {
        message.TenantId = CurrentTenantId;
        _context.IncomingSmsMessages.Add(message);
        await _context.SaveChangesAsync();
        return message;
    }

    public async Task<IncomingSmsMessage?> GetIncomingByIdAsync(Guid id)
    {
        return await _context.IncomingSmsMessages
            .FirstOrDefaultAsync(m => m.Id == id && m.TenantId == CurrentTenantId);
    }

    public async Task<List<IncomingSmsMessage>> GetRecentIncomingAsync(int tenantId, int count = 50)
    {
        return await _context.IncomingSmsMessages
            .Where(m => m.TenantId == tenantId)
            .OrderByDescending(m => m.ReceivedAtUtc)
            .Take(count)
            .ToListAsync();
    }

    public async Task UpdateIncomingAsync(IncomingSmsMessage message)
    {
        _context.IncomingSmsMessages.Update(message);
        await _context.SaveChangesAsync();
    }
}
