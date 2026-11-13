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
        _syntaxItemsByName = InitializeSyntaxItemsByName(items);

        _fuzzyMatcher = new FuzzyMatcher<SyntaxItem>(
            items,
            item => item is ComparisonSyntaxItem comparison
                ? [comparison.Name, comparison.Operator]
                : [item.Name],
            FuzzyMatcherOptions.Default);
    }

    private static FrozenDictionary<string, ImmutableArray<SyntaxItem>> InitializeSyntaxItemsByName(
        ImmutableArray<SyntaxItem> items)
    {
        var duplicateNames = items
            .Select(item => item switch
            {
                NamedSyntaxItem named => (named.Name, Kind: "named"),
                ValueSyntaxItem value => (value.Name, Kind: "value"),
                ComparisonSyntaxItem comparison => ($"{comparison.Name}{comparison.Operator}", Kind: "comparison"),
                _ => ((string Name, string Kind)?)null
            })
            .OfType<(string Name, string Kind)>()
            .CountBy(pair => (pair.Name, pair.Kind))
            .Where(pair => pair.Value > 1)
            .Select(pair => $"{pair.Key.Kind} ({pair.Key.Name})")
            .ToArray();

        if (duplicateNames.Length > 0)
            throw new InvalidOperationException(
                $"Duplicate syntax items found: {string.Join(", ", duplicateNames)}.");

        return items
            .GroupBy(item => item.Name)
            .ToFrozenDictionary(
                group => group.Key,
                group => group.ToImmutableArray());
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
