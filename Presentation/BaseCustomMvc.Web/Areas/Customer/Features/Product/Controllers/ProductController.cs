namespace BaseCustomMvc.Web.Areas.Customer.Features.Product.Controllers;

using Microsoft.AspNetCore.Mvc;
using MediatR;

using BaseCustomMvc.Application.Features.V1.Products.Queries.GetProducts;
using BaseCustomMvc.Application.Features.V1.Products.Queries.GetProductById;

/// <summary>
/// Product controller for Customer area.
/// No [Area] attribute needed - auto-detected from namespace by convention.
///
/// URL: /customer/product/{action}
/// </summary>
public class ProductController : Controller
{
    private readonly IMediator _mediator;

    public ProductController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// GET /customer/product
    /// GET /customer/product/index
    /// </summary>
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = new GetProductsQuery
        {
            PageNumber = 1,
            PageSize = 10
        };

        var result = await _mediator.Send(query, cancellationToken);

        if (result.IsFailure)
        {
            return View("Error");
        }

        return View(result.Value);
    }

    /// <summary>
    /// GET /customer/product/details/{id}
    /// </summary>
    public async Task<IActionResult> Details(Guid id, CancellationToken cancellationToken)
    {
        var query = new GetProductByIdQuery(id);
        var result = await _mediator.Send(query, cancellationToken);

        if (result.IsFailure)
        {
            return NotFound();
        }

        return View(result.Value);
    }
}
