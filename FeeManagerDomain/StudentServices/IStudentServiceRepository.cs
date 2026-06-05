namespace FeeManagerDomain.StudentServices;

public interface IStudentServiceRepository
{
    Task<StudentService?> GetByIdAsync(StudentServiceId id);
    Task<IReadOnlyList<StudentService>> GetActiveByTenantAsync(int tenantId);
    Task<IReadOnlyList<StudentService>> GetActiveByCategoryAsync(int tenantId, ServiceCategory category);
    Task<StudentService> AddAsync(StudentService service);
    Task UpdateAsync(StudentService service);
}
