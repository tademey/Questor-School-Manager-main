using FeeManagerInfrastructure.Data;
using FeeManagerDomain.Tenancy;
using Microsoft.EntityFrameworkCore;

// Connection string
var connectionString = "Host=localhost;Database=feemanagerdb;Username=feemanager;Password=feemanager123";

// Create DbContext directly
var options = new DbContextOptionsBuilder<FeeManagerDbContext>()
    .UseNpgsql(connectionString)
    .Options;

using var context = new FeeManagerDbContext(options, null!); // Pass null for tenant context during seeding

try 
{
    // Check if default tenant exists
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
        Console.WriteLine($"Default tenant already exists with ID: {defaultTenant.Id}, Name: {defaultTenant.Name}");
    }

    Console.WriteLine("Tenant seeding completed successfully!");
}
catch (Exception ex)
{
    Console.WriteLine($"Error during seeding: {ex.Message}");
    Console.WriteLine($"Stack trace: {ex.StackTrace}");
}
