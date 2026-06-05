using FeeManagerDomain.Common.Messaging;
using FeeManagerInfrastructure.Tenancy;
using FeeManagerWeb.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FeeManagerWeb.Controllers;

[Authorize]
public class MessagingController : Controller
{
    private readonly IMessagingService _messagingService;
    private readonly ISmsRepository _smsRepository;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<MessagingController> _logger;

    public MessagingController(
        IMessagingService messagingService,
        ISmsRepository smsRepository,
        ITenantContext tenantContext,
        ILogger<MessagingController> logger)
    {
        _messagingService = messagingService;
        _smsRepository = smsRepository;
        _tenantContext = tenantContext;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult SendSms()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SendSms(string toPhone, string message)
    {
        if (string.IsNullOrWhiteSpace(toPhone) || string.IsNullOrWhiteSpace(message))
        {
            TempData["Error"] = "Phone number and message are required.";
            return View();
        }

        try
        {
            var success = await _messagingService.SendFeeReminderAsync(toPhone, message);
            if (success)
            {
                TempData["Success"] = $"SMS queued successfully to {toPhone}";
                _logger.LogInformation("Manual SMS sent to {Phone}", toPhone);
            }
            else
            {
                TempData["Warning"] = "SMS provider returned false. Check logs and configuration.";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send manual SMS to {Phone}", toPhone);
            TempData["Error"] = $"Failed to send SMS: {ex.Message}";
        }

        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string? direction = null,
        string? status = null,
        string? phone = null,
        int outgoingPage = 1,
        int incomingPage = 1)
    {
        const int pageSize = 50;
        
        var model = new MessagingHistoryViewModel
        {
            Direction = direction,
            Status = status,
            Phone = phone,
            CurrentOutgoingPage = outgoingPage,
            CurrentIncomingPage = incomingPage
        };

        var tenantId = _tenantContext.CurrentTenantId;
        if (!tenantId.HasValue)
        {
            _logger.LogWarning(
                "Messaging history blocked: no tenant context for user {User}",
                User?.Identity?.Name ?? "Unknown");

            TempData["Error"] = "Tenant context is required to view messaging history. If you are SuperAdmin, impersonate a tenant first.";
            model.OutgoingMessages = new List<OutgoingSmsMessage>();
            model.IncomingMessages = new List<IncomingSmsMessage>();
            model.TotalOutgoingPages = 0;
            model.TotalIncomingPages = 0;
            return View(model);
        }
        
        // Get all outgoing messages for statistics and filtering
        var allOutgoing = await _smsRepository.GetRecentOutgoingAsync(tenantId.Value, 5000);
        
        // Apply filters
        var filteredOutgoing = allOutgoing.AsEnumerable();
        
        if (!string.IsNullOrEmpty(status) && Enum.TryParse<SmsQueueStatus>(status, out var statusEnum))
        {
            filteredOutgoing = filteredOutgoing.Where(m => m.Status == statusEnum);
        }
        
        if (!string.IsNullOrEmpty(phone))
        {
            filteredOutgoing = filteredOutgoing.Where(m => m.ToPhone.Contains(phone));
        }
        
        var filteredOutgoingList = filteredOutgoing.ToList();
        
        // Calculate statistics
        model.TotalSent = allOutgoing.Count(m => m.Status == SmsQueueStatus.Sent);
        model.TotalPending = allOutgoing.Count(m => m.Status == SmsQueueStatus.Pending);
        model.TotalFailed = allOutgoing.Count(m => m.Status == SmsQueueStatus.Failed);
        
        // Paginate outgoing
        model.TotalOutgoing = filteredOutgoingList.Count;
        model.TotalOutgoingPages = (int)Math.Ceiling(model.TotalOutgoing / (double)pageSize);
        model.OutgoingMessages = filteredOutgoingList
            .Skip((outgoingPage - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        // Get incoming messages if not filtering for outgoing only
        if (direction != "outgoing")
        {
            var allIncoming = await _smsRepository.GetRecentIncomingAsync(tenantId.Value, 5000);
            
            var filteredIncoming = allIncoming.AsEnumerable();
            
            if (!string.IsNullOrEmpty(phone))
            {
                filteredIncoming = filteredIncoming.Where(m => m.FromPhone.Contains(phone));
            }
            
            var filteredIncomingList = filteredIncoming.ToList();
            
            model.TotalReceived = allIncoming.Count;
            model.TotalIncoming = filteredIncomingList.Count;
            model.TotalIncomingPages = (int)Math.Ceiling(model.TotalIncoming / (double)pageSize);
            model.IncomingMessages = filteredIncomingList
                .Skip((incomingPage - 1) * pageSize)
                .Take(pageSize)
                .ToList();
        }

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Retry(Guid id)
    {
        try
        {
            var message = await _smsRepository.GetOutgoingByIdAsync(id);
            
            if (message == null)
            {
                return Json(new { success = false, message = "Message not found" });
            }

            // Reset for retry
            message.Status = SmsQueueStatus.Pending;
            message.RetryCount = 0;
            message.NextRetryAtUtc = DateTime.UtcNow;
            message.ErrorMessage = null;
            
            await _smsRepository.UpdateOutgoingAsync(message);
            
            _logger.LogInformation("SMS {MessageId} reset for retry", id);
            return Json(new { success = true });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retry SMS {MessageId}", id);
            return Json(new { success = false, message = ex.Message });
        }
    }
}
