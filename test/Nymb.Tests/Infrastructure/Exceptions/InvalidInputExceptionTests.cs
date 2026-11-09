using Nymb.Infrastructure;
using Nymb.Infrastructure.Exceptions;

namespace Nymb.Tests.Infrastructure.Exceptions;

public class InvalidInputExceptionTests
{
    [Fact]
    public void Exception_retains_each_invalid_input_in_order()
    {
        var firstInvalidInput = new InvalidInputException.InvalidInput(
            ErrorCode.InvalidEscapeSequence,
            "The first input error.",
            "First error.",
            SourceSpan.From(SourcePosition.From(1, 1, 2), SourcePosition.From(2, 1, 3)), "\\x");
        var secondInvalidInput = new InvalidInputException.InvalidInput(
            ErrorCode.InvalidEscapeSequence,
            "Another input error.",
            "Another error.",
            SourceSpan.From(SourcePosition.From(3, 1, 4), SourcePosition.From(4, 1, 5)), "\\y");
        var thirdInvalidInput = new InvalidInputException.InvalidInput(
            ErrorCode.UnterminatedQuotedString,
            "The second input error.",
            "Second error.",
            SourceSpan.From(SourcePosition.From(4, 1, 5), SourcePosition.From(7, 1, 8)), "\"abc");

        var exception = new InvalidInputException([firstInvalidInput, secondInvalidInput, thirdInvalidInput]);

        Assert.Equal([firstInvalidInput, secondInvalidInput, thirdInvalidInput], exception.InvalidInputs);
        Assert.Equal(ErrorCode.InvalidInput, exception.ErrorCode);
        Assert.Equal(
            $"Multiple invalid inputs were found. See the InvalidInputs property for details."
            + $"{Environment.NewLine}{Environment.NewLine}Error summary:{Environment.NewLine}"
            + $"  InvalidEscapeSequence: 2{Environment.NewLine}  UnterminatedQuotedString: 1",
            exception.Message);
        Assert.Equal(
            $"First error.{Environment.NewLine}Another error.{Environment.NewLine}Second error.",
            exception.UserMessage);
    }

    [Fact]
    public void Exception_uses_the_specific_code_for_one_invalid_input()
    {
        var invalidInput = new InvalidInputException.InvalidInput(
            ErrorCode.InvalidEscapeSequence,
            "The input error.",
            "Input error.",
            SourceSpan.From(SourcePosition.From(1, 1, 2), SourcePosition.From(2, 1, 3)),
            "\\x");

        var exception = new InvalidInputException([invalidInput]);

        Assert.Equal(invalidInput.ErrorCode, exception.ErrorCode);
        Assert.Equal(invalidInput.Message, exception.Message);
    }

    [Fact]
    public void Exception_rejects_an_input_without_a_user_message()
    {
        var invalidInput = new InvalidInputException.InvalidInput(
            ErrorCode.InvalidEscapeSequence,
            "The input error.",
            null!,
            SourceSpan.From(SourcePosition.From(1, 1, 2), SourcePosition.From(2, 1, 3)),
            "\\x");

        var exception = Assert.Throws<ArgumentNullException>(() => new InvalidInputException([invalidInput]));

        Assert.Equal("invalidInput.UserMessage", exception.ParamName);
    }

    [Fact]
    public void Exception_requires_at_least_one_invalid_input()
    {
        var exception = Assert.Throws<ArgumentException>(() => new InvalidInputException([]));

        Assert.Equal("invalidInputs", exception.ParamName);
    }
}
