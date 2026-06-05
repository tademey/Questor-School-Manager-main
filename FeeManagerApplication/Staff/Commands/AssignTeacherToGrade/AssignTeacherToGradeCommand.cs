using MediatR;

namespace FeeManagerApplication.Staff.Commands.AssignTeacherToGrade
{
    public record AssignTeacherToGradeCommand(
        Guid StaffId,
        Guid GradeId,
        bool IsClassTeacher
    ) : IRequest<bool>;
}
