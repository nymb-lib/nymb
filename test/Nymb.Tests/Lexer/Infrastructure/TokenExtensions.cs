using Nymb.Lexer;
using XunitAssert = Xunit.Assert;

namespace Nymb.Tests.Lexer.Infrastructure;

internal static class TokenExtensions
{
    extension(Token token)
    {
        public void Assert(TokenType type, string value, string rawValue)
        {
            XunitAssert.Equal(type, token.Type);
            XunitAssert.Equal(value, token.Value);
            XunitAssert.Equal(rawValue, token.RawValue);
        }

        public void Assert(TokenType type, string value, string rawValue, SourceSpan span)
        {
            token.Assert(type, value, rawValue);
            XunitAssert.Equal(span, token.Span);
        }
    }
}
