using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.AcademicPeriod;
using MediatR;

namespace FeeManagerApplication.Finance.Commands.AssignScheduledBills
{
    /// <summary>
    /// Assigns all scheduled bills (from BillSchedule) to a student for the given academic term.
    /// </summary>
    public record AssignScheduledBillsCommand(
        string StudentNumber,
        Guid AcademicTermId
    ) : IRequest<int>;  // returns the count of bills assigned
}
