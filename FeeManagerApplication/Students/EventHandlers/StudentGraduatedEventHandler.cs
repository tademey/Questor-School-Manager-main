using FeeManagerDomain.Common;
using FeeManagerDomain.Finance;
using FeeManagerDomain.Students.Events;
using MediatR;

namespace FeeManagerApplication.Students.EventHandlers
{
    /// <summary>
    /// Deactivates the StudentAccount when a student graduates.
    /// Graduation raises StudentGraduatedEvent (separate from StudentStatusChangedEvent),
    /// so it requires its own handler.
    /// </summary>
    public class StudentGraduatedEventHandler : INotificationHandler<StudentGraduatedEvent>
    {
        private readonly IStudentAccountRepository _accountRepository;
        private readonly IUnitOfWork _unitOfWork;

        public StudentGraduatedEventHandler(
            IStudentAccountRepository accountRepository,
            IUnitOfWork unitOfWork)
        {
            _accountRepository = accountRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(StudentGraduatedEvent notification, CancellationToken cancellationToken)
        {
            var account = await _accountRepository.GetByStudentIdAsync(notification.StudentId);
            if (account == null) return;

            account.Deactivate($"Account deactivated: student graduated from {notification.CompletedGradeName}");

            await _accountRepository.UpdateAsync(account);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
