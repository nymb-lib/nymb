using Nymb.Infrastructure;
using Nymb.Lexing;
using Nymb.TestInfrastructure.Extensions;
using static Nymb.Lexing.Lexer;

namespace Nymb.Tests.Lexing;

public class LexerTests
{
    [Fact]
    public void Empty_input_produces_no_tokens()
    {
        Assert.Empty(Tokenize(""));
    }

    [Fact]
    public void A_simple_word_produces_one_bare_token()
    {
        var lexerItems = Tokenize("hello");
        var lexerItem = Assert.Single(lexerItems);

        lexerItem.ShouldBe(TokenType.BareToken, "hello", "hello");
    }

    [Fact]
    public void Unconfigured_punctuation_remains_part_of_a_bare_token()
    {
        var lexerItems = Tokenize("foo=bar");
        var lexerItem = Assert.Single(lexerItems);

        lexerItem.ShouldBe(TokenType.BareToken, "foo=bar", "foo=bar");
    }

    [Fact]
    public void Null_input_is_rejected()
    {
        var exception = Assert.Throws<ArgumentNullException>(() => Tokenize(null!));

        Assert.Equal("input", exception.ParamName);
    }

    [Fact]
    public void Input_is_split_into_bare_tokens_whitespaces_delimiters_and_parentheses()
    {
        var lexerOptions = LexerOptions.Default with { Delimiters = ["="] };
        var lexerItems = Tokenize("(foo = bar)\n", lexerOptions);

        Assert.Collection(
            lexerItems,
            lexerItem => lexerItem.ShouldBe(TokenType.OpenParenthesis, "(", "("),
            lexerItem => lexerItem.ShouldBe(TokenType.BareToken, "foo", "foo"),
            lexerItem => lexerItem.ShouldBe(TokenType.Whitespace, " ", " "),
            lexerItem => lexerItem.ShouldBe(TokenType.Delimiter, "=", "="),
            lexerItem => lexerItem.ShouldBe(TokenType.Whitespace, " ", " "),
            lexerItem => lexerItem.ShouldBe(TokenType.BareToken, "bar", "bar"),
            lexerItem => lexerItem.ShouldBe(TokenType.CloseParenthesis, ")", ")"),
            lexerItem => lexerItem.ShouldBe(TokenType.Whitespace, "\n", "\n"));
    }

    [Fact]
    public void Token_positions_advance_to_the_next_line_after_a_crlf()
    {
        var lexerItems = Tokenize("first\r\nsecond");
        var secondLexerItem = Assert.Single(lexerItems, lexerItem => lexerItem is LexerToken { Value: "second" });

        var secondToken = secondLexerItem.ShouldBeToken();

        secondToken.Span.ShouldBe(SourceSpan.From(
            SourcePosition.From(7, 2, 1),
            SourcePosition.From(13, 2, 7)
        ));
    }

    [Fact]
    public void Lexer_is_deterministic_by_default()
    {
        Assert.Equal(Tokenize("some input"), Tokenize("some input"));
    }

    [Fact]
    public void The_same_token_sequence_can_be_enumerated_more_than_once()
    {
        var lexerItems = Tokenize("some input");
        var firstPass = lexerItems.ToArray();
        var secondPass = lexerItems.ToArray();

        Assert.Equal(firstPass, secondPass);
    }

    [Fact]
    public void Interleaved_enumerations_have_independent_positions()
    {
        var lexerItems = Tokenize("first second");
        using var firstEnumerator = lexerItems.GetEnumerator();
        using var secondEnumerator = lexerItems.GetEnumerator();

        Assert.True(firstEnumerator.MoveNext());
        Assert.True(secondEnumerator.MoveNext());
        Assert.Equal(firstEnumerator.Current, secondEnumerator.Current);

        Assert.True(firstEnumerator.MoveNext());
        Assert.True(secondEnumerator.MoveNext());
        Assert.Equal(firstEnumerator.Current, secondEnumerator.Current);

        Assert.True(firstEnumerator.MoveNext());
        Assert.True(secondEnumerator.MoveNext());
        Assert.Equal(firstEnumerator.Current, secondEnumerator.Current);
    }
}
