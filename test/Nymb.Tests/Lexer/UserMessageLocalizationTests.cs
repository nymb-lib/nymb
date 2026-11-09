using Nymb.Lexer;
using Nymb.Localization;

namespace Nymb.Tests.Lexer;

public class UserMessageLocalizationTests
{
    [Fact]
    public void Missing_format_arguments_are_empty_arrays()
    {
        var localization = new UserMessageLocalization("message");

        Assert.False(localization.FormatArgs.IsDefault);
        Assert.Empty(localization.FormatArgs);
        Assert.False(localization.HintFormatArgs.IsDefault);
        Assert.Empty(localization.HintFormatArgs);
    }
}
