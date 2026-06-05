using FeeManagerApplication.AcademicPeriod.Commands.CreateAcademicTerm;
using FeeManagerApplication.AcademicPeriod.DTOs;
using FeeManagerDomain.AcademicPeriod;
using MediatR;

namespace FeeManagerApplication.AcademicPeriod.Queries.GetCurrentAcademicTerm
{
    public class GetCurrentAcademicTermQueryHandler : IRequestHandler<GetCurrentAcademicTermQuery, AcademicTermDTO?>
    {
        private readonly IAcademicPeriodRepository _repository;

        public GetCurrentAcademicTermQueryHandler(IAcademicPeriodRepository repository)
            => _repository = repository;

        public async Task<AcademicTermDTO?> Handle(GetCurrentAcademicTermQuery request, CancellationToken cancellationToken)
        {
            var term = await _repository.GetCurrentTermAsync();
            return term == null ? null : CreateAcademicTermCommandHandler.MapToDTO(term);
        }
    }
}
