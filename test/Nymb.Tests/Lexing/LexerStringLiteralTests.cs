using Nymb.Infrastructure;
using Nymb.Localization;
using Nymb.TestInfrastructure.Extensions;
using static Nymb.Lexing.Lexer;

namespace Nymb.Tests.Lexing;

public class LexerStringLiteralTests
{
    [Theory]
    [InlineData("''")]
    [InlineData("\"\"")]
    public void Empty_string_literal_is_one_token(string input)
    {
        var lexerItems = Tokenize(input);
        var lexerItem = Assert.Single(lexerItems);

        lexerItem.ShouldBe(TokenType.StringLiteral, "", input);
    }

    [Fact]
    public void Two_empty_string_literals_are_two_tokens()
    {
        var lexerItems = Tokenize("\"\"\"\"");

        Assert.Collection(lexerItems,
            lexerItem => lexerItem.ShouldBe(TokenType.StringLiteral, "", "\"\""),
            lexerItem => lexerItem.ShouldBe(TokenType.StringLiteral, "", "\"\""));
    }

    [Fact]
    public void An_escaped_quote_can_appear_inside_a_quoted_string()
    {
        const string input = """
                             "say -> \" <- hello"
                             """;

        const string expectedValue = """
                                     say -> " <- hello
                                     """;

        var lexerItems = Tokenize(input);
        var lexerItem = Assert.Single(lexerItems);

        lexerItem.ShouldBe(TokenType.StringLiteral, expectedValue, input);
    }

    [Fact]
    public void Consecutive_escaped_quotes_are_preserved_in_string_literal()
    {
        const string input = """
                             "\"\"\""
                             """;
        var lexerItems = Tokenize(input);
        var token = Assert.Single(lexerItems);

        token.ShouldBe(TokenType.StringLiteral, "\"\"\"", "\"\\\"\\\"\\\"\"");
    }

    [Theory]
    [InlineData("\"it's\"")]
    [InlineData("'say \"hi\"'")]
    public void The_other_quote_character_is_preserved_inside_a_quoted_string(string input)
    {
        var lexerItem = Assert.Single(Tokenize(input));

        lexerItem.ShouldBe(TokenType.StringLiteral, input[1..^1], input);
    }

    [Fact]
    public void An_escaped_backslash_becomes_one_literal_backslash()
    {
        const string input = """
                             "C:\\temp"
                             """;
        var lexerItem = Assert.Single(Tokenize(input));

        lexerItem.ShouldBe(TokenType.StringLiteral, """C:\temp""", input);
    }

    [Fact]
    public void An_escaped_backslash_before_the_closing_quote_is_preserved()
    {
        const string input = """
                             "text\\"
                             """;
        var lexerItem = Assert.Single(Tokenize(input));

        lexerItem.ShouldBe(TokenType.StringLiteral, "text\\", input);
    }

    [Fact]
    public void An_escaped_quote_after_three_backslashes_does_not_close_the_string()
    {
        const string input = """
                             "text\\\""
                             """;
        var lexerItem = Assert.Single(Tokenize(input));

        lexerItem.ShouldBe(TokenType.StringLiteral, "text\\\"", input);
    }

    [Theory]
    [InlineData("""\t""", "\t")]
    [InlineData("""\r""", "\r")]
    [InlineData("""\n""", "\n")]
    [InlineData("""\a""", "\a")]
    [InlineData("""\b""", "\b")]
    [InlineData("""\f""", "\f")]
    [InlineData("""\v""", "\v")]
    [InlineData("""\0""", "\0")]
    public void An_allowed_backslash_sequence_represents_a_control_character(string escape, string expectedCharacter)
    {
        var source = $"""
                      "before{escape}after"
                      """;
        var lexerItem = Assert.Single(Tokenize(source));

        lexerItem.ShouldBe(TokenType.StringLiteral,
            $"before{expectedCharacter}after",
            source);
    }

