using FeeManagerDomain.Common;
using FeeManagerDomain.Common.ValueObjects;
using FeeManagerDomain.Finance;
using MediatR;

namespace FeeManagerApplication.Finance.Commands.RemoveWaiver
{
    public class RemoveWaiverCommandHandler : IRequestHandler<RemoveWaiverCommand, bool>
    {
        private readonly IStudentAccountRepository _accountRepository;
        private readonly IBillPaymentLineRepository _bplRepository;
        private readonly IUnitOfWork _unitOfWork;

        public RemoveWaiverCommandHandler(
            IStudentAccountRepository accountRepository,
            IBillPaymentLineRepository bplRepository,
            IUnitOfWork unitOfWork)
        {
            _accountRepository = accountRepository;
            _bplRepository = bplRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(RemoveWaiverCommand request, CancellationToken cancellationToken)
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

            // Capture effective amount before removal — removing a waiver increases the student's debt
            var effectiveWaiver = waiver.EffectiveWaiverAmount;

            bpl.RemoveWaiverFromBill(request.BillId, request.WaiverId);

            // Waiver removed: debt increases by the previously waived amount
            account.AdjustBalance(Money.Create(effectiveWaiver));

            await _bplRepository.UpdateAsync(bpl);
            await _accountRepository.UpdateAsync(account);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
