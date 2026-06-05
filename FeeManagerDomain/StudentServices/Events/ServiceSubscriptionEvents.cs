using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Common.Events;
using FeeManagerDomain.Students;
using MediatR;

namespace FeeManagerDomain.StudentServices.Events;

public class StudentSubscribedToServiceEvent : DomainEvent, INotification
{
    public int TenantId { get; }
    public ServiceSubscriptionId SubscriptionId { get; }
    public StudentId StudentId { get; }
    public StudentServiceId StudentServiceId { get; }
    public AcademicTermId AcademicTermId { get; }
    public string ServiceName { get; }
    public ServiceCategory ServiceCategory { get; }
    public decimal EffectivePrice { get; }
    public string SubscribedBy { get; }

    public StudentSubscribedToServiceEvent(int tenantId, ServiceSubscriptionId subscriptionId, StudentId studentId,
        StudentServiceId studentServiceId, AcademicTermId academicTermId, string serviceName,
        ServiceCategory serviceCategory, decimal effectivePrice, string subscribedBy)
    {
        TenantId = tenantId;
        SubscriptionId = subscriptionId;
        StudentId = studentId;
        StudentServiceId = studentServiceId;
        AcademicTermId = academicTermId;
        ServiceName = serviceName;
        ServiceCategory = serviceCategory;
        EffectivePrice = effectivePrice;
        SubscribedBy = subscribedBy;
    }
}

public class ServiceSubscriptionSuspendedEvent : DomainEvent, INotification
{
    public int TenantId { get; }
    public ServiceSubscriptionId SubscriptionId { get; }
    public StudentId StudentId { get; }
    public StudentServiceId StudentServiceId { get; }
    public AcademicTermId AcademicTermId { get; }
    public string? SuspensionReason { get; }
    public bool WasBilledForCurrentTerm { get; }

    public ServiceSubscriptionSuspendedEvent(int tenantId, ServiceSubscriptionId subscriptionId, StudentId studentId,
        StudentServiceId studentServiceId, AcademicTermId academicTermId, string? suspensionReason, bool wasBilledForCurrentTerm)
    {
        TenantId = tenantId;
        SubscriptionId = subscriptionId;
        StudentId = studentId;
        StudentServiceId = studentServiceId;
        AcademicTermId = academicTermId;
        SuspensionReason = suspensionReason;
        WasBilledForCurrentTerm = wasBilledForCurrentTerm;
    }
}

public class ServiceSubscriptionReinstatedEvent : DomainEvent, INotification
{
    public int TenantId { get; }
    public ServiceSubscriptionId SubscriptionId { get; }
    public StudentId StudentId { get; }
    public StudentServiceId StudentServiceId { get; }

    public ServiceSubscriptionReinstatedEvent(int tenantId, ServiceSubscriptionId subscriptionId, StudentId studentId,
        StudentServiceId studentServiceId)
    {
        TenantId = tenantId;
        SubscriptionId = subscriptionId;
        StudentId = studentId;
        StudentServiceId = studentServiceId;
    }
}

public class ServiceSubscriptionTerminatedEvent : DomainEvent, INotification
{
    public int TenantId { get; }
    public ServiceSubscriptionId SubscriptionId { get; }
    public StudentId StudentId { get; }
    public StudentServiceId StudentServiceId { get; }
    public AcademicTermId AcademicTermId { get; }
    public string? TerminationReason { get; }
    public bool WasBilledForCurrentTerm { get; }

    public ServiceSubscriptionTerminatedEvent(int tenantId, ServiceSubscriptionId subscriptionId, StudentId studentId,
        StudentServiceId studentServiceId, AcademicTermId academicTermId, string? terminationReason, bool wasBilledForCurrentTerm)
    {
        TenantId = tenantId;
        SubscriptionId = subscriptionId;
        StudentId = studentId;
        StudentServiceId = studentServiceId;
        AcademicTermId = academicTermId;
        TerminationReason = terminationReason;
        WasBilledForCurrentTerm = wasBilledForCurrentTerm;
    }
}

public class ServiceSubscriptionBilledEvent : DomainEvent, INotification
{
    public int TenantId { get; }
    public ServiceSubscriptionId SubscriptionId { get; }
    public StudentId StudentId { get; }
    public StudentServiceId StudentServiceId { get; }
    public AcademicTermId AcademicTermId { get; }
    public string ServiceName { get; }
    public decimal BilledAmount { get; }

    public ServiceSubscriptionBilledEvent(int tenantId, ServiceSubscriptionId subscriptionId, StudentId studentId,
        StudentServiceId studentServiceId, AcademicTermId academicTermId, string serviceName, decimal billedAmount)
    {
        TenantId = tenantId;
        SubscriptionId = subscriptionId;
        StudentId = studentId;
        StudentServiceId = studentServiceId;
        AcademicTermId = academicTermId;
        ServiceName = serviceName;
        BilledAmount = billedAmount;
    }
}

public class SubscriptionCustomPriceChangedEvent : DomainEvent, INotification
{
    public int TenantId { get; }
    public ServiceSubscriptionId SubscriptionId { get; }
    public StudentId StudentId { get; }
    public StudentServiceId StudentServiceId { get; }
    public AcademicTermId AcademicTermId { get; }
    public decimal? OldPrice { get; }
    public decimal? NewPrice { get; }

    public SubscriptionCustomPriceChangedEvent(int tenantId, ServiceSubscriptionId subscriptionId, StudentId studentId,
        StudentServiceId studentServiceId, AcademicTermId academicTermId, decimal? oldPrice, decimal? newPrice)
    {
        TenantId = tenantId;
        SubscriptionId = subscriptionId;
        StudentId = studentId;
        StudentServiceId = studentServiceId;
        AcademicTermId = academicTermId;
        OldPrice = oldPrice;
        NewPrice = newPrice;
    }
}
