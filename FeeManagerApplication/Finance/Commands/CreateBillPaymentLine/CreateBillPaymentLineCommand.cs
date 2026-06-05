using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Finance;
using MediatR;

namespace FeeManagerApplication.Finance.Commands.CreateBillPaymentLine;

public record CreateBillPaymentLineCommand(
    int tenantId, Guid studentAccountId, Guid termId
) : IRequest<Guid>;
