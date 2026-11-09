using System.Collections.Immutable;

namespace Nymb.Infrastructure.Exceptions;

/// <summary>
///     Represents one or more errors caused by invalid input provided to the Nymb library.
/// </summary>
/// <remarks>
///     The inherited <see cref="NymbException.ErrorCode" /> is the specific code when there is one
///     input error, or <see cref="ErrorCode.InvalidInput" /> when there are multiple input errors.
///     For multiple input errors, the inherited message contains a summary grouped by error code.
/// </remarks>
public sealed class InvalidInputException : NymbException
{
    /// <summary>
    ///     Initializes an input exception with the specified input errors.
    /// </summary>
    /// <param name="invalidInputs">The input errors. At least one error is required.</param>
    public InvalidInputException(IEnumerable<InvalidInput> invalidInputs)
        : this(ToImmutableArray(invalidInputs))
    {
    }

    private InvalidInputException(ImmutableArray<InvalidInput> invalidInputs)
        : base(
            invalidInputs.Length == 1 ? invalidInputs[0].ErrorCode : ErrorCode.InvalidInput,
            CreateMessage(invalidInputs),
            CreateUserMessage(invalidInputs))
    {
        InvalidInputs = invalidInputs;
    }

    /// <summary>
    ///     Gets the input errors that caused the exception, in their original order.
    /// </summary>
    public ImmutableArray<InvalidInput> InvalidInputs { get; }

    private static ImmutableArray<InvalidInput> ToImmutableArray(IEnumerable<InvalidInput> invalidInputs)
    {
        ArgumentNullException.ThrowIfNull(invalidInputs);

        var result = invalidInputs.ToImmutableArray();
        if (result.IsDefaultOrEmpty)
            throw new ArgumentException("At least one invalid input is required.", nameof(invalidInputs));

        foreach (var invalidInput in result)
        {
            if (invalidInput is null)
                throw new ArgumentException("Invalid inputs cannot contain null entries.", nameof(invalidInputs));

            ValidateSpan(invalidInput.Span);
            ArgumentNullException.ThrowIfNull(invalidInput.Message);
            ArgumentNullException.ThrowIfNull(invalidInput.UserMessage);
            ArgumentNullException.ThrowIfNull(invalidInput.SourceExcerpt);
        }

        return result;
    }

    private static void ValidateSpan(SourceSpan span)
    {
        if (span.Start.Line < 1)
            throw new ArgumentOutOfRangeException(nameof(span), "Start line must be greater than zero.");

        if (span.Start.Column < 1)
            throw new ArgumentOutOfRangeException(nameof(span), "Start column must be greater than zero.");

        if (span.End.Line < 1)
            throw new ArgumentOutOfRangeException(nameof(span), "End line must be greater than zero.");

        if (span.End.Column < 1)
            throw new ArgumentOutOfRangeException(nameof(span), "End column must be greater than zero.");
    }

    private static string CreateMessage(ImmutableArray<InvalidInput> invalidInputs)
    {
        if (invalidInputs.Length == 1)
            return invalidInputs[0].Message;

        var errorSummary = string.Join(
            Environment.NewLine,
            invalidInputs
                .GroupBy(invalidInput => invalidInput.ErrorCode)
                .OrderBy(errorGroup => errorGroup.Key)
                .Select(errorGroup => $"  {errorGroup.Key}: {errorGroup.Count()}"));

        return $"Multiple invalid inputs were found. See the {nameof(InvalidInputs)} property for details."
            + $"{Environment.NewLine}{Environment.NewLine}Error summary:{Environment.NewLine}{errorSummary}";
    }

    private static string CreateUserMessage(ImmutableArray<InvalidInput> invalidInputs) =>
        string.Join(
            Environment.NewLine,
            invalidInputs.Select(invalidInput => invalidInput.UserMessage));

    /// <summary>
    ///     Describes a single invalid input.
    /// </summary>
    /// <param name="ErrorCode">A stable code identifying the input error.</param>
    /// <param name="Span">The source range associated with the error.</param>
    /// <param name="Message">A message describing the error.</param>
    /// <param name="UserMessage">The localized message describing the error for end users.</param>
    /// <param name="SourceExcerpt">The source excerpt associated with the error.</param>
    public sealed record InvalidInput(
        ErrorCode ErrorCode,
        string Message,
        string UserMessage,
        SourceSpan Span,
        string SourceExcerpt);
}
