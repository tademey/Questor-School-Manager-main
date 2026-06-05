using FeeManagerDomain.Common;
using FeeManagerDomain.StudentServices;
using MediatR;

namespace FeeManagerApplication.StudentServices.Commands.ActivateStudentService;

public class ActivateStudentServiceCommandHandler : IRequestHandler<ActivateStudentServiceCommand>
{
    private readonly IStudentServiceRepository _serviceRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ActivateStudentServiceCommandHandler(
        IStudentServiceRepository serviceRepository,
        IUnitOfWork unitOfWork)
    {
        _serviceRepository = serviceRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(ActivateStudentServiceCommand request, CancellationToken cancellationToken)
    {
        var service = await _serviceRepository.GetByIdAsync(request.ServiceId)
            ?? throw new InvalidOperationException($"StudentService {request.ServiceId} not found.");

        service.Activate();

        await _serviceRepository.UpdateAsync(service);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
