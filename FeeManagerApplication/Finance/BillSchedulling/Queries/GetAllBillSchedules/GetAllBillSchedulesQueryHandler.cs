using FeeManagerApplication.Finance.BillSchedulling.DTOs;
using FeeManagerApplication.Finance.DTOs;
using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Finance.BillSchedulling;
using FeeManagerDomain.Grades;
using MediatR;

namespace FeeManagerApplication.Finance.Queries.GetAllBillSchedules;

public class GetAllBillSchedulesQueryHandler : IRequestHandler<GetAllBillSchedulesQuery, IReadOnlyList<BillScheduleDTO>>
{
    private readonly IBillScheduleRepository _repository;
    private readonly IAcademicPeriodRepository _academicPeriodRepository;
    private readonly IGradeRepository _gradeRepository;

    public GetAllBillSchedulesQueryHandler(
        IBillScheduleRepository repository,
        IAcademicPeriodRepository academicPeriodRepository,
        IGradeRepository gradeRepository)
    {
        _repository = repository;
        _academicPeriodRepository = academicPeriodRepository;
        _gradeRepository = gradeRepository;
    }

    public async Task<IReadOnlyList<BillScheduleDTO>> Handle(GetAllBillSchedulesQuery request, CancellationToken cancellationToken)
    {
        var schedules = await _repository.GetAllAsync();

        // Build a grade lookup to avoid N+1 calls
        var gradeMap = (await _gradeRepository.GetGradesAsync())
            .ToDictionary(g => g.Id, g => g.GradeName);

        var result = new List<BillScheduleDTO>(schedules.Count);

        foreach (var schedule in schedules)
        {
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

            if (schedule.GradeId != default && gradeMap.TryGetValue(schedule.GradeId, out var gradeName))
                dto.GradeName = gradeName;

            if (schedule.AcademicTermId != default)
            {
                var term = await _academicPeriodRepository.GetTermByIdAsync(schedule.AcademicTermId);
                if (term != null)
                    dto.AcademicTermName = $"{term.AcademicYear?.YearName} - {term.TermName}";
            }

            result.Add(dto);
        }

        return result.AsReadOnly();
    }
}
