using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Common;
using FeeManagerDomain.Common.Events;
using FeeManagerDomain.Common.ValueObjects;
using FeeManagerDomain.Grades;
using FeeManagerDomain.StudentServices;
using FeeManagerDomain.Students.Events;

namespace FeeManagerDomain.Students
{
    /// <summary>
    /// Represents the different reasons why a student might be inactive
    /// </summary>
    public enum StudentInactiveReason
    {
        None = 0,               // Student is active
        Transferred = 1,        // Student transferred to another school
        Suspended = 2,          // Student is temporarily suspended
        Withdrawn = 3,          // Student voluntarily withdrawn
        Graduated = 4,          // Student completed their education
        Expelled = 5,            // Student expelled for disciplinary reasons
        Deceased = 6,             // Student is deceased
        Other = 99              // Catch-all for other reasons
    }

    /// <summary>
    /// Enhanced Student aggregate root with rich domain behavior.
    /// Contains business logic for student enrollment, grade transitions, and status management.
    /// </summary>
    public class Student : IAggregateRoot
    {
        // Domain Events
        public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();
            private readonly List<IDomainEvent> _domainEvents = new List<IDomainEvent>();
        private void AddDomainEvent(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);

        public void ClearDomainEvents()
        {
            _domainEvents.Clear();
        }

        // Properties using Value Objects
        public StudentId Id { get; private set; }
        public int TenantId { get; private set; }
        public AdmissionNumber AdmissionNumber { get; private set; }
        public StudentNumber StudentNumber { get; private set; }
        public Name Name { get; private set; }
        public string Sex { get; private set; } = string.Empty;
        public DateTime DateOfBirth { get; private set; }
        public GradeId GradeId { get; private set; }
        public Grade? Grade { get; private set; }
        public DateTime GradePlacementDate { get; private set; } // Date when student was placed in current grade
        public bool IsActive { get; private set; }
        public StudentInactiveReason InactiveReason { get; private set; }
        public DateTime? InactiveDate { get; private set; }
        public string? InactiveNotes { get; private set; }
        public bool IsGraduated { get; private set; }
        public DateTime? GraduationDate { get; private set; }
        public GradeId? CompletedGradeId { get; private set; } // Last grade completed before graduation
        public DateTime EnrollmentDate { get; private set; }
        public DateTime? LastModifiedDate { get; private set; }

        // Contact Information
        public string? PhoneNumber { get; private set; }
        public string? Email { get; private set; }
        public string? EmergencyContactName { get; private set; }
        public string? EmergencyContactPhone { get; private set; }

        // Address Information
        public string? HomeAddress { get; private set; }
        public string? City { get; private set; }
        public string? State { get; private set; }
        public string? PostalCode { get; private set; }

        // Guardian/Parent Information
        public string? GuardianName { get; private set; }
        public string? GuardianRelationship { get; private set; } // Father, Mother, Guardian, etc.
        public string? GuardianPhone { get; private set; }
        public string? GuardianEmail { get; private set; }
        public string? GuardianOccupation { get; private set; }
        public string? GuardianWorkAddress { get; private set; }

        // Religious Information
        public string? Religion { get; private set; }
        public string? Denomination { get; private set; }

        // Navigation properties for services
        public virtual ICollection<ServiceSubscription> ServiceSubscriptions { get; private set; } = new List<ServiceSubscription>();

        // Private constructor for EF Core
        private Student() 
        { 
            IsActive = true;
            EnrollmentDate = DateTime.UtcNow;
            AdmissionNumber = AdmissionNumber.Create(1); // Default, will be set properly
            StudentNumber = StudentNumber.Create("210015"); // Default, will be set properly
            Name = Name.Create("Unknown", "Student"); // Default, will be set properly
        }