    [Fact]
    public void An_escaped_tab_and_a_literal_tab_produce_the_same_string_value()
    {
        const string escapedTabInput = "\"before\\tafter\"";
        const string literalTabInput = "\"before\tafter\"";
        const string expectedValue = "before\tafter";

        var escapedTabToken = Assert.Single(Tokenize(escapedTabInput));
        var literalTabToken = Assert.Single(Tokenize(literalTabInput));

        escapedTabToken.ShouldBe(TokenType.StringLiteral, expectedValue, escapedTabInput);
        literalTabToken.ShouldBe(TokenType.StringLiteral, expectedValue, literalTabInput);
    }

    [Fact]
    public void A_second_unclosed_string_literal_is_reported_as_unterminated_string()
    {
        var lexerItems = Tokenize("\"some-string-literal\"\"");

        Assert.Collection(lexerItems,
            lexerItem => lexerItem.ShouldBe(TokenType.StringLiteral, "some-string-literal", "\"some-string-literal\""),
            lexerItem => lexerItem.ShouldBeLexerError());
    }

    [Fact]
    public void An_escaped_single_quote_can_appear_inside_a_single_quoted_string()
    {
        const string input = """
                             'can\'t'
                             """;
        var lexerItem = Assert.Single(Tokenize(input));

        lexerItem.ShouldBe(TokenType.StringLiteral, "can't", input);
    }

    [Theory]
    [InlineData("""
                "say \'hi'"
                """, "say 'hi'")]
    [InlineData("""
                'say \"hi"'
                """, "say \"hi\"")]
    public void The_other_quote_character_can_be_escaped(string input, string expectedValue)
    {
        var lexerItem = Assert.Single(Tokenize(input));

        lexerItem.ShouldBe(TokenType.StringLiteral, expectedValue, input);
    }

    [Fact]
    public void A_literal_line_break_inside_a_quoted_string_is_preserved()
    {
        const string source = """
                              "first
                              second"
                              """;
        const string expectedValue = """
                                     first
                                     second
                                     """;
        var lexerItem = Assert.Single(Tokenize(source));

        lexerItem.ShouldBe(TokenType.StringLiteral, expectedValue, source);
    }

    [Theory]
    [InlineData("""
                "unfinished
                """, ErrorCode.UnterminatedQuotedString, nameof(UserMessages.UnterminatedQuotedString))]
    [InlineData("'unfinished", ErrorCode.UnterminatedQuotedString, nameof(UserMessages.UnterminatedQuotedString))]
    public void An_unterminated_quoted_string_is_reported(string input, ErrorCode expectedErrorCode,
        string expectedUserMessageKey)
    {
        var error = Assert.Single(Tokenize(input)).ShouldBeLexerError();

        Assert.Equal(expectedErrorCode, error.ErrorCode);
        Assert.Equal(expectedUserMessageKey, error.UserMessage.Key);
        Assert.Empty(error.UserMessage.FormatArgs);
        Assert.Equal(nameof(UserMessages.UnterminatedQuotedStringHint), error.UserMessage.HintKey);
        Assert.Equal([input[0]], error.UserMessage.HintFormatArgs);
    }

    [Theory]
    [InlineData("\"unfinished\\")]
    [InlineData("'unfinished\\")]
    public void Unterminated_trailing_escape_in_an_unterminated_string_reports_only_unterminated_string(
        string unescapedWithTrailingEscapeCharacter)
    {
        var lexerItems = Tokenize(unescapedWithTrailingEscapeCharacter);
        var error = Assert.Single(lexerItems).ShouldBeLexerError();

        Assert.Equal(ErrorCode.UnterminatedQuotedString, error.ErrorCode);
        Assert.Equal(nameof(UserMessages.UnterminatedQuotedString), error.UserMessage.Key);
        Assert.Empty(error.UserMessage.FormatArgs);
        Assert.Equal(nameof(UserMessages.UnterminatedQuotedStringHint), error.UserMessage.HintKey);
        Assert.Equal([unescapedWithTrailingEscapeCharacter[0]], error.UserMessage.HintFormatArgs);
    }

