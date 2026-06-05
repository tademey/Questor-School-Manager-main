using FeeManagerApplication.Grades.DTOs;
using MediatR;

namespace FeeManagerApplication.Grades.Commands.CreateLevel
{
    public enum LevelType
    {
        Preschool = 1,
        Primary = 2,
        JuniorHighSchool = 3,
        SeniorHighSchool = 4
    }

    public record CreateLevelCommand(LevelType LevelType) : IRequest<LevelDTO>;
}
