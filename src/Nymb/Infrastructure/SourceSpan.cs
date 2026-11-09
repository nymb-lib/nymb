namespace Nymb.Infrastructure;

/// <summary>
///     Represents a half-open range in lexer input: the start position is included, and the end
///     position is excluded. This applies to both <see cref="SourcePosition.CharIndex" /> and
///     <see cref="SourcePosition.Column" />.
/// </summary>
/// <param name="Start">The included start position of the range.</param>
/// <param name="End">The excluded end position, pointing to the first position after the range.</param>
public readonly record struct SourceSpan(SourcePosition Start, SourcePosition End)
{
    public static SourceSpan From(SourcePosition start, SourcePosition end) => new(start, end);
}
