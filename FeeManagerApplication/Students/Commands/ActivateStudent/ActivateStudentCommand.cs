using FeeManagerDomain.Students;
using MediatR;

namespace FeeManagerApplication.Students.Commands.ActivateStudent
{
    public record ActivateStudentCommand(StudentId StudentId) : IRequest<bool>;
}
