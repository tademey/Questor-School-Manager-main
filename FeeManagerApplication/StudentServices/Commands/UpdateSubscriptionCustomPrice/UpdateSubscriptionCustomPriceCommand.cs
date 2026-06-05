using MediatR;

namespace FeeManagerApplication.StudentServices.Commands.UpdateSubscriptionCustomPrice;

public record UpdateSubscriptionCustomPriceCommand(Guid SubscriptionId, decimal? CustomPrice) : IRequest;
