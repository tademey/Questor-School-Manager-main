using FeeManagerApplication.Grades.DTOs;
using MediatR;

namespace FeeManagerApplication.Grades.Queries.GetAllLevels
{
    public record GetAllLevelsQuery : IRequest<IReadOnlyList<LevelDTO>>;
}
