namespace BaseCustomMvc.Application.Common.Exceptions;

using System.Net;

using BaseCustomMvc.Domain.Primitives;


public class InternalServerException : DomainException
{
    public InternalServerException(string message, List<Error>? errors = default)
        : base(message, errors, HttpStatusCode.InternalServerError)
    {
    }
}
