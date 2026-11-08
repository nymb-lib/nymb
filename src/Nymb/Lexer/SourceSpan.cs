namespace Nymb.Lexer;

public readonly record struct SourceSpan(SourcePosition Start, SourcePosition End)
{
    public static SourceSpan From(SourcePosition start, SourcePosition end) => new(start, end);
}
