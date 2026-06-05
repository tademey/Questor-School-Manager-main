using FeeManagerApplication.Grades.DTOs;
using MediatR;

namespace FeeManagerApplication.Grades.Commands.UpdateLevel
{
    public record UpdateLevelCommand(
        Guid LevelId,
        string LevelName,
        bool IsActive
    ) : IRequest<LevelDTO>;
}
