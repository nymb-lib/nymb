using System.Linq.Expressions;

namespace Nymb.FilterPredicates.ExpressionFilterPredicates;

public sealed record ExpressionPredicate<TModel>(Expression<Func<TModel, bool>> FilterPredicate)
{
    public static ExpressionPredicate<TModel> From(Expression<Func<TModel, bool>> filterPredicate) =>
        new(filterPredicate);
}

public union ExpressionFilterResult<TModel>(ExpressionPredicate<TModel>, DiscardedPredicate);
