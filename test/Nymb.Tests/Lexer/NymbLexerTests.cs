using Nymb.Lexer;
using Nymb.Tests.Lexer.Infrastructure;

namespace Nymb.Tests.Lexer;

public class NymbLexerTests
{
    [Fact]
    public void Empty_input_produces_no_tokens()
    {
        Assert.Empty(new NymbLexer("").Tokenize());
    }

    [Fact]
    public void A_simple_word_produces_one_bare_token()
    {
        var tokens = new NymbLexer("hello").Tokenize();
        var token = Assert.Single(tokens);

        token.Assert(TokenType.BareToken, "hello", "hello");
    }

    [Fact]
    public void Unconfigured_punctuation_remains_part_of_a_bare_token()
    {
        var tokens = new NymbLexer("foo=bar").Tokenize();
        var token = Assert.Single(tokens);

        token.Assert(TokenType.BareToken, "foo=bar", "foo=bar");
    }

    [Fact]
    public void Null_input_is_rejected()
    {
        var exception = Assert.Throws<ArgumentNullException>(() => new NymbLexer(null!));

        Assert.Equal("input", exception.ParamName);
    }

    [Fact]
    public void Input_is_split_into_bare_tokens_whitespaces_delimiters_and_parentheses()
    {
        var lexerConfiguration = NymbLexerConfiguration.Default with { Delimiters = ["="] };
        var tokens = new NymbLexer("(foo = bar)\n").Tokenize(lexerConfiguration);

        Assert.Collection(
            tokens,
            token => token.Assert(TokenType.OpenParenthesis, "(", "("),
            token => token.Assert(TokenType.BareToken, "foo", "foo"),
            token => token.Assert(TokenType.Whitespace, " ", " "),
            token => token.Assert(TokenType.Delimiter, "=", "="),
            token => token.Assert(TokenType.Whitespace, " ", " "),
            token => token.Assert(TokenType.BareToken, "bar", "bar"),
            token => token.Assert(TokenType.CloseParenthesis, ")", ")"),
            token => token.Assert(TokenType.Whitespace, "\n", "\n"));
    }

    [Fact]
    public void Token_positions_advance_to_the_next_line_after_a_crlf()
    {
        var tokens = new NymbLexer("first\r\nsecond").Tokenize();
        var secondToken = Assert.Single(tokens, token => token.Value == "second");

        Assert.Equal(SourcePosition.From(7, 2, 1), secondToken.Span.Start);
        Assert.Equal(SourcePosition.From(13, 2, 7), secondToken.Span.End);
    }

    [Fact]
    public void Lexer_is_deterministic_by_default()
    {
        var lexer = new NymbLexer("some input");

        Assert.Equal(lexer.Tokenize(), lexer.Tokenize());
    }

    [Fact]
    public void The_same_token_sequence_can_be_enumerated_more_than_once()
    {
        var tokens = new NymbLexer("some input").Tokenize();

        var firstPass = tokens.ToArray();
        var secondPass = tokens.ToArray();

        Assert.Equal(firstPass, secondPass);
    }

    [Fact]
    public void Interleaved_enumerations_have_independent_positions()
    {
        var tokens = new NymbLexer("first second").Tokenize();
        using var firstEnumerator = tokens.GetEnumerator();
        using var secondEnumerator = tokens.GetEnumerator();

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
