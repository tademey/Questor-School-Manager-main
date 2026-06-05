using FeeManagerApplication.Finance.Commands.AssignScheduledBills;
using FeeManagerApplication.Finance.Commands.CreateStudentAccount;
using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Finance;
using FeeManagerDomain.Students.Events;
using MediatR;
using Microsoft.Extensions.Logging;

namespace FeeManagerApplication.Finance.EventHandlers;

public class StudentEnrolledEventHandler : INotificationHandler<StudentEnrolledEvent>
{
    private readonly IMediator _mediator;
    private readonly IStudentAccountRepository _accountRepository;
    private readonly IAcademicPeriodRepository _academicPeriodRepository;
    private readonly ILogger<StudentEnrolledEventHandler> _logger;

    public StudentEnrolledEventHandler(
        IMediator mediator,
        IStudentAccountRepository accountRepository,
        IAcademicPeriodRepository academicPeriodRepository,
        ILogger<StudentEnrolledEventHandler> logger)
    {
        _mediator = mediator;
        _accountRepository = accountRepository;
        _academicPeriodRepository = academicPeriodRepository;
        _logger = logger;
    }

    public async Task Handle(StudentEnrolledEvent notification, CancellationToken cancellationToken)
    {
        await _mediator.Send(new CreateStudentAccountCommand(notification.StudentId), cancellationToken);

        var currentTerm = await _academicPeriodRepository.GetCurrentTermAsync();
        if (currentTerm == null)
        {
            _logger.LogWarning(
                "No active academic term found. Skipping scheduled bill assignment for student {StudentId}.",
                notification.StudentId);
            return;
        }

        // Load the account that was just created to get the StudentNumber
        var account = await _accountRepository.GetByStudentIdAsync(notification.StudentId);
        if (account == null)
        {
            _logger.LogWarning(
                "Account not found for student {StudentId} after creation. Skipping bill assignment.",
                notification.StudentId);
            return;
        }

        var assigned = await _mediator.Send(
            new AssignScheduledBillsCommand(account.StudentNumber.Value, currentTerm.Id.Value),
            cancellationToken);

        _logger.LogInformation(
            "Assigned {Count} scheduled bill(s) to newly enrolled student {StudentNumber} for term {TermId}.",
            assigned, account.StudentNumber, currentTerm.Id);
    }
}