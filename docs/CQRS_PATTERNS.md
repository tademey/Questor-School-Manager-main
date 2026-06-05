# CQRS Patterns Reference — FeeManager

Code templates and conventions for every CQRS construct in this codebase.
All code uses MediatR 12.x. All entity IDs are `long`. `TenantId` is always `int`.

---

## 1. Command (Write Operation)

**Rule:** Commands mutate state. Load aggregate → call domain method → save via `IUnitOfWork`. Return a result DTO or `Unit`. Never query/read from a command handler beyond what is needed to load the aggregate.

### File layout
```
FeeManagerApplication/
  Finance/
    Commands/
      MakePayment/
        MakePaymentCommand.cs
        MakePaymentCommandHandler.cs
```

### MakePaymentCommand.cs
```csharp
using MediatR;

namespace FeeManagerApplication.Finance.Commands.MakePayment;

public record MakePaymentCommand(
    string StudentNumber,
    decimal Amount,
    string PaymentMode
) : IRequest<PaymentResult>;
```

### MakePaymentCommandHandler.cs
```csharp
using FeeManagerDomain.Finance;
using FeeManagerDomain.Common;
using FeeManagerDomain.Common.ValueObjects;
using FeeManagerDomain.AcademicPeriod;
using MediatR;

namespace FeeManagerApplication.Finance.Commands.MakePayment;

public class MakePaymentCommandHandler : IRequestHandler<MakePaymentCommand, PaymentResult>
{
    private readonly IStudentAccountRepository _accountRepository;
    private readonly IBillPaymentLineRepository _bplRepository;
    private readonly IAcademicPeriodRepository _periodRepository;
    private readonly IPaymentReferenceGenerator _referenceGenerator;
    private readonly IUnitOfWork _unitOfWork;

    public MakePaymentCommandHandler(
        IStudentAccountRepository accountRepository,
        IBillPaymentLineRepository bplRepository,
        IAcademicPeriodRepository periodRepository,
        IPaymentReferenceGenerator referenceGenerator,
        IUnitOfWork unitOfWork)
    {
        _accountRepository = accountRepository;
        _bplRepository = bplRepository;
        _periodRepository = periodRepository;
        _referenceGenerator = referenceGenerator;
        _unitOfWork = unitOfWork;
    }

    public async Task<PaymentResult> Handle(MakePaymentCommand request, CancellationToken cancellationToken)
    {
        // 1. Load supporting data
        var currentTerm = await _periodRepository.GetCurrentTermAsync()
            ?? throw new InvalidOperationException("No current academic term is set.");

        var reference = await _referenceGenerator.GenerateAsync();

        // 2. Load aggregate
        var account = await _accountRepository.GetByStudentNumberAsync(request.StudentNumber)
            ?? throw new InvalidOperationException($"Account not found: {request.StudentNumber}");

        // 3. Load or create BillPaymentLine for the current term
        var bpl = await _bplRepository.GetCurrentForStudentAccountAsync(account.ID, currentTerm.ID)
            ?? BillPaymentLine.CreateBillPaymentLine(account.TenantId, account.ID, currentTerm.ID);

        // 4. Call domain behavior — domain raises PaymentReceivedEvent internally
        var amount = Money.Create(request.Amount);
        bpl.AddPayment(account.TenantId, request.Amount, request.PaymentMode, reference);

        // 5. Keep StudentAccount.Balance in sync
        account.AdjustBalance(amount.Negate());

        // 6. Persist both aggregates atomically
        await _bplRepository.UpdateAsync(bpl);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        // Domain event (PaymentReceivedEvent) is dispatched by DbContext after SaveChanges

        return PaymentResult.Success(reference, amount, account.Balance);
    }
}
```

---

## 2. Query (Read Operation)

**Rule:** Queries are read-only — no state changes, no SaveChanges. Load aggregate, map to DTO, return.

