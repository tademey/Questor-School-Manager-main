using FeeManagerDomain.Common;
using FeeManagerDomain.Finance;
using FeeManagerDomain.Students.Events;
using MediatR;

namespace FeeManagerApplication.Students.EventHandlers
{
    /// <summary>
    /// Keeps StudentAccount activation status in sync with the Student.
    /// Fires after Student.Activate() or Student.Deactivate() raises StudentStatusChangedEvent
    /// (post-SaveChanges, via FeeManagerDbContext event dispatch).
    /// The command handler already performs the direct sync; this handler is an additional
    /// safety net ensuring the account is always kept consistent.
    /// </summary>
    public class StudentStatusChangedEventHandler : INotificationHandler<StudentStatusChangedEvent>
    {
        private readonly IStudentAccountRepository _accountRepository;
        private readonly IUnitOfWork _unitOfWork;

        public StudentStatusChangedEventHandler(
            IStudentAccountRepository accountRepository,
            IUnitOfWork unitOfWork)
        {
            _accountRepository = accountRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(StudentStatusChangedEvent notification, CancellationToken cancellationToken)
        {
            var account = await _accountRepository.GetByStudentIdAsync(notification.StudentId);
            if (account == null) return;

            if (notification.IsActive)
                account.Activate("Account activated in sync with student reactivation");
            else
                account.Deactivate($"Account deactivated in sync with student deactivation: {notification.Reason}");

            await _accountRepository.UpdateAsync(account);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
