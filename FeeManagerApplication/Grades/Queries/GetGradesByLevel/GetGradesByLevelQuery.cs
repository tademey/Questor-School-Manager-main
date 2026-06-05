using FeeManagerApplication.Grades.DTOs;
using MediatR;

namespace FeeManagerApplication.Grades.Queries.GetGradesByLevel
{
    public record GetGradesByLevelQuery(Guid LevelId) : IRequest<IReadOnlyList<GradeDTO>>;
}
