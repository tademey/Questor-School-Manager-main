using FeeManagerDomain.Common.ValueObjects;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FeeManagerDomain.Finance.Services
{
    /// <summary>
    /// Domain service for managing bill assignments to students and grades.
    /// Contains business logic for assigning scheduled bills to students based on academic terms and grades.
    /// </summary>
    public interface IBillAssignmentService
    {
        /// <summary>
        /// Assigns scheduled bills to a student based on their grade and academic term.
        /// </summary>
        Task<BillAssignmentResult> AssignBillsToStudentAsync(string studentNumber, int academicTermId);

        /// <summary>
        /// Assigns scheduled bills to a student based on their grade and academic term with update options.
        /// </summary>
        Task<BillAssignmentResult> AssignBillsToStudentAsync(string studentNumber, int academicTermId, bool updateExisting, bool forceUpdate);

        /// <summary>
        /// Assigns scheduled bills to all students in a specific grade for an academic term.
        /// </summary>
        Task<BulkBillAssignmentResult> AssignScheduledBillsToGradeAsync(int gradeId, int academicTermId);

        /// <summary>
        /// Assigns scheduled bills to all students in a specific grade for an academic term with update options.
        /// </summary>
        Task<BulkBillAssignmentResult> AssignScheduledBillsToGradeAsync(int gradeId, int academicTermId, bool updateExisting, bool forceUpdate);

        /// <summary>
        /// Assigns scheduled bills to all active students for an academic term.
        /// </summary>
        Task<BulkBillAssignmentResult> AssignBillsToTermAsync(int academicTermId);

        /// <summary>
        /// Creates a custom bill assignment for a specific student.
        /// </summary>
        Task<BillAssignmentResult> AssignCustomBillAsync(string studentNumber, string description, 
            Money amount, int academicTermId, DateTime? dueDate = null);

        /// <summary>
        /// Assigns bills for all active service subscriptions of a student for an academic term.
        /// </summary>
        Task<BillAssignmentResult> AssignSubscribedServiceBillsToStudentAsync(string studentNumber, int academicTermId, DateTime? billingDate = null);

        /// <summary>
        /// Validates bill assignment prerequisites.
        /// </summary>
        Task<BillAssignmentValidationResult> ValidateBillAssignmentAsync(string studentNumber, int academicTermId);

        /// <summary>
        /// Updates the amount of an existing bill for a student in a specific term.
        /// Finds the bill by description and term, then updates its amount.
        /// </summary>
        Task UpdateBillAmountAsync(string studentNumber, int academicTermId, string billDescription, Money newAmount);
    }

    /// <summary>
    /// Result of bill assignment operation.
    /// </summary>
    public class BillAssignmentResult
    {
        public bool IsSuccessful { get; }
        public string StudentNumber { get; }
        public string Message { get; }
        public IReadOnlyList<AssignedBillInfo> AssignedBills { get; }
        public IReadOnlyList<string> Errors { get; }

        public BillAssignmentResult(bool isSuccessful, string studentNumber, string message, 
            IReadOnlyList<AssignedBillInfo> assignedBills, IReadOnlyList<string> errors)
        {
            IsSuccessful = isSuccessful;
            StudentNumber = studentNumber;
            Message = message;
            AssignedBills = assignedBills ?? new List<AssignedBillInfo>();
            Errors = errors ?? new List<string>();
        }

        public static BillAssignmentResult Success(string studentNumber, IReadOnlyList<AssignedBillInfo> bills)
        {
            return new BillAssignmentResult(true, studentNumber, $"Assigned {bills.Count} bills successfully", 
                bills, new List<string>());
        }

        public static BillAssignmentResult Success(string studentNumber, IReadOnlyList<AssignedBillInfo> bills, string message)
        {
            return new BillAssignmentResult(true, studentNumber, message, 
                bills, new List<string>());
        }

        public static BillAssignmentResult Failure(string message, IReadOnlyList<string>? errors = null)
        {
            return new BillAssignmentResult(false, string.Empty, message, 
                new List<AssignedBillInfo>(), errors ?? new List<string>());
        }
    }

    /// <summary>
    /// Result of bulk bill assignment operations.
    /// </summary>
    public class BulkBillAssignmentResult
    {
        public bool IsSuccessful { get; }
        public string Message { get; }
        public int TotalProcessed { get; }
        public int Successful { get; }
        public int Failed { get; }
        public IReadOnlyList<BillAssignmentResult> Results { get; }

        public BulkBillAssignmentResult(bool isSuccessful, string message, int totalProcessed, 
            int successful, int failed, IReadOnlyList<BillAssignmentResult> results)
        {
            IsSuccessful = isSuccessful;
            Message = message;
            TotalProcessed = totalProcessed;
            Successful = successful;
            Failed = failed;
            Results = results ?? new List<BillAssignmentResult>();
        }
    }

    /// <summary>
    /// Information about a bill that has been assigned to a student.
    /// </summary>
    public class AssignedBillInfo
    {
        public int BillId { get; }
        public string Description { get; }
        public Money Amount { get; }
        public DateTime DueDate { get; }

        public AssignedBillInfo(int billId, string description, Money amount, DateTime dueDate)
        {
            BillId = billId;
            Description = description;
            Amount = amount;
            DueDate = dueDate;
        }
    }

    /// <summary>
    /// Result of bill assignment validation.
    /// </summary>
    public class BillAssignmentValidationResult
    {
        public bool IsValid { get; }
        public string Message { get; }
        public IReadOnlyList<string> Errors { get; }

        public BillAssignmentValidationResult(bool isValid, string message, IReadOnlyList<string> errors)
        {
            IsValid = isValid;
            Message = message;
            Errors = errors ?? new List<string>();
        }
    }
}
