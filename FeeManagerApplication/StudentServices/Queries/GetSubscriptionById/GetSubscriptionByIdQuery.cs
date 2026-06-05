using FeeManagerApplication.StudentServices.DTOs;
using MediatR;

namespace FeeManagerApplication.StudentServices.Queries.GetSubscriptionById;

public record GetSubscriptionByIdQuery(Guid SubscriptionId) : IRequest<ServiceSubscriptionDTO?>;
