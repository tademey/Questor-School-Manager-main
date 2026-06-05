using MediatR;

namespace FeeManagerApplication.StudentServices.Commands.RenewSubscriptionsForTerm;

public record RenewSubscriptionsForTermCommand(Guid FromTermId, Guid ToTermId, Guid? StudentServiceId = null) : IRequest<int>;
