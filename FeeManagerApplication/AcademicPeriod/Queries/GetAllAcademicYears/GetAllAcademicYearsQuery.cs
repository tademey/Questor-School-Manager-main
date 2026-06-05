using FeeManagerApplication.AcademicPeriod.DTOs;
using MediatR;

namespace FeeManagerApplication.AcademicPeriod.Queries.GetAllAcademicYears
{
    public record GetAllAcademicYearsQuery : IRequest<IReadOnlyList<AcademicYearDTO>>;
}
