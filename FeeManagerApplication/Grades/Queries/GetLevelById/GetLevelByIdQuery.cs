using FeeManagerApplication.Grades.DTOs;
using MediatR;

namespace FeeManagerApplication.Grades.Queries.GetLevelById
{
    public record GetLevelByIdQuery(Guid LevelId) : IRequest<LevelDTO?>;
}
