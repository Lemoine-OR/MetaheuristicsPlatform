using System.Diagnostics; // Launch Git as a separate process with explicitly separated arguments.
using Microsoft.CodeAnalysis; // Use Roslyn syntax nodes to compare parsed files.
using Microsoft.CodeAnalysis.CSharp; // Use the C# parser and equivalence rules for the executable token check.

if (args is ["--line-comments"]) // Recognize the report-only invocation before resolving a baseline commit.
{ // Keep the inventory path independent of syntax comparison.
    var tracked = ReadGit("ls-files", "-z") // Ask Git for tracked paths so generated output directories do not enter the audit.
        .Split('\0', StringSplitOptions.RemoveEmptyEntries) // Split on Git's NUL delimiter so whitespace in filenames is preserved.
        .Where(path => path.EndsWith(".cs", StringComparison.OrdinalIgnoreCase)); // Include only tracked C# sources, using an ordinal case-insensitive extension match.
    LineCommentAudit.WriteReport(tracked); // Emit the physical comment inventory for these source files.
    return 0; // Report success after writing the requested inventory.
} // Do not fall through into baseline comparison in report mode.

if (args.Length != 1) // Require exactly one positional baseline argument in comparison mode.
{ // Show the two supported invocations when arguments are invalid.
    Console.Error.WriteLine("Usage: dotnet run --project tools/VerifySourceSyntax -- <base-commit> | --line-comments"); // Write usage to standard error so report output remains machine-readable.
    return 2; // Return a distinct status for invalid command-line arguments.
} // Continue only with a valid comparison-mode argument count.

var baseline = ReadGit("rev-parse", "--verify", "--end-of-options", args[0] + "^{commit}").Trim(); // Resolve the argument to a commit and prevent Git from interpreting it as an option.
var before = ReadGit("ls-tree", "-r", "--name-only", "-z", baseline); // Read the full tracked file tree at the resolved commit.
var after = ReadGit("ls-files", "-z"); // Read the current tracked paths from the index.
var baselinePaths = SourcePaths(before); // Filter the baseline paths to covered C# source groups.
var workingPaths = SourcePaths(after); // Apply the same source-group filter to the current tracked paths.
var modifiedPaths = SourcePaths(ReadGit("diff", "--name-only", "--no-renames", "-z", baseline, "--")); // Identify paths changed against the resolved commit without treating renames as unchanged files.
var changes = 0; // Start with an empty count of unexpected source differences.

foreach (var path in baselinePaths.Except(workingPaths).Concat(workingPaths.Except(baselinePaths)).Order(StringComparer.Ordinal)) // Visit both removals and additions in stable ordinal order.
{ // Keep path inventory failures distinct from text comparison failures.
    Console.Error.WriteLine($"Source file added or removed: {path}"); // Report the affected source path to standard error.
    changes++; // Count this inventory difference toward the final exit status.
} // Finish reporting this added or removed path.

foreach (var path in baselinePaths.Intersect(workingPaths).Intersect(modifiedPaths).Order(StringComparer.Ordinal)) // Compare only changed C# paths that are tracked on both sides.
{ // Handle each file as a separate syntax verification unit.
    if (!File.Exists(path) || !SameSource(ReadGit("show", $"{baseline}:{path}"), File.ReadAllText(path))) // Treat an absent working file or a syntax mismatch as a verification failure.
    { // Report the location of the mismatch before advancing to the next file.
        Console.Error.WriteLine($"Executable tokens, directives, or disabled text changed: {path}"); // Identify the source path whose code or preprocessor content differs.
        changes++; // Count the failing file once.
    } // Leave equivalent files out of the failure total.
} // Finish checking the changed source files.

Console.WriteLine($"Checked {baselinePaths.Count} tracked baseline paths against {baseline[..12]} and parsed modified files with Roslyn. Files with differences: {changes}."); // Report the resolved baseline, scope and number of failing paths.
return changes == 0 ? 0 : 1; // Return a failure status when any file differs.

