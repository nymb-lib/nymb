namespace Nymb;

public interface IValueParser
{
    ValueTask<object?> Parse(string value);
    Type ValueType { get; }
}

public interface IValueParser<TValue> : IValueParser
{
    new ValueTask<TValue> Parse(string value);

    Type IValueParser.ValueType => typeof(TValue);

    async ValueTask<object?> IValueParser.Parse(string value) => await Parse(value);
}
