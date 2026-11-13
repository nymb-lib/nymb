using Nymb.Infrastructure;
using Nymb.Infrastructure.Exceptions;
using Nymb.Lexing;
using Nymb.TestInfrastructure;
using Nymb.TestInfrastructure.Extensions;
using static Nymb.Lexing.Lexer;

namespace Nymb.Tests.Lexing;

public class LexerDelimiterTests
{
    [Theory]
    [InlineData("\0")]
    [InlineData("\a")]
    [InlineData("\b")]
    public void Control_character_delimiters_are_rejected(string controlCharacter)
    {
        var lexerOptions = LexerOptions.Default with { Delimiters = [controlCharacter] };

        var invalidOptionsException =
            Assert.Throws<InvalidOptionsException>(() => Tokenize("", lexerOptions));

        Assert.Equal($"Delimiter '{controlCharacter}' contains an invalid character at column 1.",
            invalidOptionsException.Message);
        var error = Assert.Single(invalidOptionsException.Errors);
        var position = Assert.IsType<InvalidOptionsException.InvalidOptionPosition>(error.Position);
        Assert.Equal(ErrorCode.DelimiterContainsInvalidCharacters, error.ErrorCode);
        Assert.Equal(nameof(LexerOptions.Delimiters), error.Key);
        Assert.Equal(controlCharacter, error.Value);
        Assert.Equal(0, position.Index);
        Assert.Equal(1, position.Column);
        Assert.Equal(invalidOptionsException.Message, error.Message);
    }

    [Theory]
    [InlineData(" ")]
    [InlineData("\t")]
    [InlineData("\r\n")]
    public void Whitespace_only_delimiters_are_ignored(string whitespaceDelimiter)
    {
        var lexerOptions = LexerOptions.Default with
        {
            Delimiters = [whitespaceDelimiter, "::"]
        };

        var lexerItems = Tokenize("left::right", lexerOptions);

        Assert.Collection(
            lexerItems,
            lexerItem => lexerItem.ShouldBe(TokenType.BareToken, "left", "left"),
            lexerItem => lexerItem.ShouldBe(TokenType.Delimiter, "::", "::"),
            lexerItem => lexerItem.ShouldBe(TokenType.BareToken, "right", "right"));
    }

    [Fact]
    public void Delimiter_containing_a_blank_space_is_rejected()
    {
        var lexerOptions = LexerOptions.Default with { Delimiters = [": "] };

        var invalidOptionsException =
            Assert.Throws<InvalidOptionsException>(() => Tokenize("", lexerOptions));

        Assert.Equal("Delimiter ': ' contains an invalid character ' ' at column 2.",
            invalidOptionsException.Message);
        var error = Assert.Single(invalidOptionsException.Errors);
        var position = Assert.IsType<InvalidOptionsException.InvalidOptionPosition>(error.Position);
        Assert.Equal(ErrorCode.DelimiterContainsInvalidCharacters, error.ErrorCode);
        Assert.Equal(nameof(LexerOptions.Delimiters), error.Key);
        Assert.Equal(": ", error.Value);
        Assert.Equal(1, position.Index);
        Assert.Equal(2, position.Column);
        Assert.Equal(invalidOptionsException.Message, error.Message);
    }

    [Fact]
    public void Delimiter_containing_multiple_whitespace_characters_reports_each_invalid_character()
    {
        const string delimiter = ": | =";
        var lexerOptions = LexerOptions.Default with { Delimiters = [delimiter] };

        var invalidOptionsException =
            Assert.Throws<InvalidOptionsException>(() => Tokenize("", lexerOptions));

        Assert.Collection(
            invalidOptionsException.Errors,
            error => Assert.Equal(
                new InvalidOptionsException.InvalidOptions(
                    ErrorCode.DelimiterContainsInvalidCharacters,
                    nameof(LexerOptions.Delimiters),
                    delimiter,
                    new InvalidOptionsException.InvalidOptionPosition(1, 2),
                    $"Delimiter '{delimiter}' contains an invalid character ' ' at column 2."),
                error),
            error => Assert.Equal(
                new InvalidOptionsException.InvalidOptions(
                    ErrorCode.DelimiterContainsInvalidCharacters,
                    nameof(LexerOptions.Delimiters),
                    delimiter,
                    new InvalidOptionsException.InvalidOptionPosition(3, 4),
                    $"Delimiter '{delimiter}' contains an invalid character ' ' at column 4."),
                error));
        Assert.Equal(
            $"Multiple invalid options were found. See the Errors property for details."
            + $"{Environment.NewLine}{Environment.NewLine}Error summary:{Environment.NewLine}"
            + "  DelimiterContainsInvalidCharacters: 2",
            invalidOptionsException.Message);
    }

