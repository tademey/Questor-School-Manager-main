using FeeManagerDomain.Common;
using FeeManagerInfrastructure.Data;

namespace FeeManagerInfrastructure.Data
{
    /// <summary>
    /// Wraps a single FeeManagerDbContext.SaveChangesAsync() call.
    /// Injected into every command handler. Repositories must never call SaveChangesAsync directly.
    /// </summary>
    public class UnitOfWork : IUnitOfWork
    {
        private readonly FeeManagerDbContext _context;

        public UnitOfWork(FeeManagerDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
            => _context.SaveChangesAsync(cancellationToken);
    }
}
