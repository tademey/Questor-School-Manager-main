using FeeManagerDomain.Common;
using FeeManagerDomain.Grades;
using MediatR;

namespace FeeManagerApplication.Grades.Commands.DeleteGrade
{
    public class DeleteGradeCommandHandler : IRequestHandler<DeleteGradeCommand, bool>
    {
        private readonly IGradeRepository _gradeRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteGradeCommandHandler(IGradeRepository gradeRepository, IUnitOfWork unitOfWork)
        {
            _gradeRepository = gradeRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(DeleteGradeCommand request, CancellationToken cancellationToken)
        {
            var gradeId = new GradeId(request.GradeId);

            if (await _gradeRepository.HasStudentsEnrolledAsync(gradeId))
                throw new InvalidOperationException("Cannot delete a grade that has students enrolled. Move the students first.");

            await _gradeRepository.DeleteAsync(gradeId);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
