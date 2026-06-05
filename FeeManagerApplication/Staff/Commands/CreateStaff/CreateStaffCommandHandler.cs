using FeeManagerDomain.Common;
using FeeManagerDomain.Common.ValueObjects;
using FeeManagerDomain.Staff;
using FeeManagerDomain.Staff.Services;
using MediatR;

namespace FeeManagerApplication.Staff.Commands.CreateStaff
{
    public class CreateStaffCommandHandler : IRequestHandler<CreateStaffCommand, Guid>
    {
        private readonly IStaffRepository _staffRepository;
        private readonly IStaffNumberGenerator _staffNumberGenerator;
        private readonly IUnitOfWork _unitOfWork;

        public CreateStaffCommandHandler(
            IStaffRepository staffRepository,
            IStaffNumberGenerator staffNumberGenerator,
            IUnitOfWork unitOfWork)
        {
            _staffRepository = staffRepository;
            _staffNumberGenerator = staffNumberGenerator;
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> Handle(CreateStaffCommand request, CancellationToken cancellationToken)
        {
            var staffNumber = await _staffNumberGenerator.GenerateNextAsync();
            var name = Name.Create(request.FirstName, request.LastName);

            var staff = FeeManagerDomain.Staff.Staff.Create(
                name: name,
                sex: request.Sex,
                staffType: request.StaffType,
                employmentType: request.EmploymentType,
                dateOfEmployment: request.DateOfEmployment,
                tenantId: request.TenantId,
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

            staff.SetStaffNumber(staffNumber);

            await _staffRepository.AddAsync(staff);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return staff.Id.Value;
        }
    }
}
