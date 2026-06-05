using FeeManagerApplication.Finance.BillSchedulling.DTOs;
using FeeManagerApplication.Finance.Queries.GetAllBillItems;
using FeeManagerDomain.Common;
using FeeManagerDomain.Finance.BillSchedulling;
using MediatR;

namespace FeeManagerApplication.Finance.Commands.UpdateBillItem;

public class UpdateBillItemCommandHandler : IRequestHandler<UpdateBillItemCommand, BillItemDTO>
{
    private readonly IBillScheduleRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateBillItemCommandHandler(IBillScheduleRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<BillItemDTO> Handle(UpdateBillItemCommand request, CancellationToken cancellationToken)
    {
        var billItem = await _repository.GetBillItemByIdAsync(new BillItemId(request.Id))
            ?? throw new InvalidOperationException($"Bill item with ID {request.Id} not found.");

        // Only check for code conflict when the code is actually changing
        if (!string.Equals(billItem.BillCode, request.BillCode, StringComparison.OrdinalIgnoreCase))
        {
            var codeExists = await _repository.BillItemCodeExistsAsync(request.BillCode, new BillItemId(request.Id));
            if (codeExists)
                throw new InvalidOperationException($"Bill item with code '{request.BillCode}' already exists.");
        }

        billItem.UpdateBillDetails(request.BillCode, request.BillName, request.BillDescription, request.AllocationPriority);
        await _repository.UpdateBillItemAsync(billItem);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return GetAllBillItemsQueryHandler.MapToDTO(billItem);
    }
}
