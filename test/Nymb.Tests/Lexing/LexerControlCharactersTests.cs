using Nymb.Infrastructure;
using Nymb.Lexing;
using Nymb.Localization;
using Nymb.TestInfrastructure;
using Nymb.TestInfrastructure.Extensions;
using static Nymb.Lexing.Lexer;

namespace Nymb.Tests.Lexing;

public class LexerControlCharactersTests
{
    [Theory]
    [InlineData("\n", "\n")]
    [InlineData("\r", "\r")]
    [InlineData("\r\n", "\r\n")]
    public void Line_break_characters_are_whitespace_tokens(string lineBreak, string expectedValue)
    {
        var lexerItems = Tokenize(lineBreak);
        var lexerItem = Assert.Single(lexerItems);

        lexerItem.ShouldBe(TokenType.Whitespace, expectedValue, expectedValue);
    }

    [Fact]
    public void Tab_character_is_a_whitespace_token()
    {
        var lexerItems = Tokenize("\t");
        var lexerItem = Assert.Single(lexerItems);

        lexerItem
            .ShouldBeToken()
            .ShouldBe(TokenType.Whitespace, "\t", "\t");
    }

    [Fact]
    public void A_tab_advances_the_source_column_by_one()
    {
        var lexerItem = Assert.Single(Tokenize("a\tb"), lexerItem => lexerItem is LexerToken { Value: "b" });
        var token = lexerItem.ShouldBeToken();

        Assert.Equal(SourcePosition.From(2, 1, 3), token.Span.Start);
    }

    [Fact]
    public void Vertical_tab_character_is_a_whitespace_token()
    {
        var lexerItems = Tokenize("\v");
        var lexerItem = Assert.Single(lexerItems);

        lexerItem
            .ShouldBeToken()
            .ShouldBe(TokenType.Whitespace, "\v", "\v");
    }

    [Fact]
    public void Form_feed_character_is_a_whitespace_token()
    {
        var lexerItems = Tokenize("\f");
        var lexerItem = Assert.Single(lexerItems);

        lexerItem
            .ShouldBeToken()
            .ShouldBe(TokenType.Whitespace, "\f", "\f");
    }

    [Theory]
    [ClassData(typeof(NonWhitespaceControlCharactersData))]
    public void Non_whitespace_control_characters_are_rejected(char controlCharacter, string _)
    {
        var input = controlCharacter.ToString();
        var lexerItems = Tokenize(input);
        var lexerItem = Assert.Single(lexerItems);
        var expectedSpan = SourceSpan.From(
            SourcePosition.From(0, 1, 1),
            SourcePosition.From(0, 1, 1));

        lexerItem
            .ShouldBeLexerError()
            .ShouldBe(
                ErrorCode.ControlCharacterNotAllowed,
                "The filter expression contains an invalid control character at index 0.",
                nameof(UserMessages.InvalidControlCharacterInInputString),
                [1, 1],
                expectedSpan);
    }

    [Fact]
    public void Control_character_localization_uses_its_line_and_column()
    {
        var error = Assert.Single(Tokenize("first\r\nx\a").OfTypeLexerErrors());

        Assert.Equal(nameof(UserMessages.InvalidControlCharacterInInputString), error.UserMessage.Key);
        Assert.Equal([2, 2], error.UserMessage.FormatArgs);
        Assert.Null(error.UserMessage.HintKey);
        Assert.Empty(error.UserMessage.HintFormatArgs);
    }

    [Fact]
    public void Source_span_points_to_correct_position_of_rejected_input_with_a_control_character()
    {
        var lexerItems = Tokenize("a = b AND\a c = d");
        var lexerErrors = Assert.Single(lexerItems.OfTypeLexerErrors());

        lexerErrors.SourceSpan.ShouldBe(SourceSpan.From(
            SourcePosition.From(9, 1, 10),
            SourcePosition.From(9, 1, 10)));
    }

    [Fact]
    public void Each_invalid_control_character_has_its_own_diagnostic()
    {
        const char alertCharacter = '\a';
        const char backspaceCharacter = '\b';
        var lexerErrors = Tokenize($"a = b{alertCharacter}AND{backspaceCharacter} c = d")
            .OfTypeLexerErrors();

        Assert.Collection(
            lexerErrors,
            alert => alert.SourceSpan.ShouldBe(SourceSpan.From(
                SourcePosition.From(5, 1, 6),
                SourcePosition.From(5, 1, 6))),
            backspace => backspace.SourceSpan.ShouldBe(SourceSpan.From(
                SourcePosition.From(9, 1, 10),
                SourcePosition.From(9, 1, 10))));
    }

    [Fact]
    public void Control_characters_are_rejected_at_every_position()
    {
        var lexerErrors = Tokenize("\aa =\a b\aAND\a c = d\a")
            .OfTypeLexerErrors()
            .ToArray();

        Assert.Equal(5, lexerErrors.Length);
    }
}
