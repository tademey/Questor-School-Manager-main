using MediatR;
using FeeManagerApplication.StudentServices.DTOs;

namespace FeeManagerApplication.StudentServices.Commands.BulkBillSubscriptionsForTerm;

public record BulkBillSubscriptionsForTermCommand(Guid AcademicTermId, Guid? StudentServiceId = null) : IRequest<BulkBillingResultDTO>;
