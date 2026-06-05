using FeeManagerDomain.StudentServices;
using MediatR;

namespace FeeManagerApplication.StudentServices.Commands.UpdateStudentService;

public record UpdateStudentServiceCommand(
    StudentServiceId ServiceId,
    string Name,
    decimal BasePrice,
    BillingFrequency BillingFrequency,
    string? Description = null
) : IRequest;
