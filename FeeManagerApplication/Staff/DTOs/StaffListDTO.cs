using FeeManagerDomain.Staff;

namespace FeeManagerApplication.Staff.DTOs
{
    public class StaffListDTO
    {
        public IReadOnlyList<StaffDTO> Items { get; set; } = Array.Empty<StaffDTO>();
        public int TotalCount { get; set; }
        public int ActiveCount { get; set; }
        public int InactiveCount { get; set; }
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; }
        public bool HasPreviousPage => CurrentPage > 1;
        public bool HasNextPage => CurrentPage < TotalPages;
    }

    public class StaffFilterDTO
    {
        public StaffType? StaffType { get; set; }
        public StaffCategory? StaffCategory { get; set; }
        public bool? IsActive { get; set; }
        public string? SearchText { get; set; }
        public string SortBy { get; set; } = "LastName";
        public bool SortDescending { get; set; } = false;
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 50;
    }

    public class DeactivateStaffDTO
    {
        public Guid StaffId { get; set; }
        public StaffInactiveReason Reason { get; set; }
        public string? Notes { get; set; }
    }
}
