namespace Nymb;

public enum ErrorCode
{
    InvalidOptions = 50,
    DelimiterContainsInvalidCharacters = 150,

    InvalidInput = 1000,
    ControlCharacterNotAllowed = 1100,
    InvalidEscapeSequence = 1200,
    UnterminatedEscapeSequence = 1300,
    UnterminatedQuotedString = 1400
}
