namespace BaseCustomMvc.Application.Features.V1.Products.Queries.GetProductById;

using BaseCustomMvc.Application.Common.Messaging;
using BaseCustomMvc.Application.Features.V1.Products.Models;


public sealed record GetProductByIdQuery(Guid Id) : IQuery<ProductResponse>;
