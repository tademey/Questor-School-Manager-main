using System;
using System.Collections.Generic;
using System.Linq;

namespace FeeManagerDomain.Common.ValueObjects
{
    /// <summary>
    /// Name value object representing a person's full name with business rules.
    /// Ensures proper formatting and validation of first and last names.
    /// </summary>
    public class Name : ValueObject
    {
        public string FirstName { get; }
        public string LastName { get; }
        public string FullName => $"{LastName} {FirstName}";
        public string LastNameFirst => $"{LastName} {FirstName}";

        private Name(string firstName, string lastName)
        {
            if (string.IsNullOrWhiteSpace(firstName))
                throw new ArgumentException("First name cannot be null or empty", nameof(firstName));

            if (string.IsNullOrWhiteSpace(lastName))
                throw new ArgumentException("Last name cannot be null or empty", nameof(lastName));

            // Business rules for name validation
            if (firstName.Length < 2)
                throw new ArgumentException("First name must be at least 2 characters long", nameof(firstName));

            if (lastName.Length < 2)
                throw new ArgumentException("Last name must be at least 2 characters long", nameof(lastName));

            if (firstName.Length > 50)
                throw new ArgumentException("First name cannot exceed 50 characters", nameof(firstName));

            if (lastName.Length > 50)
                throw new ArgumentException("Last name cannot exceed 50 characters", nameof(lastName));

            // Format names with proper capitalization
            FirstName = FormatName(firstName);
            LastName = FormatName(lastName);
        }

        /// <summary>
        /// Creates a Name from first and last name with validation and formatting.
        /// </summary>
        public static Name Create(string firstName, string lastName)
        {
            return new Name(firstName, lastName);
        }

        /// <summary>
        /// Creates a Name from a full name string (attempts to split on space).
        /// </summary>
        public static Name CreateFromFullName(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException("Full name cannot be null or empty", nameof(fullName));

            var parts = fullName.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            
            if (parts.Length < 2)
                throw new ArgumentException("Full name must contain at least first and last name", nameof(fullName));

            var firstName = parts[0];
            var lastName = string.Join(" ", parts.Skip(1)); // Handle multiple word last names

            return new Name(firstName, lastName);
        }

        /// <summary>
        /// Changes the first name while keeping the last name.
        /// </summary>
        public Name ChangeFirstName(string newFirstName)
        {
            return new Name(newFirstName, LastName);
        }

        /// <summary>
        /// Changes the last name while keeping the first name.
        /// </summary>
        public Name ChangeLastName(string newLastName)
        {
            return new Name(FirstName, newLastName);
        }

        /// <summary>
        /// Gets initials from the name (e.g., "John Doe" -> "J.D.")
        /// </summary>
        public string GetInitials()
        {
            var firstInitial = FirstName.Substring(0, 1).ToUpperInvariant();
            var lastInitial = LastName.Substring(0, 1).ToUpperInvariant();
            return $"{firstInitial}.{lastInitial}.";
        }

        /// <summary>
        /// Checks if the name contains a specific substring (case-insensitive).
        /// </summary>
        public bool Contains(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
                return false;

            var search = searchText.ToLowerInvariant();
            return FirstName.ToLowerInvariant().Contains(search) || 
                   LastName.ToLowerInvariant().Contains(search);
        }

        /// <summary>
        /// Formats a name part with proper capitalization.
        /// </summary>
        private static string FormatName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return string.Empty;

            // Trim and handle multiple spaces
            name = name.Trim();
            while (name.Contains("  "))
                name = name.Replace("  ", " ");

            // Capitalize first letter of each word
            var words = name.Split(' ');
            for (int i = 0; i < words.Length; i++)
            {
                if (words[i].Length > 0)
                {
                    words[i] = char.ToUpperInvariant(words[i][0]) + 
                              (words[i].Length > 1 ? words[i].Substring(1).ToLowerInvariant() : "");
                }
            }

            return string.Join(" ", words);
        }

        /// <summary>
        /// Returns the full name formatted for display.
        /// </summary>
        public override string ToString()
        {
            return FullName;
        }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return FirstName;
            yield return LastName;
        }

        // Implicit conversion to string (returns full name)
        public static implicit operator string(Name name)
        {
            return name?.FullName ?? string.Empty;
        }
    }
}
