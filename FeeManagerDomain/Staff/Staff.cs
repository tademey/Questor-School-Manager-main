using FeeManagerDomain.Common;
using FeeManagerDomain.Common.Events;
using FeeManagerDomain.Common.ValueObjects;
using FeeManagerDomain.Grades;
using FeeManagerDomain.Staff.Events;

namespace FeeManagerDomain.Staff
{
    /// <summary>
    /// Staff aggregate root. Represents both teaching and non-teaching school staff.
    /// </summary>
    public class Staff : IAggregateRoot
    {
        // Domain Events
        private readonly List<IDomainEvent> _domainEvents = new();
        public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();
        public void ClearDomainEvents() => _domainEvents.Clear();
        private void AddDomainEvent(IDomainEvent @event) => _domainEvents.Add(@event);

        // Grade assignments (teaching staff only)
        private readonly List<GradeAssignment> _gradeAssignments = new();
        public IReadOnlyCollection<GradeAssignment> GradeAssignments => _gradeAssignments.AsReadOnly();

        // Identity
        public StaffId Id { get; private set; }
        public int TenantId { get; private set; }
        public StaffNumber StaffNumber { get; private set; } = null!;
        public Name Name { get; private set; } = null!;

        // Personal
        public string Sex { get; private set; } = string.Empty;
        public DateTime? DateOfBirth { get; private set; }
        public string? PhoneNumber { get; private set; }
        public string? Email { get; private set; }
        public string? NationalIdNumber { get; private set; }

        // Address
        public string? StreetAddress { get; private set; }
        public string? City { get; private set; }
        public string? State { get; private set; }
        public string? PostalCode { get; private set; }

        // Employment
        public StaffType StaffType { get; private set; }
        public StaffCategory? StaffCategory { get; private set; }
        public string? Department { get; private set; }
        public EmploymentType EmploymentType { get; private set; }
        public DateTime DateOfEmployment { get; private set; }
        public string? Qualification { get; private set; }

        // Status
        public bool IsActive { get; private set; }
        public StaffInactiveReason? InactiveReason { get; private set; }
        public DateTime? InactiveDate { get; private set; }
        public string? InactiveNotes { get; private set; }

        // Account link — nullable FK to ApplicationUser.Id
        public int? UserId { get; private set; }

        // Private EF Core constructor
        private Staff() { }

        public static Staff Create(
            Name name,
            string sex,
            StaffType staffType,
            EmploymentType employmentType,
            DateTime dateOfEmployment,
            int tenantId,
            StaffCategory? staffCategory = null,
            string? department = null,
            DateTime? dateOfBirth = null,
            string? phoneNumber = null,
            string? email = null,
            string? nationalIdNumber = null,
            string? streetAddress = null,
            string? city = null,
            string? state = null,
            string? postalCode = null,
            string? qualification = null)
        {
            if (name == null) throw new ArgumentNullException(nameof(name));
            if (tenantId <= 0) throw new ArgumentException("TenantId must be positive.", nameof(tenantId));
            if (string.IsNullOrWhiteSpace(sex)) throw new ArgumentException("Sex must be specified.", nameof(sex));
            if (dateOfEmployment == default) throw new ArgumentException("Date of employment must be provided.", nameof(dateOfEmployment));
            if (staffType == StaffType.NonTeaching && staffCategory == null)
                throw new ArgumentException("StaffCategory is required for non-teaching staff.", nameof(staffCategory));

            var staff = new Staff
            {
                Id = StaffId.New(),
                TenantId = tenantId,
                Name = name,
                Sex = sex.Trim(),
                StaffType = staffType,
                EmploymentType = employmentType,
                DateOfEmployment = dateOfEmployment.Kind == DateTimeKind.Unspecified
                    ? DateTime.SpecifyKind(dateOfEmployment, DateTimeKind.Utc)
                    : dateOfEmployment.ToUniversalTime(),
                StaffCategory = staffCategory,
                Department = department,
                DateOfBirth = dateOfBirth.HasValue
                    ? (dateOfBirth.Value.Kind == DateTimeKind.Unspecified
                        ? DateTime.SpecifyKind(dateOfBirth.Value, DateTimeKind.Utc)
                        : dateOfBirth.Value.ToUniversalTime())
                    : null,
                PhoneNumber = phoneNumber,
                Email = email,
                NationalIdNumber = nationalIdNumber,
                StreetAddress = streetAddress,
                City = city,
                State = state,
                PostalCode = postalCode,
                Qualification = qualification,
                IsActive = true
            };

            staff.AddDomainEvent(new StaffCreatedEvent(staff.Id, staff.Name, staff.StaffType));

            return staff;
        }

        /// <summary>
        /// Sets the staff number. Called by the command handler after generation.
        /// </summary>
        public void SetStaffNumber(StaffNumber staffNumber)
        {
            if (staffNumber == null) throw new ArgumentNullException(nameof(staffNumber));
            StaffNumber = staffNumber;
        }

