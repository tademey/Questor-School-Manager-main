using FeeManagerApplication.Grades.DTOs;
using MediatR;

namespace FeeManagerApplication.Grades.Queries.GetAllGrades
{
    public record GetAllGradesQuery(Guid? LevelId = null) : IRequest<IReadOnlyList<GradeDTO>>;
}
