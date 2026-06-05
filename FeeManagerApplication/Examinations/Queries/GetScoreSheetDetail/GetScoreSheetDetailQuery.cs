using FeeManagerApplication.Examinations.DTOs;
using FeeManagerDomain.Examinations;
using MediatR;

namespace FeeManagerApplication.Examinations.Queries.GetScoreSheetDetail;

public record GetScoreSheetDetailQuery(Guid GradeId, Guid SubjectId, Guid TermId) : IRequest<ScoreSheetDetailDTO?>;

public class GetScoreSheetDetailQueryHandler : IRequestHandler<GetScoreSheetDetailQuery, ScoreSheetDetailDTO?>
{
    private readonly ITermScoreSheetRepository _sheetRepository;
    private readonly ISubjectRepository _subjectRepository;

    public GetScoreSheetDetailQueryHandler(
        ITermScoreSheetRepository sheetRepository,
        ISubjectRepository subjectRepository)
    {
        _sheetRepository = sheetRepository;
        _subjectRepository = subjectRepository;
    }

    public async Task<ScoreSheetDetailDTO?> Handle(GetScoreSheetDetailQuery request, CancellationToken cancellationToken)
    {
        var sheet = await _sheetRepository.GetByGradeSubjectTermAsync(request.GradeId, request.SubjectId, request.TermId);
        if (sheet is null) return null;

        var subject = await _subjectRepository.GetByIdAsync(new SubjectId(request.SubjectId));

        var dto = new ScoreSheetDetailDTO
        {
            Id = sheet.Id.Value,
            GradeId = sheet.GradeId,
            SubjectId = sheet.SubjectId,
            SubjectName = subject?.Name ?? "Unknown",
            SubjectCode = subject?.Code ?? string.Empty,
            TermId = sheet.TermId,
            Status = (int)sheet.Status,
            StatusName = sheet.Status.ToString(),
            CompletedStudents = sheet.CompletedScoreCount,
            TotalStudents = sheet.Scores.Count,
            SubmittedDate = sheet.SubmittedDate,
            LockedDate = sheet.LockedDate,
            HasComponents = subject?.ExamConfig.HasComponents ?? false,
            ClassScoreMaxMark = subject?.ExamConfig.ClassScoreMaxMark ?? 30m,
            ExamScoreMaxMark = subject?.ExamConfig.ExamScoreMaxMark ?? 70m,
            ComponentDefs = subject?.ComponentDefs
                .Select(c => new ComponentDefDTO { Id = c.Id, Name = c.Name, MaxMark = c.MaxMark, SortOrder = c.SortOrder })
                .ToList() ?? new(),
            Scores = sheet.Scores.Select(s => new StudentScoreDTO
            {
                StudentId = s.StudentId,
                ClassScore = s.ClassScore,
                ExamScore = s.ExamScore,
                Total = s.Total,
                GradeLetter = s.GradeLetter,
                SubjectPosition = s.SubjectPosition,
                ComponentEntries = s.ComponentEntries.Select(ce => new ComponentEntryDTO
                {
                    ComponentDefinitionId = ce.ComponentDefinitionId,
                    RawScore = ce.RawScore
                }).ToList()
            }).ToList()
        };

        return dto;
    }
}
