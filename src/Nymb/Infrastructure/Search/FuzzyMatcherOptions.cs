using Nymb.Infrastructure.Algorithms;

namespace Nymb.Infrastructure.Search;

/// <summary>
///     Configuration options for fuzzy matching over candidate items.
/// </summary>
internal sealed record FuzzyMatcherOptions
{
    /// <summary>
    ///     Gets the default fuzzy match options.
    /// </summary>
    public static readonly FuzzyMatcherOptions Default = new();

    /// <summary>
    ///     The maximum allowed edit distance threshold. Serves as an upper bound when
    ///     <see cref="DynamicMaxDistance" /> is enabled, or as the fixed threshold when disabled.
    ///     Defaults to <c>2</c>.
    /// </summary>
    public int MaxDistance { get; init; } = 2;

    /// <summary>
    ///     Determines whether the maximum allowed edit distance is dynamically scaled based on the
    ///     string length using <see cref="DamerauLevenshtein.GetDefaultTypoThreshold" />.
    ///     When <see langword="true" />, shorter terms allow fewer edits (e.g. 0 edits for single-character terms,
    ///     at most 1 edit for words up to 5 characters) to prevent false positives, capped by <see cref="MaxDistance" />.
    ///     Defaults to <see langword="true" />.
    /// </summary>
    public bool DynamicMaxDistance { get; init; } = true;

    /// <summary>
    ///     Determines whether matching is case-sensitive. When <see langword="false" />, search terms
    ///     and candidate keys are normalized to lowercase invariant and compared case-insensitively.
    ///     Defaults to <see langword="false" />.
    /// </summary>
    public bool CaseSensitive { get; init; }

    /// <summary>
    ///     The maximum number of distinct matching items to return,
    ///     ordered by closest edit distance and then alphabetically. Defaults to <c>5</c>.
    /// </summary>
    public int MaxMatches { get; init; } = 5;
}
