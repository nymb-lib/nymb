namespace Nymb.Infrastructure.Exceptions;

/// <summary>
///     Represents an error produced by the Nymb library.
/// </summary>
public class NymbException : Exception
{
    /// <summary>
    ///     Initializes a Nymb exception with an error code, developer message, and optional user message.
    /// </summary>
    /// <param name="errorCode">A stable code identifying the error.</param>
    /// <param name="message">An English message describing the error for developers.</param>
    /// <param name="userMessage">
    ///     A localized message describing the error for end users, or <see langword="null" /> if no user-facing
    ///     message is appropriate. Do not substitute <paramref name="message" /> for a null value.
    /// </param>
    public NymbException(ErrorCode errorCode, string message, string? userMessage)
        : base(message)
    {
        ErrorCode = errorCode;
        UserMessage = userMessage;
    }

    /// <summary>
    ///     Initializes a Nymb exception with an error code, messages, and inner exception.
    /// </summary>
    /// <param name="errorCode">A stable code identifying the error.</param>
    /// <param name="message">An English message describing the error for developers.</param>
    /// <param name="userMessage">
    ///     A localized message describing the error for end users, or <see langword="null" /> if no user-facing
    ///     message is appropriate. Do not substitute <paramref name="message" /> for a null value.
    /// </param>
    /// <param name="innerException">The exception that caused this error.</param>
    public NymbException(ErrorCode errorCode, string message, string? userMessage, Exception innerException)
        : base(message, innerException)
    {
        ErrorCode = errorCode;
        UserMessage = userMessage;
    }

    /// <summary>
    ///     Gets the stable code identifying this error.
    /// </summary>
    public ErrorCode ErrorCode { get; }

    /// <summary>
    ///     Gets the localized message intended for end users, or <see langword="null" /> if no user-facing
    ///     message is appropriate. Consumers should not display <see cref="Exception.Message" /> as a fallback.
    /// </summary>
    public string? UserMessage { get; }
}
