using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Common;
using FeeManagerDomain.Common.ValueObjects;
using FeeManagerDomain.Finance;
using FeeManagerDomain.Finance.BillSchedulling;
using FeeManagerDomain.Students.Events;
using MediatR;
using Microsoft.Extensions.Logging;

namespace FeeManagerApplication.Students.EventHandlers
{
    /// <summary>
    /// When a student's grade changes mid-term, removes bills assigned from the old grade's
    /// schedule and assigns bills from the new grade's schedule. Custom bills are untouched.
    /// Depends on Bill.BillScheduleId being set for schedule-assigned bills (Consideration 1).
    /// </summary>
    public class StudentGradeChangedEventHandler : INotificationHandler<StudentGradeChangedEvent>
    {
        private readonly IStudentAccountRepository _accountRepository;
        private readonly IBillPaymentLineRepository _bplRepository;
        private readonly IBillScheduleRepository _billScheduleRepository;
        private readonly IAcademicPeriodRepository _academicPeriodRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<StudentGradeChangedEventHandler> _logger;

        public StudentGradeChangedEventHandler(
            IStudentAccountRepository accountRepository,
            IBillPaymentLineRepository bplRepository,
            IBillScheduleRepository billScheduleRepository,
            IAcademicPeriodRepository academicPeriodRepository,
            IUnitOfWork unitOfWork,
            ILogger<StudentGradeChangedEventHandler> logger)
        {
            _accountRepository = accountRepository;
            _bplRepository = bplRepository;
            _billScheduleRepository = billScheduleRepository;
            _academicPeriodRepository = academicPeriodRepository;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task Handle(StudentGradeChangedEvent notification, CancellationToken cancellationToken)
        {
            var currentTerm = await _academicPeriodRepository.GetCurrentTermAsync();
            if (currentTerm == null)
            {
                _logger.LogWarning(
                    "No active term found. Skipping bill reassignment for student {StudentNumber} grade change {From} → {To}.",
                    notification.StudentNumber, notification.PreviousGradeName, notification.NewGradeName);
                return;
            }

            var account = await _accountRepository.GetByStudentNumberAsync(notification.StudentNumber.Value);
            if (account == null)
            {
                _logger.LogWarning(
                    "No account found for student {StudentNumber}. Skipping bill reassignment.",
                    notification.StudentNumber);
                return;
            }

            var bpl = await _bplRepository.GetForStudentAccountAndTermAsync(account.Id, currentTerm.Id);
            if (bpl == null)
            {
                _logger.LogInformation(
                    "No BPL for student {StudentNumber} in current term. Skipping bill reassignment.",
                    notification.StudentNumber);
                return;
            }

            var oldSchedules = await _billScheduleRepository.GetByGradeAndTermAsync(notification.PreviousGradeId, currentTerm.Id);
            var newSchedules = await _billScheduleRepository.GetByGradeAndTermAsync(notification.NewGradeId, currentTerm.Id);

            var newScheduleIds = new HashSet<BillScheduleId>(newSchedules.Select(s => s.Id));
            var oldScheduleIds = new HashSet<BillScheduleId>(oldSchedules.Select(s => s.Id));

            // Remove old-grade schedule bills that don't exist in the new grade's schedule
            var billsToRemove = bpl.Bills
                .Where(b => b.BillScheduleId.HasValue
                         && oldScheduleIds.Contains(b.BillScheduleId.Value)
                         && !newScheduleIds.Contains(b.BillScheduleId.Value))
                .ToList();

            decimal totalRemoved = 0m;
            foreach (var bill in billsToRemove)
            {
                totalRemoved += bill.NetAmount;
                bpl.RemoveBill(bill.Id);
            }

            // Add new-grade schedule bills not already on the BPL
            decimal totalAdded = 0m;
            foreach (var schedule in newSchedules)
            {
                if (bpl.IsBillAlreadyAssigned(schedule.Id, currentTerm.Id))
                    continue;

                var description = schedule.Description ?? schedule.BillItem?.BillName ?? $"Bill {schedule.BillItemId}";
                bpl.AddBill(account.TenantId, description, schedule.Amount, currentTerm.Id, schedule.AllocationPriority, billScheduleId: schedule.Id);
                totalAdded += schedule.Amount;
            }

            var netBalanceChange = totalAdded - totalRemoved;
            if (netBalanceChange != 0m)
                account.AdjustBalance(Money.Create(netBalanceChange));

            if (billsToRemove.Count > 0 || totalAdded > 0m)
            {
                await _bplRepository.UpdateAsync(bpl);
                await _accountRepository.UpdateAsync(account);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }

            _logger.LogInformation(
                "Grade change bill reassignment for {StudentNumber}: removed {Removed} bill(s), added {Added} bill(s). Net balance change: {Net:F2}.",
                notification.StudentNumber, billsToRemove.Count, newSchedules.Count(s => !oldScheduleIds.Contains(s.Id)), netBalanceChange);
        }
    }
}

