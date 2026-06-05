using FeeManagerApplication.Staff.DTOs;
using FeeManagerDomain.Grades;
using FeeManagerDomain.Staff;
using MediatR;

namespace FeeManagerApplication.Staff.Queries.GetTeachersByGrade
{
    public record GetTeachersByGradeQuery(Guid GradeId) : IRequest<IReadOnlyList<StaffDTO>>;

    public class GetTeachersByGradeQueryHandler : IRequestHandler<GetTeachersByGradeQuery, IReadOnlyList<StaffDTO>>
    {
        private readonly IStaffRepository _staffRepository;

        public GetTeachersByGradeQueryHandler(IStaffRepository staffRepository)
            => _staffRepository = staffRepository;

        public async Task<IReadOnlyList<StaffDTO>> Handle(GetTeachersByGradeQuery request, CancellationToken cancellationToken)
        {
            var teachers = await _staffRepository.FindByGradeIdAsync(new GradeId(request.GradeId));
            return teachers.Select(StaffDTO.FromDomain).ToList().AsReadOnly();
        }
    }
}
