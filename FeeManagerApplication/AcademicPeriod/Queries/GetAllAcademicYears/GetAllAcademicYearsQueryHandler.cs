using FeeManagerApplication.AcademicPeriod.Commands.CreateAcademicYear;
using FeeManagerApplication.AcademicPeriod.DTOs;
using FeeManagerDomain.AcademicPeriod;
using MediatR;

namespace FeeManagerApplication.AcademicPeriod.Queries.GetAllAcademicYears
{
    public class GetAllAcademicYearsQueryHandler : IRequestHandler<GetAllAcademicYearsQuery, IReadOnlyList<AcademicYearDTO>>
    {
        private readonly IAcademicPeriodRepository _repository;

        public GetAllAcademicYearsQueryHandler(IAcademicPeriodRepository repository)
            => _repository = repository;

        public async Task<IReadOnlyList<AcademicYearDTO>> Handle(GetAllAcademicYearsQuery request, CancellationToken cancellationToken)
        {
            var years = await _repository.GetAllYearsAsync();
            return years.Select(CreateAcademicYearCommandHandler.MapToDTO).ToList();
        }
    }
}
