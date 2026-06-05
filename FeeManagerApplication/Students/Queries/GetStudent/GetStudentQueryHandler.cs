using FeeManagerApplication.Students.DTOs;
using FeeManagerDomain.Students;
using MediatR;

namespace FeeManagerApplication.Students.Queries.GetStudent
{
    public class GetStudentQueryHandler : IRequestHandler<GetStudentQuery, StudentDTO?>
    {
        private readonly IStudentRepository _studentRepository;

        public GetStudentQueryHandler(IStudentRepository studentRepository)
            => _studentRepository = studentRepository;

        public async Task<StudentDTO?> Handle(GetStudentQuery request, CancellationToken cancellationToken)
        {
            var student = await _studentRepository.GetByIdAsync(request.StudentId);
            return student == null ? null : MapToDTO(student);
        }

        internal static StudentDTO MapToDTO(Student student) => new()
        {
            ID = student.Id,
            AdmissionNumber = student.AdmissionNumber.Value,
            StudentNumber = student.StudentNumber.Value,
            FirstName = student.Name.FirstName,
            LastName = student.Name.LastName,
            Sex = student.Sex,
            DateOfBirth = student.DateOfBirth,
            GradeID = student.GradeId,
            GradeName = student.Grade?.GradeName,
            LevelName = student.Grade?.Level?.LevelName,
            GradePlacementDate = student.GradePlacementDate,
            IsActive = student.IsActive,
            InactiveReason = student.InactiveReason,
            InactiveDate = student.InactiveDate,
            InactiveNotes = student.InactiveNotes
        };
    }
}
