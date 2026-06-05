using FeeManagerApplication.Grades.DTOs;
using MediatR;

namespace FeeManagerApplication.Grades.Commands.CreateGrade
{
    public record CreateGradeCommand(
        int GradeNumber,
        string GradeName,
        Guid LevelId,
        int MaxCapacity = 60
    ) : IRequest<GradeDTO>;
}
