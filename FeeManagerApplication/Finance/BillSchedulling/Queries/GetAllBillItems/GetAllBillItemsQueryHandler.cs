using FeeManagerApplication.Finance.BillSchedulling.DTOs;
using FeeManagerApplication.Finance.DTOs;
using FeeManagerDomain.Finance.BillSchedulling;
using MediatR;

namespace FeeManagerApplication.Finance.Queries.GetAllBillItems;

public class GetAllBillItemsQueryHandler : IRequestHandler<GetAllBillItemsQuery, List<BillItemDTO>>
{
    private readonly IBillScheduleRepository _repository;

    public GetAllBillItemsQueryHandler(IBillScheduleRepository repository)
        => _repository = repository;

    public async Task<List<BillItemDTO>> Handle(GetAllBillItemsQuery request, CancellationToken cancellationToken)
    {
        var billItems = await _repository.GetAllBillItemsAsync();
        return billItems.Select(MapToDTO).ToList();
    }

    internal static BillItemDTO MapToDTO(BillItem bi) => new()
    {
        Id = bi.Id,
        TenantId = bi.TenantId,
        BillCode = bi.BillCode,
        BillName = bi.BillName,
        BillDescription = bi.BillDescription,
        AllocationPriority = bi.AllocationPriority,
        CreatedAt = bi.CreatedDate,
        UpdatedAt = bi.CreatedDate
    };
}
