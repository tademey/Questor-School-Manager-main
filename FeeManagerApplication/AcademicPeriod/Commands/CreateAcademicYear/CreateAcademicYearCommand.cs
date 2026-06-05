using FeeManagerApplication.AcademicPeriod.DTOs;
using MediatR;

namespace FeeManagerApplication.AcademicPeriod.Commands.CreateAcademicYear
{
    public record CreateAcademicYearCommand(
        string YearName,
        DateTime StartDate,
        DateTime EndDate) : IRequest<AcademicYearDTO>;
}
