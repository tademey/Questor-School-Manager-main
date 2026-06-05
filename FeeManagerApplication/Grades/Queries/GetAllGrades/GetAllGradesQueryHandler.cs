using FeeManagerApplication.Grades.Commands.CreateGrade;
using FeeManagerApplication.Grades.DTOs;
using FeeManagerDomain.Grades;
using MediatR;

namespace FeeManagerApplication.Grades.Queries.GetAllGrades
{
    public class GetAllGradesQueryHandler : IRequestHandler<GetAllGradesQuery, IReadOnlyList<GradeDTO>>
    {
        private readonly IGradeRepository _gradeRepository;

        public GetAllGradesQueryHandler(IGradeRepository gradeRepository)
            => _gradeRepository = gradeRepository;

        public async Task<IReadOnlyList<GradeDTO>> Handle(GetAllGradesQuery request, CancellationToken cancellationToken)
        {
            IEnumerable<Grade> grades;

            if (request.LevelId.HasValue)
                grades = await _gradeRepository.GetGradesByLevelAsync(new LevelId(request.LevelId.Value));
            else
                grades = await _gradeRepository.GetGradesAsync();

            return grades.Select(CreateGradeCommandHandler.MapToDTO).ToList();
        }
    }
}
