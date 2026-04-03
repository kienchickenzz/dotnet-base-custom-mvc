namespace BaseCustomMvc.Application.Features.V1.Products.Queries.GetProducts;

using BaseCustomMvc.Application.Common.Messaging;
using BaseCustomMvc.Application.Common.Models;
using BaseCustomMvc.Application.Features.V1.Products.Models;


public sealed class GetProductsQuery : PaginationFilter, IQuery<PaginationResponse<ProductResponse>>
{
}