        // Factory method for creating new students
        public static Student Create(AdmissionNumber admissionNumber, StudentNumber studentNumber, 
            Name name, string sex, DateTime dateOfBirth, GradeId gradeId, Grade grade, int tenantId,
            string? phoneNumber = null, string? email = null, string? homeAddress = null,
            string? city = null, string? state = null, string? postalCode = null,
            string? guardianName = null, string? guardianRelationship = null, string? guardianPhone = null,
            string? guardianEmail = null, string? guardianOccupation = null, string? guardianWorkAddress = null,
            string? religion = null, string? denomination = null,
            string? emergencyContactName = null, string? emergencyContactPhone = null)
        {
            // Validate inputs
            if (admissionNumber == null)
                throw new ArgumentNullException(nameof(admissionNumber));
            if (studentNumber == null)
                throw new ArgumentNullException(nameof(studentNumber));
            if (name == null)
                throw new ArgumentNullException(nameof(name));
            if (grade == null)
                throw new ArgumentNullException(nameof(grade));
            if (tenantId <= 0)
                throw new ArgumentException("TenantId must be a positive value", nameof(tenantId));

            // Validate sex
            if (string.IsNullOrWhiteSpace(sex) || !IsValidSex(sex))
                throw new ArgumentException("Sex must be specified as 'Male' or 'Female'", nameof(sex));

            if (dateOfBirth == default)
                throw new ArgumentException("Date of birth must be provided", nameof(dateOfBirth));

            var normalizedDateOfBirth = dateOfBirth.Kind == DateTimeKind.Unspecified
                ? DateTime.SpecifyKind(dateOfBirth, DateTimeKind.Utc)
                : dateOfBirth.ToUniversalTime();

            if (normalizedDateOfBirth > DateTime.UtcNow)
                throw new ArgumentException("Date of birth must be in the past", nameof(dateOfBirth));

            var age = CalculateAge(normalizedDateOfBirth);
            if (age < 2 || age > 25)
                throw new ArgumentException($"Invalid age: {age}. Must be between 2 and 25 years old.", nameof(dateOfBirth));

            var student = new Student
            {
                Id = StudentId.New(),
                TenantId = tenantId,
                AdmissionNumber = admissionNumber,
                StudentNumber = studentNumber,
                Name = name,
                Sex = sex.Trim(),
                DateOfBirth = normalizedDateOfBirth,
                GradeId = gradeId,
                Grade = grade,
                GradePlacementDate = DateTime.UtcNow, // Set current date when placed in grade
                IsActive = true,
                EnrollmentDate = DateTime.UtcNow,
                // Contact Information
                PhoneNumber = phoneNumber,
                Email = email,
                EmergencyContactName = emergencyContactName,
                EmergencyContactPhone = emergencyContactPhone,
                // Address Information
                HomeAddress = homeAddress,
                City = city,
                State = state,
                PostalCode = postalCode,
                // Guardian Information
                GuardianName = guardianName,
                GuardianRelationship = guardianRelationship,
                GuardianPhone = guardianPhone,
                GuardianEmail = guardianEmail,
                GuardianOccupation = guardianOccupation,
                GuardianWorkAddress = guardianWorkAddress,
                // Religious Information
                Religion = religion,
                Denomination = denomination
            };

            // CRITICAL: Enroll the student in the grade to update enrollment count
            grade.EnrollStudent();

            // Raise domain event
            student.AddDomainEvent(new StudentEnrolledEvent(
                student.Id, student.StudentNumber, student.AdmissionNumber, 
                student.Name, student.GradeId, grade.GradeName));

            return student;
        }

        // Business Methods

        /// <summary>
        /// Changes the student's grade with business validation.
        /// </summary>
        public void ChangeGrade(Grade newGrade)
        {
            if (newGrade == null)
                throw new ArgumentNullException(nameof(newGrade));

            if (!IsActive)
                throw new InvalidOperationException("Cannot change grade for inactive student");

            if (GradeId == newGrade.Id)
                return; // No change needed


            var previousGradeId = GradeId;
            var previousGradeName = Grade?.GradeName ?? "Unknown";
            Grade?.UnenrollStudent();
            newGrade.EnrollStudent();

            GradeId = newGrade.Id;
            Grade = newGrade;
            GradePlacementDate = DateTime.UtcNow; // Update placement date when grade changes
            LastModifiedDate = DateTime.UtcNow;

            // Raise domain event
            AddDomainEvent(new StudentGradeChangedEvent(
                Id, StudentNumber, previousGradeId, newGrade.Id, 
                previousGradeName, newGrade.GradeName));
        }

