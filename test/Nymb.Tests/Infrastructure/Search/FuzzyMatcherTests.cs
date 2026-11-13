using Nymb.Infrastructure.Search;
using Nymb.Parsing;

namespace Nymb.Tests.Infrastructure.Search;

public class FuzzyMatcherTests
{
    private static FuzzyMatcher<SyntaxItem> CreateSyntaxItemMatcher(IEnumerable<SyntaxItem> candidates,
        FuzzyMatcherOptions? options = null) => new(candidates,
        x => x is ComparisonSyntaxItem c ? [c.Name, c.Operator] : [x.Name],
        options);

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t")]
    public void Empty_or_whitespace_search_term_yields_no_matches(string searchTerm)
    {
        var candidate = new SyntaxItem(new NamedSyntaxItem("customer"));
        var matcher = CreateSyntaxItemMatcher([candidate]);

        var matches = matcher.FindMatches(searchTerm);

        Assert.Empty(matches);
    }

    [Fact]
    public void Search_against_empty_candidates_yields_no_matches()
    {
        var matcher = CreateSyntaxItemMatcher([]);

        var matches = matcher.FindMatches("customer");

        Assert.Empty(matches);
    }

    [Fact]
    public void Single_key_selector_matches_correctly()
    {
        var candidates = new[] { "apple", "banana", "cherry" };
        var matcher = new FuzzyMatcher<string>(candidates, s => s);

        var matches = matcher.FindMatches("aple");

        Assert.Equal(["apple"], matches);
    }

    [Fact]
    public void Named_syntax_item_is_matched_case_insensitively()
    {
        var expected = new SyntaxItem(new NamedSyntaxItem("customer"));
        var matcher = CreateSyntaxItemMatcher([expected]);

        var matches = matcher.FindMatches("CUSTOMER");
        var matchedItem = Assert.Single(matches);

        Assert.Equal(expected, matchedItem);
    }

    [Fact]
    public void Value_syntax_item_is_matched_case_insensitively()
    {
        var expected = new SyntaxItem(new ValueSyntaxItem("Status"));
        var matcher = CreateSyntaxItemMatcher([expected]);

        var matches = matcher.FindMatches("status");
        var matchedItem = Assert.Single(matches);

        Assert.Equal(expected, matchedItem);
    }

    [Fact]
    public void Comparison_syntax_item_is_matched_by_field_name()
    {
        var expected = new SyntaxItem(new ComparisonSyntaxItem("Country", "=="));
        var matcher = CreateSyntaxItemMatcher([expected]);

        var matches = matcher.FindMatches("country");
        var matchedItem = Assert.Single(matches);

        Assert.Equal(expected, matchedItem);
    }

    [Fact]
    public void Comparison_syntax_item_is_matched_by_operator()
    {
        var expected = new SyntaxItem(new ComparisonSyntaxItem("Name", "=="));
        var other = new SyntaxItem(new ComparisonSyntaxItem("Address", "contains"));
        var matcher = CreateSyntaxItemMatcher([expected, other]);

        var matches = matcher.FindMatches("=");
        var matchedItem = Assert.Single(matches);

        Assert.Equal(expected, matchedItem);
    }

    [Theory]
    [InlineData("cutomer")]
    [InlineData("customerr")]
    [InlineData("castomer")]
    public void Single_character_typo_in_name_finds_the_match(string typo)
    {
        var expected = new SyntaxItem(new NamedSyntaxItem("customer"));
        var matcher = CreateSyntaxItemMatcher([expected]);

        var matches = matcher.FindMatches(typo);
        var matchedItem = Assert.Single(matches);

        Assert.Equal(expected, matchedItem);
    }

    [Theory]
    [InlineData("liek", "like")]
    [InlineData("stauts", "status")]
    public void Transposed_adjacent_characters_find_the_match(string typo, string target)
    {
        var expected = target == "like"
            ? new SyntaxItem(new ComparisonSyntaxItem("Description", "like"))
            : new SyntaxItem(new ValueSyntaxItem("status"));
        var matcher = CreateSyntaxItemMatcher([expected]);

        var matches = matcher.FindMatches(typo);
        var matchedItem = Assert.Single(matches);

        Assert.Equal(expected, matchedItem);
    }

