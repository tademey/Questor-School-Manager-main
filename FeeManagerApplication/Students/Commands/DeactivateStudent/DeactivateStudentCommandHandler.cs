using FeeManagerDomain.Common;
using FeeManagerDomain.Finance;
using FeeManagerDomain.Students;
using MediatR;

namespace FeeManagerApplication.Students.Commands.DeactivateStudent
{
    public class DeactivateStudentCommandHandler : IRequestHandler<DeactivateStudentCommand, bool>
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IStudentAccountRepository _accountRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeactivateStudentCommandHandler(
            IStudentRepository studentRepository,
            IStudentAccountRepository accountRepository,
            IUnitOfWork unitOfWork)
        {
            _studentRepository = studentRepository;
            _accountRepository = accountRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(DeactivateStudentCommand request, CancellationToken cancellationToken)
        {
            var student = await _studentRepository.GetByIdAsync(request.StudentId)
                ?? throw new InvalidOperationException($"Student with ID {request.StudentId} not found");

            student.Deactivate(request.Reason, request.Notes);
            await _studentRepository.UpdateAsync(student);

            var account = await _accountRepository.GetByStudentIdAsync(request.StudentId);
            if (account != null)
            {
                account.Deactivate($"Account deactivated due to student deactivation: {request.Reason}");
                await _accountRepository.UpdateAsync(account);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
