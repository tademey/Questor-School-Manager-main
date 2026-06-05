namespace FeeManagerApplication.Students.DTOs
{
    public class BulkSubscriptionBillAssignmentResult
    {
        public bool IsSuccessful { get; set; }
        public string Message { get; set; }
        public int TotalProcessed { get; set; }
        public int SuccessCount { get; set; }
        public int FailureCount { get; set; }
        public List<string> DetailedResults { get; set; }

        public BulkSubscriptionBillAssignmentResult(bool isSuccessful, string message, int totalProcessed, 
            int successCount, int failureCount, List<string> detailedResults)
        {
            IsSuccessful = isSuccessful;
            Message = message;
            TotalProcessed = totalProcessed;
            SuccessCount = successCount;
            FailureCount = failureCount;
            DetailedResults = detailedResults;
        }
    }
}
