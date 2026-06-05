using FeeManagerApplication.Finance.BillSchedulling.DTOs;
using FeeManagerApplication.Finance.Queries.GetAllBillItems;
using FeeManagerDomain.Common;
using FeeManagerDomain.Finance.BillSchedulling;
using FeeManagerInfrastructure.Tenancy;
using MediatR;

namespace FeeManagerApplication.Finance.Commands.CreateBillItem;

public class CreateBillItemCommandHandler : IRequestHandler<CreateBillItemCommand, BillItemDTO>
{
    private readonly IBillScheduleRepository _repository;
    private readonly ITenantContext _tenantContext;
    private readonly IUnitOfWork _unitOfWork;

    public CreateBillItemCommandHandler(IBillScheduleRepository repository, ITenantContext tenantContext, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _tenantContext = tenantContext;
        _unitOfWork = unitOfWork;
    }

    public async Task<BillItemDTO> Handle(CreateBillItemCommand request, CancellationToken cancellationToken)
    {
        var existing = await _repository.GetBillItemByCodeAsync(request.BillCode);
        if (existing != null)
            throw new InvalidOperationException($"Bill item with code '{request.BillCode}' already exists.");

        var tenantId = _tenantContext.CurrentTenantId
            ?? throw new InvalidOperationException("No tenant context available.");

        var billItem = BillItem.CreateBillItem(tenantId, request.BillCode, request.BillName, request.BillDescription, request.AllocationPriority);

        var saved = await _repository.AddBillItemAsync(billItem);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return GetAllBillItemsQueryHandler.MapToDTO(saved);
    }
}
