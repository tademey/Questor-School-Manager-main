using FeeManagerApplication.Students.DTOs;
using FeeManagerDomain.Students;
using MediatR;

namespace FeeManagerApplication.Students.Queries.GetStudent
{
    public record GetStudentQuery(StudentId StudentId) : IRequest<StudentDTO?>;
}
