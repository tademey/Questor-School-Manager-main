using FeeManagerDomain.Common;
using FeeManagerDomain.Common.ValueObjects;
using FeeManagerDomain.Students;
using MediatR;

namespace FeeManagerApplication.Students.Commands.UpdateStudent
{
    public class UpdateStudentCommandHandler : IRequestHandler<UpdateStudentCommand, bool>
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateStudentCommandHandler(
            IStudentRepository studentRepository,
            IUnitOfWork unitOfWork)
        {
            _studentRepository = studentRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(UpdateStudentCommand request, CancellationToken cancellationToken)
        {
            var student = await _studentRepository.GetByIdAsync(request.StudentId)
                ?? throw new InvalidOperationException($"Student with ID {request.StudentId} not found");

            var name = Name.Create(request.FirstName, request.LastName);

            student.UpdatePersonalInfo(name, request.Sex, request.DateOfBirth);

            student.UpdateContactInfo(
                request.PhoneNumber, request.Email,
                request.EmergencyContactName, request.EmergencyContactPhone);

            student.UpdateAddress(request.HomeAddress, request.City, request.State, request.PostalCode);

            student.UpdateGuardianInfo(
                request.GuardianName, request.GuardianRelationship,
                request.GuardianPhone, request.GuardianEmail,
                request.GuardianOccupation, request.GuardianWorkAddress);

            student.UpdateReligiousInfo(request.Religion, request.Denomination);

            await _studentRepository.UpdateAsync(student);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
