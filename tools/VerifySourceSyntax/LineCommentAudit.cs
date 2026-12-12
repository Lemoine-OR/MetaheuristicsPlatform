using System.Text.Json;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;

internal static class LineCommentAudit
{
    internal static void WriteReport(IEnumerable<string> paths)
    {
        var reports = paths
            .Order(StringComparer.Ordinal)
            .Select(Measure);
        Console.WriteLine(JsonSerializer.Serialize(reports));
    }

    private static FileReport Measure(string path)
    {
        var source = SourceText.From(File.ReadAllText(path));
        var root = CSharpSyntaxTree.ParseText(source).GetRoot();
        var codeLines = new HashSet<int>();
        var inlineCommentLines = new HashSet<int>();
        var inactiveLines = new HashSet<int>();

        foreach (var token in root.DescendantTokens())
        {
            MarkLines(source, token.Span, codeLines);
        }

        foreach (var trivia in root.DescendantTrivia())
        {
            if (trivia.IsDirective)
            {
                MarkLines(source, trivia.GetStructure()!.Span, codeLines);
            }
            else if (trivia.IsKind(SyntaxKind.DisabledTextTrivia))
            {
                MarkLines(source, trivia.Span, inactiveLines);
            }
            else if (trivia.IsKind(SyntaxKind.SingleLineCommentTrivia)
                && trivia.ToString().AsSpan(2).Trim().Length != 0)
            {
                inlineCommentLines.Add(source.Lines.GetLineFromPosition(trivia.SpanStart).LineNumber);
            }
            else if (trivia.IsKind(SyntaxKind.MultiLineCommentTrivia))
            {
                if (trivia.Span.Length >= 4
                    && trivia.ToString().AsSpan(2, trivia.Span.Length - 4).Trim().Length != 0)
                {
                    MarkLines(source, trivia.Span, inlineCommentLines);
                }
            }
        }

        return new FileReport(
            path,
            codeLines.Count,
            codeLines.Count(inlineCommentLines.Contains),
            inactiveLines.Count);
    }

    private static void MarkLines(SourceText source, TextSpan span, HashSet<int> destination)
    {
        if (span.IsEmpty)
        {
            return;
        }

        var first = source.Lines.GetLineFromPosition(span.Start).LineNumber;
        var last = source.Lines.GetLineFromPosition(span.End - 1).LineNumber;
        for (var index = first; index <= last; index++)
        {
            if (source.ToString(source.Lines[index].Span).AsSpan().Trim().Length != 0)
            {
                destination.Add(index);
            }
        }
    }

    private sealed record FileReport(string Path, int CodeLines, int LinesWithInlineComment, int InactiveLines);
}
