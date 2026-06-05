using FeeManagerApplication.StudentServices.DTOs;
using FeeManagerDomain.StudentServices;
using MediatR;

namespace FeeManagerApplication.StudentServices.Queries.GetStudentServiceById;

public class GetStudentServiceByIdQueryHandler : IRequestHandler<GetStudentServiceByIdQuery, StudentServiceDTO?>
{
    private readonly IStudentServiceRepository _serviceRepository;

    public GetStudentServiceByIdQueryHandler(IStudentServiceRepository serviceRepository)
    {
        _serviceRepository = serviceRepository;
    }

    public async Task<StudentServiceDTO?> Handle(GetStudentServiceByIdQuery request, CancellationToken cancellationToken)
    {
        var service = await _serviceRepository.GetByIdAsync(new StudentServiceId(request.ServiceId));
        return service == null ? null : MapToDTO(service);
    }

    private static StudentServiceDTO MapToDTO(StudentService s) => new(
        s.Id, s.TenantId, s.Category.ToString(), s.Name, s.Description,
        s.BasePrice, s.BillingFrequency.ToString(), s.IsActive, s.CreatedDate,
        0
    );
}
