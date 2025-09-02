using Catalog.Application.Dtos;
using Catalog.Application.Features.Queries.Categories;
using Catalog.Application.Features.Queries.Products;
using Catalog.Application.Features.Queries.Variants;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.OData.Edm;
using Microsoft.OData.ModelBuilder;

namespace Catalog.Api.Controllers;

[Route("api/odata")]
[ApiController]
[EnableQuery]
public class AppODataController(
    ISender sender
) : ODataController {
    public static IEdmModel GetEdmModel() {
        ODataConventionModelBuilder builder = new();
        builder.EnableLowerCamelCase();
        builder.EntitySet<CategoryDto>("categories");
        builder.EntitySet<ProductDto>("products");
        builder.EntitySet<VariantDto>("variants");
        return builder.GetEdmModel();
    }

    [HttpGet("categories")]
    public async Task<IQueryable<CategoryDto>> GetAllCategories(CancellationToken cancellationToken) {
        var response = await sender.Send(new ResultCategoriesRequest(), cancellationToken);
        return response;
    }

    [HttpGet("products")]
    public async Task<IQueryable<ProductDto>> GetAllProducts(CancellationToken cancellationToken) {
        var response = await sender.Send(new ResultProductsRequest(), cancellationToken);
        return response;
    }

    [HttpGet("variants")]
    public async Task<IQueryable<VariantDto>> GetAllVariants(CancellationToken cancellationToken) {
        var response = await sender.Send(new ResultVariantsRequest(), cancellationToken);
        return response;
    }
}