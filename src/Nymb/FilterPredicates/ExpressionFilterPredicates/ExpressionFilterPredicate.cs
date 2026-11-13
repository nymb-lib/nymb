using System.Linq.Expressions;

namespace Nymb.FilterPredicates.ExpressionFilterPredicates;

public abstract class ExpressionFilterPredicate : FilterPredicate
{
    internal ExpressionFilterPredicate() { }
    public virtual bool IsEnabled(string queryFilter) => true;
}

public abstract class ExpressionFilterPredicate<TModel> : ExpressionFilterPredicate
{
    internal ExpressionFilterPredicate() { }

    protected ExpressionFilterResult<TModel> DiscardPredicate() => new DiscardedPredicate();

    protected ExpressionFilterResult<TModel> FromExpression(Expression<Func<TModel, bool>> predicate) =>
        ExpressionPredicate<TModel>.From(predicate);
}

public abstract class ExpressionNamedFilterPredicate<TModel> : ExpressionFilterPredicate<TModel>, INamedFilterPredicate
{
    public abstract override string Name { get; }
    public abstract ExpressionFilterResult<TModel> GetPredicate();
}

public abstract class AsyncExpressionNamedFilterPredicate<TModel> : ExpressionFilterPredicate<TModel>,
    INamedFilterPredicate
{
    public abstract override string Name { get; }

    public abstract Task<ExpressionFilterResult<TModel>> GetPredicateAsync(
        CancellationToken cancellationToken = default);
}

public abstract class ExpressionValueFilterPredicate<TModel, TValue> : ExpressionFilterPredicate<TModel>,
    IValueFilterPredicate
{
    public abstract override string Name { get; }
    public abstract ExpressionFilterResult<TModel> GetPredicate(TValue value);
}

public abstract class AsyncExpressionValueFilterPredicate<TModel, TValue> : ExpressionFilterPredicate<TModel>,
    IValueFilterPredicate
{
    public abstract override string Name { get; }

    public abstract Task<ExpressionFilterResult<TModel>> GetPredicateAsync(
        TValue value,
        CancellationToken cancellationToken = default);
}

public abstract class ExpressionComparisonFilterPredicate<TModel, TValue> : ExpressionFilterPredicate<TModel>,
    IComparisonFilterPredicate
{
    public abstract override string Name { get; }
    public abstract ComparisonOperators Operators { get; }
    public abstract ExpressionFilterResult<TModel> GetPredicate(string @operator, TValue value);
}

public abstract class AsyncExpressionComparisonFilterPredicate<TModel, TValue> : ExpressionFilterPredicate<TModel>,
    IComparisonFilterPredicate
{
    public abstract override string Name { get; }
    public abstract ComparisonOperators Operators { get; }

    public abstract Task<ExpressionFilterResult<TModel>> GetPredicateAsync(
        string @operator,
        TValue value,
        CancellationToken cancellationToken = default);
}
