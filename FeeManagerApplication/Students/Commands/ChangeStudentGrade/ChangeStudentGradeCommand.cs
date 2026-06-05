using FeeManagerDomain.Grades;
using FeeManagerDomain.Students;
using MediatR;

namespace FeeManagerApplication.Students.Commands.ChangeStudentGrade
{
    public record ChangeStudentGradeCommand(StudentId StudentId, GradeId NewGradeId) : IRequest<bool>;
}
