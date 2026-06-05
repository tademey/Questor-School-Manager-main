using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Common;
using FeeManagerDomain.Common.ValueObjects;
using FeeManagerDomain.Finance;
using MediatR;

namespace FeeManagerApplication.Finance.Commands.ProcessRefund
{
    public class ProcessRefundCommandHandler : IRequestHandler<ProcessRefundCommand, bool>
    {
        private readonly IStudentAccountRepository _accountRepository;
        private readonly IBillPaymentLineRepository _bplRepository;
        private readonly IAcademicPeriodRepository _academicPeriodRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ProcessRefundCommandHandler(
            IStudentAccountRepository accountRepository,
            IBillPaymentLineRepository bplRepository,
            IAcademicPeriodRepository academicPeriodRepository,
            IUnitOfWork unitOfWork)
        {
            _accountRepository = accountRepository;
            _bplRepository = bplRepository;
            _academicPeriodRepository = academicPeriodRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(ProcessRefundCommand request, CancellationToken cancellationToken)
        {
            var account = await _accountRepository.GetByStudentNumberAsync(request.StudentNumber)
                ?? throw new InvalidOperationException($"Student account not found: {request.StudentNumber}");

            if (!account.IsActive)
                throw new InvalidOperationException("Cannot process refund on an inactive account");

            if (request.Amount <= 0)
                throw new ArgumentException("Refund amount must be positive");

            Guid termId;
            if (request.TermId.HasValue)
            {
                termId = request.TermId.Value;
            }
            else
            {
                var currentTerm = await _academicPeriodRepository.GetCurrentTermAsync()
                    ?? throw new InvalidOperationException("No active academic term found");
                termId = currentTerm.Id;
            }

            var bpl = await _bplRepository.GetForStudentAccountAndTermAsync(account.Id, new AcademicTermId(termId))
                ?? throw new InvalidOperationException(
                    $"No bill payment line found for student {request.StudentNumber} in term {termId}");

            bpl.MakeRefund(account.TenantId, request.Reason, request.Amount, new AcademicTermId(termId), account.StudentNumber);
            // Refund increases the balance (student is owed money back)
            account.AdjustBalance(Money.Create(request.Amount));

            await _bplRepository.UpdateAsync(bpl);
            await _accountRepository.UpdateAsync(account);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
