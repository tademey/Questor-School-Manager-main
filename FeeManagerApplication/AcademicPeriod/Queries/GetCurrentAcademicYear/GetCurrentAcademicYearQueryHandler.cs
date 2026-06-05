using FeeManagerApplication.AcademicPeriod.Commands.CreateAcademicYear;
using FeeManagerApplication.AcademicPeriod.DTOs;
using FeeManagerDomain.AcademicPeriod;
using MediatR;

namespace FeeManagerApplication.AcademicPeriod.Queries.GetCurrentAcademicYear
{
    public class GetCurrentAcademicYearQueryHandler : IRequestHandler<GetCurrentAcademicYearQuery, AcademicYearDTO?>
    {
        private readonly IAcademicPeriodRepository _repository;

        public GetCurrentAcademicYearQueryHandler(IAcademicPeriodRepository repository)
            => _repository = repository;

        public async Task<AcademicYearDTO?> Handle(GetCurrentAcademicYearQuery request, CancellationToken cancellationToken)
        {
            var year = await _repository.GetCurrentYearAsync();
            return year == null ? null : CreateAcademicYearCommandHandler.MapToDTO(year);
        }
    }
}
