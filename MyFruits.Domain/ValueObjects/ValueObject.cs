using MyFruits.Domain.Exceptions;

namespace MyFruits.Domain.ValueObjects;

public abstract class ValueObject : IEquatable<ValueObject>
{
    public abstract IEnumerable<object?> GetEqualityComponents();

    public override bool Equals(object? obj)
    {
        if (obj is not ValueObject other)
        {
            return false;
        }

        return GetEqualityComponents().SequenceEqual(other.GetEqualityComponents());
    }

    public bool Equals(ValueObject? other) => Equals((object?)other);

    public override int GetHashCode()
    {
        return GetEqualityComponents()
            .Aggregate(0, (hash, component) =>
            {
                unchecked
                {
                    return (hash * 31) ^ (component?.GetHashCode() ?? 0);
                }
            });
    }

    protected static void GuardAgainstNull(string fieldName, object? value)
    {
        if (value is null)
        {
            throw new DomainException($"{fieldName} cannot be null");
        }
    }
}