    [Theory]
    [ClassData(typeof(ControlCharactersData))]
    public void Delimiters_containing_control_or_whitespace_characters_are_rejected(char invalidCharacter, string _)
    {
        var lexerOptions = LexerOptions.Default with { Delimiters = [$"a{invalidCharacter}b"] };

        var invalidOptionsException =
            Assert.Throws<InvalidOptionsException>(() => Tokenize("", lexerOptions));

        Assert.Equal($"Delimiter 'a{invalidCharacter}b' contains an invalid character at column 2.",
            invalidOptionsException.Message);
        var error = Assert.Single(invalidOptionsException.Errors);
        var position = Assert.IsType<InvalidOptionsException.InvalidOptionPosition>(error.Position);
        Assert.Equal(ErrorCode.DelimiterContainsInvalidCharacters, error.ErrorCode);
        Assert.Equal(nameof(LexerOptions.Delimiters), error.Key);
        Assert.Equal($"a{invalidCharacter}b", error.Value);
        Assert.Equal(1, position.Index);
        Assert.Equal(2, position.Column);
    }

    [Fact]
    public void Options_error_index_identifies_invalid_character_after_a_surrogate_pair()
    {
        const string delimiter = "😀😀 ";
        var lexerOptions = LexerOptions.Default with { Delimiters = [delimiter] };

        var exception = Assert.Throws<InvalidOptionsException>(() => Tokenize("", lexerOptions));
        var error = Assert.Single(exception.Errors);
        var position = Assert.IsType<InvalidOptionsException.InvalidOptionPosition>(error.Position);

        Assert.Equal(' ', error.Value[position.Index]);
        Assert.Equal(4, position.Index);
        Assert.Equal(3, position.Column);
    }

    [Fact]
    public void An_emoji_delimiter_preserves_source_positions()
    {
        var lexerOptions = LexerOptions.Default with { Delimiters = ["😀"] };
        var lexerItems = Tokenize("some😀input", lexerOptions);

        Assert.Collection(
            lexerItems,
            lexerItem => lexerItem.ShouldBe(TokenType.BareToken, "some", "some"),
            lexerItem => lexerItem.ShouldBe(
                TokenType.Delimiter,
                "😀",
                "😀",
                SourceSpan.From(SourcePosition.From(4, 1, 5), SourcePosition.From(6, 1, 6))),
            lexerItem => lexerItem.ShouldBe(
                TokenType.BareToken,
                "input",
                "input",
                SourceSpan.From(SourcePosition.From(6, 1, 6), SourcePosition.From(11, 1, 11))));
    }

    [Fact]
    public void Each_configured_emoji_is_a_delimiter()
    {
        var lexerOptions = LexerOptions.Default with { Delimiters = ["😀", "😍", "🤪"] };
        var lexerItems = Tokenize("some😀😍🤪input", lexerOptions);

        Assert.Collection(
            lexerItems,
            lexerItem => lexerItem.ShouldBe(TokenType.BareToken, "some", "some"),
            lexerItem => lexerItem.ShouldBe(
                TokenType.Delimiter,
                "😀",
                "😀",
                SourceSpan.From(SourcePosition.From(4, 1, 5), SourcePosition.From(6, 1, 6))),
            lexerItem => lexerItem.ShouldBe(
                TokenType.Delimiter,
                "😍",
                "😍",
                SourceSpan.From(SourcePosition.From(6, 1, 6), SourcePosition.From(8, 1, 7))),
            lexerItem => lexerItem.ShouldBe(
                TokenType.Delimiter,
                "🤪",
                "🤪",
                SourceSpan.From(SourcePosition.From(8, 1, 7), SourcePosition.From(10, 1, 8))),
            lexerItem => lexerItem.ShouldBe(
                TokenType.BareToken,
                "input",
                "input",
                SourceSpan.From(SourcePosition.From(10, 1, 8), SourcePosition.From(15, 1, 13))));
    }