static HashSet<string> SourcePaths(string paths) => // Define the common path filter for baseline, index, and diff inventories.
    paths.Split('\0', StringSplitOptions.RemoveEmptyEntries) // Use the same NUL-delimited input format for all three Git listings.
        .Where(path => path.EndsWith(".cs", StringComparison.OrdinalIgnoreCase) // Restrict the comparison to C# sources.
            && (path.StartsWith("src/", StringComparison.Ordinal) // Include production source files.
                || path.StartsWith("tests/", StringComparison.Ordinal) // Include verification fixtures compiled by the test project.
                || path.StartsWith("benchmarks/", StringComparison.Ordinal))) // Include benchmark workloads compiled by the benchmark project.
        .ToHashSet(StringComparer.Ordinal); // Use ordinal path equality to match Git's tracked names consistently.

static bool SameSource(string before, string after) // Compare the executable structure and preprocessor content of two decoded inputs.
{ // Keep the original and revised parse trees independent.
    var original = CSharpSyntaxTree.ParseText(before.TrimStart('\uFEFF')).GetRoot(); // Parse the baseline after removing any leading Unicode byte-order marker.
    var current = CSharpSyntaxTree.ParseText(after.TrimStart('\uFEFF')).GetRoot(); // Parse the working source with the same byte-order handling.

    // Preserve preprocessor directives and inactive branches as well as active tokens.
    return SyntaxFactory.AreEquivalent(original, current) // Use Roslyn equivalence so formatting and comment trivia do not cause false failures.
        && DirectiveAndInactiveText(original).SequenceEqual(DirectiveAndInactiveText(current)); // Also compare directives and disabled source, which can change preprocessing behavior.
} // Return the result of both checks together.

static IEnumerable<string> DirectiveAndInactiveText(SyntaxNode root) => // Extract the preprocessor information needed in addition to the syntax tree.
    root.DescendantTrivia() // Visit trivia without interpreting ordinary comments as executable source.
        .Where(trivia => trivia.IsDirective || trivia.IsKind(SyntaxKind.DisabledTextTrivia)) // Keep directives and disabled branch content.
        .Select(trivia => trivia.ToFullString().ReplaceLineEndings("\n")); // Normalize newline style while preserving the actual directive and inactive text.

static string ReadGit(params string[] arguments) // Collect Git output as text for path or blob processing.
{ // Scope the subprocess configuration to this call.
    var start = new ProcessStartInfo("git") // Create process settings for the Git executable.
    { // Set process behavior before adding arguments.
        UseShellExecute = false, // Bypass shell parsing so arguments are passed directly.
        RedirectStandardOutput = true, // Read output from a pipe instead of writing to the console.
        StandardOutputEncoding = System.Text.Encoding.UTF8 // Decode path lists and C# source using UTF-8.
    }; // Finish configuring the subprocess before applying its argument list.

    foreach (var argument in arguments) // Pass each argument independently to preserve literal whitespace and punctuation.
    { // Keep the argument order expected by the Git subcommand.
        start.ArgumentList.Add(argument); // Append the argument without constructing a shell command string.
    } // Advance only after attaching this complete argument.

    using var git = Process.Start(start) ?? throw new InvalidOperationException("Could not start Git."); // Fail immediately if Git cannot be started and dispose of the process when done.
    var output = git.StandardOutput.ReadToEnd(); // Drain standard output before waiting so a full pipe cannot block Git.
    git.WaitForExit(); // Wait for the Git exit code after reading its output.
    if (git.ExitCode != 0) // Check process success before trusting the output.
    { // Report Git failures rather than measuring incomplete or invalid data.
        throw new InvalidOperationException($"Git command '{arguments[0]}' failed with exit code {git.ExitCode}."); // Identify the failing subcommand and its exit status.
    } // Continue only after a successful Git invocation.

    return output; // Return the complete output to the calling operation.
} // End the subprocess scope after returning the captured text.
