using System.Collections.Immutable;

namespace Nymb.FilterPredicates.SqlFilterPredicates;

public sealed record SqlPredicate(string SqlWhereClause, IImmutableDictionary<string, object> Parameters)
{
    public static SqlPredicate From(string sqlWhereClause, IDictionary<string, object> parameters) =>
        new(sqlWhereClause, parameters.ToImmutableDictionary());

    public void Deconstruct(out string sqlWhereClause, out IImmutableDictionary<string, object> parameters) =>
        (sqlWhereClause, parameters) = (SqlWhereClause, Parameters);
}

public union SqlFilterResult(SqlPredicate, DiscardedPredicate);
