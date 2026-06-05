using FeeManagerApplication.AcademicPeriod.DTOs;
using MediatR;

namespace FeeManagerApplication.AcademicPeriod.Commands.CreateAcademicTerm
{
    public record CreateAcademicTermCommand(
        int TermNumber,
        DateTime StartDate,
        DateTime EndDate) : IRequest<AcademicTermDTO>;
}
