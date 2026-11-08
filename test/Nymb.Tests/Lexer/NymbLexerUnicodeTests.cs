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
        var tokens = NymbLexer.Tokenize(input);
        var xToken = Assert.Single(tokens, token => token.Value == "x");

        Assert.Equal(expectedColumn, xToken.Span.Start.Column);
    }

    [Theory]
    [ClassData(typeof(UnicodeGraphemeClusters))]
    public void Grapheme_clusters_are_single_tokens(string visualCharacter, int length)
    {
        var singleToken = Assert.Single(NymbLexer.Tokenize(visualCharacter));

        singleToken.Assert(TokenType.BareToken, visualCharacter, visualCharacter);
        Assert.Equal(length, singleToken.RawValue.Length);
    }
}
