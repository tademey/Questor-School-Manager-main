using FeeManagerApplication.Finance.DTOs;
using FeeManagerDomain.AcademicPeriod;
using MediatR;

namespace FeeManagerApplication.Finance.Queries.GetStudentFees
{
    public record GetStudentFeesQuery(
        string StudentNumber,
        AcademicTermId? TermId = null   // null = current term
    ) : IRequest<StudentFeesDTO?>;
}
