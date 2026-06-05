namespace FeeManagerApplication.Finance.BillSchedulling.DTOs
{
    public class UpdateBillItemDTO
    {
        public Guid Id { get; set; }
        public string BillCode { get; set; } = string.Empty;
        public string BillName { get; set; } = string.Empty;
        public string? BillDescription { get; set; }
        public int AllocationPriority { get; set; }
    }
}
