using FeeManagerDomain.Common;
using FeeManagerDomain.Finance.BillSchedulling;
using MediatR;

namespace FeeManagerApplication.Finance.Commands.DeleteBillItem;

public class DeleteBillItemCommandHandler : IRequestHandler<DeleteBillItemCommand>
{
    private readonly IBillScheduleRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteBillItemCommandHandler(IBillScheduleRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(DeleteBillItemCommand request, CancellationToken cancellationToken)
    {
        var exists = await _repository.BillItemExistsAsync(new BillItemId(request.Id));
        if (!exists)
            throw new InvalidOperationException($"Bill item with ID {request.Id} not found.");

        // Repository validates no referencing BillSchedules exist before deleting
        await _repository.DeleteBillItemAsync(new BillItemId(request.Id));
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
