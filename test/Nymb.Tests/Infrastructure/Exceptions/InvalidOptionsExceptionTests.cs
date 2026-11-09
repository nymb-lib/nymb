using Nymb.Infrastructure.Exceptions;

namespace Nymb.Tests.Infrastructure.Exceptions;

public class InvalidOptionsExceptionTests
{
    [Fact]
    public void Multiple_option_errors_are_summarized_by_error_code()
    {
        var errors = new[]
        {
            new InvalidOptionsException.InvalidOptions(
                ErrorCode.DelimiterContainsInvalidCharacters,
                "Delimiters",
                " : ",
                new InvalidOptionsException.InvalidOptionPosition(0, 1),
                "First delimiter error."),
            new InvalidOptionsException.InvalidOptions(
                ErrorCode.InvalidOptions,
                "Option",
                "value",
                null,
                "Another option error."),
            new InvalidOptionsException.InvalidOptions(
                ErrorCode.DelimiterContainsInvalidCharacters,
                "Delimiters",
                ": ",
                new InvalidOptionsException.InvalidOptionPosition(1, 2),
                "Second delimiter error.")
        };

        var exception = new InvalidOptionsException(errors);

        Assert.Equal(errors, exception.Errors);
        Assert.Equal(ErrorCode.InvalidOptions, exception.ErrorCode);
        Assert.Equal(
            $"Multiple invalid options were found. See the Errors property for details."
            + $"{Environment.NewLine}{Environment.NewLine}Error summary:{Environment.NewLine}"
            + $"  InvalidOptions: 1{Environment.NewLine}  DelimiterContainsInvalidCharacters: 2",
            exception.Message);
        Assert.Null(exception.UserMessage);
    }

    [Fact]
    public void A_single_option_error_keeps_its_detail_message()
    {
        const string message = "Delimiter contains an invalid character.";
        var error = new InvalidOptionsException.InvalidOptions(
            ErrorCode.DelimiterContainsInvalidCharacters,
            "Delimiters",
            " : ",
            new InvalidOptionsException.InvalidOptionPosition(0, 1),
            message);

        var exception = new InvalidOptionsException([error]);

        Assert.Equal(message, exception.Message);
    }

    [Fact]
    public void Exception_requires_at_least_one_option_error()
    {
        var exception = Assert.Throws<ArgumentException>(() => new InvalidOptionsException([]));

        Assert.Equal("errors", exception.ParamName);
    }
}
