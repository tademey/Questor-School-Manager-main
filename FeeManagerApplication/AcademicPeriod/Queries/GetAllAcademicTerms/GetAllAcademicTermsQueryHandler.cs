using FeeManagerApplication.AcademicPeriod.Commands.CreateAcademicTerm;
using FeeManagerApplication.AcademicPeriod.DTOs;
using FeeManagerDomain.AcademicPeriod;
using MediatR;

namespace FeeManagerApplication.AcademicPeriod.Queries.GetAllAcademicTerms
{
    public class GetAllAcademicTermsQueryHandler : IRequestHandler<GetAllAcademicTermsQuery, IReadOnlyList<AcademicTermDTO>>
    {
        private readonly IAcademicPeriodRepository _repository;

        public GetAllAcademicTermsQueryHandler(IAcademicPeriodRepository repository)
            => _repository = repository;

        public async Task<IReadOnlyList<AcademicTermDTO>> Handle(GetAllAcademicTermsQuery request, CancellationToken cancellationToken)
        {
            var terms = await _repository.GetAllTermsAsync();
            return terms.Select(CreateAcademicTermCommandHandler.MapToDTO).ToList();
        }
    }
}
