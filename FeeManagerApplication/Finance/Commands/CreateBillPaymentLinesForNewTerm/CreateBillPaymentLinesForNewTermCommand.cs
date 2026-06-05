using FeeManagerDomain.AcademicPeriod;
using MediatR;

namespace FeeManagerApplication.Finance.Commands.CreateBillPaymentLinesForNewTerm
{
    /// <summary>
    /// Creates BillPaymentLines for all active student accounts for the specified academic term.
    /// Used when a new term begins.
    /// </summary>
    public record CreateBillPaymentLinesForNewTermCommand(Guid TermId) : IRequest<int>;  // returns count created
}
