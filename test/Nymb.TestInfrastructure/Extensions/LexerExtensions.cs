using Nymb.Infrastructure;
using Nymb.Lexing;
using Xunit;
using Xunit.Sdk;

namespace Nymb.TestInfrastructure.Extensions;

public static class LexerExtensions
{
    extension(LexerItem lexerItem)
    {
        public LexerToken ShouldBeToken()
        {
            return lexerItem switch
            {
                LexerToken token => token,
                _ => throw new XunitException("Expected a lexer token.")
            };
        }

        public LexerToken ShouldBe(TokenType type, string value, string rawValue)
        {
            return lexerItem
                .ShouldBeToken()
                .ShouldBe(type, value, rawValue);
        }

        public LexerToken ShouldBe(TokenType type, string value, string rawValue, SourceSpan span)
        {
            return lexerItem
                .ShouldBeToken()
                .ShouldBe(type, value, rawValue, span);
        }

        public LexerError ShouldBeLexerError()
        {
            return lexerItem switch
            {
                LexerError error => error,
                _ => throw new XunitException("Expected a lexer error.")
            };
        }
    }

    extension(IEnumerable<LexerItem> lexerItems)
    {
        public IEnumerable<LexerError> OfTypeLexerErrors()
        {
            return lexerItems.SelectMany(lexerItem => lexerItem switch
            {
                LexerError error => Enumerable.Repeat(error, 1),
                _ => []
            });
        }
    }

    extension(LexerToken lexerToken)
    {
        public LexerToken ShouldBe(TokenType type, string value, string rawValue)
        {
            Assert.Equal(type, lexerToken.Type);
            Assert.Equal(value, lexerToken.Value);
            Assert.Equal(rawValue, lexerToken.RawValue);

            return lexerToken;
        }

        public LexerToken ShouldBe(TokenType type, string value, string rawValue, SourceSpan span)
        {
            lexerToken.ShouldBe(type, value, rawValue);
            lexerToken.Span.ShouldBe(span);

            return lexerToken;
        }
    }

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
