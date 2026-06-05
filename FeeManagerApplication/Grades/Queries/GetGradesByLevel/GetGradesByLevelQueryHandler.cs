using FeeManagerApplication.Grades.Commands.CreateGrade;
using FeeManagerApplication.Grades.DTOs;
using FeeManagerDomain.Grades;
using MediatR;

namespace FeeManagerApplication.Grades.Queries.GetGradesByLevel
{
    public class GetGradesByLevelQueryHandler : IRequestHandler<GetGradesByLevelQuery, IReadOnlyList<GradeDTO>>
    {
        private readonly IGradeRepository _gradeRepository;

        public GetGradesByLevelQueryHandler(IGradeRepository gradeRepository)
            => _gradeRepository = gradeRepository;

        public async Task<IReadOnlyList<GradeDTO>> Handle(GetGradesByLevelQuery request, CancellationToken cancellationToken)
        {
            var grades = await _gradeRepository.GetGradesByLevelAsync(new LevelId(request.LevelId));
            return grades.Select(CreateGradeCommandHandler.MapToDTO).ToList();
        }
    }
}
