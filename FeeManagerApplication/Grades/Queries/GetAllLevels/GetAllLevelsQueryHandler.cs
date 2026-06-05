using FeeManagerApplication.Grades.Commands.CreateLevel;
using FeeManagerApplication.Grades.DTOs;
using FeeManagerDomain.Grades;
using MediatR;

namespace FeeManagerApplication.Grades.Queries.GetAllLevels
{
    public class GetAllLevelsQueryHandler : IRequestHandler<GetAllLevelsQuery, IReadOnlyList<LevelDTO>>
    {
        private readonly IGradeRepository _gradeRepository;

        public GetAllLevelsQueryHandler(IGradeRepository gradeRepository)
            => _gradeRepository = gradeRepository;

        public async Task<IReadOnlyList<LevelDTO>> Handle(GetAllLevelsQuery request, CancellationToken cancellationToken)
        {
            var levels = await _gradeRepository.GetLevelsAsync();
            return levels.Select(CreateLevelCommandHandler.MapToDTO).ToList();
        }
    }
}
