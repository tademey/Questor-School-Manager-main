using FeeManagerDomain.Common;
using FeeManagerDomain.Staff;
using MediatR;

namespace FeeManagerApplication.Staff.Commands.ActivateStaff
{
    public class ActivateStaffCommandHandler : IRequestHandler<ActivateStaffCommand, bool>
    {
        private readonly IStaffRepository _staffRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ActivateStaffCommandHandler(IStaffRepository staffRepository, IUnitOfWork unitOfWork)
        {
            _staffRepository = staffRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(ActivateStaffCommand request, CancellationToken cancellationToken)
        {
            var staff = await _staffRepository.GetByIdAsync(new StaffId(request.StaffId))
                ?? throw new InvalidOperationException($"Staff member with ID {request.StaffId} not found.");

            staff.Activate();

            await _staffRepository.UpdateAsync(staff);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
