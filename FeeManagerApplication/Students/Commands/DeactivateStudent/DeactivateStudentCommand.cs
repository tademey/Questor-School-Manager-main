using FeeManagerDomain.Students;
using MediatR;

namespace FeeManagerApplication.Students.Commands.DeactivateStudent
{
    public record DeactivateStudentCommand(
        StudentId StudentId,
        StudentInactiveReason Reason,
        string Notes = ""
    ) : IRequest<bool>;
}
