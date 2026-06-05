using FeeManagerApplication.StudentServices.DTOs;
using MediatR;

namespace FeeManagerApplication.StudentServices.Queries.GetUnbilledSubscriptionsForTerm;

public record GetUnbilledSubscriptionsForTermQuery(Guid AcademicTermId, Guid? StudentServiceId = null) : IRequest<IReadOnlyList<ServiceSubscriptionDTO>>;
