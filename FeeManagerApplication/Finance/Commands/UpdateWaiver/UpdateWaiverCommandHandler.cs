using FeeManagerDomain.Common;
using FeeManagerDomain.Common.ValueObjects;
using FeeManagerDomain.Finance;
using MediatR;

namespace FeeManagerApplication.Finance.Commands.UpdateWaiver
{
    public class UpdateWaiverCommandHandler : IRequestHandler<UpdateWaiverCommand, bool>
    {
        private readonly IStudentAccountRepository _accountRepository;
        private readonly IBillPaymentLineRepository _bplRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateWaiverCommandHandler(
            IStudentAccountRepository accountRepository,
            IBillPaymentLineRepository bplRepository,
            IUnitOfWork unitOfWork)
        {
            _accountRepository = accountRepository;
            _bplRepository = bplRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(UpdateWaiverCommand request, CancellationToken cancellationToken)
        {
            var account = await _accountRepository.GetByStudentNumberAsync(request.StudentNumber)
                ?? throw new InvalidOperationException($"Student account not found: {request.StudentNumber}");

            var bpl = await _bplRepository.GetByIdAsync(request.BillPaymentLineId)
                ?? throw new InvalidOperationException(
                    $"BillPaymentLine {request.BillPaymentLineId} not found");

            if (bpl.StudentAccountId != account.Id)
                throw new InvalidOperationException(
                    "BillPaymentLine does not belong to the specified student account");

            var bill = bpl.Bills.FirstOrDefault(b => b.Id == request.BillId)
                ?? throw new InvalidOperationException($"Bill {request.BillId} not found in BillPaymentLine");

            var waiver = bill.FeeWaivers.FirstOrDefault(w => w.Id == request.WaiverId)
                ?? throw new InvalidOperationException($"Waiver {request.WaiverId} not found on bill");

            var oldEffective = waiver.EffectiveWaiverAmount;

            bpl.UpdateWaiverOnBill(
                request.BillId,
                request.WaiverId,
                request.WaiverType,
                request.WaiverBasis,
                request.Reason,
                request.FixedAmount,
                request.Percentage);

            var newEffective = waiver.EffectiveWaiverAmount;

            // Balance delta: positive oldEffective - newEffective means less waiver, so balance (debt) increases
            var balanceDelta = oldEffective - newEffective;
            account.AdjustBalance(Money.Create(balanceDelta));

            await _bplRepository.UpdateAsync(bpl);
            await _accountRepository.UpdateAsync(account);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
