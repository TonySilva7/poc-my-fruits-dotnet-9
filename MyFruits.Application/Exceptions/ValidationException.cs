using System.Net;

namespace MyFruits.Application.Exceptions;

public sealed class ValidationException : ApiException
{
    public IDictionary<string, string[]> Errors { get; }

    public ValidationException(string message, IDictionary<string, string[]> errors)
        : base(message, HttpStatusCode.BadRequest, "validation_error")
    {
        Errors = errors;
    }
}
