using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Common;
using FeeManagerDomain.Finance;
using FeeManagerDomain.Finance.Events;
using FeeManagerInfrastructure.Tenancy;
using MediatR;
using Microsoft.Extensions.Logging;

namespace FeeManagerApplication.Finance.EventHandlers
{
    public class StudentAccountCreatedEventHandler : INotificationHandler<StudentAccountCreatedEvent>
    {
        private readonly IBillPaymentLineRepository _billPaymentLineRepository;
        private readonly IAcademicPeriodRepository _academicPeriodRepository;
        private readonly ITenantContext _tenantContext;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<StudentAccountCreatedEventHandler> _logger;

        public StudentAccountCreatedEventHandler(
            IBillPaymentLineRepository billPaymentLineRepository,
            IAcademicPeriodRepository academicPeriodRepository,
            ITenantContext tenantContext,
            IUnitOfWork unitOfWork,
            ILogger<StudentAccountCreatedEventHandler> logger)
        {
            _billPaymentLineRepository = billPaymentLineRepository;
            _academicPeriodRepository = academicPeriodRepository;
            _tenantContext = tenantContext;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task Handle(StudentAccountCreatedEvent notification, CancellationToken cancellationToken)
        {
            ArgumentNullException.ThrowIfNull(notification);

            _logger.LogInformation(
                "Handling StudentAccountCreatedEvent for AccountId: {AccountId}, StudentNumber: {StudentNumber}",
                notification.AccountId,
                notification.StudentNumber);

            var currentTerm = await _academicPeriodRepository.GetCurrentTermAsync();
            if (currentTerm == null)
            {
                _logger.LogWarning(
                    "No active academic term found. Skipping BillPaymentLine creation for AccountId: {AccountId}.",
                    notification.AccountId);
                return;
            }

            var tenantId = _tenantContext.CurrentTenantId
                ?? throw new InvalidOperationException("No tenant context available");

            var billPaymentLine = BillPaymentLine.CreateBillPaymentLine(
                tenantId, notification.AccountId, currentTerm.Id);

            await _billPaymentLineRepository.AddAsync(billPaymentLine);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "BillPaymentLine created for AccountId: {AccountId}, TermId: {TermId}",
                notification.AccountId,
                currentTerm.Id);
        }
    }
}
