using System.Collections.Frozen;
using System.Collections.Immutable;
using System.Globalization;
using System.Text;
using Nymb.Extensions;
using Nymb.Infrastructure;
using Nymb.Infrastructure.Exceptions;
using Nymb.Localization;

namespace Nymb.Lexing;

internal static class Lexer
{
    public static IEnumerable<LexerItem> Tokenize(string input, LexerOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(input);

        options ??= LexerOptions.Default;
        var sanitizedOptions = options with
        {
            Delimiters = options.Delimiters.Where(x => !string.IsNullOrWhiteSpace(x)).ToFrozenSet()
        };

        var invalidOptions = VerifyOptions(sanitizedOptions);
        return invalidOptions.Length > 0
            ? throw new InvalidOptionsException(invalidOptions)
            : RunTokenizer(input, sanitizedOptions);
    }

    private static ImmutableArray<InvalidOptionsException.InvalidOptions> VerifyOptions(LexerOptions config)
    {
        return
        [
            .. config.Delimiters
                .SelectMany(
                    delimiter => delimiter.Index(),
                    (delimiter, delimiterChar) => new
                    {
                        DelimiterCharValue = delimiterChar.Item,
                        DelimiterCharIndex = delimiterChar.Index,
                        Delimiter = delimiter
                    })
                .Where(d => char.IsControl(d.DelimiterCharValue) || char.IsWhiteSpace(d.DelimiterCharValue))
                .Select(d =>
                {
                    var graphemeClusterColumn = d.Delimiter.GetGraphemeClusterIndex(d.DelimiterCharIndex) + 1;
                    var message = ConstructExceptionMessages(d.Delimiter,
                        d.DelimiterCharIndex,
                        graphemeClusterColumn);
                    return new InvalidOptionsException.InvalidOptions(
                        ErrorCode.DelimiterContainsInvalidCharacters,
                        nameof(config.Delimiters),
                        d.Delimiter,
                        new InvalidOptionsException.InvalidOptionPosition(
                            d.DelimiterCharIndex,
                            graphemeClusterColumn),
                        message);
                })
        ];
    }

    private static string ConstructExceptionMessages(string delimiter,
        int delimiterCharIndex,
        int graphemeClusterColumn)
    {
        var invalidCharacter = delimiter[delimiterCharIndex];

        return char.IsControl(invalidCharacter)
            ? $"Delimiter '{delimiter}' contains an invalid character at column {graphemeClusterColumn}."
            : $"Delimiter '{delimiter}' contains an invalid character '{invalidCharacter}' at column {graphemeClusterColumn}.";
    }

    private static IEnumerable<LexerItem> RunTokenizer(string input, LexerOptions options)
    {
        var run = new TokenizationRun(input, options);
        foreach (var token in run.Tokenize())
            yield return token;
    }
}

