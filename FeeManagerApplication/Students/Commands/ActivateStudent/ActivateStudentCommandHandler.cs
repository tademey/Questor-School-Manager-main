using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Common;
using FeeManagerDomain.Common.ValueObjects;
using FeeManagerDomain.Finance;
using FeeManagerDomain.Finance.BillSchedulling;
using FeeManagerDomain.Grades;
using FeeManagerDomain.Students;
using MediatR;

namespace FeeManagerApplication.Students.Commands.ActivateStudent
{
    public class ActivateStudentCommandHandler : IRequestHandler<ActivateStudentCommand, bool>
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IGradeRepository _gradeRepository;
        private readonly IStudentAccountRepository _accountRepository;
        private readonly IBillPaymentLineRepository _bplRepository;
        private readonly IBillScheduleRepository _billScheduleRepository;
        private readonly IAcademicPeriodRepository _academicPeriodRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ActivateStudentCommandHandler(
            IStudentRepository studentRepository,
            IGradeRepository gradeRepository,
            IStudentAccountRepository accountRepository,
            IBillPaymentLineRepository bplRepository,
            IBillScheduleRepository billScheduleRepository,
            IAcademicPeriodRepository academicPeriodRepository,
            IUnitOfWork unitOfWork)
        {
            _studentRepository = studentRepository;
            _gradeRepository = gradeRepository;
            _accountRepository = accountRepository;
            _bplRepository = bplRepository;
            _billScheduleRepository = billScheduleRepository;
            _academicPeriodRepository = academicPeriodRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(ActivateStudentCommand request, CancellationToken cancellationToken)
        {
            var student = await _studentRepository.GetByIdAsync(request.StudentId)
                ?? throw new InvalidOperationException($"Student not found: {request.StudentId}");

            student.Activate();
            await _studentRepository.UpdateAsync(student);

            if (student.Grade != null)
                await _gradeRepository.UpdateAsync(student.Grade);

            var account = await _accountRepository.GetByStudentIdAsync(request.StudentId);
            if (account != null)
            {
                account.Activate("Account activated due to student reactivation");
                await _accountRepository.UpdateAsync(account);

                var currentTerm = await _academicPeriodRepository.GetCurrentTermAsync();
                if (currentTerm != null)
                {
                    var bpl = await _bplRepository.GetForStudentAccountAndTermAsync(account.Id, currentTerm.Id);
                    if (bpl == null)
                    {
                        bpl = BillPaymentLine.CreateBillPaymentLine(account.TenantId, account.Id, currentTerm.Id);
                        await _bplRepository.AddAsync(bpl);

                        if (student.GradeId != default)
                        {
                            var schedules = await _billScheduleRepository.GetByGradeAndTermAsync(
                                student.GradeId, currentTerm.Id);

                            decimal totalBilled = 0m;
                            foreach (var schedule in schedules)
                            {
                                var description = schedule.Description
                                    ?? schedule.BillItem?.BillName
                                    ?? "Bill";
                                if (!bpl.IsBillAlreadyAssigned(description, currentTerm.Id))
                                {
                                    bpl.AddBill(account.TenantId, description, schedule.Amount, currentTerm.Id);
                                    totalBilled += schedule.Amount;
                                }
                            }

                            if (totalBilled > 0)
                            {
                                account.AdjustBalance(Money.Create(totalBilled));
                                await _bplRepository.UpdateAsync(bpl);
                                await _accountRepository.UpdateAsync(account);
                            }
                        }
                    }
                }
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
