using System;
using System.Collections.Generic;
using FeeManagerDomain.Common;
using FeeManagerDomain.Common.Events;
using FeeManagerDomain.Grades.Events;

namespace FeeManagerDomain.Grades
{
    /// <summary>
    /// Enhanced Grade aggregate root with rich domain behavior.
    /// Contains business logic for grade management, capacity control, and student enrollment rules.
    /// </summary>
    public class Grade : IAggregateRoot
    {
        private readonly List<IDomainEvent> _domainEvents = new List<IDomainEvent>();

        public GradeId Id { get; private set; }
        public int TenantId { get; private set; }
        public int GradeNumber { get; private set; }
        public string GradeName { get; private set; } = string.Empty;
        public LevelId LevelId { get; private set; }
        public Level? Level { get; private set; }
        public bool IsActive { get; private set; }
        public int MaxCapacity { get; private set; }
        public int CurrentEnrollment { get; private set; }
        public DateTime CreatedDate { get; private set; }
        public DateTime? LastModifiedDate { get; private set; }

        // Domain Events
        public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

        // Private constructor for EF Core
        private Grade()
        {
            IsActive = true;
            CreatedDate = DateTime.UtcNow;
            MaxCapacity = 100; // Default capacity
        }

        // Factory method for creating new grades
        public static Grade Create(int gradeNumber, string gradeName, Level level, int tenantId, int maxCapacity = 60)
        {
            // Validate inputs
            if (string.IsNullOrWhiteSpace(gradeName))
                throw new ArgumentException("Grade name cannot be null or empty", nameof(gradeName));
            
            if (level == null)
                throw new ArgumentNullException(nameof(level));

            if (gradeNumber < 1)
                throw new ArgumentException("Grade number must be positive", nameof(gradeNumber));

            if (tenantId <= 0)
                throw new ArgumentException("TenantId must be a positive value", nameof(tenantId));

            if (maxCapacity < 1 || maxCapacity > 100)
                throw new ArgumentException("Max capacity must be between 1 and 100", nameof(maxCapacity));

            // Validate grade name format
            ValidateGradeName(gradeName);

            var grade = new Grade
            {
                Id = GradeId.New(),
                TenantId = tenantId,
                GradeNumber = gradeNumber,
                GradeName = gradeName.Trim(),
                LevelId = level.Id,
                Level = level,
                IsActive = true,
                MaxCapacity = maxCapacity,
                CurrentEnrollment = 0,
                CreatedDate = DateTime.UtcNow
            };

            // Raise domain event
            grade.AddDomainEvent(new GradeCreatedEvent(
                grade.Id, grade.GradeName, grade.GradeNumber, 
                level.Id, level.LevelName));

            return grade;
        }

        // Business Methods

        /// <summary>
        /// Updates grade details with validation.
        /// </summary>
        public void UpdateDetails(string newGradeName, int newGradeNumber)
        {
            if (string.IsNullOrWhiteSpace(newGradeName))
                throw new ArgumentException("Grade name cannot be null or empty", nameof(newGradeName));

            if (newGradeNumber < 1)
                throw new ArgumentException("Grade number must be positive", nameof(newGradeNumber));

            ValidateGradeName(newGradeName);

            GradeName = newGradeName.Trim();
            GradeNumber = newGradeNumber;
            LastModifiedDate = DateTime.UtcNow;
        }

        /// <summary>
        /// Changes the grade's capacity with business validation.
        /// </summary>
        public void ChangeCapacity(int newCapacity, string reason = "Capacity updated by administrator")
        {
            if (newCapacity < 1 || newCapacity > 100)
                throw new ArgumentException("Max capacity must be between 1 and 100", nameof(newCapacity));

            if (newCapacity < CurrentEnrollment)
                throw new InvalidOperationException($"Cannot reduce capacity to {newCapacity} because {CurrentEnrollment} students are currently enrolled");

            if (MaxCapacity == newCapacity)
                return; // No change needed

            var previousCapacity = MaxCapacity;
            MaxCapacity = newCapacity;
            LastModifiedDate = DateTime.UtcNow;

            AddDomainEvent(new GradeCapacityChangedEvent(
                Id, GradeName, previousCapacity, newCapacity));
        }

        /// <summary>
        /// Activates the grade with validation.
        /// </summary>
        public void Activate(string reason = "Grade activated by administrator")
        {
            if (IsActive)
                return; // Already active

            // Business rules for activation
            if (Level == null || !Level.IsActive)
                throw new InvalidOperationException("Cannot activate grade because the associated level is inactive");

            IsActive = true;
            LastModifiedDate = DateTime.UtcNow;

            AddDomainEvent(new GradeStatusChangedEvent(Id, GradeName, true, reason));
        }

