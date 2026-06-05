using FeeManagerApplication.AcademicPeriod.Commands.CreateAcademicYear;
using FeeManagerApplication.AcademicPeriod.DTOs;
using FeeManagerDomain.AcademicPeriod;
using MediatR;

namespace FeeManagerApplication.AcademicPeriod.Queries.GetAcademicYearById
{
    public class GetAcademicYearByIdQueryHandler : IRequestHandler<GetAcademicYearByIdQuery, AcademicYearDTO?>
    {
        private readonly IAcademicPeriodRepository _repository;

        public GetAcademicYearByIdQueryHandler(IAcademicPeriodRepository repository)
            => _repository = repository;

        public async Task<AcademicYearDTO?> Handle(GetAcademicYearByIdQuery request, CancellationToken cancellationToken)
        {
            var year = await _repository.GetYearByIdAsync(new AcademicYearId(request.YearId));
            return year == null ? null : CreateAcademicYearCommandHandler.MapToDTO(year);
        }
    }
}
