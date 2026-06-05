using FeeManagerApplication.AcademicPeriod.DTOs;
using MediatR;

namespace FeeManagerApplication.AcademicPeriod.Queries.GetCurrentAcademicTerm
{
    public record GetCurrentAcademicTermQuery : IRequest<AcademicTermDTO?>;
}