    [Theory]
    [InlineData("\"unfin\\_sished")]
    [InlineData("'unfin\\_ished")]
    public void Invalid_escape_sequence_in_an_unterminated_string_reports_only_unterminated_string(
        string unescapedWithTrailingEscapeCharacter)
    {
        var lexerItems = Tokenize(unescapedWithTrailingEscapeCharacter);
        var error = Assert.Single(lexerItems).ShouldBeLexerError();

        Assert.Equal(ErrorCode.UnterminatedQuotedString, error.ErrorCode);
        Assert.Equal(nameof(UserMessages.UnterminatedQuotedString), error.UserMessage.Key);
        Assert.Empty(error.UserMessage.FormatArgs);
        Assert.Equal(nameof(UserMessages.UnterminatedQuotedStringHint), error.UserMessage.HintKey);
        Assert.Equal([unescapedWithTrailingEscapeCharacter[0]], error.UserMessage.HintFormatArgs);
    }

    [Theory]
    [InlineData("""
                "unfinished\"
                """)]
    [InlineData("""
                'unfinished\'
                """)]
    public void An_escaped_quote_at_the_end_does_not_close_the_string(string input)
    {
        var error = Assert.Single(Tokenize(input)).ShouldBeLexerError();

        Assert.Equal(ErrorCode.UnterminatedQuotedString, error.ErrorCode);
    }

    [Theory]
    [InlineData("""
                "bad\q\"
                """)]
    [InlineData("""
                'bad\q\'
                """)]
    public void An_invalid_escape_before_an_escaped_final_quote_reports_only_unterminated_string(string input)
    {
        var lexerItems = Tokenize(input);
        var error = Assert.Single(lexerItems).ShouldBeLexerError();

        Assert.Equal(ErrorCode.UnterminatedQuotedString, error.ErrorCode);
    }

    [Fact]
    public void Not_closed_string_with_multiple_invalid_escape_sequences_reports_only_unterminated_string()
    {
        var lexerItems = Tokenize("""
                                  "\o foo \q bar \l foobar
                                  """);

        var error = Assert.Single(lexerItems).ShouldBeLexerError();

        Assert.Equal(ErrorCode.UnterminatedQuotedString, error.ErrorCode);
    }

    [Fact]
    public void An_unsupported_escape_sequence_is_reported()
    {
        const string input = """
                             "bad\q"
                             """;

        var error = Assert.Single(Tokenize(input)).ShouldBeLexerError();

        Assert.Equal(ErrorCode.InvalidEscapeSequence, error.ErrorCode);
        Assert.Equal(nameof(UserMessages.InvalidEscapeSequence), error.UserMessage.Key);
        Assert.Equal(['q'], error.UserMessage.FormatArgs);
        Assert.Equal(nameof(UserMessages.InvalidEscapeSequenceHint), error.UserMessage.HintKey);
        Assert.Empty(error.UserMessage.HintFormatArgs);
        error.SourceSpan.ShouldBe(SourceSpan.From(
            SourcePosition.From(4, 1, 5),
            SourcePosition.From(6, 1, 7)));
    }

    [Fact]
    public void Invalid_escape_position_tracks_line_and_column_after_a_newline()
    {
        const string input = "\"first\nsecond\\q\"";
        var error = Assert.Single(Tokenize(input)).ShouldBeLexerError();

        error.SourceSpan.ShouldBe(SourceSpan.From(
            SourcePosition.From(13, 2, 7),
            SourcePosition.From(15, 2, 9)));
    }

    [Fact]
    public void Unterminated_string_position_tracks_line_and_column_after_a_newline()
    {
        const string input = "\"first\nsecond";
        var error = Assert.Single(Tokenize(input)).ShouldBeLexerError();

        error.SourceSpan.ShouldBe(SourceSpan.From(
            SourcePosition.From(0, 1, 1),
            SourcePosition.From(13, 2, 7)));
    }

