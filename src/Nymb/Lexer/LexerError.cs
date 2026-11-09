using Nymb.Infrastructure;
using Nymb.Localization;

namespace Nymb.Lexer;

/// <summary>
///     Represents an error encountered while lexing input.
/// </summary>
/// <param name="ErrorCode">The code identifying the error.</param>
/// <param name="Message">A diagnostic message describing the error.</param>
/// <param name="UserMessage">The localized message and formatting data for the error.</param>
/// <param name="SourceSpan">The range in the source associated with the error.</param>
public sealed record LexerError(
        ErrorCode ErrorCode,
        string Message,
        UserMessageLocalization UserMessage,
        SourceSpan SourceSpan)
#if !NET11_0_OR_GREATER
    : LexerItem
#endif
    ;
