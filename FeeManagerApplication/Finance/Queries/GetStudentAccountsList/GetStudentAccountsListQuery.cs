using FeeManagerApplication.Finance.DTOs;
using FeeManagerDomain.Grades;
using MediatR;

namespace FeeManagerApplication.Finance.Queries.GetStudentAccountsList
{
    public record GetStudentAccountsListQuery(
        bool ActiveOnly = true,
        GradeId? GradeId = null
    ) : IRequest<IEnumerable<StudentAccountDTO>>;
}
