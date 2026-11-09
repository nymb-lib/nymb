using Nymb.Extensions;

namespace Nymb.Tests.Extensions;

public class StringExtensionsTests
{
    [Fact]
    public void A_character_index_maps_to_its_grapheme_cluster_index()
    {
        const string text = "abc";

        var graphemeClusterIndex = text.GetGraphemeClusterIndex(1);

        Assert.Equal(1, graphemeClusterIndex);
    }

    [Fact]
    public void Character_indexes_inside_a_grapheme_cluster_map_to_the_same_index()
    {
        const string text = "e\u0301x";

        var baseCharacterIndex = text.GetGraphemeClusterIndex(0);
        var combiningCharacterIndex = text.GetGraphemeClusterIndex(1);
        var followingCharacterIndex = text.GetGraphemeClusterIndex(2);

        Assert.Equal(0, baseCharacterIndex);
        Assert.Equal(baseCharacterIndex, combiningCharacterIndex);
        Assert.Equal(1, followingCharacterIndex);
    }

    [Fact]
    public void Character_indexes_inside_a_surrogate_pair_map_to_the_same_index()
    {
        const string text = "😀x";

        var highSurrogateIndex = text.GetGraphemeClusterIndex(0);
        var lowSurrogateIndex = text.GetGraphemeClusterIndex(1);
        var followingCharacterIndex = text.GetGraphemeClusterIndex(2);

        Assert.Equal(0, highSurrogateIndex);
        Assert.Equal(highSurrogateIndex, lowSurrogateIndex);
        Assert.Equal(1, followingCharacterIndex);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(3)]
    public void An_out_of_range_character_index_has_no_grapheme_cluster_index(int characterIndex)
    {
        const string text = "abc";

        var graphemeClusterIndex = text.GetGraphemeClusterIndex(characterIndex);

        Assert.Equal(-1, graphemeClusterIndex);
    }

    [Fact]
    public void An_empty_string_has_no_grapheme_cluster_index()
    {
        var graphemeClusterIndex = string.Empty.GetGraphemeClusterIndex(0);

        Assert.Equal(-1, graphemeClusterIndex);
    }
}
