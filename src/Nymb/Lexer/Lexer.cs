using System.Collections.Frozen;
using System.Globalization;
using System.Text;
using Nymb.Extensions;
using Nymb.Infrastructure;
using Nymb.Infrastructure.Exceptions;
using Nymb.Localization;

namespace Nymb.Lexer;

internal static class Lexer
{
    public static IEnumerable<LexerItem> Tokenize(string input, LexerOptions? lexerOptions = null)
    {
        ArgumentNullException.ThrowIfNull(input);

        var options = lexerOptions ?? LexerOptions.Default;
        var sanitizedOptions = options with
        {
            Delimiters = options.Delimiters.Where(x => !string.IsNullOrWhiteSpace(x)).ToFrozenSet()
        };

        var invalidOptions = VerifyOptions(sanitizedOptions);
        return invalidOptions.Count > 0
            ? throw new InvalidOptionsException(invalidOptions)
            : RunTokenizer(input, sanitizedOptions);
    }

    private static List<InvalidOptionsException.InvalidOptions> VerifyOptions(LexerOptions config)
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
                .Where(x => char.IsControl(x.DelimiterCharValue) || char.IsWhiteSpace(x.DelimiterCharValue))
                .Select(x =>
                {
                    var graphemeClusterColumn = x.Delimiter.GetGraphemeClusterIndex(x.DelimiterCharIndex) + 1;
                    var message = ConstructExceptionMessages(x.Delimiter,
                        x.DelimiterCharIndex,
                        graphemeClusterColumn);
                    return new InvalidOptionsException.InvalidOptions(
                        ErrorCode.DelimiterContainsInvalidCharacters,
                        nameof(config.Delimiters),
                        x.Delimiter,
                        new InvalidOptionsException.InvalidOptionPosition(
                            x.DelimiterCharIndex,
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
    private static readonly FrozenDictionary<char, char> DecodedCharacterByEscapeCharacter = new Dictionary<char, char>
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

    private SourcePosition CurrentPosition => SourcePosition.From(_charIndex, _line, _column);

    public IEnumerable<LexerItem> Tokenize()
    {
        while (_charIndex < input.Length)
        {
            if (char.IsWhiteSpace(input[_charIndex]))
            {
                yield return ConsumeWhitespace();
                continue;
            }

            if (char.IsControl(input[_charIndex]))
            {
                var sourceSpan = SourceSpan.From(CurrentPosition, CurrentPosition);

                yield return new LexerError(ErrorCode.ControlCharacterNotAllowed,
                    $"The filter expression contains an invalid control character at index {_charIndex}.",
                    new UserMessageLocalization(nameof(UserMessages.InvalidControlCharacterInInputString),
                    [
                        sourceSpan.Start.Line,
                        sourceSpan.Start.Column
                    ]),
                    sourceSpan);

                Advance();
                continue;
            }

            var character = input[_charIndex];
            var isStartOfDelimiterSequence = IsStartOfDelimiterSequence(out var delimiterLength);

            var lexerItems = character switch
            {
                '(' => [ConsumeSingleCharacter(TokenType.OpenParenthesis)],
                ')' => [ConsumeSingleCharacter(TokenType.CloseParenthesis)],
                '\'' or '"' => ConsumeStringLiteral(),
                _ => [isStartOfDelimiterSequence ? ConsumeDelimiter(delimiterLength) : ConsumeBareToken()]
            };

            foreach (var lexerItem in lexerItems)
                yield return lexerItem;
        }
    }

    private LexerToken ConsumeWhitespace()
    {
        var startPosition = CurrentPosition;
        var startIndex = _charIndex;

        while (_charIndex < input.Length && char.IsWhiteSpace(input[_charIndex]))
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
        var value = input[_charIndex].ToString();
        Advance();

        return new LexerToken(type,
            value,
            value,
            SourceSpan.From(startPosition, CurrentPosition));
    }

    private IEnumerable<LexerItem> ConsumeStringLiteral()
    {
        var startPosition = CurrentPosition;
        var quote = input[_charIndex];

        var stringLiteralHasAtLeasOneError = false;
        var isStringLiteralTerminated = IsStringLiteralTerminated(_charIndex);

        Advance();

        var value = new StringBuilder();

        while (_charIndex < input.Length)
        {
            var character = input[_charIndex];
            if (character == quote)
            {
                Advance();
                var sourceSpan = SourceSpan.From(startPosition, CurrentPosition);
                var rawValue = input[sourceSpan.Start.CharIndex..sourceSpan.End.CharIndex];


                if (!stringLiteralHasAtLeasOneError)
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

            if (isStringLiteralTerminated && _charIndex == input.Length)
            {
                stringLiteralHasAtLeasOneError = true;
                var escapeSpan = SourceSpan.From(escapeStart, CurrentPosition);
                yield return new LexerError(ErrorCode.UnterminatedEscapeSequence,
                    $"The filter expression contains an unterminated escape sequence at index {escapeSpan.Start.CharIndex}.",
                    new UserMessageLocalization(nameof(UserMessages.UnterminatedEscapeSequence),
                        []),
                    escapeSpan);

                continue;
            }

            var escapedCharacter = input[_charIndex];
            Advance();
            var escapedEnd = CurrentPosition;

            if (!DecodedCharacterByEscapeCharacter.TryGetValue(escapedCharacter, out var escapedValue) &&
                isStringLiteralTerminated)
            {
                stringLiteralHasAtLeasOneError = true;
                yield return new LexerError(ErrorCode.InvalidEscapeSequence,
                    $"The filter expression contains an invalid escape sequence '\\{escapedCharacter}' at index {escapeStart.CharIndex}.",
                    new UserMessageLocalization(nameof(UserMessages.InvalidEscapeSequence),
                        [escapedCharacter],
                        nameof(UserMessages.InvalidEscapeSequenceHint)),
                    SourceSpan.From(escapeStart, escapedEnd));

                continue;
            }

            value.Append(escapedValue);
        }

        yield return new LexerError(ErrorCode.UnterminatedQuotedString,
            $"The filter expression contains an unterminated quoted string starting at index {startPosition.CharIndex}",
            new UserMessageLocalization(nameof(UserMessages.UnterminatedQuotedString), [],
                nameof(UserMessages.UnterminatedQuotedStringHint), [quote]),
            SourceSpan.From(startPosition, CurrentPosition)
        );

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

        while (_charIndex < input.Length &&
               !(char.IsWhiteSpace(input[_charIndex]) || char.IsControl(input[_charIndex])) &&
               !IsStartOfDelimiterSequence(out _) &&
               input[_charIndex] is not '(' and not ')' and not '\'' and not '"')
            Advance();

        var value = input[startIndex.._charIndex];

        return new LexerToken(TokenType.BareToken,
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
                var isControlCharacter = char.IsControl(currentChar);

                if (isControlCharacter)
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
