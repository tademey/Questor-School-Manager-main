using Microsoft.EntityFrameworkCore;
using FeeManagerDomain.StudentServices;
using FeeManagerInfrastructure.Data;

namespace FeeManagerInfrastructure.Domain.Students;

public class StudentServiceRepository : IStudentServiceRepository
{
    private readonly FeeManagerDbContext _context;

    public StudentServiceRepository(FeeManagerDbContext context)
    {
        _context = context;
    }

    public async Task<StudentService?> GetByIdAsync(StudentServiceId id)
    {
        return await _context.StudentServices
            .Include(s => s.BillingRules)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<IReadOnlyList<StudentService>> GetActiveByTenantAsync(int tenantId)
    {
        return await _context.StudentServices
            .Where(s => s.IsActive && s.TenantId == tenantId)
            .Include(s => s.BillingRules)
            .OrderBy(s => s.Category)
            .ThenBy(s => s.Name)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<StudentService>> GetActiveByCategoryAsync(int tenantId, ServiceCategory category)
    {
        return await _context.StudentServices
            .Where(s => s.IsActive && s.TenantId == tenantId && s.Category == category)
            .Include(s => s.BillingRules)
            .OrderBy(s => s.Name)
            .ToListAsync();
    }

    public async Task<StudentService> AddAsync(StudentService service)
    {
        _context.StudentServices.Add(service);
        return service;
    }

    public async Task UpdateAsync(StudentService service)
    {
        _context.StudentServices.Update(service);
    }
}

