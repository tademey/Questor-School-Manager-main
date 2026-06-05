using System;
using System.Collections.Generic;
using System.Globalization;

namespace FeeManagerDomain.Common.ValueObjects
{
    /// <summary>
    /// Money value object representing a monetary amount with currency.
    /// Provides arithmetic operations and business rules for financial calculations.
    /// </summary>
    public class Money : ValueObject
    {
        public decimal Amount { get; }
        public string Currency { get; }

        private Money(decimal amount, string currency)
        {
            if (string.IsNullOrWhiteSpace(currency))
                throw new ArgumentException("Currency cannot be null or empty", nameof(currency));
            
            Amount = Math.Round(amount, 2, MidpointRounding.AwayFromZero);
            Currency = currency.ToUpperInvariant();
        }

        /// <summary>
        /// Creates a new Money instance with validation.
        /// </summary>
        public static Money Create(decimal amount, string currency = "GHS")
        {
            return new Money(amount, currency);
        }

        /// <summary>
        /// Creates a zero money instance.
        /// </summary>
        public static Money Zero(string currency = "GHS")
        {
            return new Money(0, currency);
        }

        /// <summary>
        /// Adds two money amounts. Currencies must match.
        /// </summary>
        public Money Add(Money? other)
        {
            ArgumentNullException.ThrowIfNull(other);
            
            if (Currency != other.Currency)
                throw new InvalidOperationException($"Cannot add different currencies: {Currency} and {other.Currency}");

            return new Money(Amount + other.Amount, Currency);
        }

        /// <summary>
        /// Subtracts two money amounts. Currencies must match.
        /// </summary>
        public Money Subtract(Money? other)
        {
            ArgumentNullException.ThrowIfNull(other);
            
            if (Currency != other.Currency)
                throw new InvalidOperationException($"Cannot subtract different currencies: {Currency} and {other.Currency}");

            return new Money(Amount - other.Amount, Currency);
        }

        /// <summary>
        /// Multiplies money by a factor.
        /// </summary>
        public Money Multiply(decimal factor)
        {
            return new Money(Amount * factor, Currency);
        }

        /// <summary>
        /// Divides money by a divisor.
        /// </summary>
        public Money Divide(decimal divisor)
        {
            if (divisor == 0)
                throw new DivideByZeroException("Cannot divide money by zero");

            return new Money(Amount / divisor, Currency);
        }

        /// <summary>
        /// Checks if the money amount is positive.
        /// </summary>
        public bool IsPositive => Amount > 0;

        /// <summary>
        /// Checks if the money amount is negative.
        /// </summary>
        public bool IsNegative => Amount < 0;

        /// <summary>
        /// Checks if the money amount is zero.
        /// </summary>
        public bool IsZero => Amount == 0;

        /// <summary>
        /// Returns the absolute value of the money amount.
        /// </summary>
        public Money Abs()
        {
            return new Money(Math.Abs(Amount), Currency);
        }

        /// <summary>
        /// Formats the money for display.
        /// </summary>
        public override string ToString()
        {
            return $"{Amount:C} {Currency}";
        }

        /// <summary>
        /// Formats the money for display with specific culture.
        /// </summary>
        public string ToString(CultureInfo culture)
        {
            return Amount.ToString("C", culture) + " " + Currency;
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Amount;
            yield return Currency;
        }

        public override bool Equals(object? obj)
        {
            return base.Equals(obj);
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        // Operator overloads
        public static Money operator +(Money left, Money right)
        {
            return left.Add(right);
        }

        public static Money operator -(Money left, Money right)
        {
            return left.Subtract(right);
        }

        public static Money operator *(Money money, decimal factor)
        {
            return money.Multiply(factor);
        }

        public static Money operator /(Money money, decimal divisor)
        {
            return money.Divide(divisor);
        }

        public static bool operator ==(Money left, Money right)
        {
            return EqualOperator(left, right);
        }

        public static bool operator !=(Money left, Money right)
        {
            return NotEqualOperator(left, right);
        }

        public static bool operator >(Money left, Money right)
        {
            if (left.Currency != right.Currency)
                throw new InvalidOperationException($"Cannot compare different currencies: {left.Currency} and {right.Currency}");
            
            return left.Amount > right.Amount;
        }

        public static bool operator <(Money left, Money right)
        {
            if (left.Currency != right.Currency)
                throw new InvalidOperationException($"Cannot compare different currencies: {left.Currency} and {right.Currency}");
            
            return left.Amount < right.Amount;
        }

        public static bool operator >=(Money left, Money right)
        {
            return left == right || left > right;
        }

        public static bool operator <=(Money left, Money right)
        {
            return left == right || left < right;
        }
    }
}
