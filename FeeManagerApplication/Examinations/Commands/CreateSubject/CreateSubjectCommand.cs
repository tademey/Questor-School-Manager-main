using FeeManagerDomain.Examinations;
using MediatR;

namespace FeeManagerApplication.Examinations.Commands.CreateSubject;

public record CreateSubjectCommand(
    string Name,
    string Code,
    LevelGroup LevelGroup,
    bool IsCore,
    int SortOrder,
    decimal ClassScoreMaxMark = 30m,
    decimal ExamScoreMaxMark = 70m,
    bool HasComponents = false
) : IRequest<Guid>;
