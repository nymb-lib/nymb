namespace Nymb.Infrastructure;

/// <summary>
///     Identifies a position in lexer input.
/// </summary>
/// <param name="CharIndex">Zero-based UTF-16 code-unit index.</param>
/// <param name="Line">One-based line number.</param>
/// <param name="Column">One-based grapheme-cluster column.</param>
public readonly record struct SourcePosition(int CharIndex, int Line, int Column)
{
    public static SourcePosition From(int charIndex, int line, int column) => new(charIndex, line, column);
}
