using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Common;
using FeeManagerDomain.Common.ValueObjects;
using FeeManagerDomain.Finance;
using MediatR;

namespace FeeManagerApplication.Finance.Commands.AssignCustomBill
{
    public class AssignCustomBillCommandHandler : IRequestHandler<AssignCustomBillCommand, bool>
    {
        private readonly IStudentAccountRepository _accountRepository;
        private readonly IBillPaymentLineRepository _bplRepository;
        private readonly IUnitOfWork _unitOfWork;

        public AssignCustomBillCommandHandler(
            IStudentAccountRepository accountRepository,
            IBillPaymentLineRepository bplRepository,
            IUnitOfWork unitOfWork)
        {
            _accountRepository = accountRepository;
            _bplRepository = bplRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(AssignCustomBillCommand request, CancellationToken cancellationToken)
        {
            var account = await _accountRepository.GetByStudentNumberAsync(request.StudentNumber)
                ?? throw new InvalidOperationException($"Student account not found: {request.StudentNumber}");

            if (!account.IsActive)
                throw new InvalidOperationException("Cannot assign bills to an inactive account");

            if (request.Amount <= 0)
                throw new ArgumentException("Bill amount must be positive");

            if (string.IsNullOrWhiteSpace(request.Description))
                throw new ArgumentException("Bill description is required");

            var termId = new AcademicTermId(request.AcademicTermId);
            var bpl = await _bplRepository.GetForStudentAccountAndTermAsync(account.Id, termId);
            if (bpl == null)
            {
                bpl = BillPaymentLine.CreateBillPaymentLine(account.TenantId, account.Id, termId);
                await _bplRepository.AddAsync(bpl);
            }

            bpl.AddBill(account.TenantId, request.Description, request.Amount, termId,
                request.AllocationPriority);

            // Adding a bill increases the student's debt
            account.AdjustBalance(Money.Create(request.Amount));

            await _bplRepository.UpdateAsync(bpl);
            await _accountRepository.UpdateAsync(account);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
