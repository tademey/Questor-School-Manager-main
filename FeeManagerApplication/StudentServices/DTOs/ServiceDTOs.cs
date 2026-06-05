namespace FeeManagerApplication.StudentServices.DTOs;

public record StudentServiceDTO(
    Guid Id,
    int TenantId,
    string Category,
    string Name,
    string? Description,
    decimal BasePrice,
    string BillingFrequency,
    bool IsActive,
    DateTime CreatedDate,
    int ActiveSubscriptionCount
);

public record ServiceSubscriptionDTO(
    Guid Id,
    int TenantId,
    Guid StudentId,
    string StudentName,
    string StudentNumber,
    Guid StudentServiceId,
    string ServiceName,
    string ServiceCategory,
    Guid AcademicTermId,
    string TermName,
    string Status,
    DateTime StartDate,
    DateTime? EndDate,
    string? ConditionKey,
    string? SubscriptionLabel,
    decimal? CustomPrice,
    decimal EffectivePrice,
    string? SuspensionReason,
    DateTime? SuspendedDate,
    bool IsBilledForCurrentTerm,
    DateTime? LastBilledDate,
    string SubscribedBy,
    DateTime CreatedDate
);

public record ServiceBillingRuleDTO(
    Guid Id,
    Guid StudentServiceId,
    string RuleName,
    string? RuleDescription,
    string RuleType,
    decimal? FixedPrice,
    decimal? DiscountPercentage,
    decimal? DiscountAmount,
    string? ConditionKey,
    int Priority,
    bool IsActive,
    DateTime CreatedDate
);

public record BulkBillingResultDTO(
    int TotalProcessed,
    int TotalBilled,
    int TotalFailed,
    IReadOnlyList<string> Errors
);

public record ServiceBillResultDTO(
    Guid StudentId,
    string ServiceName,
    string ServiceCategory,
    string? RuleName,
    decimal BasePrice,
    decimal PriceMultiplier,
    decimal FinalPrice,
    decimal AdjustmentAmount,
    decimal AdjustmentPercentage,
    bool IsDiscount,
    string? Description
);
