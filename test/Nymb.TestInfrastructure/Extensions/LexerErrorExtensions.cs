using Nymb.Infrastructure;
using Nymb.Lexer;
using Xunit;

namespace Nymb.TestInfrastructure.Extensions;

public static class LexerErrorExtensions
{
    extension(LexerError lexerError)
    {
        public void ShouldBe(ErrorCode errorCode,
            string message,
            string userMessageKey,
            object[] userMessageFormatArgs,
            SourceSpan span)
        {
            Assert.Equal(errorCode, lexerError.ErrorCode);
            lexerError.SourceSpan.ShouldBe(span);
            Assert.Equal(message, lexerError.Message);
            Assert.Equal(userMessageKey, lexerError.UserMessage.Key);
            Assert.Equal(userMessageFormatArgs, lexerError.UserMessage.FormatArgs);
        }
    }
}
