using System.Collections.Generic;
using System.Threading.Tasks;
using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Grades;

namespace FeeManagerDomain.Finance
{
    public interface IFinancialTransactionRepository
    {
        // Basic operations (append-only — no Update/Delete on ledger entries)
        Task<FinancialTransaction?> GetByIdAsync(FinancialTransactionId id);
        Task<IEnumerable<FinancialTransaction>> GetAllAsync();
        Task<FinancialTransaction> AddAsync(FinancialTransaction transaction);

        // Query operations
        Task<IEnumerable<FinancialTransaction>> GetByStudentNumberAsync(string studentNumber);
        Task<IEnumerable<FinancialTransaction>> GetByStudentAccountAsync(StudentAccountId studentAccountId);
        Task<IEnumerable<FinancialTransaction>> GetByAcademicTermAsync(AcademicTermId academicTermId);
        Task<IEnumerable<FinancialTransaction>> GetByGradeAsync(GradeId gradeId);
        Task<IEnumerable<FinancialTransaction>> GetByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<IEnumerable<FinancialTransaction>> GetByTransactionTypeAsync(TransactionType transactionType);
        Task<IEnumerable<FinancialTransaction>> GetByStatusAsync(TransactionStatus status);
        Task<IEnumerable<FinancialTransaction>> GetByPaymentModeAsync(PaymentMode paymentMode);

        // Advanced queries
        Task<IEnumerable<FinancialTransaction>> SearchAsync(
            string? studentNumber = null,
            AcademicTermId? academicTermId = null,
            GradeId? gradeId = null,
            TransactionType? transactionType = null,
            TransactionStatus? status = null,
            DateTime? startDate = null,
            DateTime? endDate = null);

        // Statistics and reporting
        Task<decimal> GetTotalPaymentsForStudentAsync(string studentNumber);
        Task<decimal> GetTotalPaymentsForTermAsync(AcademicTermId academicTermId);
        Task<decimal> GetTotalPaymentsForGradeAsync(GradeId gradeId);
        Task<int> GetTransactionCountForStudentAsync(string studentNumber);
    }
}
