using System.Diagnostics;
using System.Numerics;
using Nymb.Attributes;
using Nymb.FilterPredicates;
using Nymb.FilterPredicates.ExpressionFilterPredicates;
using Nymb.FilterPredicates.SqlFilterPredicates;

namespace Nymb.App;

public class MyIssuesFilterPredicate : ExpressionNamedFilterPredicate<Complex>
{
    public override string Name => "MyIssues";

    public override ExpressionFilterResult<Complex> GetPredicate()
    {
        return Random.Shared.Next() == 0
            ? DiscardPredicate()
            : FromExpression(x => x.Real > 0);
    }
}

[QueryFilter("IssuesFilter")]
[QueryFilter("PublicIssuesFilter")]
public class StatusValueFilterPredicate : ExpressionValueFilterPredicate<TestIssueModel, Status>
{
    public override string Name => "Status";
    public override ExpressionFilterResult<TestIssueModel> GetPredicate(Status value) =>
        FromExpression(x => x.Status == value);

    public override bool IsEnabled(string queryFilter)
    {
        return queryFilter switch
        {
            "PublicIssuesFilter" => false,
            "IssuesFilter" => true,
            _ => false
        };
    }
}

[QueryFilter("IssuesFilter", Enabled = true)]
public class StatusComparisonFilterPredicate : ExpressionComparisonFilterPredicate<TestIssueModel, Status>
{
    public override string Name => "Status";
    public override ComparisonOperators Operators => ComparisonOperators.From("==");
    public override ExpressionFilterResult<TestIssueModel> GetPredicate(string _, Status value)
    {

        return FromExpression(x => x.Status == value);
    }
}

public class NameFilterPredicate : ExpressionComparisonFilterPredicate<Complex, double>
{
    public override string Name => "Name";
    public override ComparisonOperators Operators => ComparisonOperators.From("=", ">", "<", "!=");

    public override ExpressionFilterResult<Complex> GetPredicate(string @operator, double value)
    {
        if (string.IsNullOrWhiteSpace(@operator))
            return DiscardPredicate();

        return @operator switch
        {
            "=" => ExpressionPredicate<Complex>.From(x => x.Real == value),
            ">" => new ExpressionPredicate<Complex>(x => x.Real > value),
            "<" => FromExpression(x => x.Real < value),
            _ => throw new ArgumentException($"Invalid operator: {@operator}")
        };
    }
}

public class CountryFilterPredicate : SqlValueFilterPredicate<string>
{
    public override string Name => "Country";

    public override SqlFilterResult GetPredicate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return DiscardPredicate();

        var parameters = new Dictionary<string, object>
        {
            ["countryName"] = value
        };

        return FromSql("c.name = @countryName", parameters);
    }
}

public class SizeFilterPredicate : SqlComparisonFilterPredicate<int>
{
    public override string Name => "Size";
    public override ComparisonOperators Operators => ComparisonOperators.From("=", "<>", ">", ">=", "<", "<=");

    public override SqlFilterResult GetPredicate(string @operator, int value)
    {
        var parameter = new Dictionary<string, object>
        {
            ["size"] = value
        };

        var sql = @operator switch
        {
            "=" => "c.size = @size",
            "<>" => "c.size <> @size",
            ">" => "c.size > @size",
            ">=" => "c.size >= @size",
            "<" => "c.size < @size",
            "<=" => "c.size <= @size",
            _ => throw new UnreachableException()
        };

        return FromSql(sql, parameter);
    }
}

public class AccountAlwaysRequiredFilterPredicate : ExpressionAlwaysAppliedFilterPredicate<Complex>
{
    public override string Name => "Account Always Required";

    public override ExpressionPredicate<Complex> GetPredicate()
    {
        return new ExpressionPredicate<Complex>(x => x.Real == 0);
    }
}
