using FeeManagerApplication.Grades.Commands.CreateLevel;
using FeeManagerApplication.Grades.DTOs;
using FeeManagerDomain.Common;
using FeeManagerDomain.Grades;
using MediatR;

namespace FeeManagerApplication.Grades.Commands.UpdateLevel
{
    public class UpdateLevelCommandHandler : IRequestHandler<UpdateLevelCommand, LevelDTO>
    {
        private readonly IGradeRepository _gradeRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateLevelCommandHandler(IGradeRepository gradeRepository, IUnitOfWork unitOfWork)
        {
            _gradeRepository = gradeRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<LevelDTO> Handle(UpdateLevelCommand request, CancellationToken cancellationToken)
        {
            var level = await _gradeRepository.GetLevelByIdAsync(new LevelId(request.LevelId))
                ?? throw new InvalidOperationException($"Level with ID {request.LevelId} not found.");

            level.LevelName = request.LevelName;
            level.IsActive = request.IsActive;

            await _gradeRepository.UpdateLevelAsync(level);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return CreateLevelCommandHandler.MapToDTO(level);
        }
    }
}
