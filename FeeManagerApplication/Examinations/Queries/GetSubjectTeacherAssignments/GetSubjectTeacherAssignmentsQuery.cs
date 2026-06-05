using FeeManagerApplication.Examinations.DTOs;
using FeeManagerDomain.Examinations;
using FeeManagerDomain.Staff;
using MediatR;

namespace FeeManagerApplication.Examinations.Queries.GetSubjectTeacherAssignments;

public record GetSubjectTeacherAssignmentsQuery(Guid GradeId, Guid TermId) : IRequest<IEnumerable<SubjectTeacherAssignmentDTO>>;

public class GetSubjectTeacherAssignmentsQueryHandler : IRequestHandler<GetSubjectTeacherAssignmentsQuery, IEnumerable<SubjectTeacherAssignmentDTO>>
{
    private readonly ISubjectTeacherAssignmentRepository _assignmentRepository;
    private readonly ISubjectRepository _subjectRepository;
    private readonly IStaffRepository _staffRepository;

    public GetSubjectTeacherAssignmentsQueryHandler(
        ISubjectTeacherAssignmentRepository assignmentRepository,
        ISubjectRepository subjectRepository,
        IStaffRepository staffRepository)
    {
        _assignmentRepository = assignmentRepository;
        _subjectRepository = subjectRepository;
        _staffRepository = staffRepository;
    }

    public async Task<IEnumerable<SubjectTeacherAssignmentDTO>> Handle(
        GetSubjectTeacherAssignmentsQuery request, CancellationToken cancellationToken)
    {
        var assignments = (await _assignmentRepository.GetByGradeAndTermAsync(request.GradeId, request.TermId)).ToList();

        var subjectIds = assignments.Select(a => a.SubjectId).Distinct().ToList();
        var staffIds = assignments.Select(a => a.StaffId).Distinct().ToList();

        var allSubjects = (await _subjectRepository.GetAllForTenantAsync())
            .Where(s => subjectIds.Contains(s.Id.Value))
            .ToDictionary(s => s.Id.Value);

        var staffMap = new Dictionary<Guid, string>();
        foreach (var id in staffIds)
        {
            var staff = await _staffRepository.GetByIdAsync(new StaffId(id));
            if (staff is not null)
                staffMap[id] = $"{staff.Name.LastName} {staff.Name.FirstName}";
        }

        return assignments.Select(a =>
        {
            allSubjects.TryGetValue(a.SubjectId, out var subject);
            staffMap.TryGetValue(a.StaffId, out var staffName);
            return new SubjectTeacherAssignmentDTO
            {
                Id = a.Id,
                StaffId = a.StaffId,
                StaffName = staffName ?? "Unknown",
                GradeId = a.GradeId,
                SubjectId = a.SubjectId,
                SubjectName = subject?.Name ?? "Unknown",
                TermId = a.TermId,
                IsActive = a.IsActive
            };
        });
    }
}
