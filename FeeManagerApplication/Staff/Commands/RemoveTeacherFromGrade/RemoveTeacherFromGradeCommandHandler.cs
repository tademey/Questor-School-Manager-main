using FeeManagerDomain.Common;
using FeeManagerDomain.Grades;
using FeeManagerDomain.Staff;
using MediatR;

namespace FeeManagerApplication.Staff.Commands.RemoveTeacherFromGrade
{
    public class RemoveTeacherFromGradeCommandHandler : IRequestHandler<RemoveTeacherFromGradeCommand, bool>
    {
        private readonly IStaffRepository _staffRepository;
        private readonly IUnitOfWork _unitOfWork;

        public RemoveTeacherFromGradeCommandHandler(IStaffRepository staffRepository, IUnitOfWork unitOfWork)
        {
            _staffRepository = staffRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(RemoveTeacherFromGradeCommand request, CancellationToken cancellationToken)
        {
            var staff = await _staffRepository.GetByIdAsync(new StaffId(request.StaffId))
                ?? throw new InvalidOperationException($"Staff member with ID {request.StaffId} not found.");

            staff.RemoveFromGrade(new GradeId(request.GradeId));

            await _staffRepository.UpdateAsync(staff);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
