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
            token => AssertToken(token, TokenType.OpenParenthesis, "(", "("),
            token => AssertToken(token, TokenType.BareToken, "foo", "foo"),
            token => AssertToken(token, TokenType.Whitespace, " ", " "),
            token => AssertToken(token, TokenType.Delimiter, "=", "="),
            token => AssertToken(token, TokenType.Whitespace, " ", " "),
            token => AssertToken(token, TokenType.BareToken, "bar", "bar"),
            token => AssertToken(token, TokenType.CloseParenthesis, ")", ")"),
            token => AssertToken(token, TokenType.Whitespace, "\n", "\n"));
        return;

        void AssertToken(Token token, TokenType type, string value, string rawValue)
        {
            Assert.Equal(type, token.Type);
            Assert.Equal(value, token.Value);
            Assert.Equal(rawValue, token.RawValue);
        }
    }

    [Fact]
    public void Token_positions_advance_to_the_next_line_after_a_crlf()
    {
        var tokens = new NymbLexer("first\r\nsecond").Tokenize();
        var secondToken = Assert.Single(tokens, token => token.Value == "second");

        Assert.Equal(new SourcePosition(7, 2, 1), secondToken.Span.Start);
        Assert.Equal(new SourcePosition(13, 2, 7), secondToken.Span.End);
    }

    [Fact]
    public void Lexer_is_deterministic_by_default()
    {
        var lexer = new NymbLexer("some input");

        Assert.Equal(lexer.Tokenize(), lexer.Tokenize());
    }
}
