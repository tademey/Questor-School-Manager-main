using MediatR;

namespace FeeManagerApplication.AcademicPeriod.Queries.GetAvailableTermNumbers
{
    public record GetAvailableTermNumbersQuery : IRequest<IReadOnlyList<int>>;
}
