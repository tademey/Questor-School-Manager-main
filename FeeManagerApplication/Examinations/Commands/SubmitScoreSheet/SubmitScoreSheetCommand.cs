using MediatR;

namespace FeeManagerApplication.Examinations.Commands.SubmitScoreSheet;

public record SubmitScoreSheetCommand(Guid GradeId, Guid SubjectId, Guid TermId) : IRequest;
