using FeeManagerDomain.Common;
using FeeManagerDomain.Grades;
using FeeManagerDomain.Students;
using MediatR;

namespace FeeManagerApplication.Students.Commands.ChangeStudentGrade
{
    public class ChangeStudentGradeCommandHandler : IRequestHandler<ChangeStudentGradeCommand, bool>
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IGradeRepository _gradeRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ChangeStudentGradeCommandHandler(
            IStudentRepository studentRepository,
            IGradeRepository gradeRepository,
            IUnitOfWork unitOfWork)
        {
            _studentRepository = studentRepository;
            _gradeRepository = gradeRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(ChangeStudentGradeCommand request, CancellationToken cancellationToken)
        {
            var student = await _studentRepository.GetByIdAsync(request.StudentId)
                ?? throw new InvalidOperationException($"Student with ID {request.StudentId} not found");

            var newGrade = await _gradeRepository.GetGradeByIdAsync(new GradeId(request.NewGradeId))
                ?? throw new InvalidOperationException($"Grade with ID {request.NewGradeId} not found");

            student.ChangeGrade(newGrade);

            await _studentRepository.UpdateAsync(student);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
