using FeeManagerApplication.Finance.BillSchedulling.DTOs;
using FeeManagerApplication.Finance.DTOs;
using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Finance.BillSchedulling;
using FeeManagerDomain.Grades;
using MediatR;

namespace FeeManagerApplication.Finance.Queries.GetBillScheduleById;

public class GetBillScheduleByIdQueryHandler : IRequestHandler<GetBillScheduleByIdQuery, BillScheduleDTO?>
{
    private readonly IBillScheduleRepository _repository;
    private readonly IAcademicPeriodRepository _academicPeriodRepository;
    private readonly IGradeRepository _gradeRepository;

    public GetBillScheduleByIdQueryHandler(
        IBillScheduleRepository repository,
        IAcademicPeriodRepository academicPeriodRepository,
        IGradeRepository gradeRepository)
    {
        _repository = repository;
        _academicPeriodRepository = academicPeriodRepository;
        _gradeRepository = gradeRepository;
    }

    public async Task<BillScheduleDTO?> Handle(GetBillScheduleByIdQuery request, CancellationToken cancellationToken)
    {
        var schedule = await _repository.GetByIdAsync(new BillScheduleId(request.Id));
        if (schedule == null)
            return null;

        var dto = new BillScheduleDTO
        {
            Id = schedule.Id,
            BillItemId = schedule.BillItemId,
            GradeId = schedule.GradeId,
            Amount = schedule.Amount,
            AcademicTermId = schedule.AcademicTermId,
            Description = schedule.Description,
            CreatedDate = schedule.CreatedDate,
            // BillItem is eagerly loaded by the repository (Include)
            BillCode = schedule.BillItem?.BillCode,
            BillName = schedule.BillItem?.BillName
        };

        if (schedule.GradeId != default)
        {
            var grade = await _gradeRepository.GetGradeByIdAsync(new GradeId(schedule.GradeId));
            if (grade != null)
                dto.GradeName = grade.GradeName;
        }

        if (schedule.AcademicTermId != default)
        {
            var term = await _academicPeriodRepository.GetTermByIdAsync(new AcademicTermId(schedule.AcademicTermId));
            if (term != null)
                dto.AcademicTermName = $"{term.AcademicYear?.YearName} - {term.TermName}";
        }

        return dto;
    }
}
