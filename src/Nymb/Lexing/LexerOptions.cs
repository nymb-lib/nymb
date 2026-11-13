using System.Collections.Frozen;

namespace Nymb.Lexing;

/// <summary>
///     Specifies the options used to tokenize input.
/// </summary>
internal sealed record LexerOptions
{
    /// <summary>
    ///     Gets the default options.
    /// </summary>
    public static readonly LexerOptions Default = new();

    /// <summary>
    ///     Gets or initializes the strings recognized as delimiters.
    /// </summary>
    public FrozenSet<string> Delimiters { get; init; } = FrozenSet<string>.Empty;
}
