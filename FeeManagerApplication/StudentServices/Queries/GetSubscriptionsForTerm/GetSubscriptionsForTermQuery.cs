using FeeManagerApplication.StudentServices.DTOs;
using MediatR;

namespace FeeManagerApplication.StudentServices.Queries.GetSubscriptionsForTerm;

public record GetSubscriptionsForTermQuery(
    Guid AcademicTermId,
    Guid? StudentServiceId = null,
    string? Status = null
) : IRequest<IReadOnlyList<ServiceSubscriptionDTO>>;
