using FeeManagerApplication.Grades.DTOs;
using MediatR;

namespace FeeManagerApplication.Grades.Commands.UpdateGrade
{
    public record UpdateGradeCommand(
        Guid GradeId,
        string GradeName,
        int GradeNumber,
        Guid LevelId,
        bool IsActive,
        int MaxCapacity
    ) : IRequest<GradeDTO>;
}
