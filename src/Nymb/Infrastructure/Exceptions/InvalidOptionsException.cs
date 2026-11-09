using System.Collections.Immutable;

namespace Nymb.Infrastructure.Exceptions;

/// <summary>
///     Represents one or more errors in Nymb options. Option details are intended for developers;
///     <see cref="NymbException.UserMessage" /> is <see langword="null" /> because they are not presented as an
///     end-user message.
/// </summary>
/// <remarks>
///     For multiple option errors, the inherited message contains a summary grouped by error code.
///     See <see cref="Errors" /> for the details of each error.
/// </remarks>
public class InvalidOptionsException : NymbException
{
    /// <summary>
    ///     Initializes an exception with the specified options errors.
    /// </summary>
    /// <param name="errors">The options errors. At least one error is required.</param>
    public InvalidOptionsException(IEnumerable<InvalidOptions> errors)
        : this(ToImmutableArray(errors))
    {
    }

    private InvalidOptionsException(ImmutableArray<InvalidOptions> errors)
        : base(ErrorCode.InvalidOptions, CreateMessage(errors), null)
    {
        Errors = errors;
    }

    /// <summary>
    ///     Gets the options errors that caused the exception.
    /// </summary>
    public ImmutableArray<InvalidOptions> Errors { get; }

    private static ImmutableArray<InvalidOptions> ToImmutableArray(
        IEnumerable<InvalidOptions> errors)
    {
        ArgumentNullException.ThrowIfNull(errors);
        return [.. errors];
    }

    private static string CreateMessage(ImmutableArray<InvalidOptions> errors)
    {
        if (errors.IsDefaultOrEmpty)
            throw new ArgumentException("At least one options error is required.", nameof(errors));

        if (errors.Length == 1)
            return errors[0].Message;

        var errorSummary = string.Join(
            Environment.NewLine,
            errors
                .GroupBy(error => error.ErrorCode)
                .OrderBy(errorGroup => errorGroup.Key)
                .Select(errorGroup => $"  {errorGroup.Key}: {errorGroup.Count()}"));

        return $"Multiple invalid options were found. See the {nameof(Errors)} property for details."
            + $"{Environment.NewLine}{Environment.NewLine}Error summary:{Environment.NewLine}{errorSummary}";
    }

    /// <summary>
    ///     Identifies the position of an invalid value within an option.
    /// </summary>
    /// <param name="Index">Zero-based UTF-16 index.</param>
    /// <param name="Column">One-based grapheme-cluster column.</param>
    public sealed record InvalidOptionPosition(int Index, int Column);

    /// <summary>
    ///     Describes a single error in a Nymb options value.
    /// </summary>
    /// <param name="ErrorCode">A stable code identifying the options error.</param>
    /// <param name="Key">The name of the option containing the error.</param>
    /// <param name="Value">The options value containing the error.</param>
    /// <param name="Position">The position of the error, or <see langword="null" /> when it does not apply.</param>
    /// <param name="Message">A human-readable description of the error.</param>
    public sealed record InvalidOptions(
        ErrorCode ErrorCode,
        string Key,
        string Value,
        InvalidOptionPosition? Position,
        string Message);

}
