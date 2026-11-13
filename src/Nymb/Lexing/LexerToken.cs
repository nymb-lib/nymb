using Nymb.Infrastructure;

namespace Nymb.Lexing;

/// <summary>
///     Represents a token recognized by the lexer.
/// </summary>
/// <param name="Type">The kind of token.</param>
/// <param name="Value">The decoded token value.</param>
/// <param name="RawValue">The token text as it appears in the source.</param>
/// <param name="Span">The token's range in the source.</param>
public sealed record LexerToken(
    TokenType Type,
    string Value,
    string RawValue,
    SourceSpan Span) : IToken;
