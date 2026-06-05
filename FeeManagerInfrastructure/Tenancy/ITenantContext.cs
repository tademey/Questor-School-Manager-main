namespace FeeManagerInfrastructure.Tenancy
{
    /// <summary>
    /// Interface for managing tenant context throughout the application
    /// </summary>
    public interface ITenantContext
    {
        /// <summary>
        /// Gets the current tenant ID for the request
        /// </summary>
        int? CurrentTenantId { get; }

        /// <summary>
        /// Gets the current tenant name for the request
        /// </summary>
        string? CurrentTenantName { get; }

        /// <summary>
        /// Gets the current tenant database name
        /// </summary>
        string? CurrentTenantDatabaseName { get; }

        /// <summary>
        /// Sets the tenant context for the current request
        /// </summary>
        void SetTenant(int tenantId, string tenantName, string? databaseName = null);

        /// <summary>
        /// Clears the tenant context
        /// </summary>
        void ClearTenant();

        /// <summary>
        /// Checks if a tenant context is currently set
        /// </summary>
        bool HasTenant { get; }

        /// <summary>
        /// Checks if the current context is from SuperAdmin impersonation
        /// </summary>
        bool IsImpersonating { get; }

        /// <summary>
        /// Indicates whether the current user has super admin access (bypasses tenant filtering)
        /// </summary>
        bool IsSuperAdmin { get; }

        /// <summary>
        /// Sets tenant context with impersonation flag for SuperAdmin users
        /// </summary>
        void SetTenantImpersonation(int tenantId, string tenantName, string? databaseName = null);

        /// <summary>
        /// Sets super admin mode (bypasses tenant filtering)
        /// </summary>
        void SetSuperAdminMode();
    }
}
