using FeeManagerApplication.Finance.BillSchedulling.DTOs;
using FeeManagerApplication.Finance.DTOs;
using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Common;
using FeeManagerDomain.Finance.BillSchedulling;
using FeeManagerDomain.Grades;
using FeeManagerInfrastructure.Tenancy;
using MediatR;

namespace FeeManagerApplication.Finance.Commands.CreateBillSchedule;

public class CreateBillScheduleCommandHandler : IRequestHandler<CreateBillScheduleCommand, BillScheduleDTO>
{
    private readonly IBillScheduleRepository _billScheduleRepository;
    private readonly IAcademicPeriodRepository _academicPeriodRepository;
    private readonly IGradeRepository _gradeRepository;
    private readonly ITenantContext _tenantContext;
    private readonly IUnitOfWork _unitOfWork;

    public CreateBillScheduleCommandHandler(
        IBillScheduleRepository repository,
        IAcademicPeriodRepository academicPeriodRepository,
        IGradeRepository gradeRepository,
        ITenantContext tenantContext,
        IUnitOfWork unitOfWork)
    {
        _billScheduleRepository = repository;
        _academicPeriodRepository = academicPeriodRepository;
        _gradeRepository = gradeRepository;
        _tenantContext = tenantContext;
        _unitOfWork = unitOfWork;
    }

    public async Task<BillScheduleDTO> Handle(CreateBillScheduleCommand request, CancellationToken cancellationToken)
    {
        var billItem = await _billScheduleRepository.GetBillItemByIdAsync(new BillItemId(request.BillItemId))
            ?? throw new ArgumentException($"Bill item with ID {request.BillItemId} does not exist.");

        if (await _billScheduleRepository.ExistsAsync(new GradeId(request.GradeId), new AcademicTermId(request.AcademicTermId), new BillItemId(request.BillItemId)))
            throw new InvalidOperationException("A bill schedule already exists for this combination of grade, academic term, and bill item.");

        var tenantId = _tenantContext.CurrentTenantId
            ?? throw new InvalidOperationException("No tenant context available.");

        var schedule = BillSchedule.CreateBillSchedule(
            tenantId,
            new BillItemId(request.BillItemId),
            request.Amount,
            new AcademicTermId(request.AcademicTermId),
            new GradeId(request.GradeId),
            request.Description);

        var saved = await _billScheduleRepository.AddAsync(schedule);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var dto = new BillScheduleDTO
        {
            Id = saved.Id,
            BillItemId = saved.BillItemId,
            GradeId = saved.GradeId,
            Amount = saved.Amount,
            AcademicTermId = saved.AcademicTermId,
            Description = saved.Description,
            CreatedDate = saved.CreatedDate,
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
                dto.AcademicTermName = $"{term.AcademicYear?.YearName} - {term.TermName}"; // TODO resolve term full name across.
        }

        return dto;
    }
}
