using FeeManagerDomain.Common;
using FeeManagerDomain.Common.ValueObjects;
using FeeManagerDomain.Grades;
using FeeManagerDomain.Students;
using FeeManagerDomain.Students.Services;
using MediatR;

namespace FeeManagerApplication.Students.Commands.CreateStudent
{
    public class CreateStudentCommandHandler : IRequestHandler<CreateStudentCommand, Guid>
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IGradeRepository _gradeRepository;
        private readonly IStudentNumberGenerator _studentNumberGenerator;
        private readonly IAdmissionNumberGenerator _admissionNumberGenerator;
        private readonly IUnitOfWork _unitOfWork;

        public CreateStudentCommandHandler(
            IStudentRepository studentRepository,
            IGradeRepository gradeRepository,
            IStudentNumberGenerator studentNumberGenerator,
            IAdmissionNumberGenerator admissionNumberGenerator,
            IUnitOfWork unitOfWork)
        {
            _studentRepository = studentRepository;
            _gradeRepository = gradeRepository;
            _studentNumberGenerator = studentNumberGenerator;
            _admissionNumberGenerator = admissionNumberGenerator;
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> Handle(CreateStudentCommand request, CancellationToken cancellationToken)
        {
            var grade = await _gradeRepository.GetGradeByIdAsync(new GradeId(request.GradeId))
                ?? throw new InvalidOperationException($"Grade with ID {request.GradeId} not found");

            var studentNumber = await _studentNumberGenerator.GenerateNextAsync();
            var admissionNumber = await _admissionNumberGenerator.GenerateNextAsync();
            var name = Name.Create(request.FirstName, request.LastName);

            var student = Student.Create(
                admissionNumber: admissionNumber,
                studentNumber: studentNumber,
                name: name,
                sex: request.Sex,
                dateOfBirth: request.DateOfBirth,
                gradeId: request.GradeId,
                grade: grade,
                tenantId: request.TenantId,
                phoneNumber: request.PhoneNumber,
                email: request.Email,
                homeAddress: request.HomeAddress,
                city: request.City,
                state: request.State,
                postalCode: request.PostalCode,
                guardianName: request.GuardianName,
                guardianRelationship: request.GuardianRelationship,
                guardianPhone: request.GuardianPhone,
                guardianEmail: request.GuardianEmail,
                guardianOccupation: request.GuardianOccupation,
                guardianWorkAddress: request.GuardianWorkAddress,
                religion: request.Religion,
                denomination: request.Denomination,
                emergencyContactName: request.EmergencyContactName,
                emergencyContactPhone: request.EmergencyContactPhone);

            await _studentRepository.AddAsync(student);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return student.Id.Value;
        }
    }
}
