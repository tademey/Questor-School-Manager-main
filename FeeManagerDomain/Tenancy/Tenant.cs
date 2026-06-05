using System;
using System.ComponentModel.DataAnnotations;

namespace FeeManagerDomain.Tenancy
{
    /// <summary>
    /// Represents a tenant in the multi-tenant system.
    /// Each tenant represents a separate school or organization using the fee management system.
    /// </summary>
    public class Tenant
    {
        public int Id { get; private set; }
        
        [Required]
        [MaxLength(100)]
        public string Name { get; private set; } = string.Empty;
        
        [Required]
        [MaxLength(50)]
        public string DatabaseName { get; private set; } = string.Empty;
        
        [Required]
        [MaxLength(255)]
        public string ContactEmail { get; private set; } = string.Empty;
        
        public bool IsActive { get; private set; }
        public DateTime CreatedDate { get; private set; }
        public DateTime? LastModifiedDate { get; private set; }
        public TenantSubscription SubscriptionType { get; private set; }
        
        // Additional tenant settings
        public string? TimeZone { get; private set; }
        public string? Currency { get; private set; }
        public string? LogoUrl { get; private set; }
        public string? ThemeSettings { get; private set; }

        // Report branding — binary assets used when generating PDF report cards
        /// <summary>School logo image stored as binary (PNG/JPG). Used in PDF report headers.</summary>
        public byte[]? LogoImageData { get; private set; }
        /// <summary>MIME type of the logo image (e.g. "image/png").</summary>
        [MaxLength(50)]
        public string? LogoImageMimeType { get; private set; }
        /// <summary>Principal's signature image stored as binary. Printed on terminal report cards.</summary>
        public byte[]? PrincipalSignatureImageData { get; private set; }
        /// <summary>MIME type of the signature image (e.g. "image/png").</summary>
        [MaxLength(50)]
        public string? PrincipalSignatureImageMimeType { get; private set; }

        // School Information for printing and branding
        [MaxLength(200)]
        public string? SchoolName { get; private set; }
        
        [MaxLength(500)]
        public string? Address { get; private set; }
        
        [MaxLength(100)]
        public string? City { get; private set; }
        
        [MaxLength(100)]
        public string? State { get; private set; }
        
        [MaxLength(20)]
        public string? PostalCode { get; private set; }
        
        [MaxLength(100)]
        public string? Country { get; private set; }
        
        [MaxLength(20)]
        public string? Phone { get; private set; }
        
        [MaxLength(20)]
        public string? Fax { get; private set; }
        
        [MaxLength(255)]
        public string? Email { get; private set; }
        
        [MaxLength(255)]
        public string? Website { get; private set; }
        
        [MaxLength(100)]
        public string? PrincipalName { get; private set; }
        
        [MaxLength(255)]
        public string? PrincipalEmail { get; private set; }
        
        [MaxLength(20)]
        public string? PrincipalPhone { get; private set; }
        
        [MaxLength(50)]
        public string? RegistrationNumber { get; private set; }
        
        [MaxLength(50)]
        public string? TaxNumber { get; private set; }
        
        [MaxLength(1000)]
        public string? Motto { get; private set; }
        
        [MaxLength(2000)]
        public string? Description { get; private set; }

        // Private constructor for EF Core
        private Tenant() 
        {
            IsActive = true;
            CreatedDate = DateTime.UtcNow;
            SubscriptionType = TenantSubscription.Basic;
            Currency = "GHS";
            TimeZone = "UTC";
        }

        // Factory method for creating new tenants
        public static Tenant Create(string name, string databaseName, string contactEmail, 
            TenantSubscription subscriptionType = TenantSubscription.Basic)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Tenant name is required", nameof(name));

            if (string.IsNullOrWhiteSpace(databaseName))
                throw new ArgumentException("Database name is required", nameof(databaseName));

            if (string.IsNullOrWhiteSpace(contactEmail))
                throw new ArgumentException("Contact email is required", nameof(contactEmail));

            // Validate database name format (alphanumeric and underscores only)
            if (!System.Text.RegularExpressions.Regex.IsMatch(databaseName, @"^[a-zA-Z0-9_]+$"))
                throw new ArgumentException("Database name can only contain letters, numbers, and underscores", nameof(databaseName));

            // Validate email format
            if (!IsValidEmail(contactEmail))
                throw new ArgumentException("Invalid email format", nameof(contactEmail));

