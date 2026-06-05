using FeeManagerApplication.AcademicPeriod.DTOs;
using MediatR;

namespace FeeManagerApplication.AcademicPeriod.Commands.UpdateAcademicYear
{
    public record UpdateAcademicYearCommand(
        Guid YearId,
        string YearName,
        DateTime StartDate,
        DateTime EndDate) : IRequest<AcademicYearDTO>;
}
