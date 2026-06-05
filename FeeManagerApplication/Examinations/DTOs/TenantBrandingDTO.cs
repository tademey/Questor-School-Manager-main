namespace FeeManagerApplication.Examinations.DTOs;

public class TenantBrandingDTO
{
    public string SchoolName { get; set; } = string.Empty;
    public string? Motto { get; set; }
    public string? PrincipalName { get; set; }
    public string? Address { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    /// <summary>Raw logo image bytes (PNG/JPEG). Null = no logo.</summary>
    public byte[]? LogoImageData { get; set; }
    /// <summary>Raw signature image bytes. Null = no signature.</summary>
    public byte[]? PrincipalSignatureImageData { get; set; }
}
