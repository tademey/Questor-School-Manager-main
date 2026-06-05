using FeeManagerDomain.Common.ValueObjects;
using FeeManagerDomain.Finance.BillSchedulling;
using FeeManagerDomain.StudentServices;
using FeeManagerDomain.Students;

namespace FeeManagerDomain.Finance.Services
{
    /// <summary>
    /// Deprecated domain service. Replaced by AssignScheduledBillsCommand and AssignCustomBillCommand (MediatR).
    /// Kept as stub so existing callers compile during Phase 2->3 transition.
    /// </summary>
    [Obsolete("Use AssignScheduledBillsCommand / AssignCustomBillCommand via IMediator. Removed in Phase 3.")]
    public class BillAssignmentService : IBillAssignmentService
    {
        public BillAssignmentService(IStudentAccountRepository accountRepository,
            IBillScheduleRepository billScheduleRepository,
            IServiceSubscriptionRepository subscriptionRepository) { }

        public Task<BillAssignmentResult> AssignBillsToStudentAsync(string studentNumber, int academicTermId)
            => throw new NotSupportedException("Use AssignScheduledBillsCommand via IMediator.");

        public Task<BillAssignmentResult> AssignBillsToStudentAsync(string studentNumber, int academicTermId, bool updateExisting, bool forceUpdate)
            => throw new NotSupportedException("Use AssignScheduledBillsCommand via IMediator.");

        public Task<BulkBillAssignmentResult> AssignScheduledBillsToGradeAsync(int gradeId, int academicTermId)
            => throw new NotSupportedException("Use AssignScheduledBillsCommand via IMediator.");

        public Task<BulkBillAssignmentResult> AssignScheduledBillsToGradeAsync(int gradeId, int academicTermId, bool updateExisting, bool forceUpdate)
            => throw new NotSupportedException("Use AssignScheduledBillsCommand via IMediator.");

        public Task<BulkBillAssignmentResult> AssignBillsToTermAsync(int academicTermId)
            => throw new NotSupportedException("Use AssignScheduledBillsCommand via IMediator.");

        public Task<BillAssignmentResult> AssignCustomBillAsync(string studentNumber, string description, Money amount, int academicTermId, DateTime? dueDate = null)
            => throw new NotSupportedException("Use AssignCustomBillCommand via IMediator.");

        public Task<BillAssignmentResult> AssignSubscribedServiceBillsToStudentAsync(string studentNumber, int academicTermId, DateTime? billingDate = null)
            => throw new NotSupportedException("Use AssignSubscribedServiceBillsCommand via IMediator.");

        public Task<BillAssignmentValidationResult> ValidateBillAssignmentAsync(string studentNumber, int academicTermId)
            => throw new NotSupportedException("Use AssignScheduledBillsCommand via IMediator.");

        public Task UpdateBillAmountAsync(string studentNumber, int academicTermId, string billDescription, Money newAmount)
            => throw new NotSupportedException("Use UpdateBillCommand via IMediator.");
    }
}

