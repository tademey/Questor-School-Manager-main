using MediatR;

namespace FeeManagerApplication.Examinations.Commands.UnlockScoreSheet;

public record UnlockScoreSheetCommand(Guid GradeId, Guid SubjectId, Guid TermId) : IRequest;
