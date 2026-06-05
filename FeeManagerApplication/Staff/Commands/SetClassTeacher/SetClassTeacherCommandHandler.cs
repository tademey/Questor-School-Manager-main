using FeeManagerDomain.Common;
using FeeManagerDomain.Grades;
using FeeManagerDomain.Staff;
using MediatR;

namespace FeeManagerApplication.Staff.Commands.SetClassTeacher
{
    public class SetClassTeacherCommandHandler : IRequestHandler<SetClassTeacherCommand, bool>
    {
        private readonly IStaffRepository _staffRepository;
        private readonly IUnitOfWork _unitOfWork;

        public SetClassTeacherCommandHandler(IStaffRepository staffRepository, IUnitOfWork unitOfWork)
        {
            _staffRepository = staffRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(SetClassTeacherCommand request, CancellationToken cancellationToken)
        {
            var gradeId = new GradeId(request.GradeId);

            // Clear current class teacher for this grade (if any, and not the same person)
            var currentClassTeacher = await _staffRepository.GetClassTeacherForGradeAsync(gradeId);
            if (currentClassTeacher != null && currentClassTeacher.Id.Value != request.StaffId)
            {
                currentClassTeacher.ClearClassTeacher(gradeId);
                await _staffRepository.UpdateAsync(currentClassTeacher);
            }

            var staff = await _staffRepository.GetByIdAsync(new StaffId(request.StaffId))
                ?? throw new InvalidOperationException($"Staff member with ID {request.StaffId} not found.");

            staff.SetAsClassTeacher(gradeId);

            await _staffRepository.UpdateAsync(staff);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
