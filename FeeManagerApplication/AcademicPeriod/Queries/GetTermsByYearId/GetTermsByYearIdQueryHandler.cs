using FeeManagerApplication.AcademicPeriod.Commands.CreateAcademicTerm;
using FeeManagerApplication.AcademicPeriod.DTOs;
using FeeManagerDomain.AcademicPeriod;
using MediatR;

namespace FeeManagerApplication.AcademicPeriod.Queries.GetTermsByYearId
{
    public class GetTermsByYearIdQueryHandler : IRequestHandler<GetTermsByYearIdQuery, IReadOnlyList<AcademicTermDTO>>
    {
        private readonly IAcademicPeriodRepository _repository;

        public GetTermsByYearIdQueryHandler(IAcademicPeriodRepository repository)
            => _repository = repository;

        public async Task<IReadOnlyList<AcademicTermDTO>> Handle(GetTermsByYearIdQuery request, CancellationToken cancellationToken)
        {
            var terms = await _repository.GetTermsByYearIdAsync(new AcademicYearId(request.YearId));
            return terms
                .Select(CreateAcademicTermCommandHandler.MapToDTO)
                .OrderBy(t => t.StartDate)
                .ToList();
        }
    }
}
