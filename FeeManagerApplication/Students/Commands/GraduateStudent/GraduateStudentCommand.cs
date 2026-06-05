using FeeManagerDomain.Students;
using MediatR;

namespace FeeManagerApplication.Students.Commands.GraduateStudent
{
    public record GraduateStudentCommand(
        StudentId StudentId,
        string Notes = "Student has successfully completed their education"
    ) : IRequest<bool>;
}
