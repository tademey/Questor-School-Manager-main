using FeeManagerApplication.AcademicPeriod.DTOs;
using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Common;
using MediatR;

namespace FeeManagerApplication.AcademicPeriod.Commands.CreateAcademicTerm
{
    public class CreateAcademicTermCommandHandler : IRequestHandler<CreateAcademicTermCommand, AcademicTermDTO>
    {
        private readonly IAcademicPeriodRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateAcademicTermCommandHandler(
            IAcademicPeriodRepository repository,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<AcademicTermDTO> Handle(CreateAcademicTermCommand request, CancellationToken cancellationToken)
        {
            var currentYear = await _repository.GetCurrentYearAsync()
                ?? throw new InvalidOperationException("No current academic year found. Please create an academic year first.");

            var maxTermNumber = await _repository.GetMaxTermNumberForCurrentYearAsync();
            if (request.TermNumber <= maxTermNumber)
                throw new InvalidOperationException(
                    $"Term number {request.TermNumber} cannot be created because a higher or equal term number ({maxTermNumber}) already exists for this academic year. Terms can only increase in number.");

            // Deactivate previous current term
            var previousCurrentTerm = await _repository.GetCurrentTermAsync();
            if (previousCurrentTerm != null)
            {
                previousCurrentTerm.CurrentTerm = false;
                await _repository.UpdateTermAsync(previousCurrentTerm);
            }

            // Domain method raises AcademicTermCreatedEvent (dispatched after SaveChanges)
            var newTerm = currentYear.NewAcademicTerm(request.TermNumber, request.StartDate, request.EndDate);
            await _repository.AddTermAsync(newTerm);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return MapToDTO(newTerm);
        }

        internal static AcademicTermDTO MapToDTO(AcademicTerm term)
        {
            return new AcademicTermDTO
            {
                Id = term.Id,
                AcademicYearId = term.AcademicYearId,
                YearName = term.AcademicYear?.YearName ?? string.Empty,
                TermNumber = term.TermNumber,
                TermName = term.TermName,
                TermFullName = term.TermFullName,
                StartDate = term.StartDate,
                EndDate = term.EndDate,
                CurrentTerm = term.CurrentTerm,
                TenantId = term.TenantId
            };
        }
    }
}
