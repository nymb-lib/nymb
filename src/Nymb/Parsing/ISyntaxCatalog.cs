using System.Collections.Immutable;

namespace Nymb.Parsing;

internal interface ISyntaxCatalog
{
    ImmutableArray<SyntaxItem> GetSyntaxItems(string name);

    IEnumerable<SyntaxItem> SearchSyntaxItems(string name);
}
