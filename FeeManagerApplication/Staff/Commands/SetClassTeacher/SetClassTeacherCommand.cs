using MediatR;

namespace FeeManagerApplication.Staff.Commands.SetClassTeacher
{
    public record SetClassTeacherCommand(Guid StaffId, Guid GradeId) : IRequest<bool>;
}
