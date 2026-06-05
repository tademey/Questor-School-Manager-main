using MediatR;

namespace FeeManagerApplication.Finance.Commands.DeleteBillSchedule;

public record DeleteBillScheduleCommand(Guid Id) : IRequest;
