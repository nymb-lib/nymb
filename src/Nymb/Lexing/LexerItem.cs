namespace Nymb.Lexing;

/// <summary>
///     Represents either a lexer token or a lexer error.
/// </summary>
public union LexerItem(LexerToken, LexerError);
