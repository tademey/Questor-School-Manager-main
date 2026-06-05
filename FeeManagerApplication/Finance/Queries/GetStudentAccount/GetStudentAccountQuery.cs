using FeeManagerApplication.Finance.DTOs;
using MediatR;

namespace FeeManagerApplication.Finance.Queries.GetStudentAccount
{
    public record GetStudentAccountQuery(string StudentNumber) : IRequest<StudentAccountDTO?>;
}