        /// <summary>
        /// Deactivates the grade with validation.
        /// </summary>
        public void Deactivate(string reason = "Grade deactivated by administrator")
        {
            if (!IsActive)
                return; // Already inactive

            // Business rule: Cannot deactivate if students are enrolled
            if (CurrentEnrollment > 0)
                throw new InvalidOperationException($"Cannot deactivate grade because {CurrentEnrollment} students are currently enrolled");

            IsActive = false;
            LastModifiedDate = DateTime.UtcNow;

            AddDomainEvent(new GradeStatusChangedEvent(Id, GradeName, false, reason));
        }

        /// <summary>
        /// Enrolls a student in this grade.
        /// </summary>
        public void EnrollStudent()
        {
            if (!IsActive)
                throw new InvalidOperationException("Cannot enroll student in inactive grade");

            if (CurrentEnrollment >= MaxCapacity)
                throw new InvalidOperationException($"Grade is at maximum capacity ({MaxCapacity} students)");

            CurrentEnrollment++;
            LastModifiedDate = DateTime.UtcNow;
        }

        /// <summary>
        /// Unenrolls a student from this grade.
        /// </summary>
        public void UnenrollStudent()
        {
            if (CurrentEnrollment <= 0)
                throw new InvalidOperationException("No students to unenroll from this grade");

            CurrentEnrollment--;
            LastModifiedDate = DateTime.UtcNow;
        }

        /// <summary>
        /// Moves the grade to a different level.
        /// </summary>
        public void MoveToLevel(Level newLevel)
        {
            if (newLevel == null)
                throw new ArgumentNullException(nameof(newLevel));

            if (!newLevel.IsActive)
                throw new InvalidOperationException("Cannot move grade to inactive level");

            if (LevelId == newLevel.Id)
                return; // No change needed

            // Validate the grade number is appropriate for the new level
            ValidateGradeNumberForLevel(GradeNumber, newLevel);

            LevelId = newLevel.Id;
            Level = newLevel;
            LastModifiedDate = DateTime.UtcNow;
        }

        // Calculated Properties

        /// <summary>
        /// Gets the percentage of capacity currently used.
        /// </summary>
        public decimal CapacityUtilization => MaxCapacity > 0 ? (decimal)CurrentEnrollment / MaxCapacity * 100 : 0;

        /// <summary>
        /// Gets the remaining capacity for new enrollments.
        /// </summary>
        public int RemainingCapacity => Math.Max(0, MaxCapacity - CurrentEnrollment);

        /// <summary>
        /// Checks if the grade is at full capacity.
        /// </summary>
        public bool IsAtCapacity => CurrentEnrollment >= MaxCapacity;

        /// <summary>
        /// Checks if the grade can accept new enrollments.
        /// </summary>
        public bool CanAcceptEnrollments => IsActive && !IsAtCapacity;

        /// <summary>
        /// Gets the grade's full display name including level.
        /// </summary>
        public string FullDisplayName => Level != null ? $"{Level.LevelName} - {GradeName}" : GradeName;

        // Private Helper Methods

        private static void ValidateGradeName(string gradeName)
        {
            if (gradeName.Length < 2)
                throw new ArgumentException("Grade name must be at least 2 characters long");

            if (gradeName.Length > 100)
                throw new ArgumentException("Grade name cannot exceed 100 characters");

            // Check for invalid characters (basic validation)
            if (gradeName.Contains("<") || gradeName.Contains(">") || gradeName.Contains("&"))
                throw new ArgumentException("Grade name contains invalid characters");
        }

        private static void ValidateGradeNumberForLevel(int gradeNumber, Level level)
        {
            // Business rules for grade numbers within levels
            // These would typically be configurable
            switch (level.LevelNumber)
            {
                case 1: // Preschool
                    if (gradeNumber < 1 || gradeNumber > 4)
                        throw new ArgumentException("Preschool grades must be numbered 1-4");
                    break;
                case 2: // Primary
                    if (gradeNumber < 1 || gradeNumber > 6)
                        throw new ArgumentException("Primary grades must be numbered 1-6");
                    break;
                case 3: // Junior High School
                    if (gradeNumber < 7 || gradeNumber > 9)
                        throw new ArgumentException("Junior High School grades must be numbered 7-9");
                    break;
                case 4: // Senior High School
                    if (gradeNumber < 1 || gradeNumber > 3)
                        throw new ArgumentException("Senior High School grades must be numbered 1-3");
                    break;
                default:
                    // Allow any number for custom levels
                    break;
            }
        }

        private void AddDomainEvent(IDomainEvent domainEvent)
        {
            _domainEvents.Add(domainEvent);
        }

        public void ClearDomainEvents()
        {
            _domainEvents.Clear();
        }
    }
}
