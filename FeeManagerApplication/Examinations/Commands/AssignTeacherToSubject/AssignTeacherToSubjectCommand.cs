using MediatR;

namespace FeeManagerApplication.Examinations.Commands.AssignTeacherToSubject;

public record AssignTeacherToSubjectCommand(
    Guid StaffId,
    Guid GradeId,
    Guid SubjectId,
    Guid TermId
) : IRequest<Guid>;
