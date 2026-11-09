namespace Nymb.Lexer;

/// <summary>
///     Represents either a lexer token or a lexer error.
/// </summary>
#if NET11_0_OR_GREATER
public union LexerItem(LexerToken, LexerError);
#else
public abstract record LexerItem;
#endif
