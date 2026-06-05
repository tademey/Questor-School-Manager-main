using FeeManagerApplication.Grades.Commands.CreateLevel;
using FeeManagerApplication.Grades.DTOs;
using FeeManagerDomain.Grades;
using MediatR;

namespace FeeManagerApplication.Grades.Queries.GetLevelById
{
    public class GetLevelByIdQueryHandler : IRequestHandler<GetLevelByIdQuery, LevelDTO?>
    {
        private readonly IGradeRepository _gradeRepository;

        public GetLevelByIdQueryHandler(IGradeRepository gradeRepository)
            => _gradeRepository = gradeRepository;

        public async Task<LevelDTO?> Handle(GetLevelByIdQuery request, CancellationToken cancellationToken)
        {
            var level = await _gradeRepository.GetLevelByIdAsync(new LevelId(request.LevelId));
            return level == null ? null : CreateLevelCommandHandler.MapToDTO(level);
        }
    }
}
