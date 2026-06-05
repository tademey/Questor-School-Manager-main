using FeeManagerApplication.AcademicPeriod.Commands.CreateAcademicYear;
using FeeManagerApplication.AcademicPeriod.DTOs;
using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Common;
using MediatR;

namespace FeeManagerApplication.AcademicPeriod.Commands.UpdateAcademicYear
{
    public class UpdateAcademicYearCommandHandler : IRequestHandler<UpdateAcademicYearCommand, AcademicYearDTO>
    {
        private readonly IAcademicPeriodRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateAcademicYearCommandHandler(
            IAcademicPeriodRepository repository,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<AcademicYearDTO> Handle(UpdateAcademicYearCommand request, CancellationToken cancellationToken)
        {
            var year = await _repository.GetYearByIdAsync(new AcademicYearId(request.YearId))
                ?? throw new InvalidOperationException("Academic year not found.");

            if (request.StartDate >= request.EndDate)
                throw new InvalidOperationException("Start date must be before end date.");

            // Validate sequencing: if there is a current year different from this one, ensure no overlap
            var currentYear = await _repository.GetCurrentYearAsync();
            if (currentYear != null && currentYear.Id != new AcademicYearId(request.YearId))
            {
                if (request.StartDate <= currentYear.EndDate)
                    throw new InvalidOperationException(
                        $"Academic year must start after the current year ends ({currentYear.EndDate:yyyy-MM-dd}).");
            }

            var terms = await _repository.GetTermsByYearIdAsync(new AcademicYearId(request.YearId));
            foreach (var term in terms)
            {
                if (term.StartDate < request.StartDate || term.EndDate > request.EndDate)
                    throw new InvalidOperationException(
                        $"Term {term.TermName} dates fall outside the academic year date range. Please adjust term dates first.");
            }

            year.YearName = request.YearName;
            year.StartDate = request.StartDate.Kind == DateTimeKind.Unspecified
                ? DateTime.SpecifyKind(request.StartDate, DateTimeKind.Utc)
                : request.StartDate.ToUniversalTime();
            year.EndDate = request.EndDate.Kind == DateTimeKind.Unspecified
                ? DateTime.SpecifyKind(request.EndDate, DateTimeKind.Utc)
                : request.EndDate.ToUniversalTime();

            await _repository.UpdateYearAsync(year);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return CreateAcademicYearCommandHandler.MapToDTO(year);
        }
    }
}
