using FeeManagerInfrastructure.Data;
using FeeManagerDomain.Tenancy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using FeeManagerInfrastructure.Tenancy;
using FeeManagerWeb.Services;

namespace FeeManagerWeb
{
    public static class DatabaseSeeder
    {
        public static async Task SeedDefaultDataAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<FeeManagerDbContext>();
            var roleSeeder = scope.ServiceProvider.GetRequiredService<RoleSeeder>();
            
            // Apply pending migrations and create the database if needed.
            await context.Database.MigrateAsync();
            
            // Seed roles first
            await roleSeeder.SeedRolesAsync();

            // Check if default tenant exists and create it FIRST
            var defaultTenant = await context.Tenants.FirstOrDefaultAsync();
            if (defaultTenant == null)
            {
                // Create default tenant
                var tenant = Tenant.Create(
                    "Default School",
                    "FeeManagerDb", 
                    "admin@defaultschool.com",
                    TenantSubscription.Basic
                );
                
                // Set optional properties
                tenant.UpdateSettings(timeZone: "UTC", currency: "GHS");
                
                context.Tenants.Add(tenant);
                await context.SaveChangesAsync();
                
                Console.WriteLine($"Created default tenant with ID: {tenant.Id}");
            }
            else
            {
                Console.WriteLine($"Default tenant already exists with ID: {defaultTenant.Id}");
            }

            // THEN seed SuperAdmin user (after tenant exists)
            await roleSeeder.SeedSuperAdminUserAsync();
        }
    }
}
