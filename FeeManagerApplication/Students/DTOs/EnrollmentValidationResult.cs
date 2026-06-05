using System;
using System.Collections.Generic;
using System.Linq;

namespace FeeManagerApplication.Students.DTOs
{
    /// <summary>
    /// Represents the result of enrollment prerequisite validation.
    /// Used to validate all requirements BEFORE persistence begins.
    /// </summary>
    public class EnrollmentValidationResult
    {
        public bool IsValid { get; }
        public IReadOnlyList<string> ValidationErrors { get; }
        public string ErrorMessage { get; }

        public EnrollmentValidationResult(bool isValid, IReadOnlyList<string> validationErrors)
        {
            IsValid = isValid;
            ValidationErrors = validationErrors ?? new List<string>();
            ErrorMessage = isValid 
                ? "Enrollment prerequisites validated successfully" 
                : $"Enrollment validation failed: {string.Join("; ", ValidationErrors)}";
        }

        public static EnrollmentValidationResult Success()
        {
            return new EnrollmentValidationResult(true, new List<string>());
        }

        public static EnrollmentValidationResult Failure(params string[] errors)
        {
            return new EnrollmentValidationResult(false, errors.ToList());
        }

        public static EnrollmentValidationResult Failure(IReadOnlyList<string> errors)
        {
            return new EnrollmentValidationResult(false, errors);
        }
    }
}
