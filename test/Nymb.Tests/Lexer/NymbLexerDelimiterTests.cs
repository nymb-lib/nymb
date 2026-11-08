using Nymb.Lexer;

namespace Nymb.Tests.Lexer;

public class NymbLexerDelimiterTests
{
    [Fact]
    public void An_emoji_delimiter_preserves_source_positions()
    {
        var lexerConfiguration = NymbLexerConfiguration.Default with { Delimiters = ["😀"] };
        var tokens = new NymbLexer("some😀input").Tokenize(lexerConfiguration);

        Assert.Collection(
            tokens,
            token => AssertToken(token, TokenType.BareToken, "some", "some"),
            token => AssertToken(
                token,
                TokenType.Delimiter,
                "😀",
                "😀",
                SourceSpan.From(SourcePosition.From(4, 1, 5), SourcePosition.From(6, 1, 6))),
            token => AssertToken(
                token,
                TokenType.BareToken,
                "input",
                "input",
                SourceSpan.From(SourcePosition.From(6, 1, 6), SourcePosition.From(11, 1, 11))));
    }

    [Fact]
    public void Each_configured_emoji_is_a_delimiter()
    {
        var lexerConfiguration = NymbLexerConfiguration.Default with { Delimiters = ["😀", "😍", "🤪"] };
        var tokens = new NymbLexer("some😀😍🤪input").Tokenize(lexerConfiguration);

        Assert.Collection(
            tokens,
            token => AssertToken(token, TokenType.BareToken, "some", "some"),
            token => AssertToken(
                token,
                TokenType.Delimiter,
                "😀",
                "😀",
                SourceSpan.From(SourcePosition.From(4, 1, 5), SourcePosition.From(6, 1, 6))),
            token => AssertToken(
                token,
                TokenType.Delimiter,
                "😍",
                "😍",
                SourceSpan.From(SourcePosition.From(6, 1, 6), SourcePosition.From(8, 1, 7))),
            token => AssertToken(
                token,
                TokenType.Delimiter,
                "🤪",
                "🤪",
                SourceSpan.From(SourcePosition.From(8, 1, 7), SourcePosition.From(10, 1, 8))),
            token => AssertToken(
                token,
                TokenType.BareToken,
                "input",
                "input",
                SourceSpan.From(SourcePosition.From(10, 1, 8), SourcePosition.From(15, 1, 13))));
    }

    [Fact]
    public void A_multi_character_delimiter_is_one_token()
    {
        var lexerConfiguration = NymbLexerConfiguration.Default with { Delimiters = ["::"] };
        var tokens = new NymbLexer("left::right").Tokenize(lexerConfiguration);

        Assert.Collection(
            tokens,
            token => AssertToken(token, TokenType.BareToken, "left", "left"),
            token => AssertToken(token, TokenType.Delimiter, "::", "::"),
            token => AssertToken(token, TokenType.BareToken, "right", "right"));
    }

    [Fact]
    public void Adjacent_delimiters_produce_separate_tokens()
    {
        var lexerConfiguration = NymbLexerConfiguration.Default with { Delimiters = ["="] };
        var tokens = new NymbLexer("left==right").Tokenize(lexerConfiguration);

        Assert.Collection(
            tokens,
            token => AssertToken(token, TokenType.BareToken, "left", "left"),
            token => AssertToken(token, TokenType.Delimiter, "=", "="),
            token => AssertToken(token, TokenType.Delimiter, "=", "="),
            token => AssertToken(token, TokenType.BareToken, "right", "right"));
    }

    [Fact]
    public void A_partial_delimiter_at_the_end_remains_in_the_bare_token()
    {
        var lexerConfiguration = NymbLexerConfiguration.Default with { Delimiters = ["::"] };
        var tokens = new NymbLexer("left:").Tokenize(lexerConfiguration);

        var token = Assert.Single(tokens);

        AssertToken(token, TokenType.BareToken, "left:", "left:");
    }

    [Fact]
    public void Delimiters_inside_quoted_strings_do_not_split_the_string()
    {
        var lexerConfiguration = NymbLexerConfiguration.Default with { Delimiters = ["::"] };
        var tokens = new NymbLexer("\"left::right\"").Tokenize(lexerConfiguration);

        var token = Assert.Single(tokens);

        AssertToken(token, TokenType.StringLiteral, "left::right", "\"left::right\"");
    }

    private static void AssertToken(Token token, TokenType type, string value, string rawValue)
    {
        Assert.Equal(type, token.Type);
        Assert.Equal(value, token.Value);
        Assert.Equal(rawValue, token.RawValue);
    }

    private static void AssertToken(Token token, TokenType type, string value, string rawValue, SourceSpan span)
    {
        AssertToken(token, type, value, rawValue);
        Assert.Equal(span, token.Span);
    }
}
