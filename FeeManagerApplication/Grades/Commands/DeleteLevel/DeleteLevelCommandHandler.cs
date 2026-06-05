using FeeManagerDomain.Common;
using FeeManagerDomain.Grades;
using MediatR;

namespace FeeManagerApplication.Grades.Commands.DeleteLevel
{
    public class DeleteLevelCommandHandler : IRequestHandler<DeleteLevelCommand, bool>
    {
        private readonly IGradeRepository _gradeRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteLevelCommandHandler(IGradeRepository gradeRepository, IUnitOfWork unitOfWork)
        {
            _gradeRepository = gradeRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(DeleteLevelCommand request, CancellationToken cancellationToken)
        {
            await _gradeRepository.DeleteLevelAsync(new LevelId(request.LevelId));
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