### File layout
```
FeeManagerApplication/
  Finance/
    Queries/
      GetStudentAccount/
        GetStudentAccountQuery.cs
        GetStudentAccountQueryHandler.cs
```

### GetStudentAccountQuery.cs
```csharp
using FeeManagerApplication.Finance.DTOs;
using MediatR;

namespace FeeManagerApplication.Finance.Queries.GetStudentAccount;

public record GetStudentAccountQuery(string StudentNumber) : IRequest<StudentAccountDTO?>;
```

### GetStudentAccountQueryHandler.cs
```csharp
using FeeManagerApplication.Finance.DTOs;
using FeeManagerDomain.Finance;
using MediatR;

namespace FeeManagerApplication.Finance.Queries.GetStudentAccount;

public class GetStudentAccountQueryHandler : IRequestHandler<GetStudentAccountQuery, StudentAccountDTO?>
{
    private readonly IStudentAccountRepository _repository;

    public GetStudentAccountQueryHandler(IStudentAccountRepository repository)
        => _repository = repository;

    public async Task<StudentAccountDTO?> Handle(GetStudentAccountQuery request, CancellationToken cancellationToken)
    {
        var account = await _repository.GetByStudentNumberAsync(request.StudentNumber);
        return account == null ? null : MapToDTO(account);
    }

    private static StudentAccountDTO MapToDTO(StudentAccount account) => new(
        Id: account.ID,
        StudentNumber: account.StudentNumber.Value,
        StudentName: account.Student?.Name.FullName ?? string.Empty,
        Balance: account.Balance.Amount,
        IsActive: account.IsActive
        // ... map remaining fields
    );
}
```

### List query with filtering
```csharp
public record GetStudentAccountsListQuery(
    int? TermId,
    long? GradeId,
    string? SearchText,
    int Page = 1,
    int PageSize = 50
) : IRequest<PagedResult<StudentAccountSummaryDTO>>;

public class GetStudentAccountsListQueryHandler
    : IRequestHandler<GetStudentAccountsListQuery, PagedResult<StudentAccountSummaryDTO>>
{
    private readonly IStudentAccountRepository _repository;

    public GetStudentAccountsListQueryHandler(IStudentAccountRepository repository)
        => _repository = repository;

    public async Task<PagedResult<StudentAccountSummaryDTO>> Handle(
        GetStudentAccountsListQuery request, CancellationToken cancellationToken)
    {
        // Use repository method that filters at DB level — no in-memory filtering
        var (items, total) = await _repository.GetPagedAsync(
            termId: request.TermId,
            gradeId: request.GradeId,
            searchText: request.SearchText,
            page: request.Page,
            pageSize: request.PageSize);

        return new PagedResult<StudentAccountSummaryDTO>(
            Items: items.Select(MapToSummaryDTO).ToList(),
            TotalCount: total,
            Page: request.Page,
            PageSize: request.PageSize);
    }

    private static StudentAccountSummaryDTO MapToSummaryDTO(StudentAccount account) => new(/* ... */);
}
```

---

## 3. Domain Event Handler

**Rule:** Handles side effects after a command's SaveChanges completes. Create ledger records, send notifications, trigger cross-aggregate workflows. Event handlers may call `IUnitOfWork.SaveChangesAsync()` for their own writes.

### File layout
```
FeeManagerApplication/
  Finance/
    EventHandlers/
      PaymentReceivedEventHandler.cs
```

