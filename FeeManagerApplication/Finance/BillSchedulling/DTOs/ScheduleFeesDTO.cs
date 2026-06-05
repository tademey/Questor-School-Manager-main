using System.ComponentModel.DataAnnotations;

namespace FeeManagerApplication.Finance.BillSchedulling.DTOs
{
    /// <summary>
    /// DTO for scheduling fees - contains bill schedules and target grades
    /// </summary>
    public class ScheduleFeesDTO
    {
        [Required]
        public List<BillScheduleMiniDTO> BillSchedules { get; set; } = new List<BillScheduleMiniDTO>();
        
        [Required]
        public List<Guid> GradeIds { get; set; } = new List<Guid>();

        public void AddBillSchedule(BillScheduleMiniDTO billSchedule)
        {
            BillSchedules.Add(billSchedule);
        }

        public void AddGrade(Guid gradeId)
        {
            GradeIds.Add(gradeId);
        }
    }

    /// <summary>
    /// ViewModel for the bill schedule form
    /// Based on the VBA Form_FeesScheduler pattern
    /// </summary>
    public class BillScheduleFormViewModel
    {
        // Current entry fields
        public Guid? SelectedBillItemId { get; set; }
        public string BillCode { get; set; } = string.Empty;
        public string BillName { get; set; } = string.Empty;
        public decimal Amount { get; set; }

        // Temporary schedule items (grid data)
        public List<BillScheduleMiniDTO> TempScheduleItems { get; set; } = new();

        // Selected grades
        public List<Guid> SelectedGradeIds { get; set; } = new();

        // Session identifier for temporary data
        public string SessionId { get; set; } = Guid.NewGuid().ToString();
    }
}
