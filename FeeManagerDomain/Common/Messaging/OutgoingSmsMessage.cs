using System.ComponentModel.DataAnnotations;

namespace FeeManagerDomain.Common.Messaging;

public enum SmsQueueStatus
{
    Pending = 0,
    Sending = 1,
    Sent = 2,
    Failed = 3,
    Cancelled = 4
}

public class OutgoingSmsMessage
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    
    [Required]
    [StringLength(20)]
    public required string ToPhone { get; set; }
    
    [Required]
    [StringLength(500)]
    public required string MessageText { get; set; }
    
    public SmsQueueStatus Status { get; set; } = SmsQueueStatus.Pending;
    
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    
    public DateTime? SentAtUtc { get; set; }
    
    public int RetryCount { get; set; } = 0;
    
    public int MaxRetries { get; set; } = 3;
    
    public DateTime? NextRetryAtUtc { get; set; }
    
    public string? ErrorMessage { get; set; }
    
    [StringLength(100)]
    public string? CreatedBy { get; set; }
    
    [StringLength(50)]
    public string? MessageType { get; set; } // FeeReminder, PaymentConfirmation, etc.
    
    public int TenantId { get; set; }
}
