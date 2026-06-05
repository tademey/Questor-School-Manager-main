using FeeManagerDomain.Common.Messaging;
using Microsoft.AspNetCore.Http;

namespace FeeManagerWeb.Models;

public class MessagingHistoryViewModel
{
    public List<OutgoingSmsMessage> OutgoingMessages { get; set; } = new();
    public List<IncomingSmsMessage> IncomingMessages { get; set; } = new();
    
    // Statistics
    public int TotalSent { get; set; }
    public int TotalPending { get; set; }
    public int TotalFailed { get; set; }
    public int TotalReceived { get; set; }
    
    // Pagination
    public int CurrentOutgoingPage { get; set; } = 1;
    public int TotalOutgoingPages { get; set; }
    public int TotalOutgoing { get; set; }
    
    public int CurrentIncomingPage { get; set; } = 1;
    public int TotalIncomingPages { get; set; }
    public int TotalIncoming { get; set; }
    
    // Filters
    public string? Direction { get; set; }
    public string? Status { get; set; }
    public string? Phone { get; set; }
    
    public string GetQueryString()
    {
        var parts = new List<string>();
        if (!string.IsNullOrEmpty(Direction)) parts.Add($"direction={Direction}");
        if (!string.IsNullOrEmpty(Status)) parts.Add($"status={Status}");
        if (!string.IsNullOrEmpty(Phone)) parts.Add($"phone={Phone}");
        return parts.Any() ? "&" + string.Join("&", parts) : "";
    }
}
