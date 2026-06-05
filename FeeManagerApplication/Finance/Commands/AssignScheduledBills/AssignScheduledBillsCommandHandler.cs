using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Common;
using FeeManagerDomain.Common.ValueObjects;
using FeeManagerDomain.Finance;
using FeeManagerDomain.Finance.BillSchedulling;
using MediatR;

namespace FeeManagerApplication.Finance.Commands.AssignScheduledBills
{
    public class AssignScheduledBillsCommandHandler : IRequestHandler<AssignScheduledBillsCommand, int>
    {
        private readonly IStudentAccountRepository _accountRepository;
        private readonly IBillPaymentLineRepository _bplRepository;
        private readonly IBillScheduleRepository _billScheduleRepository;
        private readonly IUnitOfWork _unitOfWork;

        public AssignScheduledBillsCommandHandler(
            IStudentAccountRepository accountRepository,
            IBillPaymentLineRepository bplRepository,
            IBillScheduleRepository billScheduleRepository,
            IUnitOfWork unitOfWork)
        {
            _accountRepository = accountRepository;
            _bplRepository = bplRepository;
            _billScheduleRepository = billScheduleRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<int> Handle(AssignScheduledBillsCommand request, CancellationToken cancellationToken)
        {
            var account = await _accountRepository.GetByStudentNumberAsync(request.StudentNumber)
                ?? throw new InvalidOperationException($"Student account not found: {request.StudentNumber}");

            if (!account.IsActive)
                throw new InvalidOperationException("Cannot assign bills to an inactive account");

            var gradeId = account.Student?.GradeId
                ?? throw new InvalidOperationException(
                    $"Student {request.StudentNumber} has no grade assigned");

            var schedules = await _billScheduleRepository.GetByGradeAndTermAsync(
                gradeId, new AcademicTermId(request.AcademicTermId));

            if (schedules.Count == 0)
                return 0;

            var termId = new AcademicTermId(request.AcademicTermId);
            var existingBpl = await _bplRepository.GetForStudentAccountAndTermAsync(account.Id, termId);
            bool bplIsNew = existingBpl == null;
            var bpl = existingBpl ?? BillPaymentLine.CreateBillPaymentLine(account.TenantId, account.Id, termId);
            if (bplIsNew)
                await _bplRepository.AddAsync(bpl);

            int assignedCount = 0;
            decimal totalBilled = 0m;
            foreach (var schedule in schedules)
            {
                if (bpl.IsBillAlreadyAssigned(schedule.Id, termId))
                    continue;

                var description = schedule.Description ?? schedule.BillItem?.BillName ?? $"Bill {schedule.BillItemId}";
                bpl.AddBill(account.TenantId, description, schedule.Amount, termId, schedule.AllocationPriority, billScheduleId: schedule.Id);
                totalBilled += schedule.Amount;
                assignedCount++;
            }

            if (assignedCount > 0)
            {
                account.AdjustBalance(Money.Create(totalBilled));
                if (!bplIsNew)
                    await _bplRepository.UpdateAsync(bpl);
                await _accountRepository.UpdateAsync(account);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }

            return assignedCount;
        }
    }
}
