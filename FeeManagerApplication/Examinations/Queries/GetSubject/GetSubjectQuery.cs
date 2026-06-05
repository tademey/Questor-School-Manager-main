using FeeManagerApplication.Examinations.DTOs;
using FeeManagerDomain.Examinations;
using MediatR;

namespace FeeManagerApplication.Examinations.Queries.GetSubject;

public record GetSubjectQuery(Guid SubjectId) : IRequest<SubjectDTO?>;

public class GetSubjectQueryHandler : IRequestHandler<GetSubjectQuery, SubjectDTO?>
{
    private readonly ISubjectRepository _subjectRepository;

    public GetSubjectQueryHandler(ISubjectRepository subjectRepository)
        => _subjectRepository = subjectRepository;

    public async Task<SubjectDTO?> Handle(GetSubjectQuery request, CancellationToken cancellationToken)
    {
        var subject = await _subjectRepository.GetByIdAsync(new SubjectId(request.SubjectId));
        if (subject is null) return null;

        return new SubjectDTO
        {
            Id = subject.Id.Value,
            Name = subject.Name,
            Code = subject.Code,
            LevelGroup = (int)subject.LevelGroup,
            LevelGroupName = subject.LevelGroup.ToString(),
            IsCore = subject.IsCore,
            SortOrder = subject.SortOrder,
            IsActive = subject.IsActive,
            ClassScoreMaxMark = subject.ExamConfig.ClassScoreMaxMark,
            ExamScoreMaxMark = subject.ExamConfig.ExamScoreMaxMark,
            HasComponents = subject.ExamConfig.HasComponents,
            ComponentDefs = subject.ComponentDefs
                .Select(c => new ComponentDefDTO { Id = c.Id, Name = c.Name, MaxMark = c.MaxMark, SortOrder = c.SortOrder })
                .ToList()
        };
    }
}
