using System.Net;

namespace MyFruits.Application.Exceptions;

public sealed class UnauthorizedException : ApiException
{
    public UnauthorizedException(string message = "Unauthorized") 
        : base(message, HttpStatusCode.Unauthorized, "unauthorized")
    {
    }
}
