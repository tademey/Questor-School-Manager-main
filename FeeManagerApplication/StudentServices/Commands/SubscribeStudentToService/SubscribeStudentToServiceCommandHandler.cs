using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Common;
using FeeManagerDomain.StudentServices;
using FeeManagerDomain.Students;
using MediatR;

namespace FeeManagerApplication.StudentServices.Commands.SubscribeStudentToService;

public class SubscribeStudentToServiceCommandHandler : IRequestHandler<SubscribeStudentToServiceCommand, Guid>
{
    private readonly IStudentRepository _studentRepository;
    private readonly IStudentServiceRepository _serviceRepository;
    private readonly IServiceSubscriptionRepository _subscriptionRepository;
    private readonly IAcademicPeriodRepository _academicPeriodRepository;
    private readonly IUnitOfWork _unitOfWork;

    public SubscribeStudentToServiceCommandHandler(
        IStudentRepository studentRepository,
        IStudentServiceRepository serviceRepository,
        IServiceSubscriptionRepository subscriptionRepository,
        IAcademicPeriodRepository academicPeriodRepository,
        IUnitOfWork unitOfWork)
    {
        _studentRepository = studentRepository;
        _serviceRepository = serviceRepository;
        _subscriptionRepository = subscriptionRepository;
        _academicPeriodRepository = academicPeriodRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(SubscribeStudentToServiceCommand request, CancellationToken cancellationToken)
    {
        var studentId = new StudentId(request.StudentId);
        var studentServiceId = new StudentServiceId(request.StudentServiceId);

        var currentTerm = await _academicPeriodRepository.GetCurrentTermAsync()
            ?? throw new InvalidOperationException("No active academic term found. Cannot create a subscription without an active term.");
        var academicTermId = currentTerm.Id;

        var student = await _studentRepository.GetByIdAsync(studentId)
            ?? throw new InvalidOperationException($"Student {request.StudentId} not found.");

        var service = await _serviceRepository.GetByIdAsync(studentServiceId)
            ?? throw new InvalidOperationException($"Student service {request.StudentServiceId} not found.");

        if (!service.IsActive)
            throw new InvalidOperationException($"Service '{service.Name}' is not active.");

        var alreadySubscribed = await _subscriptionRepository.HasActiveSubscriptionAsync(
            studentId, studentServiceId, academicTermId);

        if (alreadySubscribed)
            throw new InvalidOperationException(
                $"Student already has an active subscription to service '{service.Name}' for the specified term.");

        decimal effectivePrice;
        if (request.CustomPrice.HasValue)
        {
            effectivePrice = request.CustomPrice.Value;
        }
        else
        {
            var matchingRule = service.BillingRules
                .Where(r => r.IsActive && r.AppliesTo(request.ConditionKey))
                .OrderBy(r => r.Priority)
                .FirstOrDefault();

            effectivePrice = matchingRule != null
                ? matchingRule.CalculatePrice(service.BasePrice)
                : service.BasePrice;
        }

        var subscription = ServiceSubscription.Create(
            student.TenantId, studentId, studentServiceId, academicTermId,
            request.StartDate, request.SubscribedBy, service.Name, service.Category,
            effectivePrice, request.ConditionKey, request.SubscriptionLabel, request.CustomPrice);

        await _subscriptionRepository.AddAsync(subscription);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return subscription.Id;
    }
}
