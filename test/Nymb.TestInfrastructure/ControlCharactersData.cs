using System.Collections;
using Xunit;

namespace Nymb.TestInfrastructure;

public class ControlCharactersData : IEnumerable<TheoryDataRow<char, string>>
{
    public IEnumerator<TheoryDataRow<char, string>> GetEnumerator()
    {
        var asciiControlCharacters = Enumerable.Range(0, 128)
            .Select(value => (char)value)
            .Where(char.IsControl);

        var unicodeControlCharacters = Enumerable.Range(0x80, 0x20)
            .Select(value => (char)value)
            .Where(char.IsControl);

        return asciiControlCharacters
            .Concat(unicodeControlCharacters)
            .Select(x => new TheoryDataRow<char, string>(x, $"U+{(int)x:X4}"))
            .GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
