using MediatR;

namespace FeeManagerApplication.Staff.Commands.DeactivateStaff
{
    public record DeactivateStaffCommand(
        Guid StaffId,
        FeeManagerDomain.Staff.StaffInactiveReason Reason,
        string? Notes = null
    ) : IRequest<bool>;
}
