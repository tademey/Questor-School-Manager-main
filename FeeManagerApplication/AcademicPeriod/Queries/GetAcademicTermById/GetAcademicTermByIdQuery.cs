using FeeManagerApplication.AcademicPeriod.DTOs;
using MediatR;

namespace FeeManagerApplication.AcademicPeriod.Queries.GetAcademicTermById
{
    public record GetAcademicTermByIdQuery(Guid TermId) : IRequest<AcademicTermDTO?>;
}
