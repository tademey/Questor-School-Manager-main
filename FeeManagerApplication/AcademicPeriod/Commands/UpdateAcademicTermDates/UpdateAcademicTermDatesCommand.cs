using FeeManagerApplication.AcademicPeriod.DTOs;
using MediatR;

namespace FeeManagerApplication.AcademicPeriod.Commands.UpdateAcademicTermDates
{
    public record UpdateAcademicTermDatesCommand(
        Guid TermId,
        DateTime StartDate,
        DateTime EndDate) : IRequest<AcademicTermDTO>;
}