file class TokenizationRun(string input, LexerOptions options)
{
    private const char SingleQuote = '\'';
    private const char DoubleQuote = '"';
    private const char OpenParenthesis = '(';
    private const char CloseParenthesis = ')';

    private static readonly FrozenDictionary<char, char> AllowedEscapeCharacters = new Dictionary<char, char>
    {
        ['"'] = '"', // double quote
        ['\''] = '\'', // single quote
        ['\\'] = '\\', // backslash
        ['t'] = '\t', // horizontal tab
        ['r'] = '\r', // carriage return
        ['n'] = '\n', // line feed
        ['a'] = '\a', // alert (bell)
        ['b'] = '\b', // backspace
        ['f'] = '\f', // form feed
        ['v'] = '\v', // vertical tab
        ['0'] = '\0' // nul character (NUL)
    }.ToFrozenDictionary();

    private int _charIndex;
    private int _column = 1;
    private int _line = 1;

    private char CurrentChar =>
        !IsAtEnd
            ? input[_charIndex]
            : throw new InvalidOperationException("The lexer is not positioned on a character.");
    private SourcePosition CurrentPosition => SourcePosition.From(_charIndex, _line, _column);
    private bool IsAtEnd => _charIndex >= input.Length;
    private bool IsCurrentCharControl => char.IsControl(CurrentChar);
    private bool IsCurrentCharWhitespace => char.IsWhiteSpace(CurrentChar);

    public IEnumerable<LexerItem> Tokenize()
    {
        while (!IsAtEnd)
        {
            if (IsCurrentCharWhitespace)
            {
                yield return ConsumeWhitespace();
                continue;
            }

            if (IsCurrentCharControl)
            {
                var sourceSpan = SourceSpan.From(CurrentPosition, CurrentPosition);
                yield return ReportInvalidControlCharacter(sourceSpan);
                Advance();
                continue;
            }

            var isStartOfDelimiterSequence = IsStartOfDelimiterSequence(out var delimiterLength);

            var lexerItems = CurrentChar switch
            {
                OpenParenthesis => [ConsumeSingleCharacter(TokenType.OpenParenthesis)],
                CloseParenthesis => [ConsumeSingleCharacter(TokenType.CloseParenthesis)],
                SingleQuote or DoubleQuote => ConsumeStringLiteral(),
                _ => [isStartOfDelimiterSequence ? ConsumeDelimiter(delimiterLength) : ConsumeBareToken()]
            };

            foreach (var lexerItem in lexerItems)
                yield return lexerItem;
        }
    }

    private LexerError ReportInvalidControlCharacter(SourceSpan sourceSpan) =>
        new(ErrorCode.ControlCharacterNotAllowed,
            $"The filter expression contains an invalid control character at index {_charIndex}.",
            new UserMessageLocalization(nameof(UserMessages.InvalidControlCharacterInInputString),
            [
                sourceSpan.Start.Line,
                sourceSpan.Start.Column
            ]),
            sourceSpan);

    private LexerToken ConsumeWhitespace()
    {
        var startPosition = CurrentPosition;
        var startIndex = _charIndex;

        while (!IsAtEnd && IsCurrentCharWhitespace)
            Advance();

        var value = input[startIndex.._charIndex];

        return new LexerToken(TokenType.Whitespace,
            value,
            value,
            SourceSpan.From(startPosition, CurrentPosition));
    }

    private LexerToken ConsumeSingleCharacter(TokenType type)
    {
        var startPosition = CurrentPosition;
        var value = CurrentChar.ToString();
        Advance();

        return new LexerToken(type,
            value,
            value,
            SourceSpan.From(startPosition, CurrentPosition));
    }

    private IEnumerable<LexerItem> ConsumeStringLiteral()
    {
        var startPosition = CurrentPosition;
        var quote = CurrentChar;

        // Discards the actual token if there is at least one error
        var stringLiteralHasAtLeastOneError = false;

        // Lookahead if the string literal isn't terminated.
        // If so, possible errors will be suppressed,
        // because a non-terminated string literal error has precedence over other errors.
        // But let the method complete anyway to get the correct source span.
        var isStringLiteralTerminated = IsStringLiteralTerminated(_charIndex);

        Advance();

        var value = new StringBuilder();

        while (!IsAtEnd)
        {
            var character = CurrentChar;
            if (character == quote)
            {
                Advance();
                var sourceSpan = SourceSpan.From(startPosition, CurrentPosition);
                var rawValue = input[sourceSpan.Start.CharIndex..sourceSpan.End.CharIndex];


                if (!stringLiteralHasAtLeastOneError)
                    yield return new LexerToken(TokenType.StringLiteral,
                        value.ToString(),
                        rawValue,
                        sourceSpan);

                yield break;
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

            if (_charIndex >= input.Length)
                continue;

            if (isStringLiteralTerminated && IsAtEnd)
            {
                stringLiteralHasAtLeastOneError = true;
                var escapeSpan = SourceSpan.From(escapeStart, CurrentPosition);
                yield return ReportUnterminatedEscapeSequence(escapeSpan);

                continue;
            }

            var escapedCharacter = CurrentChar;
            Advance();
            var escapedEnd = CurrentPosition;

            if (!AllowedEscapeCharacters.TryGetValue(escapedCharacter, out var escapedValue) &&
                isStringLiteralTerminated)
            {
                stringLiteralHasAtLeastOneError = true;
                var sourceSpan = SourceSpan.From(escapeStart, escapedEnd);
                yield return ReportInvalidEscapeSequence(escapedCharacter, sourceSpan);
                continue;
            }

            value.Append(escapedValue);
        }

        yield return ReportUnterminatedStringLiteral();

        yield break;

        bool IsStringLiteralTerminated(int charIndex)
        {
            var inputPortion = input.AsSpan(charIndex);

            return inputPortion.Length switch
            {
                0 or 1 => false,
                2 when inputPortion[0] == inputPortion[1] => true,
                _ => IsTerminated(inputPortion[1..])
            };

            bool IsTerminated(ReadOnlySpan<char> inputTail)
            {
                var indexOfQuote = inputTail.IndexOf(quote);
                return indexOfQuote switch
                {
                    -1 => false,
                    > 2 when inputTail[indexOfQuote - 1] != '\\' && inputTail[indexOfQuote - 2] != '\\' => true,
                    > 1 when inputTail[indexOfQuote - 1] != '\\' => true,
                    _ => IsTerminated(inputTail[(indexOfQuote + 1)..])
                };
            }
        }

        LexerError ReportUnterminatedEscapeSequence(SourceSpan escapeSpan) =>
            new(ErrorCode.UnterminatedEscapeSequence,
                $"The filter expression contains an unterminated escape sequence at index {escapeSpan.Start.CharIndex}.",
                new UserMessageLocalization(nameof(UserMessages.UnterminatedEscapeSequence),
                    []),
                escapeSpan);

        LexerError ReportInvalidEscapeSequence(char escapedCharacter, SourceSpan span) =>
            new(ErrorCode.InvalidEscapeSequence,
                $"The filter expression contains an invalid escape sequence '\\{escapedCharacter}' at index {span.Start.CharIndex}.",
                new UserMessageLocalization(nameof(UserMessages.InvalidEscapeSequence),
                    [escapedCharacter],
                    nameof(UserMessages.InvalidEscapeSequenceHint)),
                span);

        LexerError ReportUnterminatedStringLiteral() =>
            new(ErrorCode.UnterminatedQuotedString,
                $"The filter expression contains an unterminated quoted string starting at index {startPosition.CharIndex}",
                new UserMessageLocalization(nameof(UserMessages.UnterminatedQuotedString), [],
                    nameof(UserMessages.UnterminatedQuotedStringHint), [quote]),
                SourceSpan.From(startPosition, CurrentPosition)
            );
    }

    private bool IsStartOfDelimiterSequence(out int delimiterLength)
    {
        var longestMatch = options.Delimiters
            .Where(delimiter =>
                delimiter.Length > 0 &&
                _charIndex + delimiter.Length <= input.Length &&
                input.AsSpan(_charIndex, delimiter.Length).SequenceEqual(delimiter))
            .MaxBy(delimiter => delimiter.Length);

        delimiterLength = longestMatch?.Length ?? 0;
        return longestMatch is not null;
    }

    private LexerToken ConsumeDelimiter(int delimiterLength)
    {
        var startPosition = CurrentPosition;
        var startIndex = _charIndex;

        while (_charIndex < startIndex + delimiterLength)
            Advance();

        var value = input[startIndex.._charIndex];

        return new LexerToken(TokenType.Delimiter,
            value,
            value,
            SourceSpan.From(startPosition, CurrentPosition));
    }

    private LexerToken ConsumeBareToken()
    {
        var startPosition = CurrentPosition;
        var startIndex = _charIndex;

        while (!IsAtEnd &&
               !(IsCurrentCharWhitespace || IsCurrentCharControl) &&
               !IsStartOfDelimiterSequence(out _) &&
               CurrentChar is not OpenParenthesis
                   and not CloseParenthesis
                   and not SingleQuote
                   and not DoubleQuote)
            Advance();

        var value = input[startIndex.._charIndex];

        return new LexerToken(TokenType.BareToken,
            value,
            value,
            SourceSpan.From(startPosition, CurrentPosition));
    }

    private void Advance()
    {
        var currentChar = CurrentChar;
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
                if (IsCurrentCharControl)
                {
                    _charIndex++;
                }
                else
                {
                    var nextGraphemeClusterLength = _charIndex < input.Length
                        ? StringInfo.GetNextTextElementLength(input.AsSpan(_charIndex))
                        : 0;

                    _charIndex += nextGraphemeClusterLength;
                }

                _column++;
                break;
        }
    }
}
