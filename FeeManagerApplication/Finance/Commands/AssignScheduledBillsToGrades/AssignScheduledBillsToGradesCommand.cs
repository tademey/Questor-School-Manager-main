using MediatR;

namespace FeeManagerApplication.Finance.Commands.AssignScheduledBillsToGrades
{
    public record AssignScheduledBillsToGradesCommand(
        List<Guid> GradeIds,
        bool UpdateExisting = false,
        bool ForceUpdate = false) : IRequest<int>;
}
