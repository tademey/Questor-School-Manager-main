using FeeManagerDomain.Common.Events;
using FeeManagerDomain.Common.ValueObjects;
using FeeManagerDomain.Grades;
using MediatR;

namespace FeeManagerDomain.Students.Events
{
    public class StudentEnrolledEvent : DomainEvent, INotification
    {
        public StudentId StudentId { get; }
       

        public StudentEnrolledEvent(StudentId studentId, StudentNumber studentNumber, AdmissionNumber admissionNumber, 
            Name studentName, GradeId gradeId, string gradeName)
        {
            StudentId = studentId;
        }
    }

    public class StudentGradeChangedEvent : DomainEvent, INotification
    {
        public StudentId StudentId { get; }
        public StudentNumber StudentNumber { get; }
        public GradeId PreviousGradeId { get; }
        public GradeId NewGradeId { get; }
        public string PreviousGradeName { get; }
        public string NewGradeName { get; }

        public StudentGradeChangedEvent(StudentId studentId, StudentNumber studentNumber, 
            GradeId previousGradeId, GradeId newGradeId, string previousGradeName, string newGradeName)
        {
            StudentId = studentId;
            StudentNumber = studentNumber;
            PreviousGradeId = previousGradeId;
            NewGradeId = newGradeId;
            PreviousGradeName = previousGradeName;
            NewGradeName = newGradeName;
        }
    }

    public class StudentStatusChangedEvent : DomainEvent, INotification
    {
        public StudentId StudentId { get; }
        public StudentNumber StudentNumber { get; }
        public Name StudentName { get; }
        public bool IsActive { get; }
        public string Reason { get; }

        public StudentStatusChangedEvent(StudentId studentId, StudentNumber studentNumber, Name studentName, 
            bool isActive, string reason)
        {
            StudentId = studentId;
            StudentNumber = studentNumber;
            StudentName = studentName;
            IsActive = isActive;
            Reason = reason;
        }
    }

    public class StudentGraduatedEvent : DomainEvent, INotification
    {
        public StudentId StudentId { get; }
        public StudentNumber StudentNumber { get; }
        public Name StudentName { get; }
        public GradeId CompletedGradeId { get; }
        public string CompletedGradeName { get; }
        public DateTime GraduationDate { get; }

        public StudentGraduatedEvent(StudentId studentId, StudentNumber studentNumber, Name studentName,
            GradeId completedGradeId, string completedGradeName, DateTime graduationDate)
        {
            StudentId = studentId;
            StudentNumber = studentNumber;
            StudentName = studentName;
            CompletedGradeId = completedGradeId;
            CompletedGradeName = completedGradeName;
            GraduationDate = graduationDate;
        }
    }

    public class StudentPromotedEvent : DomainEvent, INotification
    {
        public StudentId StudentId { get; }
        public StudentNumber StudentNumber { get; }
        public Name StudentName { get; }
        public GradeId FromGradeId { get; }
        public GradeId ToGradeId { get; }
        public string FromGradeName { get; }
        public string ToGradeName { get; }
        public DateTime PromotionDate { get; }

        public StudentPromotedEvent(StudentId studentId, StudentNumber studentNumber, Name studentName,
            GradeId fromGradeId, GradeId toGradeId, string fromGradeName, string toGradeName, DateTime promotionDate)
        {
            StudentId = studentId;
            StudentNumber = studentNumber;
            StudentName = studentName;
            FromGradeId = fromGradeId;
            ToGradeId = toGradeId;
            FromGradeName = fromGradeName;
            ToGradeName = toGradeName;
            PromotionDate = promotionDate;
        }
    }
}
