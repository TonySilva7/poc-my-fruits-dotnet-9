using System.Net;

namespace MyFruits.Application.Exceptions;

public sealed class NotFoundException : ApiException
{
    public NotFoundException(string resourceName, object key)
        : base($"{resourceName} with key '{key}' was not found.", HttpStatusCode.NotFound, "not_found")
    {
    }
}
