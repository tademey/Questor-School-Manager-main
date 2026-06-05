using System;
using System.Collections.Generic;

namespace FeeManagerDomain.Common.ValueObjects
{
    /// <summary>
    /// Student Number value object. Format: YxxxxY (e.g., 210015)
    /// Y = last 2 digits of year, xxxx = sequence 1001-9999
    /// </summary>
    public class StudentNumber : ValueObject
    {
        public string Value { get; }

        private StudentNumber(string value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length != 6 || !int.TryParse(value, out _))
                throw new ArgumentException("Student number must be 6 digits", nameof(value));

            var sequence = int.Parse(value.Substring(1, 4));
            if (sequence < 1001 || sequence > 9999)
                throw new ArgumentException("Invalid sequence number", nameof(value));

            Value = value;
        }

        public static StudentNumber Create(string value) => new StudentNumber(value);

        public static StudentNumber Generate(int sequenceNumber, int? year = null)
        {
            var targetYear = year ?? DateTime.Now.Year;
            var lastTwoDigits = targetYear % 100;
            var value = $"{lastTwoDigits / 10}{sequenceNumber:D4}{lastTwoDigits % 10}";
            return new StudentNumber(value);
        }

        public override string ToString() => Value;

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }

        public static implicit operator string(StudentNumber studentNumber) => studentNumber?.Value ?? string.Empty;
    }
}
