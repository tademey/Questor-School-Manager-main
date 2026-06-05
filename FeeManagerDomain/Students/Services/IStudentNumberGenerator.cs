using FeeManagerDomain.Common.ValueObjects;
using System;
using System.Threading.Tasks;

namespace FeeManagerDomain.Students.Services
{
    /// <summary>
    /// Domain service for generating student numbers following business rules.
    /// Moved from application service to properly encapsulate business logic in domain.
    /// </summary>
    public interface IStudentNumberGenerator
    {
        /// <summary>
        /// Generates the next available student number for the current year.
        /// </summary>
        Task<StudentNumber> GenerateNextAsync();

        /// <summary>
        /// Generates the next available student number for a specific year.
        /// </summary>
        Task<StudentNumber> GenerateNextAsync(int year);

        /// <summary>
        /// Checks if a student number is available (not already in use).
        /// </summary>
        Task<bool> IsAvailableAsync(StudentNumber studentNumber);
    }

    /// <summary>
    /// Domain service implementation for student number generation.
    /// Contains business logic for student number format and sequencing.
    /// </summary>
    public class StudentNumberGenerator : IStudentNumberGenerator
    {
        private readonly IStudentRepository _studentRepository;

        public StudentNumberGenerator(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository ?? throw new ArgumentNullException(nameof(studentRepository));
        }

        public async Task<StudentNumber> GenerateNextAsync()
        {
            return await GenerateNextAsync(DateTime.Now.Year);
        }

        public async Task<StudentNumber> GenerateNextAsync(int year)
        {
            // Validate year
            var currentYear = DateTime.Now.Year;
            if (year < 2000 || year > currentYear + 10)
                throw new ArgumentException($"Invalid year: {year}. Must be between 2000 and {currentYear + 10}", nameof(year));

            // Get the highest sequence number for the year
            var highestSequence = await _studentRepository.GetHighestStudentNumberSequenceForYearAsync(year);
            
            // Generate next sequence number
            var nextSequence = highestSequence + 1;
            
            // Validate sequence doesn't exceed maximum
            if (nextSequence > 9999)
                throw new InvalidOperationException($"Maximum student numbers reached for year {year}. Cannot generate more than 9999 students per year.");

            // Generate the student number
            var studentNumber = StudentNumber.Generate(nextSequence, year);

            // Double-check availability (defensive programming)
            if (!await IsAvailableAsync(studentNumber))
            {
                throw new InvalidOperationException($"Generated student number {studentNumber} is already in use. This indicates a concurrency issue.");
            }

            return studentNumber;
        }

        public async Task<bool> IsAvailableAsync(StudentNumber studentNumber)
        {
            if (studentNumber == null)
                return false;

            return !await _studentRepository.StudentNumberExistsAsync(studentNumber.Value);
        }
    }
}
