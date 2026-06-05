using FeeManagerApplication.AcademicPeriod.DTOs;
using MediatR;

namespace FeeManagerApplication.AcademicPeriod.Queries.GetAllAcademicTerms
{
    public record GetAllAcademicTermsQuery : IRequest<IReadOnlyList<AcademicTermDTO>>;
}
