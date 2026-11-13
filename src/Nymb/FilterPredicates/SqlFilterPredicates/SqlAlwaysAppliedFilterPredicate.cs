namespace Nymb.FilterPredicates.SqlFilterPredicates;

public abstract class SqlAlwaysAppliedFilterPredicateBase : FilterPredicate
{
    internal SqlAlwaysAppliedFilterPredicateBase() { }

    protected static SqlPredicate FromSql(string sqlWhereClause, IDictionary<string, object> parameters) =>
        SqlPredicate.From(sqlWhereClause, parameters);
}

public abstract class SqlAlwaysAppliedFilterPredicate : SqlAlwaysAppliedFilterPredicateBase,
    IAlwaysAppliedFilterPredicate
{
    public abstract override string Name { get; }
    public abstract SqlPredicate GetPredicate();
}

public abstract class AsyncSqlAlwaysAppliedFilterPredicate : SqlAlwaysAppliedFilterPredicateBase,
    IAlwaysAppliedFilterPredicate
{
    public abstract override string Name { get; }
    public abstract Task<SqlPredicate> GetPredicateAsync(CancellationToken cancellationToken = default);
}
