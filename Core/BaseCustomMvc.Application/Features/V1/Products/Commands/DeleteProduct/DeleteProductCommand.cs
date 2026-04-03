namespace BaseCustomMvc.Application.Features.V1.Products.Commands.DeleteProduct;

using BaseCustomMvc.Application.Common.Messaging;


public sealed record DeleteProductCommand(Guid Id) : ICommand<Guid>;
