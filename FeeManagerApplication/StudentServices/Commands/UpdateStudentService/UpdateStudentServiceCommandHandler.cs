using FeeManagerDomain.Common;
using FeeManagerDomain.StudentServices;
using MediatR;

namespace FeeManagerApplication.StudentServices.Commands.UpdateStudentService;

public class UpdateStudentServiceCommandHandler : IRequestHandler<UpdateStudentServiceCommand>
{
    private readonly IStudentServiceRepository _serviceRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateStudentServiceCommandHandler(
        IStudentServiceRepository serviceRepository,
        IUnitOfWork unitOfWork)
    {
        _serviceRepository = serviceRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(UpdateStudentServiceCommand request, CancellationToken cancellationToken)
    {
        var service = await _serviceRepository.GetByIdAsync(request.ServiceId)
            ?? throw new InvalidOperationException($"StudentService {request.ServiceId} not found.");

        service.UpdateDetails(request.Name, request.BasePrice, request.BillingFrequency, request.Description);

        await _serviceRepository.UpdateAsync(service);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
