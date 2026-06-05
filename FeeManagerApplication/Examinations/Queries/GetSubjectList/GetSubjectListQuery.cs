using FeeManagerApplication.Examinations.DTOs;
using FeeManagerDomain.Examinations;
using MediatR;

namespace FeeManagerApplication.Examinations.Queries.GetSubjectList;

public record GetSubjectListQuery(LevelGroup? LevelGroup = null) : IRequest<IEnumerable<SubjectDTO>>;

public class GetSubjectListQueryHandler : IRequestHandler<GetSubjectListQuery, IEnumerable<SubjectDTO>>
{
    private readonly ISubjectRepository _subjectRepository;

    public GetSubjectListQueryHandler(ISubjectRepository subjectRepository)
        => _subjectRepository = subjectRepository;

    public async Task<IEnumerable<SubjectDTO>> Handle(GetSubjectListQuery request, CancellationToken cancellationToken)
    {
        IEnumerable<Subject> subjects = request.LevelGroup.HasValue
            ? await _subjectRepository.GetByLevelGroupAsync(request.LevelGroup.Value)
            : await _subjectRepository.GetAllForTenantAsync();

        return subjects.Select(MapToDTO);
    }

    private static SubjectDTO MapToDTO(Subject s) => new()
    {
        Id = s.Id.Value,
        Name = s.Name,
        Code = s.Code,
        LevelGroup = (int)s.LevelGroup,
        LevelGroupName = s.LevelGroup.ToString(),
        IsCore = s.IsCore,
        SortOrder = s.SortOrder,
        IsActive = s.IsActive,
        ClassScoreMaxMark = s.ExamConfig.ClassScoreMaxMark,
        ExamScoreMaxMark = s.ExamConfig.ExamScoreMaxMark,
        HasComponents = s.ExamConfig.HasComponents,
        ComponentDefs = s.ComponentDefs
            .Select(c => new ComponentDefDTO { Id = c.Id, Name = c.Name, MaxMark = c.MaxMark, SortOrder = c.SortOrder })
            .ToList()
    };
}
