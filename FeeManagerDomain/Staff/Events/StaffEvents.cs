using FeeManagerDomain.Common.Events;
using FeeManagerDomain.Common.ValueObjects;
using FeeManagerDomain.Grades;
using MediatR;

namespace FeeManagerDomain.Staff.Events
{
    public class StaffCreatedEvent : DomainEvent, INotification
    {
        public StaffId StaffId { get; }
        public Name Name { get; }
        public StaffType StaffType { get; }

        public StaffCreatedEvent(StaffId staffId, Name name, StaffType staffType)
        {
            StaffId = staffId;
            Name = name;
            StaffType = staffType;
        }
    }

    public class StaffDeactivatedEvent : DomainEvent, INotification
    {
        public StaffId StaffId { get; }
        public Name Name { get; }
        public StaffInactiveReason Reason { get; }

        public StaffDeactivatedEvent(StaffId staffId, Name name, StaffInactiveReason reason)
        {
            StaffId = staffId;
            Name = name;
            Reason = reason;
        }
    }

    public class StaffUserAccountLinkedEvent : DomainEvent, INotification
    {
        public StaffId StaffId { get; }
        public int UserId { get; }

        public StaffUserAccountLinkedEvent(StaffId staffId, int userId)
        {
            StaffId = staffId;
            UserId = userId;
        }
    }

    public class TeacherAssignedToGradeEvent : DomainEvent, INotification
    {
        public StaffId StaffId { get; }
        public StaffNumber StaffNumber { get; }
        public Name Name { get; }
        public GradeId GradeId { get; }
        public bool IsClassTeacher { get; }

        public TeacherAssignedToGradeEvent(StaffId staffId, StaffNumber staffNumber, Name name, GradeId gradeId, bool isClassTeacher)
        {
            StaffId = staffId;
            StaffNumber = staffNumber;
            Name = name;
            GradeId = gradeId;
            IsClassTeacher = isClassTeacher;
        }
    }

    public class TeacherRemovedFromGradeEvent : DomainEvent, INotification
    {
        public StaffId StaffId { get; }
        public GradeId GradeId { get; }

        public TeacherRemovedFromGradeEvent(StaffId staffId, GradeId gradeId)
        {
            StaffId = staffId;
            GradeId = gradeId;
        }
    }
}
