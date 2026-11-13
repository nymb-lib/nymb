using System.Linq.Expressions;

namespace Nymb.FilterPredicates.ExpressionFilterPredicates;

public abstract class ExpressionAlwaysAppliedFilterPredicate : FilterPredicate
{
    internal ExpressionAlwaysAppliedFilterPredicate() { }
}

public abstract class ExpressionAlwaysAppliedFilterPredicateBase<TModel> : ExpressionAlwaysAppliedFilterPredicate
{
    internal ExpressionAlwaysAppliedFilterPredicateBase() { }

    protected ExpressionPredicate<TModel> FromExpression(Expression<Func<TModel, bool>> predicate) =>
        ExpressionPredicate<TModel>.From(predicate);
}

public abstract class ExpressionAlwaysAppliedFilterPredicate<TModel> :
    ExpressionAlwaysAppliedFilterPredicateBase<TModel>,
    IAlwaysAppliedFilterPredicate
{
    public abstract override string Name { get; }
    public abstract ExpressionPredicate<TModel> GetPredicate();
}

public abstract class AsyncExpressionAlwaysAppliedFilterPredicate<TModel> :
    ExpressionAlwaysAppliedFilterPredicateBase<TModel>,
    IAlwaysAppliedFilterPredicate
{
    public abstract override string Name { get; }

    public abstract Task<ExpressionPredicate<TModel>> GetPredicateAsync(
        CancellationToken cancellationToken = default);
}