    [Fact]
    public void Invalid_escape_position_tracks_the_emoji_as_one_column()
    {
        const string input = "\"😀\\q\"";
        var error = Assert.Single(Tokenize(input)).ShouldBeLexerError();

        error.SourceSpan.ShouldBe(SourceSpan.From(
            SourcePosition.From(3, 1, 3),
            SourcePosition.From(5, 1, 5)));
    }

    [Fact]
    public void Multiple_invalid_escape_sequences_are_reported()
    {
        var lexerItems = Tokenize("""
                                  "\o foo \q bar \l foobar"
                                  """)
            .OfTypeLexerErrors()
            .ToArray();

        Assert.All(lexerItems, lexerItem => Assert.Equal(ErrorCode.InvalidEscapeSequence, lexerItem.ErrorCode));
        Assert.Collection(lexerItems,
            lexerItem => lexerItem.SourceSpan.ShouldBe(SourceSpan.From(
                SourcePosition.From(1, 1, 2),
                SourcePosition.From(3, 1, 4))),
            lexerItem => lexerItem.SourceSpan.ShouldBe(SourceSpan.From(
                SourcePosition.From(8, 1, 9),
                SourcePosition.From(10, 1, 11))),
            lexerItem => lexerItem.SourceSpan.ShouldBe(SourceSpan.From(
                SourcePosition.From(15, 1, 16),
                SourcePosition.From(17, 1, 18))));
    }

    [Fact]
    public void An_unsupported_escape_sequence_span_includes_both_escape_characters()
    {
        const string input = """
                             "bad\q"
                             """;

        var error = Assert.Single(Tokenize(input)).ShouldBeLexerError();

        error.SourceSpan.ShouldBe(SourceSpan.From(
            SourcePosition.From(4, 1, 5),
            SourcePosition.From(6, 1, 7)));
    }

    [Fact]
    public void Tokenization_resumes_after_an_invalid_escape_sequence()
    {
        const string input = """
                             "bad\q" next
                             """;
        var lexerItems = Tokenize(input);

        Assert.Collection(
            lexerItems,
            lexerItem => lexerItem.ShouldBeLexerError(),
            lexerItem => lexerItem.ShouldBe(TokenType.Whitespace, " ", " "),
            lexerItem => lexerItem.ShouldBe(TokenType.BareToken, "next", "next"));
    }

    [Fact]
    public void String_literal_with_an_invalid_escape_sequence_is_omitted()
    {
        const string input = """
                             "\snd"
                             """;

        var lexerItems = Tokenize(input);

        var lexerItem = Assert.Single(lexerItems);
        lexerItem.ShouldBeLexerError();
    }

    [Fact]
    public void Two_consecutive_string_literals_are_two_tokens()
    {
        const string input = """
                             "first""second"
                             """;
        var lexerItems = Tokenize(input);

        Assert.Collection(
            lexerItems,
            lexerItem => lexerItem.ShouldBe(TokenType.StringLiteral, "first", "\"first\""),
            lexerItem => lexerItem.ShouldBe(TokenType.StringLiteral, "second", "\"second\""));
    }

    [Fact]
    public void Two_consecutive_string_literals_separated_by_whitespaces_are_three_tokens()
    {
        const string input = "'first' \n 'second'";
        var lexerItems = Tokenize(input);

        Assert.Collection(
            lexerItems,
            lexerItem => lexerItem.ShouldBe(TokenType.StringLiteral, "first", "'first'"),
            lexerItem => lexerItem.ShouldBe(TokenType.Whitespace, " \n ", " \n "),
            lexerItem => lexerItem.ShouldBe(TokenType.StringLiteral, "second", "'second'"));
    }

    [Fact]
    public void Two_string_literals_with_different_quotations_marks_are_two_tokens()
    {
        const string input = """
                             "first"'second'
                             """;
        var lexerItems = Tokenize(input);

        Assert.Collection(
            lexerItems,
            lexerItem => lexerItem.ShouldBe(TokenType.StringLiteral, "first", "\"first\""),
            lexerItem => lexerItem.ShouldBe(TokenType.StringLiteral, "second", "'second'"));
    }
}
