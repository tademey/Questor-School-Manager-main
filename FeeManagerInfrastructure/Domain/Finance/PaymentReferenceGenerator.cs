using FeeManagerDomain.Finance;

namespace FeeManagerInfrastructure.Domain.Finance
{
    /// <summary>
    /// Generates unique payment references in the format: PAY-{tenantId}-{timestamp}-{random4}.
    /// </summary>
    public class PaymentReferenceGenerator : IPaymentReferenceGenerator
    {
        public Task<string> GenerateAsync(int tenantId)
        {
            var timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            var suffix = Random.Shared.Next(1000, 9999);
            var reference = $"PAY-{tenantId}-{timestamp}-{suffix}";
            return Task.FromResult(reference);
        }
    }
}
