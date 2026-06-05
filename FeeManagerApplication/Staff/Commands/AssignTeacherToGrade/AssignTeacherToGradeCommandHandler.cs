using FeeManagerDomain.Common;
using FeeManagerDomain.Grades;
using FeeManagerDomain.Staff;
using MediatR;

namespace FeeManagerApplication.Staff.Commands.AssignTeacherToGrade
{
    public class AssignTeacherToGradeCommandHandler : IRequestHandler<AssignTeacherToGradeCommand, bool>
    {
        private readonly IStaffRepository _staffRepository;
        private readonly IGradeRepository _gradeRepository;
        private readonly IUnitOfWork _unitOfWork;

        public AssignTeacherToGradeCommandHandler(
            IStaffRepository staffRepository,
            IGradeRepository gradeRepository,
            IUnitOfWork unitOfWork)
        {
            _staffRepository = staffRepository;
            _gradeRepository = gradeRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(AssignTeacherToGradeCommand request, CancellationToken cancellationToken)
        {
            var staff = await _staffRepository.GetByIdAsync(new StaffId(request.StaffId))
                ?? throw new InvalidOperationException($"Staff member with ID {request.StaffId} not found.");

            if (staff.StaffType != StaffType.Teaching)
                throw new InvalidOperationException("Only teaching staff can be assigned to grades.");

            var grade = await _gradeRepository.GetGradeByIdAsync(new GradeId(request.GradeId))
                ?? throw new InvalidOperationException($"Grade with ID {request.GradeId} not found.");

            // Enforce one class teacher per grade at the handler level
            if (request.IsClassTeacher)
            {
                var existingClassTeacher = await _staffRepository.GetClassTeacherForGradeAsync(new GradeId(request.GradeId));
                if (existingClassTeacher != null && existingClassTeacher.Id.Value != request.StaffId)
                {
                    existingClassTeacher.ClearClassTeacher(new GradeId(request.GradeId));
                    await _staffRepository.UpdateAsync(existingClassTeacher);
                }
            }

            staff.AssignToGrade(new GradeId(request.GradeId), request.IsClassTeacher);

            await _staffRepository.UpdateAsync(staff);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
