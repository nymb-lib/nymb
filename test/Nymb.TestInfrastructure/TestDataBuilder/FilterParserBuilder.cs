using System.Collections.Immutable;
using Nymb.Lexing;
using Nymb.Parsing;
using Nymb.TestInfrastructure.TestDoubles;
using static Nymb.Lexing.Lexer;

namespace Nymb.TestInfrastructure.TestDataBuilder;

internal union Tokens(IToken,
    IEnumerable<IToken>,
    IEnumerable<LexerItem>);

internal union SyntaxItems(SyntaxItem,
    IEnumerable<SyntaxItem>,
    NamedSyntaxItem,
    ValueSyntaxItem,
    ComparisonSyntaxItem);

internal record FilterParserBuilder : ITestData<FilterParser, FilterParserBuilder>
{
    public Tokens Tokens { get; init; } = Tokenize("Test");

    public SyntaxItems CatalogSyntaxItems { get; init; } =
        new NamedSyntaxItem("Test");

    public static FilterParserBuilder Default => new();

    public FilterParser Build()
    {
        ImmutableArray<IToken> tokens = Tokens switch
        {
            IToken t => [t],
            IEnumerable<IToken> t => [.. t],
            IEnumerable<LexerItem> items => [.. items.Select(x => x is LexerToken t ? t : null).OfType<IToken>()]
        };

        ImmutableArray<SyntaxItem> syntaxItems = CatalogSyntaxItems switch
        {
            SyntaxItem s => [s],
            IEnumerable<SyntaxItem> s => [.. s],
            NamedSyntaxItem n => [n],
            ValueSyntaxItem v => [v],
            ComparisonSyntaxItem c => [c],
        };

        return new FilterParser(tokens, new FakeCatalog(syntaxItems));
    }
}
