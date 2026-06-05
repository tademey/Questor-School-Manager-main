using FeeManagerDomain.Common;
using FeeManagerDomain.Students;
using MediatR;

namespace FeeManagerApplication.Students.Commands.BulkGraduateStudents
{
    public class BulkGraduateStudentsCommandHandler : IRequestHandler<BulkGraduateStudentsCommand, bool>
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IUnitOfWork _unitOfWork;

        public BulkGraduateStudentsCommandHandler(
            IStudentRepository studentRepository,
            IUnitOfWork unitOfWork)
        {
            _studentRepository = studentRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(BulkGraduateStudentsCommand request, CancellationToken cancellationToken)
        {
            var errors = new List<string>();

            foreach (var studentId in request.StudentIds)
            {
                var student = await _studentRepository.GetByIdAsync(new StudentId(studentId));
                if (student == null)
                {
                    errors.Add($"Student with ID {studentId} not found.");
                    continue;
                }

                try
                {
                    student.Graduate(request.Notes);
                    await _studentRepository.UpdateAsync(student);
                }
                catch (InvalidOperationException ex)
                {
                    errors.Add($"Could not graduate student {studentId}: {ex.Message}");
                }
            }

            if (errors.Count > 0)
                throw new InvalidOperationException(
                    $"Errors graduating {errors.Count} student(s):\n" + string.Join("\n", errors));

            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
