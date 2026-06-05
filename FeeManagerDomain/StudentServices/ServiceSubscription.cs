using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Common;
using FeeManagerDomain.Common.Events;
using FeeManagerDomain.StudentServices.Events;
using FeeManagerDomain.Students;

namespace FeeManagerDomain.StudentServices;

/// <summary>
/// Represents a student's subscription to a school service for a specific academic term.
/// This is an aggregate root — all state changes happen through its domain methods.
/// </summary>
public class ServiceSubscription : IAggregateRoot
{
    private readonly List<IDomainEvent> _domainEvents = new();
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();
    public void ClearDomainEvents() => _domainEvents.Clear();
    private void AddDomainEvent(IDomainEvent @event) => _domainEvents.Add(@event);

    private ServiceSubscription() { }

    public ServiceSubscriptionId Id { get; private set; }
    public int TenantId { get; private set; }
    public StudentId StudentId { get; private set; }
    public StudentServiceId StudentServiceId { get; private set; }
    public AcademicTermId AcademicTermId { get; private set; }
    public SubscriptionStatus Status { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime? EndDate { get; private set; }

    /// <summary>
    /// Optional key to match billing rules (e.g. route name "Adenta", meal plan "FullBoard").
    /// </summary>
    public string? ConditionKey { get; private set; }

    /// <summary>Human-readable label for the condition (e.g. "Adenta Route", "Full Board").</summary>
    public string? SubscriptionLabel { get; private set; }

    /// <summary>Custom price override. When set, takes precedence over all billing rules.</summary>
    public decimal? CustomPrice { get; private set; }

    public string? SuspensionReason { get; private set; }
    public DateTime? SuspendedDate { get; private set; }
    public bool IsBilledForCurrentTerm { get; private set; }
    public DateTime? LastBilledDate { get; private set; }
    public string SubscribedBy { get; private set; } = string.Empty;
    public DateTime CreatedDate { get; private set; }
    public DateTime? LastModifiedDate { get; private set; }

    // Navigation properties — used by EF Core; never navigate cross-aggregate
    public virtual Students.Student? Student { get; private set; }
    public virtual StudentService? StudentService { get; private set; }
    public virtual AcademicTerm? AcademicTerm { get; private set; }

    public static ServiceSubscription Create(
        int tenantId,
        StudentId studentId,
        StudentServiceId studentServiceId,
        AcademicTermId academicTermId,
        DateTime startDate,
        string subscribedBy,
        string serviceName,
        ServiceCategory serviceCategory,
        decimal effectivePrice,
        string? conditionKey = null,
        string? subscriptionLabel = null,
        decimal? customPrice = null)
    {
        if (tenantId <= 0) throw new ArgumentException("TenantId must be positive.", nameof(tenantId));
        if (studentId == default) throw new ArgumentException("StudentId must be valid.", nameof(studentId));
        if (studentServiceId == default) throw new ArgumentException("StudentServiceId must be valid.", nameof(studentServiceId));
        if (academicTermId == default) throw new ArgumentException("AcademicTermId must be valid.", nameof(academicTermId));
        if (string.IsNullOrWhiteSpace(subscribedBy)) throw new ArgumentException("SubscribedBy is required.", nameof(subscribedBy));

        var subscription = new ServiceSubscription
        {
            Id = ServiceSubscriptionId.New(),
            TenantId = tenantId,
            StudentId = studentId,
            StudentServiceId = studentServiceId,
            AcademicTermId = academicTermId,
            Status = SubscriptionStatus.Active,
            StartDate = startDate,
            ConditionKey = conditionKey,
            SubscriptionLabel = subscriptionLabel?.Trim(),
            CustomPrice = customPrice,
            IsBilledForCurrentTerm = false,
            SubscribedBy = subscribedBy,
            CreatedDate = DateTime.UtcNow
        };

        subscription.AddDomainEvent(new StudentSubscribedToServiceEvent(
            tenantId, subscription.Id, studentId, studentServiceId, academicTermId,
            serviceName, serviceCategory, effectivePrice, subscribedBy));

        return subscription;
    }

    /// <summary>Suspends the subscription. Only active subscriptions may be suspended.</summary>
    public void Suspend(string? reason = null)
    {
        if (Status != SubscriptionStatus.Active)
            throw new InvalidOperationException($"Cannot suspend a subscription with status '{Status}'.");

        var wasBilled = IsBilledForCurrentTerm;
        Status = SubscriptionStatus.Suspended;
        SuspensionReason = reason;
        SuspendedDate = DateTime.UtcNow;
        LastModifiedDate = DateTime.UtcNow;

        AddDomainEvent(new ServiceSubscriptionSuspendedEvent(TenantId, Id, StudentId, StudentServiceId, AcademicTermId, reason, wasBilled));
    }

    /// <summary>Reinstates a suspended subscription.</summary>
    public void Reinstate()
    {
        if (Status != SubscriptionStatus.Suspended)
            throw new InvalidOperationException($"Cannot reinstate a subscription with status '{Status}'.");

        Status = SubscriptionStatus.Active;
        SuspensionReason = null;
        SuspendedDate = null;
        LastModifiedDate = DateTime.UtcNow;

        AddDomainEvent(new ServiceSubscriptionReinstatedEvent(TenantId, Id, StudentId, StudentServiceId));
    }

    /// <summary>Terminates the subscription permanently.</summary>
    public void Terminate(string? reason = null)
    {
        if (Status == SubscriptionStatus.Terminated)
            throw new InvalidOperationException("Subscription is already terminated.");

        var wasBilled = IsBilledForCurrentTerm;
        Status = SubscriptionStatus.Terminated;
        EndDate = DateTime.UtcNow;
        LastModifiedDate = DateTime.UtcNow;

        AddDomainEvent(new ServiceSubscriptionTerminatedEvent(TenantId, Id, StudentId, StudentServiceId, AcademicTermId, reason, wasBilled));
    }

    /// <summary>Marks this subscription as billed for the current term and raises a billing audit event.</summary>
    public void MarkBilled(string serviceName, decimal billedAmount)
    {
        IsBilledForCurrentTerm = true;
        LastBilledDate = DateTime.UtcNow;
        LastModifiedDate = DateTime.UtcNow;
        AddDomainEvent(new ServiceSubscriptionBilledEvent(TenantId, Id, StudentId, StudentServiceId, AcademicTermId, serviceName, billedAmount));
    }

    /// <summary>Resets billing flag at the start of a new term.</summary>
    public void ResetBillingForNewTerm()
    {
        IsBilledForCurrentTerm = false;
        LastModifiedDate = DateTime.UtcNow;
    }

    /// <summary>
    /// Resolves the effective price for this subscription.
    /// Priority: CustomPrice > best matching active rule (lowest Priority wins) > basePrice.
    /// </summary>
    public decimal GetEffectivePrice(decimal serviceBasePrice, IEnumerable<ServiceBillingRule>? rules = null)
    {
        if (CustomPrice.HasValue) return CustomPrice.Value;

        if (rules != null)
        {
            var matchingRule = rules
                .Where(r => r.IsActive && r.AppliesTo(ConditionKey))
                .OrderBy(r => r.Priority)
                .FirstOrDefault();

            if (matchingRule != null)
                return matchingRule.CalculatePrice(serviceBasePrice);
        }

        return serviceBasePrice;
    }

    /// <summary>
    /// Determines whether the subscription should be billed on the given date,
    /// based on billing frequency and active status.
    /// </summary>
    public bool ShouldBillOnDate(DateTime date, BillingFrequency frequency)
    {
        if (Status != SubscriptionStatus.Active) return false;
        if (date < StartDate) return false;
        if (EndDate.HasValue && date > EndDate.Value) return false;
        if (IsBilledForCurrentTerm && frequency == BillingFrequency.PerTerm) return false;

        return true;
    }

    public void UpdateConditionKey(string? conditionKey, string? subscriptionLabel = null)
    {
        ConditionKey = conditionKey;
        SubscriptionLabel = subscriptionLabel?.Trim();
        LastModifiedDate = DateTime.UtcNow;
    }

    public void UpdateCustomPrice(decimal? price)
    {
        if (price < 0) throw new ArgumentException("Custom price cannot be negative.", nameof(price));
        var oldPrice = CustomPrice;
        CustomPrice = price;
        LastModifiedDate = DateTime.UtcNow;
        if (IsBilledForCurrentTerm)
            AddDomainEvent(new SubscriptionCustomPriceChangedEvent(TenantId, Id, StudentId, StudentServiceId, AcademicTermId, oldPrice, price));
    }
}
