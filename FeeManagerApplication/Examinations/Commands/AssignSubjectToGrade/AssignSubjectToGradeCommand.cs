using MediatR;

namespace FeeManagerApplication.Examinations.Commands.AssignSubjectToGrade;

public record AssignSubjectToGradeCommand(Guid GradeId, Guid SubjectId) : IRequest<Guid>;