    [Fact]
    public void A_multi_character_delimiter_is_one_token()
    {
        var lexerOptions = LexerOptions.Default with { Delimiters = ["::"] };
        var lexerItems = Tokenize("left::right", lexerOptions);

        Assert.Collection(
            lexerItems,
            lexerItem => lexerItem.ShouldBe(TokenType.BareToken, "left", "left"),
            lexerItem => lexerItem.ShouldBe(TokenType.Delimiter, "::", "::"),
            lexerItem => lexerItem.ShouldBe(TokenType.BareToken, "right", "right"));
    }

    [Fact]
    public void The_longest_matching_delimiter_takes_precedence_over_its_prefix()
    {
        var lexerOptions = LexerOptions.Default with { Delimiters = [":", "::"] };
        var lexerItems = Tokenize("left::right", lexerOptions);

        Assert.Collection(
            lexerItems,
            lexerItem => lexerItem.ShouldBe(TokenType.BareToken, "left", "left"),
            lexerItem => lexerItem.ShouldBe(TokenType.Delimiter, "::", "::"),
            lexerItem => lexerItem.ShouldBe(TokenType.BareToken, "right", "right"));
    }

    [Fact]
    public void A_shorter_overlapping_delimiter_still_matches_when_the_longer_one_does_not_fit()
    {
        var lexerOptions = LexerOptions.Default with { Delimiters = [":", "::"] };
        var lexerItems = Tokenize("left:", lexerOptions);

        Assert.Collection(
            lexerItems,
            lexerItem => lexerItem.ShouldBe(TokenType.BareToken, "left", "left"),
            lexerItem => lexerItem.ShouldBe(TokenType.Delimiter, ":", ":"));
    }

    [Fact]
    public void Adjacent_delimiters_produce_separate_tokens()
    {
        var lexerOptions = LexerOptions.Default with { Delimiters = ["="] };
        var lexerItems = Tokenize("left==right", lexerOptions);

        Assert.Collection(
            lexerItems,
            lexerItem => lexerItem.ShouldBe(TokenType.BareToken, "left", "left"),
            lexerItem => lexerItem.ShouldBe(TokenType.Delimiter, "=", "="),
            lexerItem => lexerItem.ShouldBe(TokenType.Delimiter, "=", "="),
            lexerItem => lexerItem.ShouldBe(TokenType.BareToken, "right", "right"));
    }

    [Fact]
    public void A_partial_delimiter_at_the_end_remains_in_the_bare_token()
    {
        var lexerOptions = LexerOptions.Default with { Delimiters = ["::"] };
        var lexerItems = Tokenize("left:", lexerOptions);

        var lexerItem = Assert.Single(lexerItems);

        lexerItem.ShouldBe(TokenType.BareToken, "left:", "left:");
    }

    [Fact]
    public void An_empty_delimiter_is_ignored()
    {
        var lexerOptions = LexerOptions.Default with { Delimiters = ["", "::"] };
        var lexerItems = Tokenize("left::right", lexerOptions);

        Assert.Collection(
            lexerItems,
            lexerItem => lexerItem.ShouldBe(TokenType.BareToken, "left", "left"),
            lexerItem => lexerItem.ShouldBe(TokenType.Delimiter, "::", "::"),
            lexerItem => lexerItem.ShouldBe(TokenType.BareToken, "right", "right"));
    }

    [Fact]
    public void Delimiters_inside_quoted_strings_do_not_split_the_string()
    {
        var lexerOptions = LexerOptions.Default with { Delimiters = ["::"] };
        var lexerItems = Tokenize("\"left::right\"", lexerOptions);

        var lexerItem = Assert.Single(lexerItems);

        lexerItem.ShouldBe(TokenType.StringLiteral, "left::right", "\"left::right\"");
    }
}
