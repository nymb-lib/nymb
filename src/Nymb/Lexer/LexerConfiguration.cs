using System.Collections.Frozen;

namespace Nymb.Lexer;

internal sealed record LexerConfiguration
{
    public static readonly LexerConfiguration Default = new();

    public FrozenSet<string> Delimiters { get; init; } = FrozenSet<string>.Empty;
}
