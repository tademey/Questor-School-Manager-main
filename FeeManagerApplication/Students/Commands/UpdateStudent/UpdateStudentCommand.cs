using FeeManagerDomain.Students;
using MediatR;

namespace FeeManagerApplication.Students.Commands.UpdateStudent
{
    public record UpdateStudentCommand(
        StudentId StudentId,
        string FirstName,
        string LastName,
        string Sex,
        DateTime DateOfBirth,
        string? PhoneNumber = null,
        string? Email = null,
        string? HomeAddress = null,
        string? City = null,
        string? State = null,
        string? PostalCode = null,
        string? GuardianName = null,
        string? GuardianRelationship = null,
        string? GuardianPhone = null,
        string? GuardianEmail = null,
        string? GuardianOccupation = null,
        string? GuardianWorkAddress = null,
        string? Religion = null,
        string? Denomination = null,
        string? EmergencyContactName = null,
        string? EmergencyContactPhone = null
    ) : IRequest<bool>;
}
