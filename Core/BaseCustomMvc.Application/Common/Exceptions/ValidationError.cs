namespace BaseCustomMvc.Application.Common.Exceptions;


public sealed record ValidationError(string PropertyName, string ErrorMessage);
