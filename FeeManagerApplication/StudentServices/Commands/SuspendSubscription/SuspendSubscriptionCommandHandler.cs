using FeeManagerDomain.Common;
using FeeManagerDomain.StudentServices;
using MediatR;

namespace FeeManagerApplication.StudentServices.Commands.SuspendSubscription;

public class SuspendSubscriptionCommandHandler : IRequestHandler<SuspendSubscriptionCommand>
{
    private readonly IServiceSubscriptionRepository _subscriptionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public SuspendSubscriptionCommandHandler(
        IServiceSubscriptionRepository subscriptionRepository,
        IUnitOfWork unitOfWork)
    {
        _subscriptionRepository = subscriptionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(SuspendSubscriptionCommand request, CancellationToken cancellationToken)
    {
        var subscription = await _subscriptionRepository.GetByIdAsync(new ServiceSubscriptionId(request.SubscriptionId))
            ?? throw new InvalidOperationException($"Subscription {request.SubscriptionId} not found.");

        subscription.Suspend(request.Reason);

        await _subscriptionRepository.UpdateAsync(subscription);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
