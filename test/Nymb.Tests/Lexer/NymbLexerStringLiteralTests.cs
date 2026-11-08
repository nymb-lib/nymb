using Nymb.Lexer;

namespace Nymb.Tests.Lexer;

public class NymbLexerStringLiteralTests
{
    [Theory]
    [InlineData("""
                "unfinished
                """, "Unterminated quoted string")]
    [InlineData("'unfinished", "Unterminated quoted string")]
    public void An_unterminated_quoted_string_is_rejected(string input, string expectedMessage)
    {
        var tokens = new NymbLexer(input).Tokenize();
        var exception = Assert.Throws<FormatException>(tokens.ToList);

        Assert.StartsWith(expectedMessage, exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void A_trailing_escape_character_is_rejected()
    {
        const string input = """
                             "unfinished\
                             """;

        var tokens = new NymbLexer(input).Tokenize();
        var exception = Assert.Throws<FormatException>(tokens.ToList);

        Assert.StartsWith("Unterminated escape sequence", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void An_unsupported_escape_sequence_is_rejected()
    {
        const string input = """
                             "bad\q"
                             """;

        var tokens = new NymbLexer(input).Tokenize();
        var exception = Assert.Throws<FormatException>(tokens.ToList);

        Assert.StartsWith("Invalid escape sequence '\\q'", exception.Message, StringComparison.Ordinal);
    }
}
