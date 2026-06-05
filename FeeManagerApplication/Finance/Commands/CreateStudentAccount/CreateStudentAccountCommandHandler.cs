using FeeManagerDomain.Common;
using FeeManagerDomain.Finance;
using FeeManagerDomain.Students;
using MediatR;

namespace FeeManagerApplication.Finance.Commands.CreateStudentAccount
{
    public class CreateStudentAccountCommandHandler : IRequestHandler<CreateStudentAccountCommand, Guid>
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IStudentAccountRepository _accountRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateStudentAccountCommandHandler(
            IStudentRepository studentRepository,
            IStudentAccountRepository accountRepository,
            IUnitOfWork unitOfWork)
        {
            _studentRepository = studentRepository;
            _accountRepository = accountRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> Handle(CreateStudentAccountCommand request, CancellationToken cancellationToken)
        {
            var student = await _studentRepository.GetByIdAsync(request.StudentId)
                ?? throw new InvalidOperationException($"Student with ID {request.StudentId} not found");

            var alreadyExists = await _accountRepository.AccountExistsAsync(student.StudentNumber.Value);
            if (alreadyExists)
                throw new InvalidOperationException(
                    $"A student account already exists for student {student.StudentNumber.Value}");

            var account = StudentAccount.CreateAccount(student);
            await _accountRepository.AddAsync(account);

            
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return account.Id.Value;
        }
    }
}
