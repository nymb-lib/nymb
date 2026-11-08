using Nymb.Lexer;

namespace Nymb.Tests.Lexer;

public class NymbLexerStringLiteralTests
{
    [Theory]
    [InlineData("\"unfinished", "Unterminated quoted string")]
    [InlineData("'unfinished", "Unterminated quoted string")]
    public void An_unterminated_quoted_string_is_rejected(string input, string expectedMessage)
    {
        var exception = Assert.Throws<FormatException>(() => new NymbLexer(input).Tokenize());

        Assert.StartsWith(expectedMessage, exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void A_trailing_escape_character_is_rejected()
    {
        const string input = "\"unfinished\\";

        var exception = Assert.Throws<FormatException>(() => new NymbLexer(input).Tokenize());

        Assert.StartsWith("Unterminated escape sequence", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void An_unsupported_escape_sequence_is_rejected()
    {
        const string input = "\"bad\\q\"";

        var exception = Assert.Throws<FormatException>(() => new NymbLexer(input).Tokenize());

        Assert.StartsWith("Invalid escape sequence '\\q'", exception.Message, StringComparison.Ordinal);
    }
}
