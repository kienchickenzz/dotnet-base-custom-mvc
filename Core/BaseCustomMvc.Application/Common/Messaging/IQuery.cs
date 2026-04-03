namespace BaseCustomMvc.Application.Common.Messaging;

using MediatR;

using BaseCustomMvc.Domain.Primitives;


public interface IQuery<TResponse> : IRequest<Result<TResponse>>
{
}
