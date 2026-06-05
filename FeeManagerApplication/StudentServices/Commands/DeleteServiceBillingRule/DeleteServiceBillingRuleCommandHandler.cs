using FeeManagerDomain.Common;
using FeeManagerDomain.StudentServices;
using MediatR;

namespace FeeManagerApplication.StudentServices.Commands.DeleteServiceBillingRule;

public class DeleteServiceBillingRuleCommandHandler : IRequestHandler<DeleteServiceBillingRuleCommand>
{
    private readonly IStudentServiceRepository _serviceRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteServiceBillingRuleCommandHandler(
        IStudentServiceRepository serviceRepository,
        IUnitOfWork unitOfWork)
    {
        _serviceRepository = serviceRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(DeleteServiceBillingRuleCommand request, CancellationToken cancellationToken)
    {
        var service = await _serviceRepository.GetByIdAsync(new StudentServiceId(request.StudentServiceId))
            ?? throw new InvalidOperationException($"Student service {request.StudentServiceId} not found.");

        service.RemoveBillingRule(request.BillingRuleId);

        await _serviceRepository.UpdateAsync(service);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
