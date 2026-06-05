using FeeManagerApplication.AcademicPeriod.DTOs;
using MediatR;

namespace FeeManagerApplication.AcademicPeriod.Queries.GetTermsByYearId
{
    public record GetTermsByYearIdQuery(Guid YearId) : IRequest<IReadOnlyList<AcademicTermDTO>>;
}
