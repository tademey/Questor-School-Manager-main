using Microsoft.EntityFrameworkCore;
using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Finance;
using FeeManagerDomain.Grades;
using FeeManagerInfrastructure.Data;

namespace FeeManagerInfrastructure.Domain.Finance
{
    public class FinancialTransactionRepository : IFinancialTransactionRepository
    {
        private readonly FeeManagerDbContext _context;

        public FinancialTransactionRepository(FeeManagerDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<FinancialTransaction?> GetByIdAsync(FinancialTransactionId id)
        {
            return await _context.FinancialTransactions
                .FirstOrDefaultAsync(ft => ft.Id == id);
        }

        public async Task<IEnumerable<FinancialTransaction>> GetAllAsync()
        {
            return await _context.FinancialTransactions
                .OrderByDescending(ft => ft.TransactionDate)
                .ToListAsync();
        }

        public async Task<FinancialTransaction> AddAsync(FinancialTransaction transaction)
        {
            _context.FinancialTransactions.Add(transaction);
            return transaction;
        }

        public async Task<IEnumerable<FinancialTransaction>> GetByStudentNumberAsync(string studentNumber)
        {
            return await _context.FinancialTransactions
                .Where(ft => ft.StudentNumber == studentNumber)
                .OrderByDescending(ft => ft.TransactionDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<FinancialTransaction>> GetByStudentAccountAsync(StudentAccountId studentAccountId)
        {
            return await _context.FinancialTransactions
                .Where(ft => ft.StudentAccountId == studentAccountId)
                .OrderByDescending(ft => ft.TransactionDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<FinancialTransaction>> GetByAcademicTermAsync(AcademicTermId academicTermId)
        {
            return await _context.FinancialTransactions
                .Where(ft => ft.AcademicTermId == academicTermId)
                .OrderByDescending(ft => ft.TransactionDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<FinancialTransaction>> GetByGradeAsync(GradeId gradeId)
        {
            return await _context.FinancialTransactions
                .Where(ft => ft.GradeId == gradeId)
                .OrderByDescending(ft => ft.TransactionDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<FinancialTransaction>> GetByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _context.FinancialTransactions
                .Where(ft => ft.TransactionDate >= startDate && ft.TransactionDate <= endDate)
                .OrderByDescending(ft => ft.TransactionDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<FinancialTransaction>> GetByTransactionTypeAsync(TransactionType transactionType)
        {
            return await _context.FinancialTransactions
                .Where(ft => ft.TransactionType == transactionType)
                .OrderByDescending(ft => ft.TransactionDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<FinancialTransaction>> GetByStatusAsync(TransactionStatus status)
        {
            return await _context.FinancialTransactions
                .Where(ft => ft.Status == status)
                .OrderByDescending(ft => ft.TransactionDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<FinancialTransaction>> GetByPaymentModeAsync(PaymentMode paymentMode)
        {
            return await _context.FinancialTransactions
                .Where(ft => ft.PaymentMode == paymentMode)
                .OrderByDescending(ft => ft.TransactionDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<FinancialTransaction>> SearchAsync(
            string? studentNumber = null,
            AcademicTermId? academicTermId = null,
            GradeId? gradeId = null,
            TransactionType? transactionType = null,
            TransactionStatus? status = null,
            DateTime? startDate = null,
            DateTime? endDate = null)
        {
            var query = _context.FinancialTransactions.AsQueryable();

            if (!string.IsNullOrWhiteSpace(studentNumber))
                query = query.Where(ft => ft.StudentNumber.Contains(studentNumber));

            if (academicTermId.HasValue)
                query = query.Where(ft => ft.AcademicTermId == academicTermId.Value);

            if (gradeId.HasValue)
                query = query.Where(ft => ft.GradeId == gradeId.Value);

            if (transactionType.HasValue)
                query = query.Where(ft => ft.TransactionType == transactionType.Value);

            if (status.HasValue)
                query = query.Where(ft => ft.Status == status.Value);

            if (startDate.HasValue)
                query = query.Where(ft => ft.TransactionDate >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(ft => ft.TransactionDate <= endDate.Value);

            return await query.OrderByDescending(ft => ft.TransactionDate).ToListAsync();
        }

        public async Task<decimal> GetTotalPaymentsForStudentAsync(string studentNumber)
        {
            return await _context.FinancialTransactions
                .Where(ft => ft.StudentNumber == studentNumber
                    && ft.TransactionType == TransactionType.PaymentReceived
                    && ft.Status == TransactionStatus.Completed)
                .SumAsync(ft => ft.Amount.Amount);
        }

        public async Task<decimal> GetTotalPaymentsForTermAsync(AcademicTermId academicTermId)
        {
            return await _context.FinancialTransactions
                .Where(ft => ft.AcademicTermId == academicTermId
                    && ft.TransactionType == TransactionType.PaymentReceived
                    && ft.Status == TransactionStatus.Completed)
                .SumAsync(ft => ft.Amount.Amount);
        }

        public async Task<decimal> GetTotalPaymentsForGradeAsync(GradeId gradeId)
        {
            return await _context.FinancialTransactions
                .Where(ft => ft.GradeId == gradeId
                    && ft.TransactionType == TransactionType.PaymentReceived
                    && ft.Status == TransactionStatus.Completed)
                .SumAsync(ft => ft.Amount.Amount);
        }

        public async Task<int> GetTransactionCountForStudentAsync(string studentNumber)
        {
            return await _context.FinancialTransactions
                .CountAsync(ft => ft.StudentNumber == studentNumber);
        }
    }
}
