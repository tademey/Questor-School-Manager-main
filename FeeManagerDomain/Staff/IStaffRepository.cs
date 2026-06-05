using FeeManagerDomain.Grades;

namespace FeeManagerDomain.Staff
{
    public interface IStaffRepository
    {
        Task<Staff?> GetByIdAsync(StaffId id);
        Task AddAsync(Staff staff);
        Task UpdateAsync(Staff staff);
        Task DeleteAsync(StaffId id);

        Task<Staff?> GetByStaffNumberAsync(string staffNumber);
        Task<IReadOnlyList<Staff>> GetByTypeAsync(StaffType staffType, bool activeOnly = true);
        Task<IReadOnlyList<Staff>> FindByGradeIdAsync(GradeId gradeId);
        Task<Staff?> GetClassTeacherForGradeAsync(GradeId gradeId);
        Task<int> GetHighestStaffNumberSequenceAsync();
    }
}
