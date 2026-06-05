using FeeManagerApplication.AcademicPeriod.Commands.CreateAcademicTerm;
using FeeManagerApplication.AcademicPeriod.DTOs;
using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Common;
using MediatR;

namespace FeeManagerApplication.AcademicPeriod.Commands.UpdateAcademicTermDates
{
    public class UpdateAcademicTermDatesCommandHandler : IRequestHandler<UpdateAcademicTermDatesCommand, AcademicTermDTO>
    {
        private readonly IAcademicPeriodRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateAcademicTermDatesCommandHandler(
            IAcademicPeriodRepository repository,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<AcademicTermDTO> Handle(UpdateAcademicTermDatesCommand request, CancellationToken cancellationToken)
        {
            var term = await _repository.GetTermByIdAsync(new AcademicTermId(request.TermId))
                ?? throw new InvalidOperationException("Academic term not found.");

            var year = await _repository.GetYearByIdAsync(term.AcademicYearId)
                ?? throw new InvalidOperationException("Academic year not found.");

            // Delegate validation + mutation to the aggregate
            year.UpdateTermDates(new AcademicTermId(request.TermId), request.StartDate, request.EndDate);

            await _repository.UpdateYearAsync(year);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Return the updated term (now updated inside the year's Terms collection)
            var updatedTerm = year.Terms.First(t => t.Id == new AcademicTermId(request.TermId));
            return CreateAcademicTermCommandHandler.MapToDTO(updatedTerm);
        }
    }
}
