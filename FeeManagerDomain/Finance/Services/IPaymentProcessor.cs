using FeeManagerDomain.Common.ValueObjects;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FeeManagerDomain.Finance.Services
{
    /// <summary>
    /// Domain service for processing student payments.
    /// Handles payment validation and transaction recording.
    /// </summary>
    public interface IPaymentProcessor
    {
        /// <summary>
        /// Processes a payment against a student account with business validation.
        /// </summary>
        Task<PaymentResult> ProcessPaymentAsync(string studentNumber, Money amount, 
            string paymentMode, string reference, int academicTermId);

        /// <summary>
        /// Validates a payment before processing.
        /// </summary>
        Task<PaymentValidationResult> ValidatePaymentAsync(string studentNumber, Money amount, string reference);
    }

    /// <summary>
    /// Result of payment processing operation.
    /// </summary>
    public class PaymentResult
    {
        public bool IsSuccessful { get; }
        public string Message { get; }
        public string PaymentReference { get; }
        public Money AmountProcessed { get; }
        public Money RemainingBalance { get; }
        public IReadOnlyList<BillPaymentDetail> BillPayments { get; }

        public PaymentResult(bool isSuccessful, string message, string paymentReference, 
            Money amountProcessed, Money remainingBalance, IReadOnlyList<BillPaymentDetail> billPayments)
        {
            IsSuccessful = isSuccessful;
            Message = message;
            PaymentReference = paymentReference;
            AmountProcessed = amountProcessed;
            RemainingBalance = remainingBalance;
            BillPayments = billPayments;
        }

        public static PaymentResult Success(string paymentReference, Money amountProcessed, 
            Money remainingBalance, IReadOnlyList<BillPaymentDetail> billPayments)
        {
            return new PaymentResult(true, "Payment processed successfully", paymentReference, 
                amountProcessed, remainingBalance, billPayments);
        }

        public static PaymentResult Failure(string message)
        {
            return new PaymentResult(false, message, string.Empty, Money.Zero(), Money.Zero(), 
                new List<BillPaymentDetail>());
        }
    }

    /// <summary>
    /// Result of payment validation.
    /// </summary>
    public class PaymentValidationResult
    {
        public bool IsValid { get; }
        public string Message { get; }
        public IReadOnlyList<string> ValidationErrors { get; }

        public PaymentValidationResult(bool isValid, string message, IReadOnlyList<string> validationErrors)
        {
            IsValid = isValid;
            Message = message;
            ValidationErrors = validationErrors ?? new List<string>();
        }

        public static PaymentValidationResult Valid()
        {
            return new PaymentValidationResult(true, "Payment is valid", new List<string>());
        }

        public static PaymentValidationResult Invalid(string message, IReadOnlyList<string> errors)
        {
            return new PaymentValidationResult(false, message, errors);
        }
    }

    /// <summary>
    /// Details of payment applied to a specific bill.
    /// </summary>
    public class BillPaymentDetail
    {
        public int BillId { get; }
        public string BillDescription { get; }
        public Money Amount { get; }
        public DateTime PaymentDate { get; }

        public BillPaymentDetail(int billId, string billDescription, Money amount, DateTime paymentDate)
        {
            BillId = billId;
            BillDescription = billDescription;
            Amount = amount;
            PaymentDate = paymentDate;
        }
    }
}
