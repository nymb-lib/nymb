using System.Collections.Immutable;

namespace Nymb.FilterPredicates;

public union ComparisonOperators(string, ImmutableArray<string>)
{
    public static ComparisonOperators From(string head, params IEnumerable<string> tail) => new([head, .. tail]);

    public ImmutableArray<string> ToImmutableArray() => this switch
    {
        string op => [op],
        ImmutableArray<string> operators => operators
    };
}