            var tenant = new Tenant
            {
                Name = name.Trim(),
                DatabaseName = databaseName.ToLowerInvariant().Trim(),
                ContactEmail = contactEmail.ToLowerInvariant().Trim(),
                SubscriptionType = subscriptionType,
                IsActive = true,
                CreatedDate = DateTime.UtcNow
            };

            return tenant;
        }

        // Business methods
        public void UpdateDetails(string name, string contactEmail)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Tenant name is required", nameof(name));

            if (string.IsNullOrWhiteSpace(contactEmail))
                throw new ArgumentException("Contact email is required", nameof(contactEmail));

            if (!IsValidEmail(contactEmail))
                throw new ArgumentException("Invalid email format", nameof(contactEmail));

            Name = name.Trim();
            ContactEmail = contactEmail.ToLowerInvariant().Trim();
            LastModifiedDate = DateTime.UtcNow;
        }

        public void UpdateSubscription(TenantSubscription newSubscriptionType)
        {
            SubscriptionType = newSubscriptionType;
            LastModifiedDate = DateTime.UtcNow;
        }

        public void UpdateSettings(string? timeZone = null, string? currency = null, 
            string? logoUrl = null, string? themeSettings = null)
        {
            if (!string.IsNullOrWhiteSpace(timeZone))
                TimeZone = timeZone;

            if (!string.IsNullOrWhiteSpace(currency))
                Currency = currency;

            if (!string.IsNullOrWhiteSpace(logoUrl))
                LogoUrl = logoUrl;

            if (!string.IsNullOrWhiteSpace(themeSettings))
                ThemeSettings = themeSettings;

            LastModifiedDate = DateTime.UtcNow;
        }

        public void UpdateSchoolInformation(string? schoolName = null, string? address = null, 
            string? city = null, string? state = null, string? postalCode = null, 
            string? country = null, string? phone = null, string? fax = null, 
            string? email = null, string? website = null, string? principalName = null, 
            string? principalEmail = null, string? principalPhone = null, 
            string? registrationNumber = null, string? taxNumber = null, 
            string? motto = null, string? description = null)
        {
            SchoolName = schoolName;
            Address = address;
            City = city;
            State = state;
            PostalCode = postalCode;
            Country = country;
            Phone = phone;
            Fax = fax;
            Email = email;
            Website = website;
            PrincipalName = principalName;
            PrincipalEmail = principalEmail;
            PrincipalPhone = principalPhone;
            RegistrationNumber = registrationNumber;
            TaxNumber = taxNumber;
            Motto = motto;
            Description = description;
            LastModifiedDate = DateTime.UtcNow;
        }

        /// <summary>
        /// Updates the binary image assets used for PDF report card branding.
        /// Pass null to a parameter to leave the existing value unchanged.
        /// </summary>
        public void UpdateReportBranding(
            byte[]? logoImageData = null,
            string? logoImageMimeType = null,
            byte[]? principalSignatureImageData = null,
            string? principalSignatureImageMimeType = null)
        {
            if (logoImageData is not null)
            {
                LogoImageData = logoImageData;
                LogoImageMimeType = logoImageMimeType?.Trim();
            }

            if (principalSignatureImageData is not null)
            {
                PrincipalSignatureImageData = principalSignatureImageData;
                PrincipalSignatureImageMimeType = principalSignatureImageMimeType?.Trim();
            }

            LastModifiedDate = DateTime.UtcNow;
        }

        public void Activate()
        {
            IsActive = true;
            LastModifiedDate = DateTime.UtcNow;
        }

        public void Deactivate()
        {
            IsActive = false;
            LastModifiedDate = DateTime.UtcNow;
        }

        // Helper methods
        private static bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        public bool CanAccessFeature(TenantFeature feature)
        {
            return SubscriptionType switch
            {
                TenantSubscription.Basic => feature == TenantFeature.BasicBilling || 
                                          feature == TenantFeature.StudentManagement,
                TenantSubscription.Premium => feature != TenantFeature.CustomIntegrations && 
                                            feature != TenantFeature.AdvancedReporting,
                TenantSubscription.Enterprise => true,
                _ => false
            };
        }
    }

    /// <summary>
    /// Defines the subscription tiers for tenants
    /// </summary>
    public enum TenantSubscription
    {
        Basic = 1,
        Premium = 2,
        Enterprise = 3
    }

    /// <summary>
    /// Defines features available to tenants based on subscription
    /// </summary>
    public enum TenantFeature
    {
        BasicBilling = 1,
        StudentManagement = 2,
        ServiceManagement = 3,
        AdvancedBilling = 4,
        Reports = 5,
        AdvancedReporting = 6,
        CustomIntegrations = 7,
        APIAccess = 8
    }
}
