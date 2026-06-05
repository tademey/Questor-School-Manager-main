using FeeManagerApplication.Students.DTOs;
using MediatR;

namespace FeeManagerApplication.Students.Queries.GetStudentList
{
    public record GetStudentListQuery(
        bool ActiveOnly = true,
        Guid? GradeId = null
    ) : IRequest<IEnumerable<StudentDTO>>;
}
