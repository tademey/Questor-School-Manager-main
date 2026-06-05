using FeeManagerApplication.Finance.DTOs;
using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Finance;
using MediatR;

namespace FeeManagerApplication.Finance.Queries.GetBillPaymentLines
{
    public class GetBillPaymentLinesQueryHandler : IRequestHandler<GetBillPaymentLinesQuery, IEnumerable<BillPaymentLineDTO>>
    {
        private readonly IStudentAccountRepository _accountRepository;
        private readonly IBillPaymentLineRepository _bplRepository;
        private readonly IAcademicPeriodRepository _academicPeriodRepository;

        public GetBillPaymentLinesQueryHandler(
            IStudentAccountRepository accountRepository,
            IBillPaymentLineRepository bplRepository,
            IAcademicPeriodRepository academicPeriodRepository)
        {
            _accountRepository = accountRepository;
            _bplRepository = bplRepository;
            _academicPeriodRepository = academicPeriodRepository;
        }

        public async Task<IEnumerable<BillPaymentLineDTO>> Handle(GetBillPaymentLinesQuery request, CancellationToken cancellationToken)
        {
            var account = await _accountRepository.GetByStudentNumberAsync(request.StudentNumber);
            if (account == null) return Enumerable.Empty<BillPaymentLineDTO>();

            var bpls = await _bplRepository.GetAllForStudentAccountAsync(account.Id);
            var sorted = bpls.OrderBy(b => (Guid)b.TermId).ToList();

            var allTerms = await _academicPeriodRepository.GetAllTermsAsync();
            var termLookup = allTerms.ToDictionary(t => (Guid)t.Id);

            decimal runningBalance = 0m;
            return sorted.Select(bpl =>
            {
                runningBalance += bpl.Balance;
                termLookup.TryGetValue((Guid)bpl.TermId, out var term);
                return new BillPaymentLineDTO
                {
                    Id = (Guid)bpl.Id,
                    StudentAccountId = (Guid)bpl.StudentAccountId,
                    TermId = (Guid)bpl.TermId,
                    TermName = term != null
                        ? (string.IsNullOrWhiteSpace(term.TermFullName) ? $"Term {term.TermNumber}" : term.TermFullName)
                        : $"Term {(Guid)bpl.TermId}",
                    TotalBill = bpl.TotalBill,
                    TotalPaid = bpl.TotalPaid,
                    TotalRefunds = bpl.TotalRefunds,
                    Balance = bpl.Balance,
                    RunningBalance = runningBalance,
                    CarryForward = bpl.CarryForward,
                    TotalWaived = bpl.Bills.Sum(b => b.WaivedAmount),
                    CreatedDate = bpl.CreatedDate,
                    IsCurrent = bpl.IsCurrent,
                    PaymentsCount = bpl.Payments.Count,
                    RefundsCount = bpl.Refunds.Count,
                    Bills = bpl.Bills.Select(b => new BillDTO
                    {
                        Id = (Guid)b.Id,
                        BillPaymentLineId = (Guid)bpl.Id,
                        Description = b.Description,
                        Amount = b.OriginalAmount,
                        OriginalAmount = b.OriginalAmount,
                        WaivedAmount = b.WaivedAmount,
                        CreatedDate = b.CreatedDate,
                        ServiceSubscriptionId = b.ServiceSubscriptionId,
                        FeeWaivers = b.FeeWaivers.Select(w => new WaiverInfoDTO
                        {
                            Id = (Guid)w.Id,
                            WaiverTypeName = w.Type.ToString(),
                            WaiverTypeValue = (int)w.Type,
                            BasisName = w.Basis.ToString(),
                            BasisValue = (int)w.Basis,
                            FixedAmount = w.FixedAmount,
                            Percentage = w.Percentage,
                            EffectiveAmount = w.EffectiveWaiverAmount,
                            Reason = w.Reason,
                            CreatedDate = w.CreatedDate
                        }).ToList()
                    }).ToList(),
                    Refunds = bpl.Refunds.Select(r => new RefundDTO
                    {
                        Id = (Guid)r.Id,
                        Description = r.Description,
                        Amount = r.Amount,
                        CreatedDate = r.CreatedDate
                    }).ToList()
                };
            }).ToList();
        }
    }
}
