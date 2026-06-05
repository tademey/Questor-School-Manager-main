using FeeManagerApplication.StudentServices.DTOs;
using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Common;
using FeeManagerDomain.Common.ValueObjects;
using FeeManagerDomain.Finance;
using FeeManagerDomain.StudentServices;
using FeeManagerInfrastructure.Tenancy;
using MediatR;

namespace FeeManagerApplication.StudentServices.Commands.BulkBillSubscriptionsForTerm;

public class BulkBillSubscriptionsForTermCommandHandler : IRequestHandler<BulkBillSubscriptionsForTermCommand, BulkBillingResultDTO>
{
    private readonly IServiceSubscriptionRepository _subscriptionRepository;
    private readonly IStudentServiceRepository _serviceRepository;
    private readonly IStudentAccountRepository _accountRepository;
    private readonly IBillPaymentLineRepository _bplRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITenantContext _tenantContext;

    public BulkBillSubscriptionsForTermCommandHandler(
        IServiceSubscriptionRepository subscriptionRepository,
        IStudentServiceRepository serviceRepository,
        IStudentAccountRepository accountRepository,
        IBillPaymentLineRepository bplRepository,
        IUnitOfWork unitOfWork,
        ITenantContext tenantContext)
    {
        _subscriptionRepository = subscriptionRepository;
        _serviceRepository = serviceRepository;
        _accountRepository = accountRepository;
        _bplRepository = bplRepository;
        _unitOfWork = unitOfWork;
        _tenantContext = tenantContext;
    }

    public async Task<BulkBillingResultDTO> Handle(BulkBillSubscriptionsForTermCommand request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.CurrentTenantId
            ?? throw new InvalidOperationException("No tenant context available.");

        var academicTermId = new AcademicTermId(request.AcademicTermId);
        StudentServiceId? serviceIdFilter = request.StudentServiceId.HasValue
            ? new StudentServiceId(request.StudentServiceId.Value)
            : null;

        var subscriptions = await _subscriptionRepository.GetUnbilledSubscriptionsForTermAsync(academicTermId, tenantId);

        if (serviceIdFilter.HasValue)
            subscriptions = subscriptions.Where(s => s.StudentServiceId == serviceIdFilter.Value).ToList();

        var errors = new List<string>();
        int totalBilled = 0;

        foreach (var subscription in subscriptions)
        {
            try
            {
                var service = await _serviceRepository.GetByIdAsync(subscription.StudentServiceId);
                if (service == null)
                {
                    errors.Add($"Service not found for subscription {subscription.Id.Value}.");
                    continue;
                }

                var effectivePrice = subscription.GetEffectivePrice(service.BasePrice, service.BillingRules);

                var account = await _accountRepository.GetByStudentIdAsync(subscription.StudentId);
                if (account == null)
                {
                    errors.Add($"Account not found for student {subscription.StudentId.Value} (subscription {subscription.Id.Value}).");
                    continue;
                }

                var bpl = await _bplRepository.GetForStudentAccountAndTermAsync(account.Id, subscription.AcademicTermId);
                bool isNewBpl = bpl == null;
                if (isNewBpl)
                    bpl = BillPaymentLine.CreateBillPaymentLine(account.TenantId, account.Id, subscription.AcademicTermId);

                bpl!.AddBill(account.TenantId, service.Name, effectivePrice, subscription.AcademicTermId,
                    serviceSubscriptionId: subscription.Id.Value);

                account.AdjustBalance(Money.Create(effectivePrice));
                subscription.MarkBilled(service.Name, effectivePrice);

                if (isNewBpl)
                    await _bplRepository.AddAsync(bpl);
                else
                    await _bplRepository.UpdateAsync(bpl);

                await _accountRepository.UpdateAsync(account);
                await _subscriptionRepository.UpdateAsync(subscription);

                totalBilled++;
            }
            catch (Exception ex)
            {
                errors.Add($"Failed to bill subscription {subscription.Id.Value}: {ex.Message}");
            }
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new BulkBillingResultDTO(
            TotalProcessed: subscriptions.Count,
            TotalBilled: totalBilled,
            TotalFailed: errors.Count,
            Errors: errors.AsReadOnly());
    }
}
