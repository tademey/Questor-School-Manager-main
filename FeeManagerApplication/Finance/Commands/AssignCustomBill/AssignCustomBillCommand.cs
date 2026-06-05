using FeeManagerDomain.AcademicPeriod;
using MediatR;

namespace FeeManagerApplication.Finance.Commands.AssignCustomBill
{
    /// <summary>
    /// Assigns a one-off custom bill to a specific student for the given academic term.
    /// </summary>
    public record AssignCustomBillCommand(
        string StudentNumber,
        string Description,
        decimal Amount,
        Guid AcademicTermId,
        int AllocationPriority = 0
    ) : IRequest<bool>;
}
