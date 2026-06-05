using Microsoft.EntityFrameworkCore;
using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.StudentServices;
using FeeManagerDomain.Students;
using FeeManagerInfrastructure.Data;

namespace FeeManagerInfrastructure.Domain.Students;

public class ServiceSubscriptionRepository : IServiceSubscriptionRepository
{
    private readonly FeeManagerDbContext _context;

    public ServiceSubscriptionRepository(FeeManagerDbContext context)
    {
        _context = context;
    }

    public async Task<ServiceSubscription?> GetByIdAsync(ServiceSubscriptionId id)
    {
        return await _context.ServiceSubscriptions
            .Include(s => s.Student)
            .Include(s => s.StudentService)
                .ThenInclude(ss => ss!.BillingRules)
            .Include(s => s.AcademicTerm)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<ServiceSubscription?> GetActiveSubscriptionAsync(StudentId studentId, StudentServiceId serviceId, AcademicTermId academicTermId)
    {
        return await _context.ServiceSubscriptions
            .Include(s => s.StudentService)
                .ThenInclude(ss => ss!.BillingRules)
            .FirstOrDefaultAsync(s =>
                s.StudentId == studentId &&
                s.StudentServiceId == serviceId &&
                s.AcademicTermId == academicTermId &&
                s.Status == SubscriptionStatus.Active);
    }

    public async Task<IReadOnlyList<ServiceSubscription>> GetActiveByStudentAndTermAsync(StudentId studentId, AcademicTermId academicTermId)
    {
        return await _context.ServiceSubscriptions
            .Where(s => s.StudentId == studentId && s.AcademicTermId == academicTermId && s.Status == SubscriptionStatus.Active)
            .Include(s => s.Student)
            .Include(s => s.StudentService)
                .ThenInclude(ss => ss!.BillingRules)
            .Include(s => s.AcademicTerm)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<ServiceSubscription>> GetAllByStudentAsync(StudentId studentId)
    {
        return await _context.ServiceSubscriptions
            .Where(s => s.StudentId == studentId)
            .Include(s => s.StudentService)
                .ThenInclude(ss => ss!.BillingRules)
            .Include(s => s.AcademicTerm)
            .OrderByDescending(s => s.CreatedDate)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<ServiceSubscription>> GetUnbilledSubscriptionsForTermAsync(AcademicTermId academicTermId, int tenantId)
    {
        return await _context.ServiceSubscriptions
            .Where(s => s.AcademicTermId == academicTermId && s.TenantId == tenantId &&
                        s.Status == SubscriptionStatus.Active && !s.IsBilledForCurrentTerm)
            .Include(s => s.Student)
            .Include(s => s.StudentService)
                .ThenInclude(ss => ss!.BillingRules)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<ServiceSubscription>> GetActiveByServiceAsync(StudentServiceId serviceId, AcademicTermId academicTermId)
    {
        return await _context.ServiceSubscriptions
            .Where(s => s.StudentServiceId == serviceId && s.AcademicTermId == academicTermId && s.Status == SubscriptionStatus.Active)
            .Include(s => s.Student)
            .Include(s => s.StudentService)
                .ThenInclude(ss => ss!.BillingRules)
            .ToListAsync();
    }

    public async Task<bool> HasActiveSubscriptionAsync(StudentId studentId, StudentServiceId serviceId, AcademicTermId academicTermId)
    {
        return await _context.ServiceSubscriptions.AnyAsync(s =>
            s.StudentId == studentId &&
            s.StudentServiceId == serviceId &&
            s.AcademicTermId == academicTermId &&
            s.Status == SubscriptionStatus.Active);
    }

    public async Task<ServiceSubscription> AddAsync(ServiceSubscription subscription)
    {
        _context.ServiceSubscriptions.Add(subscription);
        return subscription;
    }

    public async Task UpdateAsync(ServiceSubscription subscription)
    {
        _context.ServiceSubscriptions.Update(subscription);
    }

    public async Task<IReadOnlyList<ServiceSubscription>> GetActiveByTermAsync(AcademicTermId termId, int tenantId, StudentServiceId? serviceId = null)
    {
        var query = _context.ServiceSubscriptions
            .Where(s => s.AcademicTermId == termId && s.TenantId == tenantId && s.Status == SubscriptionStatus.Active)
            .Include(s => s.Student)
            .Include(s => s.StudentService)
                .ThenInclude(ss => ss!.BillingRules)
            .AsQueryable();

        if (serviceId.HasValue)
            query = query.Where(s => s.StudentServiceId == serviceId.Value);

        return await query.ToListAsync();
    }

    public async Task<IReadOnlyList<ServiceSubscription>> GetAllByTermAsync(AcademicTermId termId, int tenantId, StudentServiceId? serviceId = null)
    {
        var query = _context.ServiceSubscriptions
            .Where(s => s.AcademicTermId == termId && s.TenantId == tenantId)
            .Include(s => s.Student)
            .Include(s => s.StudentService)
                .ThenInclude(ss => ss!.BillingRules)
            .AsQueryable();

        if (serviceId.HasValue)
            query = query.Where(s => s.StudentServiceId == serviceId.Value);

        return await query.ToListAsync();
    }

    public async Task<IReadOnlyList<ServiceSubscription>> GetRecentAsync(int tenantId, int count)
    {
        return await _context.ServiceSubscriptions
            .Include(s => s.Student)
            .Include(s => s.StudentService)
            .Include(s => s.AcademicTerm)
            .OrderByDescending(s => s.CreatedDate)
            .Take(count)
            .ToListAsync();
    }
}

