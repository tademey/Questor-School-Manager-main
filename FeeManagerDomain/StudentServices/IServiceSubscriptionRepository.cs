using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Students;

namespace FeeManagerDomain.StudentServices;

public interface IServiceSubscriptionRepository
{
    Task<ServiceSubscription?> GetByIdAsync(ServiceSubscriptionId id);
    Task<ServiceSubscription?> GetActiveSubscriptionAsync(StudentId studentId, StudentServiceId serviceId, AcademicTermId academicTermId);
    Task<IReadOnlyList<ServiceSubscription>> GetActiveByStudentAndTermAsync(StudentId studentId, AcademicTermId academicTermId);
    Task<IReadOnlyList<ServiceSubscription>> GetAllByStudentAsync(StudentId studentId);
    Task<IReadOnlyList<ServiceSubscription>> GetUnbilledSubscriptionsForTermAsync(AcademicTermId academicTermId, int tenantId);
    Task<IReadOnlyList<ServiceSubscription>> GetActiveByServiceAsync(StudentServiceId serviceId, AcademicTermId academicTermId);
    Task<IReadOnlyList<ServiceSubscription>> GetActiveByTermAsync(AcademicTermId termId, int tenantId, StudentServiceId? serviceId = null);
    Task<IReadOnlyList<ServiceSubscription>> GetAllByTermAsync(AcademicTermId termId, int tenantId, StudentServiceId? serviceId = null);
    Task<bool> HasActiveSubscriptionAsync(StudentId studentId, StudentServiceId serviceId, AcademicTermId academicTermId);
    Task<ServiceSubscription> AddAsync(ServiceSubscription subscription);
    Task UpdateAsync(ServiceSubscription subscription);
    Task<IReadOnlyList<ServiceSubscription>> GetRecentAsync(int tenantId, int count);
}
