using FeeManagerDomain.Common;
using FeeManagerDomain.Common.ValueObjects;
using FeeManagerDomain.Finance;
using MediatR;

namespace FeeManagerApplication.Finance.Commands.UpdateBill
{
    public class UpdateBillCommandHandler : IRequestHandler<UpdateBillCommand, bool>
    {
        private readonly IStudentAccountRepository _accountRepository;
        private readonly IBillPaymentLineRepository _bplRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateBillCommandHandler(
            IStudentAccountRepository accountRepository,
            IBillPaymentLineRepository bplRepository,
            IUnitOfWork unitOfWork)
        {
            _accountRepository = accountRepository;
            _bplRepository = bplRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(UpdateBillCommand request, CancellationToken cancellationToken)
        {
            var account = await _accountRepository.GetByStudentNumberAsync(request.StudentNumber)
                ?? throw new InvalidOperationException($"Account not found for student: {request.StudentNumber}");

            var billPaymentLines = await _bplRepository.GetAllForStudentAccountAsync(account.Id);
            var billId = new BillId(request.BillId);
            var bpl = billPaymentLines.FirstOrDefault(b => b.Bills.Any(bill => bill.Id == billId))
                ?? throw new InvalidOperationException($"Bill {request.BillId} not found for student: {request.StudentNumber}");

            var bill = bpl.Bills.First(b => b.Id == billId);
            var oldAmount = bill.OriginalAmount;

            bpl.UpdateBill(billId, request.Description, request.Amount);

            var delta = request.Amount - oldAmount;
            if (delta != 0)
            {
                account.AdjustBalance(Money.Create(delta));
                await _accountRepository.UpdateAsync(account);
            }

            await _bplRepository.UpdateAsync(bpl);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
