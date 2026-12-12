using System.Diagnostics;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

if (args is ["--line-comments"])
{
    var tracked = ReadGit("ls-files", "-z")
        .Split('\0', StringSplitOptions.RemoveEmptyEntries)
        .Where(path => path.EndsWith(".cs", StringComparison.OrdinalIgnoreCase));
    LineCommentAudit.WriteReport(tracked);
    return 0;
}

if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: dotnet run --project tools/VerifySourceSyntax -- <base-commit> | --line-comments");
    return 2;
}

var baseline = ReadGit("rev-parse", "--verify", "--end-of-options", args[0] + "^{commit}").Trim();
var before = ReadGit("ls-tree", "-r", "--name-only", "-z", baseline);
var after = ReadGit("ls-files", "-z");
var baselinePaths = SourcePaths(before);
var workingPaths = SourcePaths(after);
var modifiedPaths = SourcePaths(ReadGit("diff", "--name-only", "--no-renames", "-z", baseline, "--"));
var changes = 0;

foreach (var path in baselinePaths.Except(workingPaths).Concat(workingPaths.Except(baselinePaths)).Order(StringComparer.Ordinal))
{
    Console.Error.WriteLine($"Source file added or removed: {path}");
    changes++;
}

foreach (var path in baselinePaths.Intersect(workingPaths).Intersect(modifiedPaths).Order(StringComparer.Ordinal))
{
    if (!File.Exists(path) || !SameSource(ReadGit("show", $"{baseline}:{path}"), File.ReadAllText(path)))
    {
        Console.Error.WriteLine($"Executable tokens, directives, or disabled text changed: {path}");
        changes++;
    }
}

Console.WriteLine($"Checked {baselinePaths.Count} tracked baseline paths against {baseline[..12]} and parsed modified files with Roslyn. Files with differences: {changes}.");
return changes == 0 ? 0 : 1;

static HashSet<string> SourcePaths(string paths) =>
    paths.Split('\0', StringSplitOptions.RemoveEmptyEntries)
        .Where(path => path.EndsWith(".cs", StringComparison.OrdinalIgnoreCase)
            && (path.StartsWith("src/", StringComparison.Ordinal)
                || path.StartsWith("tests/", StringComparison.Ordinal)
                || path.StartsWith("benchmarks/", StringComparison.Ordinal)))
        .ToHashSet(StringComparer.Ordinal);

static bool SameSource(string before, string after)
{
    var original = CSharpSyntaxTree.ParseText(before.TrimStart('\uFEFF')).GetRoot();
    var current = CSharpSyntaxTree.ParseText(after.TrimStart('\uFEFF')).GetRoot();

    // Preserve preprocessor directives and inactive branches as well as active tokens.
    return SyntaxFactory.AreEquivalent(original, current)
        && DirectiveAndInactiveText(original).SequenceEqual(DirectiveAndInactiveText(current));
}

static IEnumerable<string> DirectiveAndInactiveText(SyntaxNode root) =>
    root.DescendantTrivia()
        .Where(trivia => trivia.IsDirective || trivia.IsKind(SyntaxKind.DisabledTextTrivia))
        .Select(trivia => trivia.ToFullString().ReplaceLineEndings("\n"));

static string ReadGit(params string[] arguments)
{
    var start = new ProcessStartInfo("git")
    {
        UseShellExecute = false,
        RedirectStandardOutput = true,
        StandardOutputEncoding = System.Text.Encoding.UTF8
    };

    foreach (var argument in arguments)
    {
        start.ArgumentList.Add(argument);
    }

    using var git = Process.Start(start) ?? throw new InvalidOperationException("Could not start Git.");
    var output = git.StandardOutput.ReadToEnd();
    git.WaitForExit();
    if (git.ExitCode != 0)
    {
        throw new InvalidOperationException($"Git command '{arguments[0]}' failed with exit code {git.ExitCode}.");
    }

    return output;
}
