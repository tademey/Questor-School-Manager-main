using FeeManagerApplication.AcademicPeriod.Commands.CreateAcademicTerm;
using FeeManagerApplication.AcademicPeriod.DTOs;
using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Common;
using FeeManagerInfrastructure.Tenancy;
using MediatR;

namespace FeeManagerApplication.AcademicPeriod.Commands.CreateAcademicYear
{
    public class CreateAcademicYearCommandHandler : IRequestHandler<CreateAcademicYearCommand, AcademicYearDTO>
    {
        private readonly IAcademicPeriodRepository _repository;
        private readonly ITenantContext _tenantContext;
        private readonly IUnitOfWork _unitOfWork;

        public CreateAcademicYearCommandHandler(
            IAcademicPeriodRepository repository,
            ITenantContext tenantContext,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _tenantContext = tenantContext;
            _unitOfWork = unitOfWork;
        }

        public async Task<AcademicYearDTO> Handle(CreateAcademicYearCommand request, CancellationToken cancellationToken)
        {
            var tenantId = _tenantContext.CurrentTenantId
                ?? throw new InvalidOperationException("Unable to determine tenant context for academic year creation.");

            var currentYear = await _repository.GetCurrentYearAsync();
            if (currentYear != null)
            {
                if (request.StartDate <= currentYear.EndDate)
                    throw new InvalidOperationException(
                        $"New academic year must start after the current year ends ({currentYear.EndDate:yyyy-MM-dd}).");

                currentYear.CurrentYear = false;
                await _repository.UpdateYearAsync(currentYear);
            }

            var newYear = AcademicYear.NewAcademicYear(request.YearName, request.StartDate, request.EndDate, tenantId);
            await _repository.AddYearAsync(newYear);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return MapToDTO(newYear);
        }

        internal static AcademicYearDTO MapToDTO(AcademicYear year)
        {
            return new AcademicYearDTO
            {
                Id = year.Id,
                YearName = year.YearName,
                StartDate = year.StartDate,
                EndDate = year.EndDate,
                CurrentYear = year.CurrentYear,
                TenantId = year.TenantId,
                Terms = year.Terms
                    .Select(CreateAcademicTermCommandHandler.MapToDTO)
                    .OrderBy(t => t.StartDate)
                    .ToList()
            };
        }
    }
}
