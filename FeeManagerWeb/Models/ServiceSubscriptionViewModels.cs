using System.ComponentModel.DataAnnotations;

namespace FeeManagerWeb.Models;

public class CreateSubscriptionViewModel
{
    [Required]
    public Guid StudentId { get; set; }

    [Required]
    public Guid StudentServiceId { get; set; }

    [Required]
    public DateTime StartDate { get; set; } = DateTime.Today;

    [Range(0, 999999.99)]
    public decimal? CustomPrice { get; set; }

    public string? ConditionKey { get; set; }
    public string? SubscriptionLabel { get; set; }
    public string? Notes { get; set; }
}

public class UpdateSubscriptionViewModel
{
    [Range(0, 999999.99)]
    public decimal? CustomPrice { get; set; }

    public string? Notes { get; set; }
}

public class BulkBillViewModel
{
    [Required(ErrorMessage = "Please select an academic term")]
    public Guid AcademicTermId { get; set; }

    public Guid? StudentServiceId { get; set; }
}

public class RenewSubscriptionsViewModel
{
    [Required(ErrorMessage = "Please select the source term")]
    public Guid FromTermId { get; set; }

    [Required(ErrorMessage = "Please select the target term")]
    public Guid ToTermId { get; set; }

    public Guid? StudentServiceId { get; set; }
}
