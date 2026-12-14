namespace API.Monads;

using System.Diagnostics.CodeAnalysis;

public record Maybe<T>
{
    [MemberNotNullWhen(true, nameof(Value))]
    public bool HasValue { get; }

    public T? Value { get; }

    private Maybe() { }

    private Maybe(T value)
    {
        Value = value;
        HasValue = true;
    }

    public static implicit operator Maybe<T>(T? value) => value is null ? new Maybe<T>() : new Maybe<T>(value);
    public static implicit operator T?(Maybe<T> maybe) => maybe.Value;
}
