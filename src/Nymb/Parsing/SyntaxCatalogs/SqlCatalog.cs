using Nymb.FilterPredicates;
using Nymb.FilterPredicates.SqlFilterPredicates;

namespace Nymb.Parsing.SyntaxCatalogs;

internal class SqlCatalog(IEnumerable<SqlFilterPredicate> sqlFilterPredicates)
: SyntaxCatalogBase(CreateSyntaxItems(sqlFilterPredicates))
{
    private static IEnumerable<SyntaxItem> CreateSyntaxItems(
        IEnumerable<SqlFilterPredicate> sqlFilterPredicates)
    {
        ArgumentNullException.ThrowIfNull(sqlFilterPredicates);

        foreach (var predicate in sqlFilterPredicates)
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