        public void UpdateDetails(
            Name name,
            string sex,
            StaffType staffType,
            EmploymentType employmentType,
            DateTime dateOfEmployment,
            StaffCategory? staffCategory = null,
            string? department = null,
            DateTime? dateOfBirth = null,
            string? phoneNumber = null,
            string? email = null,
            string? nationalIdNumber = null,
            string? streetAddress = null,
            string? city = null,
            string? state = null,
            string? postalCode = null,
            string? qualification = null)
        {
            if (name == null) throw new ArgumentNullException(nameof(name));
            if (string.IsNullOrWhiteSpace(sex)) throw new ArgumentException("Sex must be specified.", nameof(sex));
            if (staffType == StaffType.NonTeaching && staffCategory == null)
                throw new ArgumentException("StaffCategory is required for non-teaching staff.", nameof(staffCategory));

            Name = name;
            Sex = sex.Trim();
            StaffType = staffType;
            EmploymentType = employmentType;
            DateOfEmployment = dateOfEmployment.Kind == DateTimeKind.Unspecified
                ? DateTime.SpecifyKind(dateOfEmployment, DateTimeKind.Utc)
                : dateOfEmployment.ToUniversalTime();
            StaffCategory = staffCategory;
            Department = department;
            DateOfBirth = dateOfBirth.HasValue
                ? (dateOfBirth.Value.Kind == DateTimeKind.Unspecified
                    ? DateTime.SpecifyKind(dateOfBirth.Value, DateTimeKind.Utc)
                    : dateOfBirth.Value.ToUniversalTime())
                : null;
            PhoneNumber = phoneNumber;
            Email = email;
            NationalIdNumber = nationalIdNumber;
            StreetAddress = streetAddress;
            City = city;
            State = state;
            PostalCode = postalCode;
            Qualification = qualification;
        }

        public void Activate()
        {
            if (IsActive) return;
            IsActive = true;
            InactiveReason = null;
            InactiveDate = null;
            InactiveNotes = null;
        }

        public void Deactivate(StaffInactiveReason reason, string? notes = null)
        {
            if (!IsActive) return;
            IsActive = false;
            InactiveReason = reason;
            InactiveDate = DateTime.UtcNow;
            InactiveNotes = notes;
            AddDomainEvent(new StaffDeactivatedEvent(Id, Name, reason));
        }

        /// <summary>
        /// Assigns this teaching staff member to a grade.
        /// </summary>
        public void AssignToGrade(GradeId gradeId, bool isClassTeacher)
        {
            if (StaffType != StaffType.Teaching)
                throw new InvalidOperationException("Only teaching staff can be assigned to grades.");

            if (_gradeAssignments.Any(a => a.GradeId == gradeId.Value))
                throw new InvalidOperationException("Staff member is already assigned to this grade.");

            var assignment = GradeAssignment.Assign(Id, gradeId, isClassTeacher, TenantId);
            _gradeAssignments.Add(assignment);

            AddDomainEvent(new TeacherAssignedToGradeEvent(Id, StaffNumber, Name, gradeId, isClassTeacher));
        }

        /// <summary>
        /// Removes this staff member from a grade assignment.
        /// </summary>
        public void RemoveFromGrade(GradeId gradeId)
        {
            var assignment = _gradeAssignments.FirstOrDefault(a => a.GradeId == gradeId.Value)
                ?? throw new InvalidOperationException("Staff member is not assigned to this grade.");

            _gradeAssignments.Remove(assignment);
            AddDomainEvent(new TeacherRemovedFromGradeEvent(Id, gradeId));
        }

        /// <summary>
        /// Designates this staff member as the class teacher for a grade they are already assigned to.
        /// Caller is responsible for clearing the previous class teacher's flag before calling this.
        /// </summary>
        public void SetAsClassTeacher(GradeId gradeId)
        {
            var assignment = _gradeAssignments.FirstOrDefault(a => a.GradeId == gradeId.Value)
                ?? throw new InvalidOperationException("Staff member is not assigned to this grade. Assign them first.");

            assignment.SetClassTeacher(true);
        }

        /// <summary>
        /// Clears the class teacher designation for a grade (used when a new class teacher is being set).
        /// </summary>
        public void ClearClassTeacher(GradeId gradeId)
        {
            var assignment = _gradeAssignments.FirstOrDefault(a => a.GradeId == gradeId.Value);
            assignment?.SetClassTeacher(false);
        }

        /// <summary>
        /// Links this staff record to an Identity login account.
        /// </summary>
        public void LinkUserAccount(int userId)
        {
            if (userId <= 0) throw new ArgumentException("UserId must be positive.", nameof(userId));
            if (UserId.HasValue) throw new InvalidOperationException("A user account is already linked to this staff record.");
            UserId = userId;
            AddDomainEvent(new StaffUserAccountLinkedEvent(Id, userId));
        }

        public void UnlinkUserAccount()
        {
            UserId = null;
        }
    }
}
