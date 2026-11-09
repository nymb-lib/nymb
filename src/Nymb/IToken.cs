using Nymb.Infrastructure;

namespace Nymb;

public interface IToken
{
    TokenType Type { get; }
    string Value { get; }
    string RawValue { get; }
    SourceSpan Span { get; }
}
