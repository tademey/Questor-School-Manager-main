using FeeManagerDomain.Common;
using FeeManagerDomain.Common.ValueObjects;
using FeeManagerDomain.Staff;
using MediatR;

namespace FeeManagerApplication.Staff.Commands.UpdateStaff
{
    public class UpdateStaffCommandHandler : IRequestHandler<UpdateStaffCommand, bool>
    {
        private readonly IStaffRepository _staffRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateStaffCommandHandler(IStaffRepository staffRepository, IUnitOfWork unitOfWork)
        {
            _staffRepository = staffRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(UpdateStaffCommand request, CancellationToken cancellationToken)
        {
            var staff = await _staffRepository.GetByIdAsync(new StaffId(request.StaffId))
                ?? throw new InvalidOperationException($"Staff member with ID {request.StaffId} not found.");

            var name = Name.Create(request.FirstName, request.LastName);

            staff.UpdateDetails(
                name: name,
                sex: request.Sex,
                staffType: request.StaffType,
                employmentType: request.EmploymentType,
                dateOfEmployment: request.DateOfEmployment,
                staffCategory: request.StaffCategory,
                department: request.Department,
                dateOfBirth: request.DateOfBirth,
                phoneNumber: request.PhoneNumber,
                email: request.Email,
                nationalIdNumber: request.NationalIdNumber,
                streetAddress: request.StreetAddress,
                city: request.City,
                state: request.State,
                postalCode: request.PostalCode,
                qualification: request.Qualification
            );

            await _staffRepository.UpdateAsync(staff);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
