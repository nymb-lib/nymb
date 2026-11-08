using System.Collections;

namespace Nymb.Tests.Lexer.Infrastructure;

public class UnicodeGraphemeClusters : IEnumerable<TheoryDataRow<string, int>>
{
    public IEnumerator<TheoryDataRow<string, int>> GetEnumerator()
    {
        yield return new TheoryDataRow<string, int>("🇦🇹", 4);
        yield return new TheoryDataRow<string, int>("😀", 2);
        yield return new TheoryDataRow<string, int>("1️⃣", 3);
        yield return new TheoryDataRow<string, int>("👍🏽", 4);
        yield return new TheoryDataRow<string, int>("👍", 2);
        yield return new TheoryDataRow<string, int>("A⃝", 2);
        yield return new TheoryDataRow<string, int>("é", 2);
        yield return new TheoryDataRow<string, int>("Å", 2);
        yield return new TheoryDataRow<string, int>("❤️", 2);
        yield return new TheoryDataRow<string, int>("👩‍💻", 5);
        yield return new TheoryDataRow<string, int>("👩‍⚕️", 5);
        yield return new TheoryDataRow<string, int>("👨‍👩‍👧‍👦", 11);
        yield return new TheoryDataRow<string, int>("👩🏽‍🚀", 7);
        yield return new TheoryDataRow<string, int>("🇯🇵", 4);
        yield return new TheoryDataRow<string, int>("가", 2);
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