### PaymentReceivedEventHandler.cs
```csharp
using FeeManagerDomain.Finance;
using FeeManagerDomain.Finance.Events;
using FeeManagerDomain.Common;
using MediatR;

namespace FeeManagerApplication.Finance.EventHandlers;

/// <summary>
/// Creates the PaymentTransaction ledger record when a payment is confirmed.
/// PaymentTransaction is ONLY ever created here — never in command handlers.
/// </summary>
public class PaymentReceivedEventHandler : INotificationHandler<PaymentReceivedEvent>
{
    private readonly IPaymentTransactionRepository _txRepository;
    private readonly IUnitOfWork _unitOfWork;

    public PaymentReceivedEventHandler(
        IPaymentTransactionRepository txRepository,
        IUnitOfWork unitOfWork)
    {
        _txRepository = txRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(PaymentReceivedEvent notification, CancellationToken cancellationToken)
    {
        var transaction = PaymentTransaction.CreatePayment(
            tenantId: notification.TenantId,
            studentName: notification.StudentName,
            studentNumber: notification.StudentNumber.Value,
            gradeId: notification.GradeId,
            academicTermId: notification.AcademicTermId,
            description: $"Payment received — {notification.PaymentMode}",
            amount: notification.PaymentAmount.Amount,
            paymentMode: Enum.Parse<PaymentMode>(notification.PaymentMode, ignoreCase: true),
            referenceNumber: notification.PaymentReference
        );

        await _txRepository.AddAsync(transaction);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
```

---

## 4. Aggregate Root — Adding a New Domain Method

**Rule:** All state changes go through aggregate methods. Private setters. Raise domain events for significant operations. Never bypass via property setters.

```csharp
// In BillPaymentLine.cs

/// <summary>
/// Records a payment against this bill payment line.
/// Recalculates running totals and raises PaymentReceivedEvent.
/// </summary>
public Payment AddPayment(int tenantId, decimal amount, string paymentMode, string reference)
{
    // Guard invariants first
    if (!IsCurrent)
        throw new InvalidOperationException("Cannot add payments to a non-current bill payment line.");
    if (amount <= 0)
        throw new ArgumentException("Payment amount must be positive.", nameof(amount));
    if (string.IsNullOrWhiteSpace(reference))
        throw new ArgumentException("Payment reference is required.", nameof(reference));

    // Create child entity via its factory
    var payment = Payment.CreatePayment(tenantId, Id, amount, paymentMode, reference);
    Payments.Add(payment);

    // Update derived state — always inside the aggregate, never outside
    RecalculateTotals();

    // Raise domain event — dispatched by DbContext after SaveChanges
    AddDomainEvent(new PaymentReceivedEvent(
        tenantId: tenantId,
        accountId: StudentAccountId,
        studentNumber: /* passed in or resolved */,
        amount: Money.Create(amount),
        reference: reference,
        paymentMode: paymentMode
    ));

    return payment;
}

// Private helper — only called from within the aggregate
private void RecalculateTotals()
{
    TotalPaid = Payments.Sum(p => p.Amount);
    TotalBill = Bills.Sum(b => b.OriginalAmount - b.WaivedAmount);
    TotalRefunds = Refunds.Sum(r => r.Amount);
}
```

---

## 5. Adding a New Aggregate Root

```csharp
using FeeManagerDomain.Common;
using FeeManagerDomain.Common.Events;

namespace FeeManagerDomain.Finance;

public class NewAggregate : IAggregateRoot
{
    // --- IAggregateRoot ---
    private readonly List<IDomainEvent> _domainEvents = new();
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();
    public void ClearDomainEvents() => _domainEvents.Clear();
    protected void AddDomainEvent(IDomainEvent @event) => _domainEvents.Add(@event);

    // --- Identity ---
    public long ID { get; private set; }
    public int TenantId { get; private set; }  // always int

    // --- Properties (private setters) ---
    public string Name { get; private set; } = string.Empty;

    // --- EF Core constructor ---
    private NewAggregate() { }

    // --- Factory method ---
    public static NewAggregate Create(int tenantId, string name)
    {
        if (tenantId <= 0) throw new ArgumentException("TenantId must be positive", nameof(tenantId));
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required", nameof(name));

        return new NewAggregate
        {
            TenantId = tenantId,
            Name = name.Trim()
        };
    }

    // --- Domain methods ---
    public void Rename(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName)) throw new ArgumentException("Name is required", nameof(newName));
        Name = newName.Trim();
        AddDomainEvent(new NewAggregateRenamedEvent(ID, newName));
    }
}
```

