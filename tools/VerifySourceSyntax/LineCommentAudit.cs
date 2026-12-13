using System.Text.Json; // Serialize the inventory as data readable by the PowerShell wrapper.
using Microsoft.CodeAnalysis; // Use Roslyn tokens and trivia to distinguish code from comments.
using Microsoft.CodeAnalysis.CSharp; // Parse C# according to the same grammar used for syntax verification.
using Microsoft.CodeAnalysis.Text; // Use Roslyn's physical text spans and line coordinates.

internal static class LineCommentAudit // Keep the coverage calculation internal to the verification tool.
{ // Group report emission, counting and span mapping in one implementation.
    internal static void WriteReport(IEnumerable<string> paths) // Write one report for all paths selected by the command-line entry point.
    { // Defer per-file measurement until serializing the ordered list.
        var reports = paths // Use the selected source paths as the set to measure.
            .Order(StringComparer.Ordinal) // Sort paths ordinally for reproducible report ordering.
            .Select(Measure); // Project each source path to its coverage record.
        Console.WriteLine(JsonSerializer.Serialize(reports)); // Emit a single JSON value to standard output.
    } // End report emission once all selected files have been serialized.

    private static FileReport Measure(string path) // Count physical source and comment lines for the given file.
    { // Use separate sets so repeated tokens on one line count only once.
        var source = SourceText.From(File.ReadAllText(path)); // Retain the original decoded text for physical position lookups.
        var root = CSharpSyntaxTree.ParseText(source).GetRoot(); // Parse the text before interpreting tokens or trivia.
        var codeLines = new HashSet<int>(); // Collect distinct lines containing active code or directives.
        var inlineCommentLines = new HashSet<int>(); // Collect distinct lines carrying a qualifying comment.
        var inactiveLines = new HashSet<int>(); // Track disabled preprocessor source separately.

        foreach (var token in root.DescendantTokens()) // Visit active syntax tokens to locate real code spans.
        { // Process each token independently of the trivia attached to it.
            MarkLines(source, token.Span, codeLines); // Record all nonblank physical lines occupied by this token.
        } // Finish processing this token without changing the source text.

        foreach (var trivia in root.DescendantTrivia()) // Inspect comments, directives, and disabled branches through Roslyn trivia.
        { // Use trivia kinds to decide which coverage set to update.
            if (trivia.IsDirective) // Treat preprocessor directives as part of the active source inventory.
            { // Keep directive lines in the same denominator as active C# tokens.
                MarkLines(source, trivia.GetStructure()!.Span, codeLines); // Use the structured directive span to locate its physical lines.
            } // Finish counting the directive before considering other trivia.
            else if (trivia.IsKind(SyntaxKind.DisabledTextTrivia)) // Detect text excluded by the current preprocessor configuration.
            { // Account for this branch without treating it as active compiled code.
                MarkLines(source, trivia.Span, inactiveLines); // Record the physical lines covered by this disabled span.
            } // Keep disabled lines separate from the active coverage calculation.
            else if (trivia.IsKind(SyntaxKind.SingleLineCommentTrivia) // Recognize line comments that can annotate code on the same line.
                && trivia.ToString().AsSpan(2).Trim().Length != 0) // Ignore the delimiters and require a nonempty explanatory payload.
            { // Resolve the physical location of the comment.
                inlineCommentLines.Add(source.Lines.GetLineFromPosition(trivia.SpanStart).LineNumber); // Record the comment line for later intersection with active code.
            } // End handling of this single-line comment.
            else if (trivia.IsKind(SyntaxKind.MultiLineCommentTrivia)) // Recognize block comments separately because they can span lines.
            { // Check the block payload before recording its span.
                if (trivia.Span.Length >= 4 // Require enough characters to hold both comment delimiters.
                    && trivia.ToString().AsSpan(2, trivia.Span.Length - 4).Trim().Length != 0) // Ignore whitespace-only content between the delimiters.
                { // Apply the normal span-to-line conversion to qualifying content.
                    MarkLines(source, trivia.Span, inlineCommentLines); // Record every nonblank physical line touched by the block comment.
                } // Finish checking and recording this block comment.
            } // Leave other trivia kinds outside the coverage sets.
        } // Finish classifying the file's trivia.

        return new FileReport( // Package the separate measurements as one report row.
            path, // Keep the tracked path so callers can locate this result.
            codeLines.Count, // Use the distinct active source line count as the denominator.
            codeLines.Count(inlineCommentLines.Contains), // Count comments only where the same physical line also contains code.
            inactiveLines.Count); // Expose disabled source as a separate count.
    } // End the file measurement after producing its record.

    private static void MarkLines(SourceText source, TextSpan span, HashSet<int> destination) // Map a Roslyn span to distinct nonblank physical lines.
    { // Use the caller's set to deduplicate against previously mapped spans.
        if (span.IsEmpty) // Avoid computing a final character position for an empty span.
        { // Skip a span with no source characters.
            return; // Leave the destination unchanged.
        } // Continue only when the span has at least one character.

        var first = source.Lines.GetLineFromPosition(span.Start).LineNumber; // Locate the physical line of the first character in the span.
        var last = source.Lines.GetLineFromPosition(span.End - 1).LineNumber; // Use the last included character because Roslyn spans have exclusive ends.
        for (var index = first; index <= last; index++) // Walk the closed range of physical line indices touched by this span.
        { // Inspect the original physical line rather than a normalized syntax string.
            if (source.ToString(source.Lines[index].Span).AsSpan().Trim().Length != 0) // Ignore lines that consist only of whitespace.
            { // Record only the nonblank line.
                destination.Add(index); // Deduplicate by adding the index to the caller's set.
            } // Proceed without adding anything for blank lines.
        } // Finish mapping the full span.
    } // Return after adding each qualifying physical line.

    private sealed record FileReport(string Path, int CodeLines, int LinesWithInlineComment, int InactiveLines); // Keep the path, active lines, commented lines, and inactive lines together in the output.
} // Close the implementation of the source coverage report.
