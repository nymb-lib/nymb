using Nymb.FilterPredicates;
using Nymb.FilterPredicates.ExpressionFilterPredicates;

namespace Nymb.Parsing.SyntaxCatalogs;

internal class ExpressionCatalog(IEnumerable<ExpressionFilterPredicate> expressionFilterPredicates)
    : SyntaxCatalogBase(CreateSyntaxItems(expressionFilterPredicates))
{
    private static IEnumerable<SyntaxItem> CreateSyntaxItems(
        IEnumerable<ExpressionFilterPredicate> expressionFilterPredicates)
    {
        ArgumentNullException.ThrowIfNull(expressionFilterPredicates);

        foreach (var predicate in expressionFilterPredicates)
        {
            switch (predicate)
            {
                case IComparisonFilterPredicate comparison:
                    foreach (var @operator in comparison.Operators.ToImmutableArray())
                        yield return new SyntaxItem(new ComparisonSyntaxItem(comparison.Name, @operator));
                    break;
                case IValueFilterPredicate value:
                    yield return new SyntaxItem(new ValueSyntaxItem(value.Name));
                    break;
                case INamedFilterPredicate named:
                    yield return new SyntaxItem(new NamedSyntaxItem(named.Name));
                    break;
            }
        }
    }
}
