using FeeManagerDomain.StudentServices;
using MediatR;

namespace FeeManagerApplication.StudentServices.Commands.CreateStudentService;

public record CreateStudentServiceCommand(
    ServiceCategory Category,
    string Name,
    decimal BasePrice,
    BillingFrequency BillingFrequency,
    string? Description = null
) : IRequest<Guid>;
