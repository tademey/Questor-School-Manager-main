using FeeManagerApplication.Grades.DTOs;
using FeeManagerDomain.Common;
using FeeManagerDomain.Grades;
using FeeManagerInfrastructure.Tenancy;
using MediatR;

namespace FeeManagerApplication.Grades.Commands.CreateLevel
{
    public class CreateLevelCommandHandler : IRequestHandler<CreateLevelCommand, LevelDTO>
    {
        private readonly IGradeRepository _gradeRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITenantContext _tenantContext;

        public CreateLevelCommandHandler(
            IGradeRepository gradeRepository,
            IUnitOfWork unitOfWork,
            ITenantContext tenantContext)
        {
            _gradeRepository = gradeRepository;
            _unitOfWork = unitOfWork;
            _tenantContext = tenantContext;
        }

        public async Task<LevelDTO> Handle(CreateLevelCommand request, CancellationToken cancellationToken)
        {
            var tenantId = _tenantContext.CurrentTenantId
                ?? throw new InvalidOperationException("No tenant context available");

            var levelNumber = (int)request.LevelType;

            if (await _gradeRepository.LevelExistsAsync(levelNumber))
                throw new InvalidOperationException($"A level of type '{request.LevelType}' already exists.");

            var level = request.LevelType switch
            {
                LevelType.Preschool => Level.CreatePreschoolLevel(tenantId),
                LevelType.Primary => Level.CreatePrimaryLevel(tenantId),
                LevelType.JuniorHighSchool => Level.CreateJuniorHighSchoolLevel(tenantId),
                LevelType.SeniorHighSchool => Level.CreateSeniorHighSchoolLevel(tenantId),
                _ => throw new ArgumentOutOfRangeException(nameof(request.LevelType), "Unknown level type.")
            };

            await _gradeRepository.AddLevelAsync(level);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return MapToDTO(level);
        }

        internal static LevelDTO MapToDTO(Level level) => new()
        {
            Id = level.Id.Value,
            LevelNumber = level.LevelNumber,
            LevelName = level.LevelName,
            IsActive = level.IsActive,
            TenantId = level.TenantId
        };
    }
}
