using FeeManagerApplication.AcademicPeriod.DTOs;
using MediatR;

namespace FeeManagerApplication.AcademicPeriod.Queries.GetCurrentAcademicYear
{
    public record GetCurrentAcademicYearQuery : IRequest<AcademicYearDTO?>;
}
