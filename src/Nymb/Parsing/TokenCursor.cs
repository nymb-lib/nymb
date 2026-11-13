using System.Collections.Immutable;

namespace Nymb.Parsing;

internal class TokenCursor(ImmutableArray<IToken> tokens, int tokenIndex = 0)
{
    public readonly ImmutableArray<IToken> Tokens = tokens;
    private readonly List<IToken> _tokenBuffer = [];
    public int TokenIndex { get; private set; } = tokenIndex;
    public bool IsAtEnd => TokenIndex >= Tokens.Length;

    public IToken CurrentToken =>
        TokenIndex < Tokens.Length
            ? Tokens[TokenIndex]
            : throw new InvalidOperationException("The parser is not positioned on a token.");

    public IToken? NextNonWhitespaceToken =>
        TokenIndex + 1 >= Tokens.Length
            ? null
            : Tokens[(TokenIndex + 1)..]
                .FirstOrDefault(x => x.Type != TokenType.Whitespace);

    public ImmutableArray<IToken> RemainingTokens => Tokens[TokenIndex..];

    public TokenCursor Clone() => new(Tokens, TokenIndex);

    public void FastForward(int index)
    {
        if (index < TokenIndex)
            throw new InvalidOperationException($"TokenIndex must be greater than or equal to {TokenIndex}");

        TokenIndex = index;
    }

    public void Advance()
    {
        if (CurrentToken.Type is not TokenType.Whitespace)
        {
            _tokenBuffer.Add(CurrentToken);
            TokenIndex++;
        }

        while (!IsAtEnd && CurrentToken.Type == TokenType.Whitespace)
        {
            _tokenBuffer.Add(CurrentToken);
            TokenIndex++;
        }
    }

    public NextTokens PeekNextThreeNonWhitespaceTokensAfterCurrent()
    {
        var next = Tokens
            .Skip(TokenIndex + 1)
            .Where(token => token.Type != TokenType.Whitespace)
            .Take(3)
            .ToArray();

        return new NextTokens(
            next.ElementAtOrDefault(0),
            next.ElementAtOrDefault(1),
            next.ElementAtOrDefault(2));
    }

    public ImmutableArray<IToken> DrainBuffer()
    {
        var tokens = _tokenBuffer.ToImmutableArray();
        _tokenBuffer.Clear();

        return tokens;
    }
}

internal record NextTokens(IToken? First, IToken? Second, IToken? Third);