        /// <summary>
        /// Activates the student and clears inactive status.
        /// </summary>
        public void Activate(string reason = "Student reactivated")
        {
            if (IsActive)
                return; // Already active
           
            IsActive = true;
            InactiveReason = StudentInactiveReason.None;
            InactiveDate = null;
            InactiveNotes = null;
            LastModifiedDate = DateTime.UtcNow;

            // CRITICAL: Re-enroll the student in their grade when reactivated
            Grade?.EnrollStudent();

            AddDomainEvent(new StudentStatusChangedEvent(
                Id, StudentNumber, Name, true, reason));
        }

        /// <summary>
        /// Deactivates the student with a specific reason.
        /// </summary>
        public void Deactivate(StudentInactiveReason reason, string notes = "")
        {
            ValidateCanChangeStatus();

            // Validate required notes for certain reasons
            if ((reason == StudentInactiveReason.Suspended || reason == StudentInactiveReason.Expelled || reason == StudentInactiveReason.Other) 
                && string.IsNullOrWhiteSpace(notes))
            {
                throw new ArgumentException($"{reason} requires detailed notes/reason", nameof(notes));
            }

            // Set default notes if not provided
            if (string.IsNullOrWhiteSpace(notes))
            {
                notes = reason switch
                {
                    StudentInactiveReason.Transferred => "Student transferred to another school",
                    StudentInactiveReason.Withdrawn => "Voluntary withdrawal",
                    StudentInactiveReason.Graduated => "Student graduated successfully",
                    StudentInactiveReason.Deceased => "Student is deceased",
                    _ => $"Student deactivated: {reason}"
                };
            }

            IsActive = false;
            InactiveReason = reason;
            InactiveDate = DateTime.UtcNow;
            InactiveNotes = notes;
            LastModifiedDate = DateTime.UtcNow;
            Grade?.UnenrollStudent();

            // Special handling for graduation
            if (reason == StudentInactiveReason.Graduated)
            {
                IsGraduated = true;
                GraduationDate = DateTime.UtcNow;
                CompletedGradeId = (GradeId == default) ? null : GradeId;

                AddDomainEvent(new StudentGraduatedEvent(
                    Id, StudentNumber, Name, GradeId, Grade?.GradeName ?? "Unknown", DateTime.UtcNow));
            }
            else
            {
                AddDomainEvent(new StudentStatusChangedEvent(
                    Id, StudentNumber, Name, false, $"{reason}: {notes}"));
            }
        }

        /// <summary>
        /// Graduates the student, marking them as successfully completed their education.
        /// </summary>
        /// <param name="notes">Optional graduation notes. If not provided, a default message will be used.</param>
        public void Graduate(string notes = "Student has successfully completed their education")
        {
            if (!IsActive)
                throw new InvalidOperationException("Cannot graduate an inactive student");

            if (IsGraduated)
                throw new InvalidOperationException("Student is already graduated");

            Deactivate(StudentInactiveReason.Graduated, notes);
        }

        /// <summary>
        /// Promotes student to next grade with validation.
        /// </summary>
        public void PromoteToNextGrade(Grade nextGrade, AcademicYearId academicYearId)
        {
            if (nextGrade == null)
                throw new ArgumentNullException(nameof(nextGrade));

            if (!IsActive)
                throw new InvalidOperationException("Cannot promote inactive student");

            if (IsGraduated)
                throw new InvalidOperationException("Cannot promote graduated student");

            // Validate grade progression logic
            if (!IsValidGradeProgression(Grade, nextGrade))
                throw new InvalidOperationException($"Invalid grade progression from {Grade?.GradeName} to {nextGrade.GradeName}");

            var previousGrade = Grade;
            ChangeGrade(nextGrade);

            AddDomainEvent(new StudentPromotedEvent(
                Id, StudentNumber, Name, previousGrade?.Id ?? default, nextGrade.Id, 
                previousGrade?.GradeName ?? "Unknown", nextGrade.GradeName, DateTime.UtcNow));
        }

