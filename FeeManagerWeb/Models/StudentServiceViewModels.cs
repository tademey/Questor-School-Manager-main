using System.ComponentModel.DataAnnotations;
using FeeManagerApplication.StudentServices.DTOs;
using FeeManagerDomain.StudentServices;

namespace FeeManagerWeb.Models;

public class CreateStudentServiceViewModel
{
    [Required(ErrorMessage = "Service name is required")]
    [StringLength(100, ErrorMessage = "Service name cannot exceed 100 characters")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Please select a category")]
    public ServiceCategory Category { get; set; }

    [Required(ErrorMessage = "Base price is required")]
    [Range(0, 999999.99, ErrorMessage = "Base price must be between 0 and 999,999.99")]
    public decimal BasePrice { get; set; }

    [Required(ErrorMessage = "Billing frequency is required")]
    public BillingFrequency BillingFrequency { get; set; }
}

public class UpdateStudentServiceViewModel
{
    [Required(ErrorMessage = "Service name is required")]
    [StringLength(100, ErrorMessage = "Service name cannot exceed 100 characters")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Base price is required")]
    [Range(0, 999999.99, ErrorMessage = "Base price must be between 0 and 999,999.99")]
    public decimal BasePrice { get; set; }

    [Required(ErrorMessage = "Billing frequency is required")]
    public BillingFrequency BillingFrequency { get; set; }
}

// Dashboard ViewModel
public class ServicesDashboardViewModel
{
    public int TotalServices { get; set; }
    public int ActiveServices { get; set; }
    public int ActiveSubscriptions { get; set; }
    public IReadOnlyList<ServiceSubscriptionDTO> RecentSubscriptions { get; set; } = Array.Empty<ServiceSubscriptionDTO>();
}

// Billing Rule ViewModels
public class CreateBillingRuleViewModel
{
    [Required]
    public Guid StudentServiceId { get; set; }

    [Required(ErrorMessage = "Rule name is required")]
    [StringLength(100)]
    public string RuleName { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Rule type is required")]
    public BillingRuleType RuleType { get; set; }

    public string? ConditionKey { get; set; }

    [Range(0, 999999.99)]
    public decimal? FixedPrice { get; set; }

    [Range(0, 100)]
    public decimal? DiscountPercentage { get; set; }

    [Range(0, 999999.99)]
    public decimal? DiscountAmount { get; set; }

    [Range(1, 9999)]
    public int Priority { get; set; } = 100;
}

public class UpdateBillingRuleViewModel
{
    [Required]
    public Guid StudentServiceId { get; set; }

    [Required]
    public Guid RuleId { get; set; }

    [Required(ErrorMessage = "Rule name is required")]
    [StringLength(100)]
    public string RuleName { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Rule type is required")]
    public BillingRuleType RuleType { get; set; }

    public string? ConditionKey { get; set; }

    [Range(0, 999999.99)]
    public decimal? FixedPrice { get; set; }

    [Range(0, 100)]
    public decimal? DiscountPercentage { get; set; }

    [Range(0, 999999.99)]
    public decimal? DiscountAmount { get; set; }

    [Range(1, 9999)]
    public int Priority { get; set; } = 100;

    public bool IsActive { get; set; } = true;
}
