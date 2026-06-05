using FeeManagerDomain.Common;
using FeeManagerDomain.StudentServices;
using MediatR;

namespace FeeManagerApplication.StudentServices.Commands.DeactivateStudentService;

public class DeactivateStudentServiceCommandHandler : IRequestHandler<DeactivateStudentServiceCommand>
{
    private readonly IStudentServiceRepository _serviceRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeactivateStudentServiceCommandHandler(
        IStudentServiceRepository serviceRepository,
        IUnitOfWork unitOfWork)
    {
        _serviceRepository = serviceRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(DeactivateStudentServiceCommand request, CancellationToken cancellationToken)
    {
        var service = await _serviceRepository.GetByIdAsync(request.ServiceId)
            ?? throw new InvalidOperationException($"StudentService {request.ServiceId} not found.");

        service.Deactivate();

        await _serviceRepository.UpdateAsync(service);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
