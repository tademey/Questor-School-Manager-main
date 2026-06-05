using MediatR;

namespace FeeManagerApplication.Examinations.Commands.LockScoreSheet;

public record LockScoreSheetCommand(Guid GradeId, Guid SubjectId, Guid TermId) : IRequest;
