using MediatR;

namespace FeeManagerApplication.Staff.Commands.CreateStaff
{
    public record CreateStaffCommand(
        string FirstName,
        string LastName,
        string Sex,
        FeeManagerDomain.Staff.StaffType StaffType,
        FeeManagerDomain.Staff.EmploymentType EmploymentType,
        DateTime DateOfEmployment,
        int TenantId,
        FeeManagerDomain.Staff.StaffCategory? StaffCategory = null,
        string? Department = null,
        DateTime? DateOfBirth = null,
        string? PhoneNumber = null,
        string? Email = null,
        string? NationalIdNumber = null,
        string? StreetAddress = null,
        string? City = null,
        string? State = null,
        string? PostalCode = null,
        string? Qualification = null
    ) : IRequest<Guid>;
}
