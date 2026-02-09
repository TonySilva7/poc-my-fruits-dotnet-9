using System.Text.RegularExpressions;
using MyFruits.Domain.Exceptions;

namespace MyFruits.Domain.ValueObjects;

public sealed class Email : ValueObject
{
    private static readonly Regex EmailRegex = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public string Address { get; }

    private Email(string address)
    {
        Address = address;
    }

    public static Email From(string address)
    {
        GuardAgainstNull(nameof(address), address);

        if (!EmailRegex.IsMatch(address))
        {
            throw new DomainException($"Invalid email format: {address}");
        }

        return new Email(address.Trim().ToLowerInvariant());
    }

    public override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Address;
    }

    public override string ToString() => Address;
}
