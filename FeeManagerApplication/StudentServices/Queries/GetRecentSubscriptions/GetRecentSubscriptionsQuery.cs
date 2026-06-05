using FeeManagerApplication.StudentServices.DTOs;
using MediatR;

namespace FeeManagerApplication.StudentServices.Queries.GetRecentSubscriptions;

public record GetRecentSubscriptionsQuery(int Count = 5) : IRequest<IReadOnlyList<ServiceSubscriptionDTO>>;