---

## 6. Repository Interface (Domain Layer)

```csharp
// FeeManagerDomain/Finance/IBillPaymentLineRepository.cs
using FeeManagerDomain.Finance;

namespace FeeManagerDomain.Finance;

public interface IBillPaymentLineRepository
{
    Task<BillPaymentLine?> GetByIdAsync(long id);
    Task<BillPaymentLine?> GetCurrentForStudentAccountAsync(long studentAccountId, int termId);
    Task<IEnumerable<BillPaymentLine>> GetAllForStudentAccountAsync(long studentAccountId);
    Task<BillPaymentLine> AddAsync(BillPaymentLine bpl);
    Task<BillPaymentLine> UpdateAsync(BillPaymentLine bpl);
}
```

**Rules:**
- Methods return domain entities or primitives only — no `DbSet`, no `IQueryable`, no `DbContext`
- IDs are `long`; `TenantId` parameters are `int`
- No `SaveChangesAsync()` — that is `IUnitOfWork`'s job

---

## 7. Repository Implementation (Infrastructure Layer)

```csharp
// FeeManagerInfrastructure/Domain/Finance/BillPaymentLineRepository.cs
using FeeManagerDomain.Finance;
using FeeManagerInfrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FeeManagerInfrastructure.Domain.Finance;

public class BillPaymentLineRepository : IBillPaymentLineRepository
{
    private readonly FeeManagerDbContext _context;

    public BillPaymentLineRepository(FeeManagerDbContext context)
        => _context = context ?? throw new ArgumentNullException(nameof(context));

    public async Task<BillPaymentLine?> GetByIdAsync(long id)
        => await _context.BillPaymentLines
            .Include(bpl => bpl.Bills)
                .ThenInclude(b => b.FeeWaivers)
            .Include(bpl => bpl.Payments)
            .Include(bpl => bpl.Refunds)
            .FirstOrDefaultAsync(bpl => bpl.Id == id);

    public async Task<BillPaymentLine?> GetCurrentForStudentAccountAsync(long studentAccountId, int termId)
        => await _context.BillPaymentLines
            .Include(bpl => bpl.Bills)
                .ThenInclude(b => b.FeeWaivers)
            .Include(bpl => bpl.Payments)
            .Include(bpl => bpl.Refunds)
            .FirstOrDefaultAsync(bpl =>
                bpl.StudentAccountId == studentAccountId &&
                bpl.TermId == termId);

    public async Task<IEnumerable<BillPaymentLine>> GetAllForStudentAccountAsync(long studentAccountId)
        => await _context.BillPaymentLines
            .Include(bpl => bpl.Bills)
            .Include(bpl => bpl.Payments)
            .Include(bpl => bpl.Refunds)
            .Where(bpl => bpl.StudentAccountId == studentAccountId)
            .OrderByDescending(bpl => bpl.CreatedDate)
            .ToListAsync();

    public async Task<BillPaymentLine> AddAsync(BillPaymentLine bpl)
    {
        _context.BillPaymentLines.Add(bpl);
        // No SaveChangesAsync — caller uses IUnitOfWork
        return bpl;
    }

    public async Task<BillPaymentLine> UpdateAsync(BillPaymentLine bpl)
    {
        _context.BillPaymentLines.Update(bpl);
        // No SaveChangesAsync — caller uses IUnitOfWork
        return bpl;
    }
}
```

---

## 8. Domain Service (Cross-Aggregate Coordination)

Use a domain service only when a business operation spans multiple aggregates or requires data not owned by a single aggregate. Keep it free of infrastructure concerns.