        /// <summary>
        /// Updates student personal information.
        /// </summary>
        public void UpdatePersonalInfo(Name newName, string newSex, DateTime newDateOfBirth)
        {
            if (newName == null)
                throw new ArgumentNullException(nameof(newName));

            if (!IsValidSex(newSex))
                throw new ArgumentException("Invalid sex value", nameof(newSex));

            // Validate age change is reasonable
            var newAge = CalculateAge(newDateOfBirth);
            if (newAge < 2 || newAge > 25)
                throw new ArgumentException($"Invalid age: {newAge}. Must be between 2 and 25 years old.");

            Name = newName;
            Sex = newSex.Trim();
            DateOfBirth = newDateOfBirth.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(newDateOfBirth, DateTimeKind.Utc) : newDateOfBirth.ToUniversalTime();
            LastModifiedDate = DateTime.UtcNow;
        }

        /// <summary>
        /// Updates student contact information.
        /// </summary>
        public void UpdateContactInfo(string? phoneNumber = null, string? email = null, 
            string? emergencyContactName = null, string? emergencyContactPhone = null)
        {
            PhoneNumber = phoneNumber;
            Email = email;
            EmergencyContactName = emergencyContactName;
            EmergencyContactPhone = emergencyContactPhone;
            LastModifiedDate = DateTime.UtcNow;
        }

        /// <summary>
        /// Updates student address information.
        /// </summary>
        public void UpdateAddress(string? homeAddress = null, string? city = null, 
            string? state = null, string? postalCode = null)
        {
            HomeAddress = homeAddress;
            City = city;
            State = state;
            PostalCode = postalCode;
            LastModifiedDate = DateTime.UtcNow;
        }

        /// <summary>
        /// Updates guardian/parent information.
        /// </summary>
        public void UpdateGuardianInfo(string? guardianName = null, string? guardianRelationship = null,
            string? guardianPhone = null, string? guardianEmail = null, string? guardianOccupation = null,
            string? guardianWorkAddress = null)
        {
            GuardianName = guardianName;
            GuardianRelationship = guardianRelationship;
            GuardianPhone = guardianPhone;
            GuardianEmail = guardianEmail;
            GuardianOccupation = guardianOccupation;
            GuardianWorkAddress = guardianWorkAddress;
            LastModifiedDate = DateTime.UtcNow;
        }

        /// <summary>
        /// Updates religious information.
        /// </summary>
        public void UpdateReligiousInfo(string? religion = null, string? denomination = null)
        {
            Religion = religion;
            Denomination = denomination;
            LastModifiedDate = DateTime.UtcNow;
        }

        // Calculated Properties

       
        public int Age => CalculateAge(DateOfBirth);

        public string FullName => Name?.FullName ?? string.Empty;

        public int YearsEnrolled => DateTime.UtcNow.Year - EnrollmentDate.Year;

        public string FullAddress => string.Join(", ", new[] { HomeAddress, City, State, PostalCode }.Where(s => !string.IsNullOrWhiteSpace(s)));

        public bool HasContactInfo => !string.IsNullOrWhiteSpace(PhoneNumber) || !string.IsNullOrWhiteSpace(Email);

        public bool HasGuardianInfo => !string.IsNullOrWhiteSpace(GuardianName);

        public bool HasEmergencyContact => !string.IsNullOrWhiteSpace(EmergencyContactName) && !string.IsNullOrWhiteSpace(EmergencyContactPhone);

        // Private Helper Methods
        private void ValidateCanChangeStatus()
        {
            if (!IsActive && InactiveReason == StudentInactiveReason.Graduated)
                throw new InvalidOperationException("Cannot change status of graduated student");

            if (!IsActive && InactiveReason == StudentInactiveReason.Expelled)
                throw new InvalidOperationException("Cannot change status of expelled student");
        }

        private bool IsValidGradeProgression(Grade? currentGrade, Grade nextGrade)
        {
            if (currentGrade == null) return true;
            
            // Implement your school's grade progression rules
            // Example: Grade levels should increment by 1 or allow lateral moves within same level
            return nextGrade.Level?.LevelNumber >= currentGrade.Level?.LevelNumber;
        }

        private static int CalculateAge(DateTime dateOfBirth)
        {
            var today = DateTime.Today;
            var age = today.Year - dateOfBirth.Year;
            if (dateOfBirth.Date > today.AddYears(-age)) age--;
            return age;
        }

        private static bool IsValidSex(string sex)
        {
            if (string.IsNullOrWhiteSpace(sex))
                return false;

            var normalizedSex = sex.Trim().ToUpperInvariant();
            return normalizedSex == "MALE" || normalizedSex == "FEMALE";
        }



    }
}
