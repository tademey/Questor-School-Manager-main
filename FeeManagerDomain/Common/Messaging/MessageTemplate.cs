using System.ComponentModel.DataAnnotations;

namespace FeeManagerDomain.Common.Messaging;

public enum MessageTemplateType
{
    FeeReminder = 1,
    PaymentConfirmation = 2,
    BalanceAlert = 3,
    GeneralAnnouncement = 4,
    Custom = 99
}

public class MessageTemplate
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    [StringLength(100)]
    public required string Name { get; set; }
    
    public MessageTemplateType Type { get; set; }
    
    [Required]
    [StringLength(500)]
    public required string TemplateText { get; set; }
    
    public bool IsActive { get; set; } = true;
    
    public int TenantId { get; set; }
    
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    
    [StringLength(500)]
    public string? Description { get; set; }
}