```csharp
// FeeManagerDomain/Finance/Services/BillAssignmentService.cs

public class BillAssignmentService : IBillAssignmentService
{
    private readonly IStudentAccountRepository _accountRepository;
    private readonly IBillPaymentLineRepository _bplRepository;
    private readonly IBillScheduleRepository _scheduleRepository;

    public BillAssignmentService(
        IStudentAccountRepository accountRepository,
        IBillPaymentLineRepository bplRepository,
        IBillScheduleRepository scheduleRepository)
    {
        _accountRepository = accountRepository;
        _bplRepository = bplRepository;
        _scheduleRepository = scheduleRepository;
    }

    public async Task<BillAssignmentResult> AssignScheduledBillsAsync(
        string studentNumber, int academicTermId)
    {
        var account = await _accountRepository.GetByStudentNumberAsync(studentNumber)
            ?? return BillAssignmentResult.Failure($"Account not found: {studentNumber}");

        var bpl = await _bplRepository.GetCurrentForStudentAccountAsync(account.ID, academicTermId)
            ?? BillPaymentLine.CreateBillPaymentLine(account.TenantId, account.ID, academicTermId);

        var schedules = await _scheduleRepository.GetByGradeAndTermAsync(
            account.Student!.GradeID, academicTermId);

        var assigned = new List<Bill>();
        foreach (var schedule in schedules)
        {
            // Duplicate check is inside BillPaymentLine.AddBill
            var bill = bpl.AddBill(account.TenantId, schedule.Description, schedule.Amount,
                academicTermId, schedule.AllocationPriority);
            account.AdjustBalance(Money.Create(schedule.Amount));
            assigned.Add(bill);
        }

        // Domain service does NOT call SaveChangesAsync — caller (command handler) does
        await _bplRepository.UpdateAsync(bpl);
        return BillAssignmentResult.Success(assigned);
    }
}
```

---

## 9. Domain Event Definition

```csharp
// FeeManagerDomain/Finance/Events/FinanceEvents.cs
using FeeManagerDomain.Common.Events;
using FeeManagerDomain.Common.ValueObjects;
using MediatR;

namespace FeeManagerDomain.Finance.Events;

/// <summary>
/// Raised by BillPaymentLine.AddPayment() after a payment is recorded.
/// Handled by PaymentReceivedEventHandler which creates the PaymentTransaction ledger entry.
/// </summary>
public class PaymentReceivedEvent : DomainEvent, INotification
{
    public int TenantId { get; }
    public long AccountId { get; }
    public string StudentName { get; }
    public StudentNumber StudentNumber { get; }
    public long? GradeId { get; }
    public int AcademicTermId { get; }
    public Money PaymentAmount { get; }
    public Money PreviousBalance { get; }
    public Money NewBalance { get; }
    public string PaymentReference { get; }
    public string PaymentMode { get; }

    public PaymentReceivedEvent(
        int tenantId, long accountId, string studentName, StudentNumber studentNumber,
        long? gradeId, int academicTermId, Money paymentAmount,
        Money previousBalance, Money newBalance,
        string paymentReference, string paymentMode)
    {
        TenantId = tenantId;
        AccountId = accountId;
        StudentName = studentName;
        StudentNumber = studentNumber;
        GradeId = gradeId;
        AcademicTermId = academicTermId;
        PaymentAmount = paymentAmount;
        PreviousBalance = previousBalance;
        NewBalance = newBalance;
        PaymentReference = paymentReference;
        PaymentMode = paymentMode;
    }
}
```

---

## 10. Controller Using IMediator

