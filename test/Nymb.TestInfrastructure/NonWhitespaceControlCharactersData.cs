using System.Collections;
using Xunit;

namespace Nymb.TestInfrastructure;

public class NonWhitespaceControlCharactersData : IEnumerable<TheoryDataRow<char, string>>
{
    public IEnumerator<TheoryDataRow<char, string>> GetEnumerator()
    {
        var nonWhitespaceAsciiControlCharacters = Enumerable.Range(0, 128)
            .Select(value => (char)value)
            .Where(char.IsControl)
            .Where(controlCharacter => !char.IsWhiteSpace(controlCharacter));

        var nonWhitespaceUnicodeControlCharacters = Enumerable.Range(0x80, 0x20)
            .Select(value => (char)value)
            .Where(char.IsControl)
            .Where(x => !char.IsWhiteSpace(x));

        return nonWhitespaceAsciiControlCharacters
            .Concat(nonWhitespaceUnicodeControlCharacters)
            .Select(x => new TheoryDataRow<char, string>(x, $"U+{(int)x:X4}"))
            .GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
