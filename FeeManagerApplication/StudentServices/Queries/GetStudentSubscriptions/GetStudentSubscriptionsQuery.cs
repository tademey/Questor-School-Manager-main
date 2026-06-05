using FeeManagerApplication.StudentServices.DTOs;
using MediatR;

namespace FeeManagerApplication.StudentServices.Queries.GetStudentSubscriptions;

public record GetStudentSubscriptionsQuery(Guid StudentId, Guid AcademicTermId) : IRequest<IReadOnlyList<ServiceSubscriptionDTO>>;