```csharp
[Authorize]
public class StudentAccountController : Controller
{
    private readonly IMediator _mediator;

    public StudentAccountController(IMediator mediator) => _mediator = mediator;

    // --- Commands ---
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MakePayment(MakePaymentViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var result = await _mediator.Send(
            new MakePaymentCommand(model.StudentNumber, model.Amount, model.PaymentMode));

        if (!result.IsSuccessful)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            return View(model);
        }

        TempData["Success"] = $"Payment of {result.Amount:C} recorded (Ref: {result.Reference})";
        return RedirectToAction(nameof(Details), new { studentNumber = model.StudentNumber });
    }

    // --- Queries ---
    public async Task<IActionResult> Details(string studentNumber)
    {
        var dto = await _mediator.Send(new GetStudentAccountQuery(studentNumber));
        if (dto == null) return NotFound();
        return View(dto);
    }

    public async Task<IActionResult> Index(int? termId, long? gradeId, string? search, int page = 1)
    {
        var result = await _mediator.Send(
            new GetStudentAccountsListQuery(termId, gradeId, search, page));
        return View(result);
    }
}
```

---

## 11. IUnitOfWork — DbContext Override Pattern

```csharp
// FeeManagerInfrastructure/Data/FeeManagerDbContext.cs (relevant override)

public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
{
    // Collect domain events from all tracked aggregates BEFORE saving
    var aggregates = ChangeTracker.Entries<IAggregateRoot>()
        .Where(e => e.Entity.DomainEvents.Any())
        .Select(e => e.Entity)
        .ToList();

    var domainEvents = aggregates
        .SelectMany(a => a.DomainEvents)
        .ToList();

    // Save first, then dispatch events
    var result = await base.SaveChangesAsync(cancellationToken);

    // Publish each event — handlers run in the same DI scope
    foreach (var domainEvent in domainEvents)
        await _publisher.Publish(domainEvent, cancellationToken);

    // Clear events to avoid re-dispatch
    foreach (var aggregate in aggregates)
        aggregate.ClearDomainEvents();

    return result;
}
```

---

## 12. Service Subscription — Condition Key Pattern

When creating a service subscription, the `ConditionKey` drives which billing rule applies:

```csharp
// Transport: conditionKey = route name (e.g. "Adenta", "Tema")
var subscription = ServiceSubscription.Create(
    tenantId: tenantId,
    studentId: student.ID,
    studentServiceId: service.ID,
    academicTermId: termId,
    startDate: DateTime.UtcNow,
    subscribedBy: currentUser,
    conditionKey: "Adenta",           // matches RouteBased rule with ConditionKey = "Adenta"
    subscriptionLabel: "Adenta Route" // human-readable label for display
);

// Resolve effective price — delegate to domain, never compute in handler
var rules = await _ruleRepository.GetActiveByServiceIdAsync(service.ID);
var effectivePrice = subscription.GetEffectivePrice(service.BasePrice, rules);

// Bill subscription via Finance domain
await _mediator.Send(new AssignCustomBillCommand(
    studentAccountId: account.ID,
    description: $"{service.Name} — {subscription.SubscriptionLabel}",
    amount: effectivePrice,
    termId: termId
));

subscription.MarkBilled();
```

---

## Quick Reference

| Construct | File suffix | MediatR interface | Namespace |
|---|---|---|---|
| Command | `Command.cs` | `IRequest<TResult>` | `FeeManagerApplication.{Context}.Commands.{Name}` |
| Command Handler | `CommandHandler.cs` | `IRequestHandler<TCmd, TResult>` | same folder as command |
| Query | `Query.cs` | `IRequest<TResult>` | `FeeManagerApplication.{Context}.Queries.{Name}` |
| Query Handler | `QueryHandler.cs` | `IRequestHandler<TQuery, TResult>` | same folder as query |
| Domain Event | `Events.cs` | `IDomainEvent` + `INotification` | `FeeManagerDomain.{Context}.Events` |
| Event Handler | `EventHandler.cs` | `INotificationHandler<TEvent>` | `FeeManagerApplication.{Context}.EventHandlers` |
| Aggregate Root | `{Name}.cs` | `IAggregateRoot` | `FeeManagerDomain.{Context}` |
| Repository Interface | `I{Name}Repository.cs` | — | `FeeManagerDomain.{Context}` |
| Repository Impl | `{Name}Repository.cs` | — | `FeeManagerInfrastructure.Domain.{Context}` |
