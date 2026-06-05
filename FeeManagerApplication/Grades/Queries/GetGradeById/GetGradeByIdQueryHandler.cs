using FeeManagerApplication.Grades.Commands.CreateGrade;
using FeeManagerApplication.Grades.DTOs;
using FeeManagerDomain.Grades;
using MediatR;

namespace FeeManagerApplication.Grades.Queries.GetGradeById
{
    public class GetGradeByIdQueryHandler : IRequestHandler<GetGradeByIdQuery, GradeDTO?>
    {
        private readonly IGradeRepository _gradeRepository;

        public GetGradeByIdQueryHandler(IGradeRepository gradeRepository)
            => _gradeRepository = gradeRepository;

        public async Task<GradeDTO?> Handle(GetGradeByIdQuery request, CancellationToken cancellationToken)
        {
            var grade = await _gradeRepository.GetGradeByIdAsync(new GradeId(request.GradeId));
            return grade == null ? null : CreateGradeCommandHandler.MapToDTO(grade);
        }
    }
}
