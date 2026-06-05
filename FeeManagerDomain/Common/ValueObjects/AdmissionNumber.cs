using System;
using System.Collections.Generic;

namespace FeeManagerDomain.Common.ValueObjects
{
    /// <summary>
    /// Admission Number value object with year-based generation logic.
    /// Format: YYNNN (e.g., 25001 for first student in 2025)
    /// </summary>
    public class AdmissionNumber : ValueObject
    {
        public int Value { get; }
        public int Year { get; }
        public int SequenceNumber { get; }

        private AdmissionNumber(int value)
        {
            if (value <= 0)
                throw new ArgumentException("Admission number must be positive", nameof(value));

            Value = value;
            
            // Extract year and sequence from the admission number
            // Format: YYNNN where YY is last 2 digits of year, NNN is sequence
            Year = (value / 1000) + 2000; // Convert back to full year
            SequenceNumber = value % 1000;

            // Validate extracted components
            var currentYear = DateTime.Now.Year;
            if (Year < 2000 || Year > currentYear + 10)
                throw new ArgumentException($"Invalid year in admission number: {Year}", nameof(value));

            if (SequenceNumber < 1 || SequenceNumber > 999)
                throw new ArgumentException($"Invalid sequence number: {SequenceNumber}", nameof(value));
        }

        /// <summary>
        /// Creates an admission number from integer value with validation.
        /// </summary>
        public static AdmissionNumber Create(int value)
        {
            return new AdmissionNumber(value);
        }

        /// <summary>
        /// Generates a new admission number for a specific year and sequence.
        /// </summary>
        public static AdmissionNumber Generate(int year, int sequenceNumber)
        {
            if (year < 2000 || year > DateTime.Now.Year + 10)
                throw new ArgumentException($"Invalid year: {year}", nameof(year));

            if (sequenceNumber < 1 || sequenceNumber > 999)
                throw new ArgumentException($"Sequence number must be between 1 and 999: {sequenceNumber}", nameof(sequenceNumber));

            var yearPrefix = year % 100; // Get last 2 digits
            var admissionNumber = (yearPrefix * 1000) + sequenceNumber;
            
            return new AdmissionNumber(admissionNumber);
        }

        /// <summary>
        /// Generates the next admission number for the current year.
        /// </summary>
        public static AdmissionNumber GenerateNext(int highestExistingSequence, int? year = null)
        {
            var targetYear = year ?? DateTime.Now.Year;
            var nextSequence = highestExistingSequence + 1;
            
            if (nextSequence > 999)
                throw new InvalidOperationException($"Maximum admission numbers reached for year {targetYear}");

            return Generate(targetYear, nextSequence);
        }

        /// <summary>
        /// Checks if this admission number belongs to the current year.
        /// </summary>
        public bool IsCurrentYear()
        {
            return Year == DateTime.Now.Year;
        }

        /// <summary>
        /// Checks if this admission number belongs to a specific year.
        /// </summary>
        public bool BelongsToYear(int year)
        {
            return Year == year;
        }

        /// <summary>
        /// Gets the academic year this admission belongs to.
        /// </summary>
        public int GetAcademicYear()
        {
            // Similar logic to StudentNumber for academic year calculation
            var currentMonth = DateTime.Now.Month;
            if (currentMonth <= 8 && Year == DateTime.Now.Year)
            {
                return Year - 1;
            }
            return Year;
        }

        /// <summary>
        /// Formats the admission number for display.
        /// </summary>
        public override string ToString()
        {
            return Value.ToString();
        }

        /// <summary>
        /// Formats the admission number with year prefix for clarity.
        /// </summary>
        public string ToFormattedString()
        {
            return $"{Year}-{SequenceNumber:D3}";
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }

        // Implicit conversion to int
        public static implicit operator int(AdmissionNumber admissionNumber)
        {
            return admissionNumber?.Value ?? 0;
        }

        // Explicit conversion from int
        public static explicit operator AdmissionNumber(int value)
        {
            return Create(value);
        }

        // Comparison operators
        public static bool operator >(AdmissionNumber left, AdmissionNumber right)
        {
            return left.Value > right.Value;
        }

        public static bool operator <(AdmissionNumber left, AdmissionNumber right)
        {
            return left.Value < right.Value;
        }

        public static bool operator >=(AdmissionNumber left, AdmissionNumber right)
        {
            return left.Value >= right.Value;
        }

        public static bool operator <=(AdmissionNumber left, AdmissionNumber right)
        {
            return left.Value <= right.Value;
        }
    }
}
