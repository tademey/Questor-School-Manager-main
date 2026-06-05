using FeeManagerApplication.StudentServices.DTOs;
using MediatR;

namespace FeeManagerApplication.StudentServices.Queries.GetServiceCatalogue;

public record GetServiceCatalogueQuery(int? CategoryFilter = null) : IRequest<IReadOnlyList<StudentServiceDTO>>;
