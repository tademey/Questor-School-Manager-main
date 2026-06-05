using FeeManagerDomain.AcademicPeriod;
using MediatR;

namespace FeeManagerApplication.AcademicPeriod.Queries.GetAvailableTermNumbers
{
    public class GetAvailableTermNumbersQueryHandler : IRequestHandler<GetAvailableTermNumbersQuery, IReadOnlyList<int>>
    {
        private readonly IAcademicPeriodRepository _repository;

        public GetAvailableTermNumbersQueryHandler(IAcademicPeriodRepository repository)
            => _repository = repository;

        public async Task<IReadOnlyList<int>> Handle(GetAvailableTermNumbersQuery request, CancellationToken cancellationToken)
        {
            var maxTermNumber = await _repository.GetMaxTermNumberForCurrentYearAsync();

            // If no terms exist yet, all numbers are available
            if (maxTermNumber == 0)
                return new List<int> { 1, 2, 3 };

            // Only allow term numbers greater than the current maximum (terms increase in number only)
            return Enumerable.Range(maxTermNumber + 1, 3 - maxTermNumber).ToList();
        }
    }
}
