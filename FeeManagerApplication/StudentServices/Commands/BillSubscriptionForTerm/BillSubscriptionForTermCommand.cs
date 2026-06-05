using MediatR;

namespace FeeManagerApplication.StudentServices.Commands.BillSubscriptionForTerm;

public record BillSubscriptionForTermCommand(Guid SubscriptionId) : IRequest<decimal>;
