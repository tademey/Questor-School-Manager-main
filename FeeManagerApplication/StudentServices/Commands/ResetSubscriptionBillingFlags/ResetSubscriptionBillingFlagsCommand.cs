using MediatR;

namespace FeeManagerApplication.StudentServices.Commands.ResetSubscriptionBillingFlags;

public record ResetSubscriptionBillingFlagsCommand(Guid AcademicTermId, Guid? StudentServiceId = null) : IRequest<int>;
