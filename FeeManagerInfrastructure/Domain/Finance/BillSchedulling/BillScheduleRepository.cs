using Microsoft.EntityFrameworkCore;
using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Finance.BillSchedulling;
using FeeManagerDomain.Grades;
using FeeManagerInfrastructure.Data;

namespace FeeManagerInfrastructure.Domain.Finance.BillSchedulling
{
    public class BillScheduleRepository : IBillScheduleRepository
    {
        private readonly FeeManagerDbContext _context;
        private readonly FeeManagerInfrastructure.Tenancy.ITenantContext? _tenantContext;

        public BillScheduleRepository(FeeManagerDbContext context, FeeManagerInfrastructure.Tenancy.ITenantContext? tenantContext = null)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _tenantContext = tenantContext;
        }

        public async Task<BillSchedule?> GetByIdAsync(BillScheduleId id)
        {
            return await _context.BillSchedules
                .Include(bs => bs.BillItem)
                .FirstOrDefaultAsync(bs => bs.Id == id);
        }

        public async Task<List<BillSchedule>> GetByGradeAndTermAsync(GradeId gradeId, AcademicTermId academicTermId)
        {
            return await _context.BillSchedules
                .Include(bs => bs.BillItem)
                .Where(bs => bs.GradeId == gradeId && bs.AcademicTermId == academicTermId)
                .OrderBy(bs => bs.BillItem.BillName)
                .ToListAsync();
        }

        public async Task<List<BillSchedule>> GetByBillItemIdAsync(BillItemId billItemId)
        {
            return await _context.BillSchedules
                .Include(bs => bs.BillItem)
                .Where(bs => bs.BillItemId == billItemId)
                .OrderBy(bs => bs.GradeId)
                .ThenBy(bs => bs.AcademicTermId)
                .ToListAsync();
        }

        public async Task<List<BillSchedule>> GetAllAsync()
        {
            return await _context.BillSchedules
                .Include(bs => bs.BillItem)
                .OrderBy(bs => bs.BillItem.BillName)
                .ThenBy(bs => bs.GradeId)
                .ThenBy(bs => bs.AcademicTermId)
                .ToListAsync();
        }

        public async Task<BillSchedule> AddAsync(BillSchedule billSchedule)
        {
            _context.BillSchedules.Add(billSchedule);
            await _context.SaveChangesAsync();
            
            // Load the navigation property
            await _context.Entry(billSchedule)
                .Reference(bs => bs.BillItem)
                .LoadAsync();
            
            return billSchedule;
        }

        public async Task UpdateAsync(BillSchedule billSchedule)
        {
            _context.BillSchedules.Update(billSchedule);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(BillScheduleId id)
        {
            var billSchedule = await _context.BillSchedules.FindAsync(id.Value);
            if (billSchedule != null)
            {
                _context.BillSchedules.Remove(billSchedule);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(GradeId gradeId, AcademicTermId academicTermId, BillItemId billItemId)
        {
            return await _context.BillSchedules
                .AnyAsync(bs => bs.GradeId == gradeId && 
                               bs.AcademicTermId == academicTermId && 
                               bs.BillItemId == billItemId);
        }

        public async Task<AcademicTermId> GetCurrentAcademicTermIdAsync()
        {
            var currentTerm = await _context.AcademicTerms
                .FirstOrDefaultAsync(at => at.CurrentTerm);

            if (currentTerm == null)
            {
                throw new InvalidOperationException("No current academic term found.");
            }

            return currentTerm.Id;
        }

        public async Task<BillItem?> GetBillItemByIdAsync(BillItemId id)
        {
            return await _context.BillItems.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<BillItem?> GetBillItemByCodeAsync(string billCode)
        {
            var query = _context.BillItems.AsQueryable();
            if (_tenantContext?.CurrentTenantId != null)
            {
                var tenantId = _tenantContext.CurrentTenantId.Value;
                query = query.Where(bi => bi.TenantId == tenantId);
            }
            return await query.FirstOrDefaultAsync(bi => bi.BillCode == billCode);
        }

        public async Task<List<BillItem>> GetAllBillItemsAsync()
        {
            var query = _context.BillItems.AsQueryable();
            if (_tenantContext?.CurrentTenantId != null)
            {
                var tenantId = _tenantContext.CurrentTenantId.Value;
                query = query.Where(bi => bi.TenantId == tenantId);
            }
            return await query.OrderBy(bi => bi.BillName).ToListAsync();
        }

        public async Task<BillItem> AddBillItemAsync(BillItem billItem)
        {
            _context.BillItems.Add(billItem);
            await _context.SaveChangesAsync();
            return billItem;
        }

        public async Task UpdateBillItemAsync(BillItem billItem)
        {
            _context.BillItems.Update(billItem);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteBillItemAsync(BillItemId id)
        {
            var billItem = await _context.BillItems.FirstOrDefaultAsync(x => x.Id == id);
            if (billItem != null)
            {
                // Check if there are any BillSchedule records referencing this BillItem
                var hasReferences = await _context.BillSchedules.AnyAsync(bs => bs.BillItemId == id);
                
                if (hasReferences)
                {
                    throw new InvalidOperationException(
                        "Cannot delete this bill item because it is referenced by one or more bill schedules. " +
                        "Please delete or update the related bill schedules first.");
                }
                
                _context.BillItems.Remove(billItem);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> BillItemExistsAsync(BillItemId id)
        {
            var query = _context.BillItems.AsQueryable();
            if (_tenantContext?.CurrentTenantId != null)
            {
                var tenantId = _tenantContext.CurrentTenantId.Value;
                query = query.Where(bi => bi.TenantId == tenantId);
            }
            return await query.AnyAsync(bi => bi.Id == id);
        }

        public async Task<bool> BillItemCodeExistsAsync(string billCode, BillItemId? excludeId = null)
        {
            var query = _context.BillItems.AsQueryable();
            if (_tenantContext?.CurrentTenantId != null)
            {
                var tenantId = _tenantContext.CurrentTenantId.Value;
                query = query.Where(bi => bi.TenantId == tenantId);
            }
            query = query.Where(bi => bi.BillCode == billCode);
            if (excludeId.HasValue)
            {
                query = query.Where(bi => bi.Id != excludeId.Value);
            }
            return await query.AnyAsync();
        }
    }
}
