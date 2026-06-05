using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Common;
using FeeManagerDomain.Common.ValueObjects;
using FeeManagerDomain.Finance;
using FeeManagerDomain.Finance.Services;
using MediatR;

namespace FeeManagerApplication.Finance.Commands.MakePayment
{
    public class MakePaymentCommandHandler : IRequestHandler<MakePaymentCommand, PaymentResult>
    {
        private readonly IStudentAccountRepository _accountRepository;
        private readonly IBillPaymentLineRepository _bplRepository;
        private readonly IPaymentReferenceGenerator _referenceGenerator;
        private readonly IAcademicPeriodRepository _academicPeriodRepository;
        private readonly IUnitOfWork _unitOfWork;

        public MakePaymentCommandHandler(
            IStudentAccountRepository accountRepository,
            IBillPaymentLineRepository bplRepository,
            IPaymentReferenceGenerator referenceGenerator,
            IAcademicPeriodRepository academicPeriodRepository,
            IUnitOfWork unitOfWork)
        {
            _accountRepository = accountRepository;
            _bplRepository = bplRepository;
            _referenceGenerator = referenceGenerator;
            _academicPeriodRepository = academicPeriodRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<PaymentResult> Handle(MakePaymentCommand request, CancellationToken cancellationToken)
        {
            var account = await _accountRepository.GetByStudentNumberAsync(request.StudentNumber);
            if (account == null)
                return PaymentResult.Failure($"Student account not found: {request.StudentNumber}");

            if (!account.IsActive)
                return PaymentResult.Failure("Cannot process payment on an inactive account");

            if (request.Amount <= 0)
                return PaymentResult.Failure("Payment amount must be positive");

            var currentTerm = await _academicPeriodRepository.GetCurrentTermAsync();
            if (currentTerm == null)
                return PaymentResult.Failure("No active academic term found");

            var reference = request.Reference
                ?? await _referenceGenerator.GenerateAsync(account.TenantId);

            var bpl = await _bplRepository.GetForStudentAccountAndTermAsync(account.Id, currentTerm.Id);
            if (bpl == null)
            {
                bpl = BillPaymentLine.CreateBillPaymentLine(account.TenantId, account.Id, currentTerm.Id);
                await _bplRepository.AddAsync(bpl);
            }

            bpl.AddPayment(account.TenantId, request.Amount, request.PaymentMode, reference, account.StudentNumber);
            account.AdjustBalance(Money.Create(-request.Amount));

            await _bplRepository.UpdateAsync(bpl);
            await _accountRepository.UpdateAsync(account);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return PaymentResult.Success(reference, Money.Create(request.Amount), account.Balance,
                new List<BillPaymentDetail>());
        }
    }
}
