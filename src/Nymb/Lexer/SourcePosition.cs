namespace Nymb.Lexer;

public readonly record struct SourcePosition(int CharIndex, int Line, int Column)
{
    public static SourcePosition From(int charIndex, int line, int column) => new(charIndex, line, column);
}
