using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Grades;

namespace FeeManagerDomain.Finance.BillSchedulling
{
    public interface IBillScheduleRepository
    {
        // BillSchedule methods
        Task<BillSchedule?> GetByIdAsync(BillScheduleId id);
        Task<List<BillSchedule>> GetByGradeAndTermAsync(GradeId gradeId, AcademicTermId academicTermId);
        Task<List<BillSchedule>> GetByBillItemIdAsync(BillItemId billItemId);
        Task<List<BillSchedule>> GetAllAsync();
        Task<BillSchedule> AddAsync(BillSchedule billSchedule);
        Task UpdateAsync(BillSchedule billSchedule);
        Task DeleteAsync(BillScheduleId id);
        Task<bool> ExistsAsync(GradeId gradeId, AcademicTermId academicTermId, BillItemId billItemId);
        Task<AcademicTermId> GetCurrentAcademicTermIdAsync();

        // BillItem methods
        Task<BillItem?> GetBillItemByIdAsync(BillItemId id);
        Task<BillItem?> GetBillItemByCodeAsync(string billCode);
        Task<List<BillItem>> GetAllBillItemsAsync();
        Task<BillItem> AddBillItemAsync(BillItem billItem);
        Task UpdateBillItemAsync(BillItem billItem);
        Task DeleteBillItemAsync(BillItemId id);
        Task<bool> BillItemExistsAsync(BillItemId id);
        Task<bool> BillItemCodeExistsAsync(string billCode, BillItemId? excludeId = null);
    }
}