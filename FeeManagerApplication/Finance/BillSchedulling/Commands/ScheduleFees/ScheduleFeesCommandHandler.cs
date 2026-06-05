using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.Common;
using FeeManagerDomain.Finance.BillSchedulling;
using FeeManagerDomain.Grades;
using FeeManagerInfrastructure.Tenancy;
using MediatR;

namespace FeeManagerApplication.Finance.Commands.ScheduleFees;

public class ScheduleFeesCommandHandler : IRequestHandler<ScheduleFeesCommand>
{
    private readonly IBillScheduleRepository _billScheduleRepository;
    private readonly IAcademicPeriodRepository _academicPeriodRepository;
    private readonly ITenantContext _tenantContext;
    private readonly IUnitOfWork _unitOfWork;

    public ScheduleFeesCommandHandler(
        IBillScheduleRepository billScheduleRepository,
        IAcademicPeriodRepository academicPeriodRepository,
        ITenantContext tenantContext,
        IUnitOfWork unitOfWork)
    {
        _billScheduleRepository = billScheduleRepository;
        _academicPeriodRepository = academicPeriodRepository;
        _tenantContext = tenantContext;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(ScheduleFeesCommand request, CancellationToken cancellationToken)
    {
        var currentTerm = await _academicPeriodRepository.GetCurrentTermAsync()
            ?? throw new InvalidOperationException("No current academic term found.");

        var tenantId = _tenantContext.CurrentTenantId
            ?? throw new InvalidOperationException("No tenant context available.");

        foreach (var gradeId in request.GradeIds)
        {
            foreach (var billMini in request.BillSchedules)
            {
                // Skip combinations that already exist (idempotent)
                if (await _billScheduleRepository.ExistsAsync(new GradeId(gradeId), currentTerm.Id, new BillItemId(billMini.BillItemId)))
                    continue;

                var schedule = BillSchedule.CreateBillSchedule(
                    tenantId,
                    new BillItemId(billMini.BillItemId),
                    billMini.Amount,
                    currentTerm.Id,
                    new GradeId(gradeId),
                    billMini.Description ?? billMini.BillName,
                    billMini.AllocationPriority);

                await _billScheduleRepository.AddAsync(schedule);
            }
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
