using Nymb.Lexer;
using Nymb.Tests.Lexer.Infrastructure;

namespace Nymb.Tests.Lexer;

public class NymbLexerUnicodeTests
{
    [Theory]
    [InlineData("🇦🇹🇨 x", 4)]
    [InlineData("a‍b x", 4)]
    [InlineData("a\u1AB0 x", 3)]
    [InlineData("가 x", 3)]
    [InlineData("👩‍💻 x", 3)]
    public void Source_columns_count_grapheme_clusters_not_code_units(string input, int expectedColumn)
    {
        var lexer = new NymbLexer(input);
        var tokens = lexer.Tokenize();
        var xToken = Assert.Single(tokens, token => token.Value == "x");

        Assert.Equal(expectedColumn, xToken.Span.Start.Column);
    }

    [Theory]
    [ClassData(typeof(UnicodeGraphemeClusters))]
    public void Grapheme_clusters_are_single_tokens(string visualCharacter, int length)
    {
        var lexer = new NymbLexer(visualCharacter);
        var singleToken = Assert.Single(lexer.Tokenize());

        Assert.Equal(TokenType.BareToken, singleToken.Type);
        Assert.Equal(visualCharacter, singleToken.Value);
        Assert.Equal(visualCharacter, singleToken.RawValue);
        Assert.Equal(length, singleToken.RawValue.Length);
    }
}
