using System;
using System.Collections.Generic;
using FeeManagerDomain.Common.Events;
using MediatR;

namespace FeeManagerDomain.Grades.Events
{
    /// <summary>
    /// Domain event raised when a new grade is created.
    /// </summary>
    public class GradeCreatedEvent : DomainEvent, INotification
    {
        public GradeId GradeId { get; }
        public string GradeName { get; }
        public int GradeNumber { get; }
        public LevelId LevelId { get; }
        public string LevelName { get; }

        public GradeCreatedEvent(GradeId gradeId, string gradeName, int gradeNumber, LevelId levelId, string levelName)
        {
            GradeId = gradeId;
            GradeName = gradeName;
            GradeNumber = gradeNumber;
            LevelId = levelId;
            LevelName = levelName;
        }
    }

    /// <summary>
    /// Domain event raised when a grade's status changes.
    /// </summary>
    public class GradeStatusChangedEvent : DomainEvent, INotification
    {
        public GradeId GradeId { get; }
        public string GradeName { get; }
        public bool IsActive { get; }
        public string Reason { get; }

        public GradeStatusChangedEvent(GradeId gradeId, string gradeName, bool isActive, string reason)
        {
            GradeId = gradeId;
            GradeName = gradeName;
            IsActive = isActive;
            Reason = reason;
        }
    }

    /// <summary>
    /// Domain event raised when a grade's capacity is changed.
    /// </summary>
    public class GradeCapacityChangedEvent : DomainEvent, INotification
    {
        public GradeId GradeId { get; }
        public string GradeName { get; }
        public int PreviousCapacity { get; }
        public int NewCapacity { get; }

        public GradeCapacityChangedEvent(GradeId gradeId, string gradeName, int previousCapacity, int newCapacity)
        {
            GradeId = gradeId;
            GradeName = gradeName;
            PreviousCapacity = previousCapacity;
            NewCapacity = newCapacity;
        }
    }
}
