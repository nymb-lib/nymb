using Nymb.Lexer;

namespace Nymb.Tests.Lexer;

public class NymbLexerStringLiteralTests
{
    [Fact]
    public void An_escaped_quote_can_appear_inside_a_quoted_string()
    {
        const string input = """
                             "say -> \" <- hello"
                             """;

        const string expectedValue = """
                                     say -> " <- hello
                                     """;

        var tokens = new NymbLexer(input).Tokenize();
        var token = Assert.Single(tokens);

        Assert.Equal(expectedValue, token.Value);
        Assert.Equal(input, token.RawValue);
    }

    [Fact]
    public void An_escaped_backslash_becomes_one_literal_backslash()
    {
        const string input = """
                             "C:\\temp"
                             """;
        var token = Assert.Single(new NymbLexer(input).Tokenize());

        Assert.Equal("""C:\temp""", token.Value);
        Assert.Equal(input, token.RawValue);
    }

    [Theory]
    [InlineData("""\t""", "\t")]
    [InlineData("""\r""", "\r")]
    [InlineData("""\n""", "\n")]
    [InlineData("""\a""", "\a")]
    [InlineData("""\b""", "\b")]
    [InlineData("""\f""", "\f")]
    [InlineData("""\v""", "\v")]
    [InlineData("""\0""", "\0")]
    public void An_allowed_backslash_sequence_represents_a_control_character(string escape, string expectedCharacter)
    {
        var source = $"""
                      "before{escape}after"
                      """;
        var token = Assert.Single(new NymbLexer(source).Tokenize());

        Assert.Equal($"before{expectedCharacter}after", token.Value);
        Assert.Equal(source, token.RawValue);
    }

    [Fact]
    public void An_escaped_single_quote_can_appear_inside_a_single_quoted_string()
    {
        const string input = """
                             'can\'t'
                             """;
        var token = Assert.Single(new NymbLexer(input).Tokenize());

        Assert.Equal("can't", token.Value);
        Assert.Equal(input, token.RawValue);
    }

    [Fact]
    public void A_literal_line_break_inside_a_quoted_string_is_preserved()
    {
        const string source = """
                              "first
                              second"
                              """;
        const string expectedValue = """
                                     first
                                     second
                                     """;
        var token = Assert.Single(new NymbLexer(source).Tokenize());

        Assert.Equal(expectedValue, token.Value);
        Assert.Equal(source, token.RawValue);
    }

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
