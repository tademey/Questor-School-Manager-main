using FeeManagerApplication.Examinations.DTOs;
using FeeManagerDomain.Examinations;
using MediatR;

namespace FeeManagerApplication.Examinations.Queries.GetGradeSubjectAssignments;

public record GetGradeSubjectAssignmentsQuery(Guid GradeId) : IRequest<IEnumerable<GradeSubjectAssignmentDTO>>;

public class GetGradeSubjectAssignmentsQueryHandler : IRequestHandler<GetGradeSubjectAssignmentsQuery, IEnumerable<GradeSubjectAssignmentDTO>>
{
    private readonly IGradeSubjectAssignmentRepository _assignmentRepository;
    private readonly ISubjectRepository _subjectRepository;

    public GetGradeSubjectAssignmentsQueryHandler(
        IGradeSubjectAssignmentRepository assignmentRepository,
        ISubjectRepository subjectRepository)
    {
        _assignmentRepository = assignmentRepository;
        _subjectRepository = subjectRepository;
    }

    public async Task<IEnumerable<GradeSubjectAssignmentDTO>> Handle(
        GetGradeSubjectAssignmentsQuery request, CancellationToken cancellationToken)
    {
        var assignments = (await _assignmentRepository.GetByGradeIdAsync(request.GradeId)).ToList();
        var subjectIds = assignments.Select(a => a.SubjectId).Distinct().ToList();
        var allSubjects = (await _subjectRepository.GetAllForTenantAsync())
            .Where(s => subjectIds.Contains(s.Id.Value))
            .ToDictionary(s => s.Id.Value);

        return assignments.Select(a =>
        {
            allSubjects.TryGetValue(a.SubjectId, out var subject);
            return new GradeSubjectAssignmentDTO
            {
                Id = a.Id,
                GradeId = a.GradeId,
                SubjectId = a.SubjectId,
                SubjectName = subject?.Name ?? "Unknown",
                SubjectCode = subject?.Code ?? string.Empty,
                AssignedDate = a.AssignedDate
            };
        });
    }
}
