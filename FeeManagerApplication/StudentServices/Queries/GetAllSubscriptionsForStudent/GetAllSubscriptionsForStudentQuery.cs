using FeeManagerApplication.StudentServices.DTOs;
using MediatR;

namespace FeeManagerApplication.StudentServices.Queries.GetAllSubscriptionsForStudent;

public record GetAllSubscriptionsForStudentQuery(Guid StudentId) : IRequest<IReadOnlyList<ServiceSubscriptionDTO>>;
