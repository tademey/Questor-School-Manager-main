using FeeManagerDomain.Common;
using FeeManagerDomain.Finance.BillSchedulling;
using MediatR;

namespace FeeManagerApplication.Finance.Commands.DeleteBillSchedule;

public class DeleteBillScheduleCommandHandler : IRequestHandler<DeleteBillScheduleCommand>
{
    private readonly IBillScheduleRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteBillScheduleCommandHandler(IBillScheduleRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(DeleteBillScheduleCommand request, CancellationToken cancellationToken)
    {
        var schedule = await _repository.GetByIdAsync(new BillScheduleId(request.Id))
            ?? throw new ArgumentException($"Bill schedule with ID {request.Id} does not exist.");

        await _repository.DeleteAsync(schedule.Id);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
