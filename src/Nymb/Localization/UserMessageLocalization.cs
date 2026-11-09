using System.Collections.Immutable;

namespace Nymb.Localization;

/// <summary>
///     Describes a localized user message and its optional formatting arguments and hint.
/// </summary>
/// <param name="Key">The key identifying the localized message.</param>
/// <param name="FormatArgs">Arguments used to format the localized message.</param>
/// <param name="HintKey">The optional key identifying a localized hint.</param>
/// <param name="HintFormatArgs">Arguments used to format the localized hint.</param>
public sealed record UserMessageLocalization(
    string Key,
    ImmutableArray<object> FormatArgs = default,
    string? HintKey = null,
    ImmutableArray<object> HintFormatArgs = default)
{
    public ImmutableArray<object> FormatArgs
    {
        get;
        init => field = value.IsDefault ? [] : value;
    } = FormatArgs.IsDefault ? [] : FormatArgs;

    public ImmutableArray<object> HintFormatArgs
    {
        get;
        init => field = value.IsDefault ? [] : value;
    } = HintFormatArgs.IsDefault ? [] : HintFormatArgs;
}
