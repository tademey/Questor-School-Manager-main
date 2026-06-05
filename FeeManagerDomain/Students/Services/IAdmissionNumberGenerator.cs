using FeeManagerDomain.Common.ValueObjects;
using System;
using System.Threading.Tasks;

namespace FeeManagerDomain.Students.Services
{
    /// <summary>
    /// Domain service for generating admission numbers following business rules.
    /// Moved from application service to properly encapsulate business logic in domain.
    /// </summary>
    public interface IAdmissionNumberGenerator
    {
        /// <summary>
        /// Generates the next available admission number for the current year.
        /// </summary>
        Task<AdmissionNumber> GenerateNextAsync();

        /// <summary>
        /// Generates the next available admission number for a specific year.
        /// </summary>
        Task<AdmissionNumber> GenerateNextAsync(int year);

        /// <summary>
        /// Checks if an admission number is available (not already in use).
        /// </summary>
        Task<bool> IsAvailableAsync(AdmissionNumber admissionNumber);
    }

    /// <summary>
    /// Domain service implementation for admission number generation.
    /// Contains business logic for admission number format and sequencing.
    /// </summary>
    public class AdmissionNumberGenerator : IAdmissionNumberGenerator
    {
        private readonly IStudentRepository _studentRepository;

        public AdmissionNumberGenerator(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository ?? throw new ArgumentNullException(nameof(studentRepository));
        }

        public async Task<AdmissionNumber> GenerateNextAsync()
        {
            return await GenerateNextAsync(DateTime.Now.Year);
        }

        public async Task<AdmissionNumber> GenerateNextAsync(int year)
        {
            // Validate year
            var currentYear = DateTime.Now.Year;
            if (year < 2000 || year > currentYear + 10)
                throw new ArgumentException($"Invalid year: {year}. Must be between 2000 and {currentYear + 10}", nameof(year));

            // Get the highest admission number for the year
            var highestAdmissionNumber = await _studentRepository.GetHighestAdmissionNumberForYearAsync(year);
            
            // Extract sequence number from the highest admission number
            var highestSequence = highestAdmissionNumber == 0 ? 0 : (highestAdmissionNumber % 1000);
            
            // Generate next sequence number
            var nextSequence = highestSequence + 1;
            
            // Validate sequence doesn't exceed maximum
            if (nextSequence > 999)
                throw new InvalidOperationException($"Maximum admission numbers reached for year {year}. Cannot generate more than 999 students per year.");

            // Generate the admission number
            var admissionNumber = AdmissionNumber.Generate(year, nextSequence);

            // Double-check availability (defensive programming)
            if (!await IsAvailableAsync(admissionNumber))
            {
                throw new InvalidOperationException($"Generated admission number {admissionNumber} is already in use. This indicates a concurrency issue.");
            }

            return admissionNumber;
        }

        public async Task<bool> IsAvailableAsync(AdmissionNumber admissionNumber)
        {
            if (admissionNumber == null)
                return false;

            return !await _studentRepository.AdmissionNumberExistsAsync(admissionNumber.Value);
        }
    }
}
