using FeeManagerApplication.Grades.Queries.GetAllGrades;
using FeeManagerApplication.Staff.DTOs;
using FeeManagerDomain.Staff;
using MediatR;

namespace FeeManagerApplication.Staff.Queries.GetStaff
{
    public record GetStaffQuery(Guid StaffId) : IRequest<StaffDTO?>;

    public class GetStaffQueryHandler : IRequestHandler<GetStaffQuery, StaffDTO?>
    {
        private readonly IStaffRepository _staffRepository;
        private readonly IMediator _mediator;

        public GetStaffQueryHandler(IStaffRepository staffRepository, IMediator mediator)
        {
            _staffRepository = staffRepository;
            _mediator = mediator;
        }

        public async Task<StaffDTO?> Handle(GetStaffQuery request, CancellationToken cancellationToken)
        {
            var staff = await _staffRepository.GetByIdAsync(new StaffId(request.StaffId));
            if (staff == null) return null;

            var dto = StaffDTO.FromDomain(staff);

            if (dto.GradeAssignments.Any())
            {
                var grades = await _mediator.Send(new GetAllGradesQuery(), cancellationToken);
                var gradeMap = grades.ToDictionary(g => g.Id, g => g);

                foreach (var assignment in dto.GradeAssignments)
                {
                    if (gradeMap.TryGetValue(assignment.GradeId, out var grade))
                    {
                        assignment.GradeName = grade.GradeName;
                        assignment.LevelName = grade.LevelName;
                    }
                }
            }

            return dto;
        }
    }
}
