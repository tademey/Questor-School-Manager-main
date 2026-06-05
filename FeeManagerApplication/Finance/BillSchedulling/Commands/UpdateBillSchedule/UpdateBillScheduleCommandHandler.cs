using FeeManagerApplication.Finance.BillSchedulling.DTOs;
using FeeManagerApplication.Finance.DTOs;
using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Common;
using FeeManagerDomain.Finance.BillSchedulling;
using FeeManagerDomain.Grades;
using MediatR;

namespace FeeManagerApplication.Finance.Commands.UpdateBillSchedule;

public class UpdateBillScheduleCommandHandler : IRequestHandler<UpdateBillScheduleCommand, BillScheduleDTO>
{
    private readonly IBillScheduleRepository _repository;
    private readonly IAcademicPeriodRepository _academicPeriodRepository;
    private readonly IGradeRepository _gradeRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateBillScheduleCommandHandler(
        IBillScheduleRepository repository,
        IAcademicPeriodRepository academicPeriodRepository,
        IGradeRepository gradeRepository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _academicPeriodRepository = academicPeriodRepository;
        _gradeRepository = gradeRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<BillScheduleDTO> Handle(UpdateBillScheduleCommand request, CancellationToken cancellationToken)
    {
        var schedule = await _repository.GetByIdAsync(new BillScheduleId(request.Id))
            ?? throw new ArgumentException($"Bill schedule with ID {request.Id} does not exist.");

        var billItem = await _repository.GetBillItemByIdAsync(new BillItemId(request.BillItemId))
            ?? throw new ArgumentException($"Bill item with ID {request.BillItemId} does not exist.");

        // Only check uniqueness if the key combination is actually changing
        bool keyChanged = schedule.GradeId != request.GradeId
            || schedule.AcademicTermId != request.AcademicTermId
            || schedule.BillItemId != request.BillItemId;

        if (keyChanged && await _repository.ExistsAsync(new GradeId(request.GradeId), new AcademicTermId(request.AcademicTermId), new BillItemId(request.BillItemId)))
            throw new InvalidOperationException("A bill schedule already exists for this combination of grade, academic term, and bill item.");

        schedule.UpdateScheduleDetails(
            new BillItemId(request.BillItemId),
            request.Amount,
            new AcademicTermId(request.AcademicTermId),
            new GradeId(request.GradeId),
            request.Description);

        await _repository.UpdateAsync(schedule);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var dto = new BillScheduleDTO
        {
            Id = schedule.Id,
            BillItemId = schedule.BillItemId,
            GradeId = schedule.GradeId,
            Amount = schedule.Amount,
            AcademicTermId = schedule.AcademicTermId,
            Description = schedule.Description,
            CreatedDate = schedule.CreatedDate,
            BillCode = billItem.BillCode,
            BillName = billItem.BillName
        };

        if (request.GradeId != Guid.Empty)
        {
            var grade = await _gradeRepository.GetGradeByIdAsync(new GradeId(request.GradeId));
            if (grade != null)
                dto.GradeName = grade.GradeName;
        }

        if (request.AcademicTermId != Guid.Empty)
        {
            var term = await _academicPeriodRepository.GetTermByIdAsync(new AcademicTermId(request.AcademicTermId));
            if (term != null)
                dto.AcademicTermName = $"{term.AcademicYear?.YearName} - {term.TermName}";
        }

        return dto;
    }
}
