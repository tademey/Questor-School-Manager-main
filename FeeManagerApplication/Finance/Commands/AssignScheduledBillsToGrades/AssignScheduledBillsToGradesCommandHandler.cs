using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Common;
using FeeManagerDomain.Common.ValueObjects;
using FeeManagerDomain.Finance;
using FeeManagerDomain.Finance.BillSchedulling;
using FeeManagerDomain.Grades;
using FeeManagerDomain.Students;
using MediatR;

namespace FeeManagerApplication.Finance.Commands.AssignScheduledBillsToGrades
{
    public class AssignScheduledBillsToGradesCommandHandler : IRequestHandler<AssignScheduledBillsToGradesCommand, int>
    {
        private readonly IStudentAccountRepository _accountRepository;
        private readonly IBillPaymentLineRepository _bplRepository;
        private readonly IBillScheduleRepository _billScheduleRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly IAcademicPeriodRepository _academicPeriodRepository;
        private readonly IUnitOfWork _unitOfWork;

        public AssignScheduledBillsToGradesCommandHandler(
            IStudentAccountRepository accountRepository,
            IBillPaymentLineRepository bplRepository,
            IBillScheduleRepository billScheduleRepository,
            IStudentRepository studentRepository,
            IAcademicPeriodRepository academicPeriodRepository,
            IUnitOfWork unitOfWork)
        {
            _accountRepository = accountRepository;
            _bplRepository = bplRepository;
            _billScheduleRepository = billScheduleRepository;
            _studentRepository = studentRepository;
            _academicPeriodRepository = academicPeriodRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<int> Handle(AssignScheduledBillsToGradesCommand request, CancellationToken cancellationToken)
        {
            var currentTerm = await _academicPeriodRepository.GetCurrentTermAsync()
                ?? throw new InvalidOperationException("No current academic term is set.");

            int totalAssigned = 0;

            foreach (var gradeGuid in request.GradeIds)
            {
                var gradeId = new GradeId(gradeGuid);
                var schedules = await _billScheduleRepository.GetByGradeAndTermAsync(gradeId, currentTerm.Id);
                if (!schedules.Any()) continue;

                var students = await _studentRepository.FindByGradeIdAndActiveStatusAsync(gradeId, true);
                foreach (var student in students)
                {
                    var account = await _accountRepository.GetByStudentIdAsync(student.Id);
                    if (account == null || !account.IsActive) continue;

                    var bpl = await _bplRepository.GetForStudentAccountAndTermAsync(account.Id, currentTerm.Id);
                    bool isNewBpl = false;
                    if (bpl == null)
                    {
                        bpl = BillPaymentLine.CreateBillPaymentLine(account.TenantId, account.Id, currentTerm.Id);
                        await _bplRepository.AddAsync(bpl);
                        isNewBpl = true;
                    }

                    decimal totalBilledForStudent = 0m;
                    foreach (var schedule in schedules)
                    {
                        var description = schedule.Description
                            ?? schedule.BillItem?.BillName
                            ?? "Bill";

                        bool alreadyAssigned = bpl.IsBillAlreadyAssigned(description, currentTerm.Id);
                        if (alreadyAssigned && !request.ForceUpdate) continue;

                        bpl.AddBill(account.TenantId, description, schedule.Amount, currentTerm.Id);
                        totalBilledForStudent += schedule.Amount;
                        totalAssigned++;
                    }

                    if (totalBilledForStudent > 0)
                    {
                        account.AdjustBalance(Money.Create(totalBilledForStudent));
                        await _bplRepository.UpdateAsync(bpl);
                        await _accountRepository.UpdateAsync(account);
                    }
                    else if (isNewBpl)
                    {
                        await _bplRepository.UpdateAsync(bpl);
                    }
                }
            }

            if (totalAssigned > 0)
                await _unitOfWork.SaveChangesAsync(cancellationToken);

            return totalAssigned;
        }
    }
}
