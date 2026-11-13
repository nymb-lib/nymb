using Nymb.Lexing;
using Nymb.TestInfrastructure;
using Nymb.TestInfrastructure.Extensions;
using static Nymb.Lexing.Lexer;

namespace Nymb.Tests.Lexing;

public class LexerUnicodeTests
{
    [Theory]
    [InlineData("🇦🇹🇨 x", 4)]
    [InlineData("a‍b x", 4)]
    [InlineData("a\u1AB0 x", 3)]
    [InlineData("가 x", 3)]
    [InlineData("👩‍💻 x", 3)]
    public void Source_columns_count_grapheme_clusters_not_code_units(string input, int expectedColumn)
    {
        var lexerItems = Tokenize(input);
        var lexerItem = Assert.Single(lexerItems, lexerItem => lexerItem is LexerToken { Value: "x" });
        var token = lexerItem.ShouldBeToken();

        Assert.Equal(expectedColumn, token.Span.Start.Column);
    }

    [Theory]
    [ClassData(typeof(GraphemeClustersWithMultipleUtf16CodeUnits))]
    public void Grapheme_clusters_are_single_tokens(string visualCharacter, int length)
    {
        var lexerItem = Assert.Single(Tokenize(visualCharacter));
        var token = lexerItem.ShouldBeToken();

        token.ShouldBe(TokenType.BareToken, visualCharacter, visualCharacter);
        Assert.Equal(length, token.RawValue.Length);
    }
}
