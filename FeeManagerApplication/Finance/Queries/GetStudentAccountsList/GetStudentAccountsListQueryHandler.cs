using FeeManagerApplication.Finance.DTOs;
using FeeManagerDomain.Finance;
using MediatR;

namespace FeeManagerApplication.Finance.Queries.GetStudentAccountsList
{
    public class GetStudentAccountsListQueryHandler
        : IRequestHandler<GetStudentAccountsListQuery, IEnumerable<StudentAccountDTO>>
    {
        private readonly IStudentAccountRepository _accountRepository;

        public GetStudentAccountsListQueryHandler(IStudentAccountRepository accountRepository)
            => _accountRepository = accountRepository;

        public async Task<IEnumerable<StudentAccountDTO>> Handle(
            GetStudentAccountsListQuery request,
            CancellationToken cancellationToken)
        {
            IEnumerable<StudentAccount> accounts;

            if (request.GradeId.HasValue)
            {
                accounts = await _accountRepository.GetActiveAccountsByGradeAsync(request.GradeId.Value);
            }
            else if (request.ActiveOnly)
            {
                accounts = await _accountRepository.GetAllActiveAccountsAsync();
            }
            else
            {
                accounts = await _accountRepository.GetAllActiveAccountsAsync();
            }

            return accounts.Select(a => new StudentAccountDTO
            {
                ID = a.Id,
                StudentID = a.StudentId,
                StudentNumber = a.StudentNumber.Value,
                StudentFirstName = a.Student?.Name.FirstName ?? string.Empty,
                StudentLastName = a.Student?.Name.LastName ?? string.Empty,
                Balance = a.Balance.Amount,
                CreatedDate = a.CreatedDate,
                IsActive = a.IsActive,
                GradeID = a.Student?.GradeId,
                GradeName = a.Student?.Grade?.GradeName ?? string.Empty,
                LevelID = a.Student?.Grade?.LevelId.Value,
            });
        }
    }
}