    [Fact]
    public void Transposed_symbolic_operator_characters_find_the_match()
    {
        var expected = new SyntaxItem(new ComparisonSyntaxItem("Priority", ">="));
        var matcher = CreateSyntaxItemMatcher([expected]);

        var matches = matcher.FindMatches("=>");
        var matchedItem = Assert.Single(matches);

        Assert.Equal(expected, matchedItem);
    }

    [Fact]
    public void Search_term_exceeding_max_distance_yields_no_matches()
    {
        var candidate = new SyntaxItem(new NamedSyntaxItem("customer"));
        var matcher = CreateSyntaxItemMatcher([candidate]);

        var matches = matcher.FindMatches("custXYZ");

        Assert.Empty(matches);
    }

    [Fact]
    public void Whitespace_around_search_term_is_trimmed()
    {
        var expected = new SyntaxItem(new NamedSyntaxItem("customer"));
        var matcher = CreateSyntaxItemMatcher([expected]);

        var matches = matcher.FindMatches("  customer  ");
        var matchedItem = Assert.Single(matches);

        Assert.Equal(expected, matchedItem);
    }

    [Fact]
    public void Decomposed_unicode_characters_match_composed_candidates()
    {
        var expected = new SyntaxItem(new NamedSyntaxItem("café"));
        var matcher = CreateSyntaxItemMatcher([expected]);

        // "cafe\u0301" uses 'e' followed by combining acute accent (decomposed FormD)
        var matches = matcher.FindMatches("cafe\u0301");
        var matchedItem = Assert.Single(matches);

        Assert.Equal(expected, matchedItem);
    }

    [Fact]
    public void Single_surrogate_pair_emoji_edit_is_treated_as_distance_one()
    {
        var expected = new SyntaxItem(new NamedSyntaxItem("Feature_🚀"));
        var matcher = CreateSyntaxItemMatcher([expected]);

        // Substituting a surrogate-pair emoji (🚀 to 🔥) counts as one code point substitution
        var matches = matcher.FindMatches("Feature_🔥");
        var matchedItem = Assert.Single(matches);

        Assert.Equal(expected, matchedItem);
    }

    [Fact]
    public void Multi_word_syntax_item_is_matched_with_typo()
    {
        var expected = new SyntaxItem(new NamedSyntaxItem("My Issues"));
        var matcher = CreateSyntaxItemMatcher([expected]);

        var matches = matcher.FindMatches("My Isues");
        var matchedItem = Assert.Single(matches);

        Assert.Equal(expected, matchedItem);
    }

    [Fact]
    public void Matches_are_ordered_by_edit_distance_ascending()
    {
        var exactMatch = new SyntaxItem(new ValueSyntaxItem("status"));
        var oneEditMatch = new SyntaxItem(new ValueSyntaxItem("stats"));
        var twoEditsMatch = new SyntaxItem(new ValueSyntaxItem("stts"));

        var matcher = CreateSyntaxItemMatcher([twoEditsMatch, exactMatch, oneEditMatch]);

        var matches = matcher.FindMatches("status");

        Assert.Collection(
            matches,
            first => Assert.Equal(exactMatch, first),
            second => Assert.Equal(oneEditMatch, second),
            third => Assert.Equal(twoEditsMatch, third));
    }

    [Fact]
    public void Matches_with_equal_distance_are_ordered_alphabetically()
    {
        var candidateAlpha = new SyntaxItem(new ValueSyntaxItem("Order"));
        var candidateBeta = new SyntaxItem(new ValueSyntaxItem("Other"));

        var matcher = CreateSyntaxItemMatcher([candidateBeta, candidateAlpha]);

        var matches = matcher.FindMatches("Otder");

        Assert.Collection(
            matches,
            first => Assert.Equal(candidateAlpha, first),
            second => Assert.Equal(candidateBeta, second));
    }

    [Fact]
    public void Candidate_matching_by_both_name_and_operator_is_returned_only_once()
    {
        var candidate = new SyntaxItem(new ComparisonSyntaxItem("like", "like"));
        var matcher = CreateSyntaxItemMatcher([candidate]);

        var matches = matcher.FindMatches("like");

        Assert.Single(matches);
    }

