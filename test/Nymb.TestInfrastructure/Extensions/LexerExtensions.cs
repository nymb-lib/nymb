using Nymb.Infrastructure;
using Nymb.Lexer;
using Xunit;
using Xunit.Sdk;

namespace Nymb.TestInfrastructure.Extensions;

public static class LexerExtensions
{
    extension(LexerItem lexerItem)
    {
        public LexerToken ShouldBeToken()
        {
#if NET11_0_OR_GREATER
            return lexerItem switch
            {
                LexerToken token => token,
                _ => throw new XunitException("Expected a lexer token.")
            };
#else
            return Assert.IsType<LexerToken>(lexerItem);
#endif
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
#if NET11_0_OR_GREATER
            return lexerItem switch
            {
                LexerError error => error,
                _ => throw new XunitException("Expected a lexer error.")
            };
#else
            return Assert.IsType<LexerError>(lexerItem);
#endif
        }
    }

    extension(IEnumerable<LexerItem> lexerItems)
    {
        public IEnumerable<LexerError> OfTypeLexerErrors()
        {
#if NET11_0_OR_GREATER
            return lexerItems.SelectMany(lexerItem => lexerItem switch
            {
                LexerError error => Enumerable.Repeat(error, 1),
                _ => []
            });
#else
            return lexerItems.OfType<LexerError>();
#endif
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
}
