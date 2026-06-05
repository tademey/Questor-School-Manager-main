using FeeManagerDomain.Common.ValueObjects;
using FeeManagerDomain.Finance.Services;

namespace FeeManagerDomain.Finance.Services
{
    /// <summary>
    /// Deprecated domain service. Replaced by MakePaymentCommand (MediatR).
    /// Kept as stub so existing application service callers compile during transition.
    /// </summary>
    [Obsolete("Use MakePaymentCommand via IMediator instead. This service will be removed in Phase 3.")]
    public class PaymentProcessor : IPaymentProcessor
    {
        public Task<PaymentResult> ProcessPaymentAsync(string studentNumber, Money amount,
            string paymentMode, string reference, int academicTermId)
            => throw new NotSupportedException("Use MakePaymentCommand via IMediator.");

        public Task<PaymentValidationResult> ValidatePaymentAsync(string studentNumber, Money amount, string reference)
            => throw new NotSupportedException("Use MakePaymentCommand via IMediator.");
    }
}
