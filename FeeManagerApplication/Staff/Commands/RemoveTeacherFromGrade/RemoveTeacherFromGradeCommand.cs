using MediatR;

namespace FeeManagerApplication.Staff.Commands.RemoveTeacherFromGrade
{
    public record RemoveTeacherFromGradeCommand(Guid StaffId, Guid GradeId) : IRequest<bool>;
}
