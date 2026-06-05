using FeeManagerDomain.StudentServices;
using FeeManagerDomain.StudentServices;
using MediatR;

namespace FeeManagerApplication.StudentServices.Commands.DeactivateStudentService;

public record DeactivateStudentServiceCommand(StudentServiceId ServiceId) : IRequest;
