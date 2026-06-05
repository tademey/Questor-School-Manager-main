using FeeManagerApplication.Finance.BillSchedulling.DTOs;
using FeeManagerApplication.Finance.DTOs;
using FeeManagerApplication.Finance.Queries.GetAllBillItems;
using FeeManagerDomain.Finance.BillSchedulling;
using MediatR;

namespace FeeManagerApplication.Finance.Queries.GetBillItemById;

public class GetBillItemByIdQueryHandler : IRequestHandler<GetBillItemByIdQuery, BillItemDTO?>
{
    private readonly IBillScheduleRepository _repository;

    public GetBillItemByIdQueryHandler(IBillScheduleRepository repository)
        => _repository = repository;

    public async Task<BillItemDTO?> Handle(GetBillItemByIdQuery request, CancellationToken cancellationToken)
    {
        var billItem = await _repository.GetBillItemByIdAsync(new BillItemId(request.Id));
        return billItem == null ? null : GetAllBillItemsQueryHandler.MapToDTO(billItem);
    }
}
