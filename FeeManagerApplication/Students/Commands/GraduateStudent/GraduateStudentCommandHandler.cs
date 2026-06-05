using FeeManagerDomain.Common;
using FeeManagerDomain.Students;
using MediatR;

namespace FeeManagerApplication.Students.Commands.GraduateStudent
{
    public class GraduateStudentCommandHandler : IRequestHandler<GraduateStudentCommand, bool>
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IUnitOfWork _unitOfWork;

        public GraduateStudentCommandHandler(
            IStudentRepository studentRepository,
            IUnitOfWork unitOfWork)
        {
            _studentRepository = studentRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(GraduateStudentCommand request, CancellationToken cancellationToken)
        {
            var student = await _studentRepository.GetByIdAsync(request.StudentId)
                ?? throw new InvalidOperationException($"Student with ID {request.StudentId} not found");

            student.Graduate(request.Notes);

            await _studentRepository.UpdateAsync(student);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
