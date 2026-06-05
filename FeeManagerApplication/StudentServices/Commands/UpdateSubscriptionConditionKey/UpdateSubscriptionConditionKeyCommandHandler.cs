using FeeManagerDomain.Common;
using FeeManagerDomain.StudentServices;
using MediatR;

namespace FeeManagerApplication.StudentServices.Commands.UpdateSubscriptionConditionKey;

public class UpdateSubscriptionConditionKeyCommandHandler : IRequestHandler<UpdateSubscriptionConditionKeyCommand>
{
    private readonly IServiceSubscriptionRepository _subscriptionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateSubscriptionConditionKeyCommandHandler(
        IServiceSubscriptionRepository subscriptionRepository,
        IUnitOfWork unitOfWork)
    {
        _subscriptionRepository = subscriptionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(UpdateSubscriptionConditionKeyCommand request, CancellationToken cancellationToken)
    {
        var subscription = await _subscriptionRepository.GetByIdAsync(new ServiceSubscriptionId(request.SubscriptionId))
            ?? throw new InvalidOperationException($"Subscription {request.SubscriptionId} not found.");

        subscription.UpdateConditionKey(request.ConditionKey, request.SubscriptionLabel);

        await _subscriptionRepository.UpdateAsync(subscription);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
