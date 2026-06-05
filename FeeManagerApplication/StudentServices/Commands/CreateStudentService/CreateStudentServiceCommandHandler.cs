using FeeManagerDomain.Common;
using FeeManagerDomain.StudentServices;
using FeeManagerInfrastructure.Tenancy;
using MediatR;

namespace FeeManagerApplication.StudentServices.Commands.CreateStudentService;

public class CreateStudentServiceCommandHandler : IRequestHandler<CreateStudentServiceCommand, Guid>
{
    private readonly IStudentServiceRepository _serviceRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITenantContext _tenantContext;

    public CreateStudentServiceCommandHandler(
        IStudentServiceRepository serviceRepository,
        IUnitOfWork unitOfWork,
        ITenantContext tenantContext)
    {
        _serviceRepository = serviceRepository;
        _unitOfWork = unitOfWork;
        _tenantContext = tenantContext;
    }

    public async Task<Guid> Handle(CreateStudentServiceCommand request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.CurrentTenantId
            ?? throw new InvalidOperationException("No tenant context available.");

        var service = StudentService.Create(
            tenantId,
            request.Category,
            request.Name,
            request.BasePrice,
            request.BillingFrequency,
            request.Description);

        await _serviceRepository.AddAsync(service);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return (Guid)service.Id;
    }
}
