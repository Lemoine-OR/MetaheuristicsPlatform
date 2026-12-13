using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using Xunit; // Use xUnit's test discovery and assertion APIs.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class V1PublicApiFreezeTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for V1PublicApiFreezeTests together.
    private const string GenerateVariable =
        "METAHEURISTICSPLATFORM_GENERATE_V1_API_BASELINE";

    [Fact] // Run this scenario once with its fixed fixture.
    public void V1_public_api_baseline_is_preserved()
    { // Set up the input and exercise the contract under test.
        var root = FindRepositoryRoot();
        var baselinePath =
            Path.Combine(root, "docs", "v1-public-api-baseline.json");

        var signatures =
            V1PublicApiSurface.Capture(typeof(IMetaheuristic<>).Assembly);

        if (string.Equals(
                Environment.GetEnvironmentVariable(GenerateVariable), // Use the value computed by GetEnvironmentVariable as an input to Equals.
                "1",
                StringComparison.Ordinal)) // Use StringComparison's ordinal as an input to Equals.
        { // Keep the work that depends on this condition within the guarded path.
            var payload = new
            {
                schemaVersion = 1,
                baselineRelease = "1.0.0",
                sourceCommit = "7ac478247fc88052296565f22a2eb2d2809f0b5f",
                signatures
            };

            var json =
                JsonSerializer.Serialize( // Compute json from the inputs supplied in the following call.
                    payload,
                    new JsonSerializerOptions
                    { // Supply the configuration values before the constructed object is used.
                        WriteIndented = true // Set the constructed object's write indented before using it.
                    }); // Complete the initialized argument before invoking the surrounding operation.

            File.WriteAllText(
                baselinePath,
                json + Environment.NewLine,
                new UTF8Encoding(false));

            return; // Exit this path before performing the remaining work of the operation.
        } // Rejoin the enclosing operation after handling this condition.

        Assert.True( // Require the predicate below to hold for the resulting state.
            File.Exists(baselinePath), // Use the value computed by Exists as an input to True.
            "The v1 public API baseline is missing.");

        using var document =
            JsonDocument.Parse(File.ReadAllText(baselinePath));

        var rootElement = document.RootElement;

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "1.0.0", // Supply the expected value from the fixture's contract.
            rootElement.GetProperty("baselineRelease").GetString()); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "7ac478247fc88052296565f22a2eb2d2809f0b5f", // Supply the expected value from the fixture's contract.
            rootElement.GetProperty("sourceCommit").GetString()); // Read the observed result to compare against the expectation.

        var baseline =
            rootElement
                .GetProperty("signatures")
                .EnumerateArray()
                .Select(element => element.GetString() ?? "")
                .Where(value => value.Length != 0)
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        Assert.True( // Require the predicate below to hold for the resulting state.
            baseline.Length > 100,
            "The v1 public API baseline is unexpectedly small.");

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            baseline.Length, // Supply the expected value from the fixture's contract.
            baseline.Distinct(StringComparer.Ordinal).Count()); // Read the observed result to compare against the expectation.

        var actual =
            signatures.ToHashSet(StringComparer.Ordinal);

        var missing =
            baseline
                .Where(signature => !actual.Contains(signature))
                .Take(40)
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        Assert.True( // Require the predicate below to hold for the resulting state.
            missing.Length == 0,
            "Breaking v1 public API change detected. Missing baseline signature(s):" + // Include this value in the accumulated sum.
            Environment.NewLine + // Include this value in the accumulated sum.
            string.Join(Environment.NewLine, missing)); // Include this value in the accumulated sum.
    } // End the scenario after all assertions have been evaluated.

    private static string FindRepositoryRoot()
    { // Prepare the local state needed to produce the result of FindRepositoryRoot.
        DirectoryInfo? directory =
            new DirectoryInfo(AppContext.BaseDirectory); // Construct the value used for directory before invoking its consumers.

        while (directory is not null) // Recheck the continuation condition before performing another pass.
        { // Perform one pass while the loop condition still permits progress.
            if (File.Exists(Path.Combine(directory.FullName, "version.json")) &&
                Directory.Exists(Path.Combine(directory.FullName, "src"))) // Require this additional condition before taking the guarded path.
            { // Resolve this case immediately instead of running the rest of the operation.
                return directory.FullName;
            } // Continue into the remaining work only when this early-return condition does not hold.

            directory = directory.Parent;
        } // Return to the condition before attempting another pass.

        throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
            "Unable to locate the MetaheuristicsPlatform repository root."); // Supply this fixed value at argument 1 of InvalidOperationException.
    } // End FindRepositoryRoot after resolving its result or failure path.
} // End the fixture scope for V1PublicApiFreezeTests.