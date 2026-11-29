using System.Collections.Immutable;

namespace Nymb.Parsing;

internal class FilterParser
{
    private readonly TokenCursor _cursor;
    private readonly FilterParserOptions _options;
    private readonly StringComparison _stringComparison;
    private readonly ISyntaxCatalog _syntaxCatalog;

    public FilterParser(ImmutableArray<IToken> tokens, ISyntaxCatalog syntaxCatalog,
        FilterParserOptions? options = null)
    {
        if (tokens.IsDefault || tokens.IsEmpty)
            throw new ArgumentException("Tokens cannot be empty or default");

        _cursor = new TokenCursor(tokens);

        _syntaxCatalog = syntaxCatalog;
        _options = options ?? FilterParserOptions.Default;
        _stringComparison = _options.CaseSensitiveLogicalOperators
            ? StringComparison.Ordinal
            : StringComparison.OrdinalIgnoreCase;
    }

    public FilterNode Parse()
    {
        var node = ParseOr();

        var orphanedTokens = _cursor.DrainBuffer();

        if (orphanedTokens.Length > 0)
        {
            // TODO: Handle orphaned tokens
        }

        var remainingTokens = _cursor.RemainingTokens;
        if (remainingTokens.Length > 0)
        {
            // TODO: Handle remaining tokens
        }

        return node;
    }

    private FilterNode ParseOr()
    {
        var left = ParseAnd();

        while (MatchOr())
        {
            var orToken = _cursor.DrainBuffer();
            var right = ParseAnd();
            left = new LogicalFilterNode(left, LogicalOperator.Or, right, orToken);
        }

        return left;
    }

    private FilterNode ParseAnd()
    {
        var left = ParseNot();

        while (MatchAnd())
        {
            var andToken = _cursor.DrainBuffer();
            var right = ParseNot();
            left = new LogicalFilterNode(left, LogicalOperator.And, right, andToken);
        }

        return left;
    }

    private FilterNode ParseNot()
    {
        if (MatchNot())
        {
            var notToken = _cursor.DrainBuffer();
            return new NotFilterNode(ParseNot(), notToken);
        }

        return ParsePrimary();
    }

    private FilterNode ParsePrimary()
    {
        if (!MatchOpenParenthesis())
            return ParsePredicate();

        _cursor.Advance();
        var openParenthesisToken = _cursor.DrainBuffer();
        var inner = ParseOr();

        if (!MatchCloseParenthesis())
            throw new InvalidOperationException("Expected closing parenthesis");

        _cursor.Advance();
        var closeParenthesisToken = _cursor.DrainBuffer();
        return new GroupFilterNode(inner, openParenthesisToken, closeParenthesisToken);
    }

    private FilterNode ParsePredicate()
    {
        var currentToken = _cursor.CurrentToken;
        var syntaxItems = _syntaxCatalog.GetSyntaxItems(currentToken.Value);
        var nextThreeTokensAfterCurrent = _cursor.PeekNextThreeNonWhitespaceTokensAfterCurrent();

        var filterNodeMatches = syntaxItems
            .Select(item => item switch
            {
                NamedSyntaxItem named => TryMatchNamedFilterNode(named, nextThreeTokensAfterCurrent),
                ValueSyntaxItem value => TryMatchValueFilterNode(value, nextThreeTokensAfterCurrent),
                ComparisonSyntaxItem comparison => TryMatchComparisonFilterNode(comparison, nextThreeTokensAfterCurrent)
            })
            .Where(m => m.MatchedFilterNode is not null)
            .ToImmutableArray();

        switch (filterNodeMatches.Length)
        {
            case 1:
                var singleMatch = filterNodeMatches[0];
                _cursor.FastForward(singleMatch.EndCursorIndex);

                return singleMatch.MatchedFilterNode!;
            case > 1:
                return ReportAmbiguity(filterNodeMatches);
            default:
            {
                // No syntax item exists
                // Search for possible candidates using the fuzzy matching algorithm
                _cursor.Advance();
                var tokens = _cursor.DrainBuffer();
                return new ErrorFilterNode("Predicate not found", tokens);
            }
        }
    }

    private FilterNode ReportAmbiguity(ImmutableArray<FilterNodeMatch> filterNodeMatches)
    {
        throw new NotImplementedException();
    }

    private FilterNodeMatch TryMatchNamedFilterNode(NamedSyntaxItem namedSyntaxItem, NextTokens nextTokensAfterCurrent)
    {
        var isSubsequentTokenPlausible =
            nextTokensAfterCurrent.First is null ||
            nextTokensAfterCurrent.First.Type is TokenType.CloseParenthesis ||
            IsLogicalOperator(nextTokensAfterCurrent.First);

        // Consider the predicate as complete if the subsequent token is a closing parenthesis or a logical operator
        if (!isSubsequentTokenPlausible)
            return new FilterNodeMatch(namedSyntaxItem, null, _cursor.TokenIndex);

        var virtualCursor = _cursor.Clone();

        var named = virtualCursor.CurrentToken;
        virtualCursor.Advance();

        var namedFilterNode = new NamedFilterNode(named.Value, virtualCursor.DrainBuffer());
        return new FilterNodeMatch(namedSyntaxItem, namedFilterNode, virtualCursor.TokenIndex);
    }

