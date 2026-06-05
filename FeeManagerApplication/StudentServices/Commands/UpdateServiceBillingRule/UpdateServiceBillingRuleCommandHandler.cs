using FeeManagerDomain.Common;
using FeeManagerDomain.StudentServices;
using MediatR;

namespace FeeManagerApplication.StudentServices.Commands.UpdateServiceBillingRule;

public class UpdateServiceBillingRuleCommandHandler : IRequestHandler<UpdateServiceBillingRuleCommand>
{
    private readonly IStudentServiceRepository _serviceRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateServiceBillingRuleCommandHandler(
        IStudentServiceRepository serviceRepository,
        IUnitOfWork unitOfWork)
    {
        _serviceRepository = serviceRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(UpdateServiceBillingRuleCommand request, CancellationToken cancellationToken)
    {
        var service = await _serviceRepository.GetByIdAsync(new StudentServiceId(request.StudentServiceId))
            ?? throw new InvalidOperationException($"Student service {request.StudentServiceId} not found.");

        service.UpdateBillingRule(
            request.BillingRuleId,
            request.RuleName,
            request.FixedPrice,
            request.DiscountPercentage,
            request.DiscountAmount,
            request.ConditionKey,
            request.Description,
            request.Priority,
            request.IsActive);

        await _serviceRepository.UpdateAsync(service);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
