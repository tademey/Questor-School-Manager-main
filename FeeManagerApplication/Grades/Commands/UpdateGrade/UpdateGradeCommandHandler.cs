using FeeManagerApplication.Grades.Commands.CreateGrade;
using FeeManagerApplication.Grades.DTOs;
using FeeManagerDomain.Common;
using FeeManagerDomain.Grades;
using MediatR;

namespace FeeManagerApplication.Grades.Commands.UpdateGrade
{
    public class UpdateGradeCommandHandler : IRequestHandler<UpdateGradeCommand, GradeDTO>
    {
        private readonly IGradeRepository _gradeRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateGradeCommandHandler(IGradeRepository gradeRepository, IUnitOfWork unitOfWork)
        {
            _gradeRepository = gradeRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<GradeDTO> Handle(UpdateGradeCommand request, CancellationToken cancellationToken)
        {
            var grade = await _gradeRepository.GetGradeByIdAsync(new GradeId(request.GradeId))
                ?? throw new InvalidOperationException($"Grade with ID {request.GradeId} not found.");

            if (await _gradeRepository.GradeNameExistsExcludingCurrentAsync(request.GradeName, new GradeId(request.GradeId)))
                throw new InvalidOperationException($"A grade named '{request.GradeName}' already exists.");

            grade.UpdateDetails(request.GradeName, request.GradeNumber);

            if (grade.LevelId.Value != request.LevelId)
            {
                var newLevel = await _gradeRepository.GetLevelByIdAsync(new LevelId(request.LevelId))
                    ?? throw new InvalidOperationException($"Level with ID {request.LevelId} not found.");
                grade.MoveToLevel(newLevel);
            }

            if (grade.IsActive && !request.IsActive)
                grade.Deactivate();
            else if (!grade.IsActive && request.IsActive)
                grade.Activate();

            if (grade.MaxCapacity != request.MaxCapacity)
                grade.ChangeCapacity(request.MaxCapacity);

            await _gradeRepository.UpdateAsync(grade);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return CreateGradeCommandHandler.MapToDTO(grade);
        }
    }
}
