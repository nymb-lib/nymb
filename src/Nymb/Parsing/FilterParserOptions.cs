using System.Collections.Immutable;
using Nymb.Localization;

namespace Nymb.Parsing;

public sealed record FilterParserOptions
{
    public static readonly FilterParserOptions Default = new();
    public bool CaseSensitiveLogicalOperators { get; init; } = false;
    public ImmutableArray<string> LogicalAndKeywords { get; init; } = [UserMessages.LogicalAndCapitalized];
    public ImmutableArray<string> LogicalOrKeywords { get; init; } = [UserMessages.LogicalOrCapitalized];
    public ImmutableArray<string> LogicalNotKeywords { get; init; } = [UserMessages.LogicalNotCapitalized];
}
