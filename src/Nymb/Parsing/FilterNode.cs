using System.Collections.Immutable;

namespace Nymb.Parsing;

public abstract record FilterNode;

public sealed record ErrorFilterNode(string Message, ImmutableArray<IToken> Tokens) : FilterNode;

public sealed record NamedFilterNode(string Name, ImmutableArray<IToken> Tokens) : FilterNode;

public sealed record ValueFilterNode(string Name, string Value, ImmutableArray<IToken> Tokens) : FilterNode;

public sealed record ComparisonFilterNode(string Name, string Operator, string Value, ImmutableArray<IToken> Tokens)
    : FilterNode;

public sealed record LogicalFilterNode(FilterNode Left, LogicalOperator Operator, FilterNode Right, ImmutableArray<IToken> Tokens) : FilterNode;

public sealed record NotFilterNode(FilterNode Inner, ImmutableArray<IToken> Tokens) : FilterNode;

public sealed record GroupFilterNode(FilterNode Inner, ImmutableArray<IToken> TokensBefore, ImmutableArray<IToken> TokensAfter) : FilterNode;
