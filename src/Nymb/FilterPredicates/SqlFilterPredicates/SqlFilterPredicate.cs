using System.Collections.Immutable;

namespace Nymb.FilterPredicates.SqlFilterPredicates;

public abstract class SqlFilterPredicate : FilterPredicate
{
    internal SqlFilterPredicate() { }

    protected static SqlFilterResult DiscardPredicate() => new DiscardedPredicate();

    protected static SqlFilterResult FromSql(string sqlWhereClause, IDictionary<string, object> parameters) =>
        SqlPredicate.From(sqlWhereClause, parameters);

    public virtual bool IsEnabled(string queryFilter) => true;
}

public abstract class SqlNamedFilterPredicate : SqlFilterPredicate, INamedFilterPredicate
{
    public abstract override string Name { get; }
    public abstract SqlFilterResult GetPredicate();
}

public abstract class AsyncSqlNamedFilterPredicate : SqlFilterPredicate, INamedFilterPredicate
{
    public abstract override string Name { get; }
    public abstract Task<SqlFilterResult> GetPredicateAsync(CancellationToken cancellationToken = default);
}

public abstract class SqlValueFilterPredicate<TValue> : SqlFilterPredicate, IValueFilterPredicate
{
    public abstract override string Name { get; }
    public abstract SqlFilterResult GetPredicate(TValue value);
}

public abstract class AsyncSqlValueFilterPredicate<TValue> : SqlFilterPredicate, IValueFilterPredicate
{
    public abstract override string Name { get; }

    public abstract Task<SqlFilterResult> GetPredicateAsync(
        TValue value,
        CancellationToken cancellationToken = default);
}

public abstract class SqlComparisonFilterPredicate<TValue> : SqlFilterPredicate, IComparisonFilterPredicate
{
    public abstract override string Name { get; }
    public abstract ComparisonOperators Operators { get; }
    public abstract SqlFilterResult GetPredicate(string @operator, TValue value);
}

public abstract class AsyncSqlComparisonFilterPredicate<TValue> : SqlFilterPredicate, IComparisonFilterPredicate
{
    public abstract override string Name { get; }
    public abstract ComparisonOperators Operators { get; }

    public abstract Task<SqlFilterResult> GetPredicateAsync(
        string @operator,
        TValue value,
        CancellationToken cancellationToken = default);
}
