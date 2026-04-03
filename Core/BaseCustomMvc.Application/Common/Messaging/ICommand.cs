namespace BaseCustomMvc.Application.Common.Messaging;

using MediatR;

using BaseCustomMvc.Domain.Primitives;


public interface ICommand : IRequest<Result>
{
}

public interface ICommand<TResponse> : IRequest<Result<TResponse>>
{
}
