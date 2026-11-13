namespace Nymb.Parsing;

internal sealed record NamedSyntaxItem(string Name);

internal sealed record ValueSyntaxItem(string Name);

internal sealed record ComparisonSyntaxItem(string Name, string Operator);

internal union SyntaxItem(NamedSyntaxItem, ValueSyntaxItem, ComparisonSyntaxItem) : IEquatable<SyntaxItem>
{
    public string Name => this switch
    {
        NamedSyntaxItem named => named.Name,
        ValueSyntaxItem value => value.Name,
        ComparisonSyntaxItem comparison => comparison.Name
    };

    public bool Equals(SyntaxItem other) => Equals(Value, other.Value);

    public override bool Equals(object? obj) => obj is SyntaxItem other && Equals(other);

    public override int GetHashCode() => Value != null ? Value.GetHashCode() : 0;
}
