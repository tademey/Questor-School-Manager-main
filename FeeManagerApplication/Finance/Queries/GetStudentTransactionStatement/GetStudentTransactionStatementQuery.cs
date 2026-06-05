using FeeManagerApplication.Finance.DTOs;
using MediatR;

namespace FeeManagerApplication.Finance.Queries.GetStudentTransactionStatement
{
    public record GetStudentTransactionStatementQuery(
        string StudentNumber,
        Guid? TermId = null,
        bool AllTerms = false
    ) : IRequest<TransactionStatementDTO?>;
}
