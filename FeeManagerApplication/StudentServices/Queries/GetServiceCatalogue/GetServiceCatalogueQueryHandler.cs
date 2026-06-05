using FeeManagerApplication.StudentServices.DTOs;
using FeeManagerDomain.AcademicPeriod;
using FeeManagerDomain.StudentServices;
using FeeManagerInfrastructure.Tenancy;
using MediatR;

namespace FeeManagerApplication.StudentServices.Queries.GetServiceCatalogue;

public class GetServiceCatalogueQueryHandler : IRequestHandler<GetServiceCatalogueQuery, IReadOnlyList<StudentServiceDTO>>
{
    private readonly IStudentServiceRepository _serviceRepository;
    private readonly IServiceSubscriptionRepository _subscriptionRepository;
    private readonly IAcademicPeriodRepository _academicPeriodRepository;
    private readonly ITenantContext _tenantContext;

    public GetServiceCatalogueQueryHandler(
        IStudentServiceRepository serviceRepository,
        IServiceSubscriptionRepository subscriptionRepository,
        IAcademicPeriodRepository academicPeriodRepository,
        ITenantContext tenantContext)
    {
        _serviceRepository = serviceRepository;
        _subscriptionRepository = subscriptionRepository;
        _academicPeriodRepository = academicPeriodRepository;
        _tenantContext = tenantContext;
    }

    public async Task<IReadOnlyList<StudentServiceDTO>> Handle(GetServiceCatalogueQuery request, CancellationToken cancellationToken)
    {
        var tenantId = _tenantContext.CurrentTenantId
            ?? throw new InvalidOperationException("No tenant context available.");

        IReadOnlyList<StudentService> services;

        if (request.CategoryFilter.HasValue)
        {
            var category = (ServiceCategory)request.CategoryFilter.Value;
            services = await _serviceRepository.GetActiveByCategoryAsync(tenantId, category);
        }
        else
        {
            services = await _serviceRepository.GetActiveByTenantAsync(tenantId);
        }

        Dictionary<Guid, int> subscriptionCounts = new();
        var currentTerm = await _academicPeriodRepository.GetCurrentTermAsync();
        if (currentTerm != null)
        {
            var activeSubscriptions = await _subscriptionRepository.GetActiveByTermAsync(currentTerm.Id, tenantId);
            subscriptionCounts = activeSubscriptions
                .GroupBy(s => (Guid)s.StudentServiceId)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        return services.Select(s => MapToDTO(s, subscriptionCounts)).ToList().AsReadOnly();
    }

    private static StudentServiceDTO MapToDTO(StudentService s, Dictionary<Guid, int> subscriptionCounts) => new(
        s.Id, s.TenantId, s.Category.ToString(), s.Name, s.Description,
        s.BasePrice, s.BillingFrequency.ToString(), s.IsActive, s.CreatedDate,
        subscriptionCounts.TryGetValue((Guid)s.Id, out var count) ? count : 0
    );
}
