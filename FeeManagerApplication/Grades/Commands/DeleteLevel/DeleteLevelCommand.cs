using MediatR;

namespace FeeManagerApplication.Grades.Commands.DeleteLevel
{
    public record DeleteLevelCommand(Guid LevelId) : IRequest<bool>;
}
