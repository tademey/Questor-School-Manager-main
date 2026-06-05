using FeeManagerApplication.Grades.Queries.GetAllGrades;
using FeeManagerApplication.Staff.DTOs;
using FeeManagerDomain.Staff;
using MediatR;

namespace FeeManagerApplication.Staff.Queries.GetStaffGradeAssignments
{
    public record GetStaffGradeAssignmentsQuery(Guid StaffId) : IRequest<IReadOnlyList<GradeAssignmentDTO>>;

    public class GetStaffGradeAssignmentsQueryHandler : IRequestHandler<GetStaffGradeAssignmentsQuery, IReadOnlyList<GradeAssignmentDTO>>
    {
        private readonly IStaffRepository _staffRepository;
        private readonly IMediator _mediator;

        public GetStaffGradeAssignmentsQueryHandler(IStaffRepository staffRepository, IMediator mediator)
        {
            _staffRepository = staffRepository;
            _mediator = mediator;
        }

        public async Task<IReadOnlyList<GradeAssignmentDTO>> Handle(GetStaffGradeAssignmentsQuery request, CancellationToken cancellationToken)
        {
            var staff = await _staffRepository.GetByIdAsync(new StaffId(request.StaffId));
            if (staff == null) return Array.Empty<GradeAssignmentDTO>();

            var grades = await _mediator.Send(new GetAllGradesQuery(), cancellationToken);
            var gradeMap = grades.ToDictionary(g => g.Id, g => g);

            return staff.GradeAssignments
                .Select(a =>
                {
                    gradeMap.TryGetValue(a.GradeId, out var grade);
                    return new GradeAssignmentDTO
                    {
                        GradeId = a.GradeId,
                        GradeName = grade?.GradeName ?? string.Empty,
                        LevelName = grade?.LevelName ?? string.Empty,
                        IsClassTeacher = a.IsClassTeacher,
                        AssignedDate = a.AssignedDate
                    };
                })
                .ToList()
                .AsReadOnly();
        }
    }
}
