using FeeManagerApplication.AcademicPeriod.Commands.CreateAcademicTerm;
using FeeManagerApplication.AcademicPeriod.DTOs;
using FeeManagerDomain.AcademicPeriod;
using MediatR;

namespace FeeManagerApplication.AcademicPeriod.Queries.GetAcademicTermById
{
    public class GetAcademicTermByIdQueryHandler : IRequestHandler<GetAcademicTermByIdQuery, AcademicTermDTO?>
    {
        private readonly IAcademicPeriodRepository _repository;

        public GetAcademicTermByIdQueryHandler(IAcademicPeriodRepository repository)
            => _repository = repository;

        public async Task<AcademicTermDTO?> Handle(GetAcademicTermByIdQuery request, CancellationToken cancellationToken)
        {
            var term = await _repository.GetTermByIdAsync(new AcademicTermId(request.TermId));
            return term == null ? null : CreateAcademicTermCommandHandler.MapToDTO(term);
        }
    }
}
