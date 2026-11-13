namespace Nymb.FilterPredicates;

public readonly record struct DiscardedPredicate;

public abstract class FilterPredicate
{
    internal FilterPredicate() { }

    public abstract string Name { get; }
}

public interface INamedFilterPredicate
{
    string Name { get; }
}

public interface IValueFilterPredicate
{
    string Name { get; }
}

public interface IComparisonFilterPredicate
{
    string Name { get; }
    ComparisonOperators Operators { get; }
}

public interface IAlwaysAppliedFilterPredicate
{
    string Name { get; }
}
