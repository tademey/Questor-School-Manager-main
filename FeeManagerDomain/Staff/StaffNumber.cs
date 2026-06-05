using System.Collections.Generic;
using FeeManagerDomain.Common.ValueObjects;

namespace FeeManagerDomain.Staff
{
    /// <summary>
    /// StaffNumber value object. Format: STxxxx (e.g., ST0001)
    /// xxxx = 4-digit sequence 0001-9999
    /// </summary>
    public class StaffNumber : ValueObject
    {
        public string Value { get; }

        private StaffNumber(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Staff number cannot be empty.", nameof(value));

            if (!value.StartsWith("ST", StringComparison.OrdinalIgnoreCase) || value.Length != 6)
                throw new ArgumentException("Staff number must be in format STxxxx (e.g. ST0001).", nameof(value));

            if (!int.TryParse(value.Substring(2), out var sequence) || sequence < 1 || sequence > 9999)
                throw new ArgumentException("Staff number sequence must be between 0001 and 9999.", nameof(value));

            Value = value.ToUpperInvariant();
        }

        public static StaffNumber Create(string value) => new(value);

        public static StaffNumber Generate(int sequenceNumber)
        {
            if (sequenceNumber < 1 || sequenceNumber > 9999)
                throw new ArgumentException("Sequence number must be between 1 and 9999.", nameof(sequenceNumber));

            return new StaffNumber($"ST{sequenceNumber:D4}");
        }

        public override string ToString() => Value;

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }

        public static implicit operator string(StaffNumber staffNumber) => staffNumber?.Value ?? string.Empty;
    }
}
