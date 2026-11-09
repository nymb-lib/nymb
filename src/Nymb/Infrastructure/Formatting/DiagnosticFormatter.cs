namespace Nymb.Infrastructure.Formatting;

public static class DiagnosticFormatter
{
    public static string FormatDiagnostic(string input, string message, SourceSpan span)
    {
        var sourceExcerpt = GetSourceExcerpt(input, span);
        return $"{message} at line {span.Start.Line}, column {span.Start.Column}.";
    }

    public static string GetSourceExcerpt(string input, SourceSpan span)
    {
        var lineStart = input.AsSpan(0, span.Start.CharIndex).LastIndexOfAny('\r', '\n') + 1;
        var lineEndOffset = input.AsSpan(span.Start.CharIndex).IndexOfAny('\r', '\n');
        var lineEnd = lineEndOffset < 0 ? input.Length : span.Start.CharIndex + lineEndOffset;

        const int contextBefore = 15;
        const int contextAfter = 15;

        var excerptStart = Math.Max(lineStart, span.Start.CharIndex - contextBefore);
        var excerptEnd = Math.Min(lineEnd, span.Start.CharIndex + contextAfter);
        var hasLeadingOmission = excerptStart > lineStart;
        var hasTrailingOmission = excerptEnd < lineEnd;

        return $"{(hasLeadingOmission ? "…" : "")}{input[excerptStart..excerptEnd]}{(hasTrailingOmission ? "…" : "")}";
    }
}
