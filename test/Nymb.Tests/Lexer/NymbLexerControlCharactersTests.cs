using Nymb.Lexer;
using Nymb.Tests.Lexer.Infrastructure;

namespace Nymb.Tests.Lexer;

public class NymbLexerControlCharactersTests
{
    [Theory]
    [InlineData("\n", "\n")]
    [InlineData("\r", "\r")]
    [InlineData("\r\n", "\r\n")]
    public void Line_break_characters_are_whitespace_tokens(string lineBreak, string expectedValue)
    {
        var tokens = new NymbLexer(lineBreak).Tokenize();
        var whitespaceToken = Assert.Single(tokens);

        whitespaceToken.Assert(TokenType.Whitespace, expectedValue, expectedValue);
    }

    [Fact]
    public void Tab_character_is_a_whitespace_token()
    {
        var tokens = new NymbLexer("\t").Tokenize();
        var whitespaceToken = Assert.Single(tokens);

        whitespaceToken.Assert(TokenType.Whitespace, "\t", "\t");
    }

    [Fact]
    public void Vertical_tab_character_is_a_whitespace_token()
    {
        var tokens = new NymbLexer("\v").Tokenize();
        var whitespaceToken = Assert.Single(tokens);

        whitespaceToken.Assert(TokenType.Whitespace, "\v", "\v");
    }

    [Fact]
    public void Form_feed_character_is_a_whitespace_token()
    {
        var tokens = new NymbLexer("\f").Tokenize();
        var whitespaceToken = Assert.Single(tokens);

        whitespaceToken.Assert(TokenType.Whitespace, "\f", "\f");
    }

    [Theory]
    [ClassData(typeof(NonWhitespaceControlCharactersData))]
    public void Non_whitespace_control_characters_are_rejected(char controlCharacter, string codePoint)
    {
        var input = controlCharacter.ToString();
        var tokens = new NymbLexer(input).Tokenize();
        var formatException = Assert.Throws<FormatException>(tokens.ToList);

        Assert.True(
            formatException.Message.StartsWith("Not allowed control character", StringComparison.Ordinal),
            $"Expected {codePoint} to be rejected, but got: {formatException.Message}");
    }
}
