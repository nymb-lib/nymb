using System.Collections.Immutable;
using System.Text;
using Nymb.Infrastructure.Algorithms;

namespace Nymb.Infrastructure.Search;

internal class FuzzyMatcher<T>
{
    private readonly Lazy<ImmutableArray<SearchCandidate>> _candidates;
    private readonly FuzzyMatcherOptions _options;

    public FuzzyMatcher(
        IEnumerable<T> candidates,
        Func<T, string> keySelector,
        FuzzyMatcherOptions? options = null)
        : this(candidates, item => [keySelector(item)], options)
    {
    }

    public FuzzyMatcher(
        IEnumerable<T> candidates,
        Func<T, IEnumerable<string>> keysSelector,
        FuzzyMatcherOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(candidates);
        ArgumentNullException.ThrowIfNull(keysSelector);

        _candidates = new Lazy<ImmutableArray<SearchCandidate>>(() =>
        [
            .. candidates.SelectMany(keysSelector, (candidate, key) =>
                {
                    if (string.IsNullOrWhiteSpace(key))
                        return null;

                    var normalizedKey = Normalize(key);
                    return new SearchCandidate(
                        key,
                        normalizedKey,
                        normalizedKey.EnumerateRunes().Count(),
                        candidate);
                })
                .OfType<SearchCandidate>()
        ]);

        _options = options ?? FuzzyMatcherOptions.Default;
    }

    private StringComparer StringComparer => _options.CaseSensitive
        ? StringComparer.Ordinal
        : StringComparer.OrdinalIgnoreCase;

    public ImmutableArray<T> FindMatches(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return ImmutableArray<T>.Empty;

        var normalizedSearchTerm = Normalize(searchTerm);
        var searchTermLength = normalizedSearchTerm.EnumerateRunes().Count();

        var result = _candidates.Value
            .Select(FindMatchesCore)
            .Where(x => x.Distance <= x.MaxAllowedDistance);

        return
        [
            .. result
                .OrderBy(x => x.Distance)
                .ThenBy(x => x.Candidate.OriginalKey, StringComparer)
                .Select(x => x.Candidate.Item)
                .Distinct()
                .Take(_options.MaxMatches)
        ];

        (int Distance, int MaxAllowedDistance, SearchCandidate Candidate) FindMatchesCore(
            SearchCandidate searchCandidate)
        {
            var maxAllowedDistance = GetMaxAllowedDistance(searchTermLength, searchCandidate.Length);
            var distance = DamerauLevenshtein.CalculateDistance(
                normalizedSearchTerm,
                searchCandidate.NormalizedKey,
                maxAllowedDistance);

            return (Distance: distance, MaxAllowedDistance: maxAllowedDistance, Candidate: searchCandidate);
        }
    }

    private int GetMaxAllowedDistance(int searchTermLength, int candidateLength)
    {
        if (!_options.DynamicMaxDistance)
            return _options.MaxDistance;

        var effectiveLength = Math.Max(searchTermLength, candidateLength);
        var dynamicThreshold = DamerauLevenshtein.GetDefaultTypoThreshold(effectiveLength);

        return Math.Min(_options.MaxDistance, dynamicThreshold);
    }

    private string Normalize(string s)
    {
        var normalized = s
            .Normalize(NormalizationForm.FormC)
            .Trim();

        return _options.CaseSensitive
            ? normalized
            : normalized.ToLowerInvariant();
    }

    private sealed record SearchCandidate(string OriginalKey, string NormalizedKey, int Length, T Item);
}
