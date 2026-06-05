using FeeManagerDomain.Examinations;
using MediatR;

namespace FeeManagerApplication.Examinations.Commands.UpdateSubject;

public record UpdateSubjectCommand(
    Guid SubjectId,
    string Name,
    string Code,
    LevelGroup LevelGroup,
    bool IsCore,
    int SortOrder,
    decimal ClassScoreMaxMark,
    decimal ExamScoreMaxMark,
    bool HasComponents
) : IRequest;