    private FilterNodeMatch TryMatchValueFilterNode(ValueSyntaxItem valueSyntaxItem, NextTokens nextTokensAfterCurrent)
    {
        if (!IsStringLiteralOrBareToken(nextTokensAfterCurrent.First))
            return new FilterNodeMatch(valueSyntaxItem, null, _cursor.TokenIndex);

        var isSubsequentTokenPlausible =
            nextTokensAfterCurrent.Second is null ||
            nextTokensAfterCurrent.Second.Type is TokenType.CloseParenthesis ||
            IsLogicalOperator(nextTokensAfterCurrent.First);

        // Consider the predicate as complete if the subsequent token is a closing parenthesis or a logical operator
        if (!isSubsequentTokenPlausible)
            return new FilterNodeMatch(valueSyntaxItem, null, _cursor.TokenIndex);

        var virtualCursor = _cursor.Clone();
        var name = virtualCursor.CurrentToken;
        virtualCursor.Advance();
        var value = virtualCursor.CurrentToken;
        virtualCursor.Advance();

        var valueFilterNode = new ValueFilterNode(name.Value, value.Value, virtualCursor.DrainBuffer());
        return new FilterNodeMatch(valueSyntaxItem, valueFilterNode, virtualCursor.TokenIndex);
    }

    private FilterNodeMatch TryMatchComparisonFilterNode(ComparisonSyntaxItem comparisonSyntaxItem,
        NextTokens nextTokensAfterCurrent)
    {
        var operatorCandidate = nextTokensAfterCurrent.First;
        if (operatorCandidate is null)
            return new FilterNodeMatch(comparisonSyntaxItem, null, _cursor.TokenIndex);

        var isNextTokenOperator =
            operatorCandidate.Type is TokenType.BareToken or TokenType.StringLiteral &&
            operatorCandidate.Value.Equals(comparisonSyntaxItem.Operator, _stringComparison);

        if (!isNextTokenOperator)
            return new FilterNodeMatch(comparisonSyntaxItem, null, _cursor.TokenIndex);

        var comparisonValueCandidate = nextTokensAfterCurrent.Second;
        if (comparisonValueCandidate?.Type is not (TokenType.BareToken or TokenType.StringLiteral))
            return new FilterNodeMatch(comparisonSyntaxItem, null, _cursor.TokenIndex);

        var isSubsequentTokenPlausible =
            nextTokensAfterCurrent.Third is null ||
            nextTokensAfterCurrent.Third.Type is TokenType.CloseParenthesis ||
            IsLogicalOperator(nextTokensAfterCurrent.First);

        // Consider the predicate as complete if the subsequent token is a closing parenthesis or a logical operator
        if (!isSubsequentTokenPlausible)
            return new FilterNodeMatch(comparisonSyntaxItem, null, _cursor.TokenIndex);

        var virtualCursor = _cursor.Clone();

        var name = virtualCursor.CurrentToken;
        virtualCursor.Advance();
        var @operator = virtualCursor.CurrentToken;
        virtualCursor.Advance();
        var comparisonValue = virtualCursor.CurrentToken;
        virtualCursor.Advance();

        var comparisonFilterNode = new ComparisonFilterNode(name.Value,
            @operator.Value,
            comparisonValue.Value,
            virtualCursor.DrainBuffer());

        return new FilterNodeMatch(comparisonSyntaxItem, comparisonFilterNode, virtualCursor.TokenIndex);
    }

    private static bool IsStringLiteralOrBareToken(IToken? token) =>
        token?.Type is TokenType.BareToken or TokenType.StringLiteral;

    private bool IsLogicalOperator(IToken? token)
    {
        return
            token?.Type is TokenType.BareToken &&
            (_options.LogicalAndKeywords.Any(x => x.Equals(token.Value, _stringComparison)) ||
             _options.LogicalOrKeywords.Any(x => x.Equals(token.Value, _stringComparison)) ||
             _options.LogicalNotKeywords.Any(x => x.Equals(token.Value, _stringComparison)));
    }

    private bool MatchOpenParenthesis() => !_cursor.IsAtEnd && _cursor is
        { IsAtEnd: false, CurrentToken.Type: TokenType.OpenParenthesis };

    private bool MatchCloseParenthesis() =>  !_cursor.IsAtEnd && _cursor is
        { IsAtEnd: false, CurrentToken.Type: TokenType.CloseParenthesis };

    private bool MatchNot()
    {
        if (_cursor.IsAtEnd)
            return false;

        var currentToken = _cursor.CurrentToken;
        var isLogicalNot = currentToken.Type == TokenType.BareToken &&
               _options.LogicalNotKeywords.Any(x => x.Equals(currentToken.Value, _stringComparison));

        if(isLogicalNot)
            _cursor.Advance();

        return isLogicalNot;
    }

    private bool MatchAnd()
    {
        if (_cursor.IsAtEnd)
            return false;

        var currentToken = _cursor.CurrentToken;
        var isLogicalOr = currentToken.Type == TokenType.BareToken &&
               _options.LogicalAndKeywords.Any(x => x.Equals(currentToken.Value, _stringComparison));

        if(isLogicalOr)
            _cursor.Advance();

        return isLogicalOr;
    }

    private bool MatchOr()
    {
        if (_cursor.IsAtEnd)
            return false;

        var currentToken = _cursor.CurrentToken;
        var isLogicalOr = currentToken.Type == TokenType.BareToken &&
               _options.LogicalOrKeywords.Any(x => x.Equals(currentToken.Value, _stringComparison));

        if (isLogicalOr)
            _cursor.Advance();

        return isLogicalOr;
    }

    private record FilterNodeMatch(SyntaxItem SyntaxItem, FilterNode? MatchedFilterNode, int EndCursorIndex);
}
