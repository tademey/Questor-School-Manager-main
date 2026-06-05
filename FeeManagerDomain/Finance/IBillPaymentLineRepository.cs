using FeeManagerDomain.AcademicPeriod;

namespace FeeManagerDomain.Finance
{
    public interface IBillPaymentLineRepository
    {
        Task<BillPaymentLine?> GetByIdAsync(BillPaymentLineId id);

        /// <summary>
        /// Gets the BillPaymentLine for a specific student account in a specific term.
        /// Returns null if none exists yet.
        /// </summary>
        Task<BillPaymentLine?> GetForStudentAccountAndTermAsync(StudentAccountId studentAccountId, AcademicTermId termId);

        /// <summary>
        /// Gets all BillPaymentLines for a student account across all terms, ordered by term descending.
        /// </summary>
        Task<IEnumerable<BillPaymentLine>> GetAllForStudentAccountAsync(StudentAccountId studentAccountId);

        /// <summary>
        /// Gets the current (IsCurrent == true) BillPaymentLine for a student account, regardless of term.
        /// Returns null if none exists.
        /// </summary>
        Task<BillPaymentLine?> GetCurrentByStudentAccountAsync(StudentAccountId studentAccountId);

        Task<BillPaymentLine> AddAsync(BillPaymentLine bpl);
        Task<BillPaymentLine> UpdateAsync(BillPaymentLine bpl);
    }
}
