using FeeManagerDomain.Grades;

namespace FeeManagerDomain.Staff
{
    /// <summary>
    /// Child entity of Staff representing an assignment of a teaching staff member to a grade.
    /// References GradeId by identity only — no navigation property.
    /// </summary>
    public class GradeAssignment
    {
        public Guid Id { get; private set; }
        public StaffId StaffId { get; private set; }
        public Guid GradeId { get; private set; }
        public bool IsClassTeacher { get; private set; }
        public DateTime AssignedDate { get; private set; }
        public int TenantId { get; private set; }

        // Private constructor for EF Core
        private GradeAssignment() { }

        public static GradeAssignment Assign(StaffId staffId, GradeId gradeId, bool isClassTeacher, int tenantId)
        {
            return new GradeAssignment
            {
                Id = Guid.CreateVersion7(),
                StaffId = staffId,
                GradeId = gradeId.Value,
                IsClassTeacher = isClassTeacher,
                AssignedDate = DateTime.UtcNow,
                TenantId = tenantId
            };
        }

        internal void SetClassTeacher(bool isClassTeacher)
        {
            IsClassTeacher = isClassTeacher;
        }
    }
}
