using Nymb.Parsing;
using Nymb.TestInfrastructure.TestDataBuilder;
using static Nymb.Lexing.Lexer;

namespace Nymb.Tests.Parsing;

public class FilterParserTests
{
    [Fact]
    public void A_known_name_produces_a_named_filter_node()
    {
        var parser = (FilterParserBuilder.Default with
        {
            Tokens = Tokenize("MyIssues"),
            CatalogSyntaxItems = new NamedSyntaxItem("MyIssues")
        }).Build();

        var result = parser.Parse();

        var node = Assert.IsType<NamedFilterNode>(result);
        Assert.Equal("MyIssues", node.Name);
        Assert.Equal("MyIssues", Assert.Single(node.Tokens).RawValue);
    }

    [Fact]
    public void A_name_matching_named_and_value_syntax_items_produces_a_named_filter_node()
    {
        IEnumerable<SyntaxItem> catalogSyntaxItems = [
            new NamedSyntaxItem("Status"),
            new ValueSyntaxItem("Status")
        ];

        var parser = (FilterParserBuilder.Default with
        {
            Tokens = Tokenize("Status"),
            CatalogSyntaxItems = catalogSyntaxItems
        }).Build();

        var result = parser.Parse();

        var node = Assert.IsType<NamedFilterNode>(result);
        Assert.Equal("Status", node.Name);
        Assert.Equal("Status", Assert.Single(node.Tokens).RawValue);
    }

    [Fact]
    public void AI_give_me_a_good_name()
    {
        IEnumerable<SyntaxItem> catalogSyntaxItems = [
            new ValueSyntaxItem("Status")
        ];

        var parser = (FilterParserBuilder.Default with
        {
            Tokens = Tokenize("Status Active"),
            CatalogSyntaxItems = catalogSyntaxItems
        }).Build();

        var result = parser.Parse();

        var node = Assert.IsType<ValueFilterNode>(result);
        Assert.Equal("Status", node.Name);
        Assert.Equal("Active", node.Value);
    }

    [Fact]
    public void A_name_with_a_value_matching_named_and_value_syntax_items_produces_a_value_filter_node()
    {
        IEnumerable<SyntaxItem> catalogSyntaxItems = [
            new NamedSyntaxItem("Status"),
            new ValueSyntaxItem("Status")
        ];

        var parser = (FilterParserBuilder.Default with
        {
            Tokens = Tokenize("Status Active"),
            CatalogSyntaxItems = catalogSyntaxItems
        }).Build();

        var result = parser.Parse();

        var node = Assert.IsType<ValueFilterNode>(result);
        Assert.Equal("Status", node.Name);
        Assert.Equal("Active", node.Value);
    }

    [Fact]
    public void A_comparison_syntax_item_with_matching_tokens_produces_a_comparison_filter_node()
    {
        IEnumerable<SyntaxItem> catalogSyntaxItems = [
            new ComparisonSyntaxItem("Status", "==")
        ];

        var parser = (FilterParserBuilder.Default with
        {
            Tokens = Tokenize("Status == Active"),
            CatalogSyntaxItems = catalogSyntaxItems
        }).Build();

        var result = parser.Parse();

        var node = Assert.IsType<ComparisonFilterNode>(result);
        Assert.Equal("Status", node.Name);
        Assert.Equal("==", node.Operator);
        Assert.Equal("Active", node.Value);
    }

    [Fact]
    public void A_name_matching_comparison_and_value_syntax_items_produces_a_comparison_filter_node()
    {
        IEnumerable<SyntaxItem> catalogSyntaxItems = [
            new ComparisonSyntaxItem("Status", "=="),
            new ValueSyntaxItem("Status")
        ];

        var parser = (FilterParserBuilder.Default with
        {
            Tokens = Tokenize("Status == Active"),
            CatalogSyntaxItems = catalogSyntaxItems
        }).Build();

        var result = parser.Parse();

        var node = Assert.IsType<ComparisonFilterNode>(result);
        Assert.Equal("Status", node.Name);
        Assert.Equal("==", node.Operator);
        Assert.Equal("Active", node.Value);
    }
}
