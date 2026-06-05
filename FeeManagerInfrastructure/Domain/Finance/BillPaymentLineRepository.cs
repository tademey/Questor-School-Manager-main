using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Finance;
using FeeManagerInfrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FeeManagerInfrastructure.Domain.Finance
{
    public class BillPaymentLineRepository : IBillPaymentLineRepository
    {
        private readonly FeeManagerDbContext _context;

        public BillPaymentLineRepository(FeeManagerDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<BillPaymentLine?> GetByIdAsync(BillPaymentLineId id)
        {
            return await _context.BillPaymentLines
                .Include(bpl => bpl.Bills)
                    .ThenInclude(b => b.FeeWaivers)
                .Include(bpl => bpl.Payments)
                .Include(bpl => bpl.Refunds)
                .Include(bpl => bpl.CarryForwards)
                .FirstOrDefaultAsync(bpl => bpl.Id == id);
        }

        public async Task<BillPaymentLine?> GetForStudentAccountAndTermAsync(StudentAccountId studentAccountId, AcademicTermId termId)
        {
            return await _context.BillPaymentLines
                .Include(bpl => bpl.Bills)
                    .ThenInclude(b => b.FeeWaivers)
                .Include(bpl => bpl.Payments)
                .Include(bpl => bpl.Refunds)
                .Include(bpl => bpl.CarryForwards)
                .FirstOrDefaultAsync(bpl =>
                    bpl.StudentAccountId == studentAccountId &&
                    bpl.TermId == termId);
        }

        public async Task<IEnumerable<BillPaymentLine>> GetAllForStudentAccountAsync(StudentAccountId studentAccountId)
        {
            return await _context.BillPaymentLines
                .Include(bpl => bpl.Bills)
                    .ThenInclude(b => b.FeeWaivers)
                .Include(bpl => bpl.Payments)
                .Include(bpl => bpl.Refunds)
                .Include(bpl => bpl.CarryForwards)
                .Where(bpl => bpl.StudentAccountId == studentAccountId)
                .OrderByDescending(bpl => bpl.TermId)
                .ToListAsync();
        }

        public async Task<BillPaymentLine?> GetCurrentByStudentAccountAsync(StudentAccountId studentAccountId)
        {
            return await _context.BillPaymentLines
                .Include(bpl => bpl.Bills)
                    .ThenInclude(b => b.FeeWaivers)
                .Include(bpl => bpl.Payments)
                .Include(bpl => bpl.Refunds)
                .Include(bpl => bpl.CarryForwards)
                .FirstOrDefaultAsync(bpl =>
                    bpl.StudentAccountId == studentAccountId &&
                    bpl.IsCurrent);
        }

        public async Task<BillPaymentLine> AddAsync(BillPaymentLine bpl)
        {
            _context.BillPaymentLines.Add(bpl);
            return bpl;
        }

        public async Task<BillPaymentLine> UpdateAsync(BillPaymentLine bpl)
        {
            _context.BillPaymentLines.Update(bpl);
            return bpl;
        }
    }
}
