using MediatR;

namespace FeeManagerApplication.StudentServices.Commands.SubscribeStudentToService;

public record SubscribeStudentToServiceCommand(
    Guid StudentId,
    Guid StudentServiceId,
    DateTime StartDate,
    string SubscribedBy,
    string? ConditionKey = null,
    string? SubscriptionLabel = null,
    decimal? CustomPrice = null
) : IRequest<Guid>;
