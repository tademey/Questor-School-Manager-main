using FeeManagerApplication.AcademicPeriod.DTOs;
using MediatR;

namespace FeeManagerApplication.AcademicPeriod.Queries.GetAcademicYearById
{
    public record GetAcademicYearByIdQuery(Guid YearId) : IRequest<AcademicYearDTO?>;
}
