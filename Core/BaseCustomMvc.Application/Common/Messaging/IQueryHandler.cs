namespace BaseCustomMvc.Application.Common.Messaging;

using BaseCustomMvc.Domain.Primitives;

using MediatR;


public interface IQueryHandler<TQuery, TResponse>
    : IRequestHandler<TQuery, Result<TResponse>>
    where TQuery : IQuery<TResponse>
{
}
