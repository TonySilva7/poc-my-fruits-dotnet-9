using System.Runtime.Serialization;

namespace MyFruits.Domain.Exceptions;

/// <summary>
/// Base exception for domain invariants and business rules.
/// </summary>
[Serializable]
public class DomainException : Exception
{
    public string? Code { get; }

    public DomainException()
    {
    }

    public DomainException(string message, string? code = null) : base(message)
    {
        Code = code;
    }

    public DomainException(string message, Exception innerException, string? code = null)
        : base(message, innerException)
    {
        Code = code;
    }

    protected DomainException(SerializationInfo info, StreamingContext context) : base(info, context)
    {
        Code = info.GetString(nameof(Code));
    }

    public override void GetObjectData(SerializationInfo info, StreamingContext context)
    {
        base.GetObjectData(info, context);
        info.AddValue(nameof(Code), Code);
    }
}
