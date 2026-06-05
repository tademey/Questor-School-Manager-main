using FeeManagerDomain.Common;
using FeeManagerDomain.Common.ValueObjects;
using FeeManagerDomain.Finance;
using FeeManagerDomain.StudentServices;
using FeeManagerDomain.StudentServices.Events;
using MediatR;

namespace FeeManagerApplication.StudentServices.EventHandlers;

public class StudentSubscribedToServiceEventHandler : INotificationHandler<StudentSubscribedToServiceEvent>
{
    private readonly IStudentAccountRepository _accountRepository;
    private readonly IBillPaymentLineRepository _bplRepository;
    private readonly IServiceSubscriptionRepository _subscriptionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public StudentSubscribedToServiceEventHandler(
        IStudentAccountRepository accountRepository,
        IBillPaymentLineRepository bplRepository,
        IServiceSubscriptionRepository subscriptionRepository,
        IUnitOfWork unitOfWork)
    {
        _accountRepository = accountRepository;
        _bplRepository = bplRepository;
        _subscriptionRepository = subscriptionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(StudentSubscribedToServiceEvent notification, CancellationToken cancellationToken)
    {
        var account = await _accountRepository.GetByStudentIdAsync(notification.StudentId);
        if (account == null)
            return; // No account yet — billing will be handled when account is created

        var bpl = await _bplRepository.GetForStudentAccountAndTermAsync(account.Id, notification.AcademicTermId);
        bool isNewBpl = bpl == null;
        if (isNewBpl)
            bpl = BillPaymentLine.CreateBillPaymentLine(notification.TenantId, account.Id, notification.AcademicTermId);

        bpl!.AddBill(notification.TenantId, notification.ServiceName, notification.EffectivePrice,
            notification.AcademicTermId, serviceSubscriptionId: notification.SubscriptionId.Value);

        account.AdjustBalance(Money.Create(notification.EffectivePrice));

        var subscription = await _subscriptionRepository.GetByIdAsync(notification.SubscriptionId);
        if (subscription != null)
            subscription.MarkBilled(notification.ServiceName, notification.EffectivePrice);

        if (isNewBpl)
            await _bplRepository.AddAsync(bpl);
        else
            await _bplRepository.UpdateAsync(bpl);

        await _accountRepository.UpdateAsync(account);

        if (subscription != null)
            await _subscriptionRepository.UpdateAsync(subscription);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
