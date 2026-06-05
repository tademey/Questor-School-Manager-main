namespace FeeManagerDomain.Finance
{
    /// <summary>
    /// Generates unique payment reference strings (e.g. "PAY-20260508-001234").
    /// Implemented in Infrastructure.
    /// </summary>
    public interface IPaymentReferenceGenerator
    {
        Task<string> GenerateAsync(int tenantId);
    }
}
