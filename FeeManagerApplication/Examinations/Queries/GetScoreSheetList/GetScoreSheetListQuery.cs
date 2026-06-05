using FeeManagerApplication.Examinations.DTOs;
using FeeManagerDomain.Examinations;
using MediatR;

namespace FeeManagerApplication.Examinations.Queries.GetScoreSheetList;

public record GetScoreSheetListQuery(Guid GradeId, Guid TermId) : IRequest<IEnumerable<ScoreSheetSummaryDTO>>;

public class GetScoreSheetListQueryHandler : IRequestHandler<GetScoreSheetListQuery, IEnumerable<ScoreSheetSummaryDTO>>
{
    private readonly ITermScoreSheetRepository _sheetRepository;
    private readonly ISubjectRepository _subjectRepository;

    public GetScoreSheetListQueryHandler(ITermScoreSheetRepository sheetRepository, ISubjectRepository subjectRepository)
    {
        _sheetRepository = sheetRepository;
        _subjectRepository = subjectRepository;
    }

    public async Task<IEnumerable<ScoreSheetSummaryDTO>> Handle(GetScoreSheetListQuery request, CancellationToken cancellationToken)
    {
        var sheets = (await _sheetRepository.GetAllForGradeTermAsync(request.GradeId, request.TermId)).ToList();
        var allSubjects = (await _subjectRepository.GetAllForTenantAsync())
            .ToDictionary(s => s.Id.Value);

        return sheets.Select(s =>
        {
            allSubjects.TryGetValue(s.SubjectId, out var subject);
            return new ScoreSheetSummaryDTO
            {
                Id = s.Id.Value,
                GradeId = s.GradeId,
                SubjectId = s.SubjectId,
                SubjectName = subject?.Name ?? "Unknown",
                SubjectCode = subject?.Code ?? string.Empty,
                TermId = s.TermId,
                Status = (int)s.Status,
                StatusName = s.Status.ToString(),
                CompletedStudents = s.CompletedScoreCount,
                TotalStudents = s.Scores.Count,
                SubmittedDate = s.SubmittedDate,
                LockedDate = s.LockedDate
            };
        });
    }
}
