using FeeManagerApplication.Grades.DTOs;
using FeeManagerDomain.Common;
using FeeManagerDomain.Grades;
using FeeManagerInfrastructure.Tenancy;
using MediatR;

namespace FeeManagerApplication.Grades.Commands.CreateGrade
{
    public class CreateGradeCommandHandler : IRequestHandler<CreateGradeCommand, GradeDTO>
    {
        private readonly IGradeRepository _gradeRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITenantContext _tenantContext;

        public CreateGradeCommandHandler(
            IGradeRepository gradeRepository,
            IUnitOfWork unitOfWork,
            ITenantContext tenantContext)
        {
            _gradeRepository = gradeRepository;
            _unitOfWork = unitOfWork;
            _tenantContext = tenantContext;
        }

        public async Task<GradeDTO> Handle(CreateGradeCommand request, CancellationToken cancellationToken)
        {
            var tenantId = _tenantContext.CurrentTenantId
                ?? throw new InvalidOperationException("No tenant context available");

            if (await _gradeRepository.GradeNameExistsAsync(request.GradeName))
                throw new InvalidOperationException($"A grade named '{request.GradeName}' already exists.");

            var level = await _gradeRepository.GetLevelByIdAsync(new LevelId(request.LevelId))
                ?? throw new InvalidOperationException($"Level with ID {request.LevelId} not found.");

            var grade = Grade.Create(request.GradeNumber, request.GradeName, level, tenantId, request.MaxCapacity);

            await _gradeRepository.AddAsync(grade);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return MapToDTO(grade);
        }

        internal static GradeDTO MapToDTO(Grade grade) => new()
        {
            Id = grade.Id.Value,
            GradeNumber = grade.GradeNumber,
            GradeName = grade.GradeName,
            LevelId = grade.LevelId.Value,
            LevelName = grade.Level?.LevelName ?? string.Empty,
            LevelNumber = grade.Level?.LevelNumber ?? 0,
            IsActive = grade.IsActive,
            MaxCapacity = grade.MaxCapacity,
            CurrentEnrollment = grade.CurrentEnrollment,
            TenantId = grade.TenantId,
            CreatedDate = grade.CreatedDate
        };
    }
}
