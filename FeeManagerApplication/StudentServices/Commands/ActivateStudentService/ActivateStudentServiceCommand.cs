using FeeManagerDomain.StudentServices;
using MediatR;

namespace FeeManagerApplication.StudentServices.Commands.ActivateStudentService;

public record ActivateStudentServiceCommand(StudentServiceId ServiceId) : IRequest;
