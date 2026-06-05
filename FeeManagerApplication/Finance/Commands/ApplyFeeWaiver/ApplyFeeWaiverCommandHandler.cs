using FeeManagerDomain.Common;
using FeeManagerDomain.Common.ValueObjects;
using FeeManagerDomain.Finance;
using FeeManagerDomain.Finance.Events;
using MediatR;

namespace FeeManagerApplication.Finance.Commands.ApplyFeeWaiver
{
    public class ApplyFeeWaiverCommandHandler : IRequestHandler<ApplyFeeWaiverCommand, bool>
    {
        private readonly IStudentAccountRepository _accountRepository;
        private readonly IBillPaymentLineRepository _bplRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ApplyFeeWaiverCommandHandler(
            IStudentAccountRepository accountRepository,
            IBillPaymentLineRepository bplRepository,
            IUnitOfWork unitOfWork)
        {
            _accountRepository = accountRepository;
            _bplRepository = bplRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(ApplyFeeWaiverCommand request, CancellationToken cancellationToken)
        {
            var account = await _accountRepository.GetByStudentNumberAsync(request.StudentNumber)
                ?? throw new InvalidOperationException($"Student account not found: {request.StudentNumber}");

            var bpl = await _bplRepository.GetByIdAsync(request.BillPaymentLineId)
                ?? throw new InvalidOperationException(
                    $"BillPaymentLine {request.BillPaymentLineId} not found");

            if (bpl.StudentAccountId != account.Id)
                throw new InvalidOperationException(
                    "BillPaymentLine does not belong to the specified student account");

            // Get bill amount before waiver to calculate delta for balance adjustment
            var billBefore = bpl.Bills.FirstOrDefault(b => b.Id == request.BillId)
                ?? throw new InvalidOperationException($"Bill {request.BillId} not found in BillPaymentLine");
            var waivedBefore = billBefore.WaivedAmount;

            bpl.ApplyWaiverToBill(
                request.BillId,
                account.TenantId,
                request.WaiverType,
                request.WaiverBasis,
                request.Reason,
                request.FixedAmount,
                request.Percentage);

            // Calculate the effective waiver amount applied in this operation
            var effectiveWaiver = billBefore.WaivedAmount - waivedBefore;

            // Waiver reduces the student's debt
            account.AdjustBalance(Money.Create(-effectiveWaiver));

            await _bplRepository.UpdateAsync(bpl);
            await _accountRepository.UpdateAsync(account);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
