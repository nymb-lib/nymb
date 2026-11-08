using System.Globalization;
using System.Text;

namespace Nymb.Lexer;

internal sealed class NymbLexer
{
    private readonly string _input;

    public NymbLexer(string input)
    {
        ArgumentNullException.ThrowIfNull(input);

        _input = input;
    }

    public List<Token> Tokenize(NymbLexerConfiguration? configuration = null)
    {
        var config = configuration ?? NymbLexerConfiguration.Default;
        if (config.Delimiters.Any(x => x.Any(c => char.IsWhiteSpace(c) || char.IsControl(c))))
            throw new FormatException("Delimiters must not contain control characters.");

        return new TokenizationRun(_input, config).Tokenize();
    }
}

file class TokenizationRun(string input, NymbLexerConfiguration configuration)
{
    private int _charIndex;
    private int _column = 1;
    private int _line = 1;

    private SourcePosition CurrentPosition => SourcePosition.From(_charIndex, _line, _column);

    public List<Token> Tokenize()
    {
        var tokens = new List<Token>();

        while (_charIndex < input.Length)
        {
            if (char.IsWhiteSpace(input[_charIndex]))
            {
                tokens.Add(ConsumeWhitespace());
                continue;
            }

            if (char.IsControl(input[_charIndex]))
            {
                var sourceSpan = SourceSpan.From(CurrentPosition, CurrentPosition);
                throw new FormatException(FormatDiagnostic("Not allowed control character", sourceSpan));
            }

            var character = input[_charIndex];
            var isStartOfDelimiterSequence = IsStartOfDelimiterSequence(out var delimiterLength);

            switch (character)
            {
                case '(':
                    tokens.Add(ConsumeSingleCharacter(TokenType.OpenParenthesis));
                    break;
                case ')':
                    tokens.Add(ConsumeSingleCharacter(TokenType.CloseParenthesis));
                    break;
                case '\'':
                case '"':
                    tokens.Add(ConsumeStringLiteral());
                    break;
                default:
                    tokens.Add(isStartOfDelimiterSequence
                        ? ConsumeDelimiter(delimiterLength)
                        : ConsumeBareToken());
                    break;
            }
        }

        return tokens;
    }

    private Token ConsumeDelimiter(int delimiterLength)
    {
        var startPosition = CurrentPosition;
        var startIndex = _charIndex;

        while (_charIndex < startIndex + delimiterLength)
            Advance();

        var delimiter = input[startIndex.._charIndex];

        return new Token(TokenType.Delimiter, delimiter,
            delimiter,
            SourceSpan.From(startPosition, CurrentPosition));
    }

    private bool IsStartOfDelimiterSequence(out int delimiterLength)
    {
        delimiterLength = 0;
        foreach (var delimiter in configuration.Delimiters)
        {
            if (_charIndex + delimiter.Length > input.Length)
                return false;

            var foundDelimiter = input.AsSpan(_charIndex, delimiter.Length);

            if (!foundDelimiter.SequenceEqual(delimiter))
                continue;

            delimiterLength = foundDelimiter.Length;
            return true;
        }

        return false;
    }

    private Token ConsumeWhitespace()
    {
        var startPosition = CurrentPosition;
        var startIndex = _charIndex;

        while (_charIndex < input.Length && char.IsWhiteSpace(input[_charIndex]))
            Advance();

        var value = input[startIndex.._charIndex];
        return new Token(TokenType.Whitespace, value, value, SourceSpan.From(startPosition, CurrentPosition));
    }

    private Token ConsumeSingleCharacter(TokenType type)
    {
        var startPosition = CurrentPosition;
        var value = input[_charIndex].ToString();
        Advance();

        return new Token(type, value, value, SourceSpan.From(startPosition, CurrentPosition));
    }

    private Token ConsumeStringLiteral()
    {
        var startPosition = CurrentPosition;
        var quote = input[_charIndex];
        Advance();
        var value = new StringBuilder();

        while (_charIndex < input.Length)
        {
            var character = input[_charIndex];
            if (character == quote)
            {
                Advance();
                var span = SourceSpan.From(startPosition, CurrentPosition);
                var rawValue = input[span.Start.CharIndex..span.End.CharIndex];
                return new Token(TokenType.StringLiteral, value.ToString(), rawValue, span);
            }

            if (character != '\\')
            {
                var characterStart = _charIndex;
                Advance();
                value.Append(input.AsSpan(characterStart, _charIndex - characterStart));
                continue;
            }

            var escapeStart = CurrentPosition;
            Advance();

            if (_charIndex == input.Length)
            {
                var escapeSpan = SourceSpan.From(escapeStart, CurrentPosition);
                throw new FormatException(FormatDiagnostic("Unterminated escape sequence", escapeSpan));
            }

            var escapedCharacter = input[_charIndex];
            Advance();
            var escapedValue = escapedCharacter switch
            {
                '"' => '"', // double quote
                '\'' => '\'', // single quote
                '\\' => '\\', // backslash
                't' => '\t', // horizontal tab
                'r' => '\r', // carriage return
                'n' => '\n', // line feed
                'a' => '\a', // alert (bell)
                'b' => '\b', // backspace
                'f' => '\f', // form feed
                'v' => '\v', // vertical tab
                '0' => '\0', // nul character (NUL)
                _ => throw new FormatException(FormatDiagnostic(
                    $"Invalid escape sequence '\\{escapedCharacter}'",
                    SourceSpan.From(escapeStart, CurrentPosition)))
            };

            value.Append(escapedValue);
        }

        var errorSpan = SourceSpan.From(startPosition, CurrentPosition);
        throw new FormatException(FormatDiagnostic("Unterminated quoted string", errorSpan));
    }

    private Token ConsumeBareToken()
    {
        var startPosition = CurrentPosition;
        var startIndex = _charIndex;

        while (_charIndex < input.Length &&
               !char.IsWhiteSpace(input[_charIndex]) &&
               !IsStartOfDelimiterSequence(out _) &&
               input[_charIndex] is not '(' and not ')' and not '\'' and not '"')
            Advance();

        var value = input[startIndex.._charIndex];
        return new Token(TokenType.BareToken,
            value,
            value,
            SourceSpan.From(startPosition, CurrentPosition));
    }

    private void Advance()
    {
        var currentChar = input[_charIndex];
        switch (currentChar)
        {
            case '\r':
            {
                var offset = _charIndex + 1 < input.Length && input[_charIndex + 1] == '\n' ? 2 : 1;
                _charIndex += offset;
                _line++;
                _column = 1;
                break;
            }
            case '\n':
                _charIndex++;
                _line++;
                _column = 1;
                break;
            default:
                _charIndex += GetLengthOfGraphemeCluster(_charIndex);
                _column++;
                break;
        }

        return;

        int GetLengthOfGraphemeCluster(int index) =>
            index >= input.Length
                ? 0
                : StringInfo.GetNextTextElementLength(input.AsSpan(index));
    }

    private string FormatDiagnostic(string message, SourceSpan span)
    {
        var (sourceExcerpt, markerColumn) = GetSourceExcerpt(span);
        var marker = new string(' ', markerColumn) + '↑';

        return $"""
                {message} at line {span.Start.Line}, column {span.Start.Column}.
                {sourceExcerpt}{Environment.NewLine}{marker}
                """;
    }

    private (string Text, int MarkerColumn) GetSourceExcerpt(SourceSpan span)
    {
        var lineStart = input.AsSpan(0, span.Start.CharIndex).LastIndexOfAny('\r', '\n') + 1;
        var lineEndOffset = input.AsSpan(span.Start.CharIndex).IndexOfAny('\r', '\n');
        var lineEnd = lineEndOffset < 0 ? input.Length : span.Start.CharIndex + lineEndOffset;

        const int contextBefore = 15;
        const int contextAfter = 15;

        var excerptStart = Math.Max(lineStart, span.Start.CharIndex - contextBefore);
        var excerptEnd = Math.Min(lineEnd, span.Start.CharIndex + contextAfter);
        var hasLeadingOmission = excerptStart > lineStart;
        var hasTrailingOmission = excerptEnd < lineEnd;

        var text =
            $"{(hasLeadingOmission ? "…" : "")}{input[excerptStart..excerptEnd]}{(hasTrailingOmission ? "…" : "")}";
        var markerColumn = (hasLeadingOmission ? 1 : 0) + span.Start.CharIndex - excerptStart;

        return (text, markerColumn);
    }
}
