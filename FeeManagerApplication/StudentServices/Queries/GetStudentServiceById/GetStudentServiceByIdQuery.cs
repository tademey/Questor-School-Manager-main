using FeeManagerApplication.StudentServices.DTOs;
using MediatR;

namespace FeeManagerApplication.StudentServices.Queries.GetStudentServiceById;

public record GetStudentServiceByIdQuery(Guid ServiceId) : IRequest<StudentServiceDTO?>;
