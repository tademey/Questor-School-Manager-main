namespace FeeManagerDomain.Staff.Services
{
    public interface IStaffNumberGenerator
    {
        Task<StaffNumber> GenerateNextAsync();
        Task<bool> IsAvailableAsync(StaffNumber staffNumber);
    }

    public class StaffNumberGenerator : IStaffNumberGenerator
    {
        private readonly IStaffRepository _staffRepository;

        public StaffNumberGenerator(IStaffRepository staffRepository)
        {
            _staffRepository = staffRepository ?? throw new ArgumentNullException(nameof(staffRepository));
        }

        public async Task<StaffNumber> GenerateNextAsync()
        {
            var highestSequence = await _staffRepository.GetHighestStaffNumberSequenceAsync();
            var nextSequence = highestSequence + 1;

            if (nextSequence > 9999)
                throw new InvalidOperationException("Maximum staff numbers reached. Cannot generate more than 9999 staff records.");

            var staffNumber = StaffNumber.Generate(nextSequence);

            if (!await IsAvailableAsync(staffNumber))
                throw new InvalidOperationException($"Generated staff number {staffNumber} is already in use. This indicates a concurrency issue.");

            return staffNumber;
        }

        public async Task<bool> IsAvailableAsync(StaffNumber staffNumber)
        {
            if (staffNumber == null) return false;
            var existing = await _staffRepository.GetByStaffNumberAsync(staffNumber.Value);
            return existing == null;
        }
    }
}
