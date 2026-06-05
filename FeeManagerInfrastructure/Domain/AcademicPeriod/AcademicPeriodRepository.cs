using FeeManagerDomain.AcademicPeriod;
using FeeManagerInfrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FeeManagerInfrastructure.Domain.AcademicPeriod
{
    public class AcademicPeriodRepository : IAcademicPeriodRepository
    {
        private readonly FeeManagerDbContext _context;

        public AcademicPeriodRepository(FeeManagerDbContext context)
        {
            _context = context;
        }

        public Task AddTermAsync(AcademicTerm term)
        {
            _context.AcademicTerms.Add(term);
            return Task.CompletedTask;
        }

        public Task AddYearAsync(AcademicYear year)
        {
            _context.AcademicYears.Add(year);
            return Task.CompletedTask;
        }

        public async Task<AcademicYear?> GetCurrentYearAsync()
        {
            return await _context.AcademicYears
                                 .Include(y => y.Terms)
                                 .FirstOrDefaultAsync(y => y.CurrentYear);
        }

        public async Task<AcademicTerm?> GetCurrentTermAsync()
        {
            return await _context.AcademicTerms
                                 .FirstOrDefaultAsync(t => t.CurrentTerm);
        }

        public async Task<int> GetNextTermNumberAsync()
        {
            var currentYear = await GetCurrentYearAsync();
            if (currentYear?.Terms == null || !currentYear.Terms.Any()) 
                return 1;
            
            var maxTerm = await _context.AcademicTerms
                                      .Where(t => t.AcademicYearId == currentYear.Id)
                                      .MaxAsync(t => (int?)t.TermNumber) ?? 0;
            return maxTerm + 1;
        }

        public async Task<int> GetMaxTermNumberForCurrentYearAsync()
        {
            var currentYear = await GetCurrentYearAsync();
            if (currentYear?.Terms == null || !currentYear.Terms.Any()) 
                return 0;
            
            var maxTerm = await _context.AcademicTerms
                                      .Where(t => t.AcademicYearId == currentYear.Id)
                                      .MaxAsync(t => (int?)t.TermNumber) ?? 0;
            return maxTerm;
        }

        public Task UpdateTermAsync(AcademicTerm term)
        {
            _context.AcademicTerms.Update(term);
            return Task.CompletedTask;
        }

        public Task UpdateYearAsync(AcademicYear year)
        {
            _context.AcademicYears.Update(year);
            return Task.CompletedTask;
        }

        public async Task<IEnumerable<AcademicYear>> GetAllYearsAsync()
        {
            return await _context.AcademicYears
                                .Include(y => y.Terms)
                                .OrderByDescending(y => y.YearName)
                                .ToListAsync();
        }

        public async Task<IEnumerable<AcademicTerm>> GetAllTermsAsync()
        {
            return await _context.AcademicTerms
                                .Include(t => t.AcademicYear)
                                .OrderByDescending(t => t.AcademicYear!.YearName)
                                .ThenBy(t => t.TermNumber)
                                .ToListAsync();
        }

        public async Task<AcademicTerm?> GetTermByIdAsync(AcademicTermId id)
        {
            return await _context.AcademicTerms
                                .Include(t => t.AcademicYear)
                                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<AcademicYear?> GetYearByIdAsync(AcademicYearId id)
        {
            return await _context.AcademicYears
                                .Include(y => y.Terms)
                                .FirstOrDefaultAsync(y => y.Id == id);
        }

        public async Task<IEnumerable<AcademicTerm>> GetTermsByYearIdAsync(AcademicYearId yearId)
        {
            return await _context.AcademicTerms
                                .Include(t => t.AcademicYear)
                                .Where(t => t.AcademicYearId == yearId)
                                .OrderBy(t => t.StartDate)
                                .ToListAsync();
        }

    }
}
