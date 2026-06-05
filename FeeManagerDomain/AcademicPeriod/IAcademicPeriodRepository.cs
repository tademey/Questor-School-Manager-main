using FeeManagerDomain.AcademicPeriod;
using System.Threading.Tasks;

namespace FeeManagerDomain.AcademicPeriod
{
    public interface IAcademicPeriodRepository
    {
        Task<AcademicYear?> GetCurrentYearAsync();
        Task<AcademicTerm?> GetCurrentTermAsync();
        Task<int> GetNextTermNumberAsync();
        Task<int> GetMaxTermNumberForCurrentYearAsync();
        Task AddYearAsync(AcademicYear year);
        Task AddTermAsync(AcademicTerm term);
        Task UpdateYearAsync(AcademicYear year);
        Task UpdateTermAsync(AcademicTerm term);
        Task<IEnumerable<AcademicYear>> GetAllYearsAsync();
        Task<IEnumerable<AcademicTerm>> GetAllTermsAsync();
        Task<AcademicYear?> GetYearByIdAsync(AcademicYearId id);
        Task<AcademicTerm?> GetTermByIdAsync(AcademicTermId id);
        Task<IEnumerable<AcademicTerm>> GetTermsByYearIdAsync(AcademicYearId yearId);
    }
}