    [Fact]
    public void Duplicate_candidate_in_source_is_returned_only_once()
    {
        var item = new SyntaxItem(new NamedSyntaxItem("customer"));
        var matcher = CreateSyntaxItemMatcher([item, item]);

        var matches = matcher.FindMatches("customer");

        Assert.Single(matches);
    }

    [Fact]
    public void Max_matches_caps_the_maximum_number_of_returned_matches()
    {
        var candidates = new[]
        {
            new SyntaxItem(new NamedSyntaxItem("item1")),
            new SyntaxItem(new NamedSyntaxItem("item2")),
            new SyntaxItem(new NamedSyntaxItem("item3")),
            new SyntaxItem(new NamedSyntaxItem("item4"))
        };

        var options = new FuzzyMatcherOptions { MaxMatches = 2 };
        var matcher = CreateSyntaxItemMatcher(candidates, options);

        var matches = matcher.FindMatches("item");

        Assert.Equal(2, matches.Length);
    }

    [Fact]
    public void Custom_max_distance_filters_out_matches_beyond_the_threshold()
    {
        var candidate = new SyntaxItem(new NamedSyntaxItem("customer"));
        var options = new FuzzyMatcherOptions { MaxDistance = 1 };
        var matcher = CreateSyntaxItemMatcher([candidate], options);

        var twoEditsMatches = matcher.FindMatches("ctomer");
        var oneEditMatches = matcher.FindMatches("cutomer");

        Assert.Empty(twoEditsMatches);
        Assert.Single(oneEditMatches);
    }

    [Fact]
    public void Case_sensitive_option_rejects_matches_with_differing_case()
    {
        var candidate = new SyntaxItem(new NamedSyntaxItem("Customer"));
        var options = new FuzzyMatcherOptions { CaseSensitive = true };
        var matcher = CreateSyntaxItemMatcher([candidate], options);

        var differingCaseMatches = matcher.FindMatches("CUSTOMER");
        var exactCaseMatches = matcher.FindMatches("Customer");

        Assert.Empty(differingCaseMatches);
        Assert.Single(exactCaseMatches);
    }

    [Fact]
    public void Single_character_search_term_requires_an_exact_match()
    {
        var candidate = new SyntaxItem(new ComparisonSyntaxItem("Priority", "<"));
        var matcher = CreateSyntaxItemMatcher([candidate]);

        // A single character substitution has distance 1, but single-character terms require distance 0
        var mismatchMatches = matcher.FindMatches(">");
        var exactMatches = matcher.FindMatches("<");

        Assert.Empty(mismatchMatches);
        Assert.Single(exactMatches);
    }

    [Fact]
    public void Short_syntax_items_allow_at_most_one_edit_distance()
    {
        var candidate = new SyntaxItem(new ValueSyntaxItem("like"));
        var matcher = CreateSyntaxItemMatcher([candidate]);

        // "liek" has 1 edit (transposition) -> allowed for length <= 5
        var oneEditMatches = matcher.FindMatches("liek");
        // "lixx" has 2 edits (substitutions) -> rejected for length <= 5
        var twoEditsMatches = matcher.FindMatches("lixx");

        Assert.Single(oneEditMatches);
        Assert.Empty(twoEditsMatches);
    }

    [Fact]
    public void Longer_syntax_items_allow_up_to_two_edit_distances()
    {
        var candidate = new SyntaxItem(new NamedSyntaxItem("customer"));
        var matcher = CreateSyntaxItemMatcher([candidate]);

        // "ctomer" has 2 edits (two deletions) -> allowed for length > 5
        var twoEditsMatches = matcher.FindMatches("ctomer");

        Assert.Single(twoEditsMatches);
    }

    [Fact]
    public void Dynamic_max_distance_can_be_disabled_to_use_fixed_threshold()
    {
        var candidate = new SyntaxItem(new ValueSyntaxItem("like"));
        var options = new FuzzyMatcherOptions { DynamicMaxDistance = false, MaxDistance = 2 };
        var matcher = CreateSyntaxItemMatcher([candidate], options);

        // With dynamic distance disabled, fixed MaxDistance = 2 applies even to 4-character words
        var twoEditsMatches = matcher.FindMatches("lixx");

        Assert.Single(twoEditsMatches);
    }
}
