using System.ComponentModel.DataAnnotations;

namespace FeeManagerDomain.Common.Messaging;

public class IncomingSmsMessage
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    
    [Required]
    [StringLength(20)]
    public required string FromPhone { get; set; }
    
    [Required]
    [StringLength(500)]
    public required string MessageText { get; set; }
    
    public DateTime ReceivedAtUtc { get; set; } = DateTime.UtcNow;
    
    public bool IsProcessed { get; set; } = false;
    
    public string? ProcessedNote { get; set; }
    
    public int TenantId { get; set; }
}
