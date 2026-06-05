namespace FeeManagerDomain.Common
{
    /// <summary>
    /// Wraps a single DbContext.SaveChangesAsync() call.
    /// Every command handler calls this exactly once at the end — never call
    /// SaveChangesAsync() directly on the DbContext or inside repositories.
    /// </summary>
    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
