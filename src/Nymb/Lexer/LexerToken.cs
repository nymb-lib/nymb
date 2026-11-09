using Nymb.Infrastructure;

namespace Nymb.Lexer;

/// <summary>
///     Represents a token recognized by the lexer.
/// </summary>
/// <param name="Type">The kind of token.</param>
/// <param name="Value">The decoded token value.</param>
/// <param name="RawValue">The token text as it appears in the source.</param>
/// <param name="Span">The token's range in the source.</param>
#if NET11_0_OR_GREATER
public sealed record LexerToken(
    TokenType Type,
    string Value,
    string RawValue,
    SourceSpan Span) : IToken;
#else
public sealed record LexerToken(
    TokenType Type,
    string Value,
    string RawValue,
    SourceSpan Span) : LexerItem, IToken;
#endif
