using System.Collections.Frozen;
using System.Collections.Immutable;
using Nymb.Infrastructure.Search;

namespace Nymb.Parsing.SyntaxCatalogs;

internal abstract class SyntaxCatalogBase : ISyntaxCatalog
{
    private readonly FuzzyMatcher<SyntaxItem> _fuzzyMatcher;

    private readonly FrozenDictionary<string, ImmutableArray<SyntaxItem>> _syntaxItemsByName;

    protected SyntaxCatalogBase(IEnumerable<SyntaxItem> syntaxItems)
    {
        ArgumentNullException.ThrowIfNull(syntaxItems);

        var items = syntaxItems.ToImmutableArray();
        _syntaxItemsByName = items
            .GroupBy(item => item.Name)
            .ToFrozenDictionary(
                group => group.Key,
                group => group.ToImmutableArray());

        _fuzzyMatcher = new FuzzyMatcher<SyntaxItem>(
            items,
            item => item is ComparisonSyntaxItem comparison
                ? [comparison.Name, comparison.Operator]
                : [item.Name],
            FuzzyMatcherOptions.Default);
    }

    public ImmutableArray<SyntaxItem> GetSyntaxItems(string name)
    {
        var syntaxItemsOrDefault = _syntaxItemsByName.GetValueOrDefault(name);

        return syntaxItemsOrDefault.IsDefault
            ? []
            : syntaxItemsOrDefault;
    }

    public IEnumerable<SyntaxItem> SearchSyntaxItems(string name) => _fuzzyMatcher.FindMatches(name);
}
