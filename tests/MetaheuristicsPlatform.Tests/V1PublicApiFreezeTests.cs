using System; // Bring the System contracts into scope for this file.
using System.IO; // Bring the System.IO contracts into scope for this file.
using System.Linq; // Bring the System.Linq contracts into scope for this file.
using System.Text; // Bring the System.Text contracts into scope for this file.
using System.Text.Json; // Bring the System.Text.Json contracts into scope for this file.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using Xunit; // Use xUnit's test discovery and assertion APIs.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class V1PublicApiFreezeTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for V1PublicApiFreezeTests together.
    private const string GenerateVariable = // Retain the fixture's generate variable for use across its operations.
        "METAHEURISTICSPLATFORM_GENERATE_V1_API_BASELINE"; // Provide the initial value for the generate variable.

    [Fact] // Run this scenario once with its fixed fixture.
    public void V1_public_api_baseline_is_preserved() // Verify the scenario for v1 public api baseline is preserved.
    { // Set up the input and exercise the contract under test.
        var root = FindRepositoryRoot(); // Keep the root local to the operation that uses it below.
        var baselinePath = // Keep the baseline path local to the operation that uses it below.
            Path.Combine(root, "docs", "v1-public-api-baseline.json"); // Use the result of Combine as the baseline path for subsequent work.

        var signatures = // Keep the signatures local to the operation that uses it below.
            V1PublicApiSurface.Capture(typeof(IMetaheuristic<>).Assembly); // Use the result of Capture as the signatures for subsequent work.

        if (string.Equals( // Use the predicate's outcome to decide whether to enter the guarded work.
                Environment.GetEnvironmentVariable(GenerateVariable), // Use the value computed by GetEnvironmentVariable as an input to Equals.
                "1", // Supply the fixture text expected by Equals.
                StringComparison.Ordinal)) // Use StringComparison's ordinal as an input to Equals.
        { // Keep the work that depends on this condition within the guarded path.
            var payload = new // Keep the payload local to the operation that uses it below.
            { // Collect the related values in one object for the operation that consumes them.
                schemaVersion = 1, // Collect the related values in one object for the operation that consumes them.
                baselineRelease = "1.0.0", // Collect the related values in one object for the operation that consumes them.
                sourceCommit = "7ac478247fc88052296565f22a2eb2d2809f0b5f", // Collect the related values in one object for the operation that consumes them.
                signatures // Use the collected signatures to compare against the expected public API.
            }; // Finish preparing the payload for subsequent use.

            var json = // Keep the json local to the operation that uses it below.
                JsonSerializer.Serialize( // Compute json from the inputs supplied in the following call.
                    payload, // Supply payload as input 1 to Serialize.
                    new JsonSerializerOptions // Construct the value consumed as input 2 to Serialize.
                    { // Supply the configuration values before the constructed object is used.
                        WriteIndented = true // Set the constructed object's write indented before using it.
                    }); // Complete the initialized argument before invoking the surrounding operation.

            File.WriteAllText( // Perform the write all text operation before continuing with this path.
                baselinePath, // Supply baselinePath as input 1 to WriteAllText.
                json + Environment.NewLine, // Pass the sum of these contributions to WriteAllText.
                new UTF8Encoding(false)); // Construct the value consumed as input 3 to WriteAllText.

            return; // Exit this path before performing the remaining work of the operation.
        } // Rejoin the enclosing operation after handling this condition.

        Assert.True( // Require the predicate below to hold for the resulting state.
            File.Exists(baselinePath), // Use the value computed by Exists as an input to True.
            "The v1 public API baseline is missing."); // Supply the fixture text expected by True.

        using var document = // Keep the document local to the operation that uses it below.
            JsonDocument.Parse(File.ReadAllText(baselinePath)); // Use the result of Parse as the document for subsequent work.

        var rootElement = document.RootElement; // Keep the root element local to the operation that uses it below.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "1.0.0", // Supply the expected value from the fixture's contract.
            rootElement.GetProperty("baselineRelease").GetString()); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "7ac478247fc88052296565f22a2eb2d2809f0b5f", // Supply the expected value from the fixture's contract.
            rootElement.GetProperty("sourceCommit").GetString()); // Read the observed result to compare against the expectation.

        var baseline = // Keep the baseline local to the operation that uses it below.
            rootElement // Use the result of ToArray as the baseline for subsequent work.
                .GetProperty("signatures") // Read or invoke the get property member on the value produced above.
                .EnumerateArray() // Read or invoke the enumerate array member on the value produced above.
                .Select(element => element.GetString() ?? "") // Project each input entry to the form consumed by the next stage.
                .Where(value => value.Length != 0) // Keep only entries that satisfy the specified predicate.
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        Assert.True( // Require the predicate below to hold for the resulting state.
            baseline.Length > 100, // Supply the final input to True before using its outcome.
            "The v1 public API baseline is unexpectedly small."); // Supply the fixture text expected by True.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            baseline.Length, // Supply the expected value from the fixture's contract.
            baseline.Distinct(StringComparer.Ordinal).Count()); // Read the observed result to compare against the expectation.

        var actual = // Keep the actual local to the operation that uses it below.
            signatures.ToHashSet(StringComparer.Ordinal); // Use the result of ToHashSet as the actual for subsequent work.

        var missing = // Keep the missing local to the operation that uses it below.
            baseline // Use the result of ToArray as the missing for subsequent work.
                .Where(signature => !actual.Contains(signature)) // Keep only entries that satisfy the specified predicate.
                .Take(40) // Restrict the sequence to the requested number of leading entries.
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        Assert.True( // Require the predicate below to hold for the resulting state.
            missing.Length == 0, // Supply the final input to True before using its outcome.
            "Breaking v1 public API change detected. Missing baseline signature(s):" + // Include this value in the accumulated sum.
            Environment.NewLine + // Include this value in the accumulated sum.
            string.Join(Environment.NewLine, missing)); // Include this value in the accumulated sum.
    } // End the scenario after all assertions have been evaluated.

    private static string FindRepositoryRoot() // Expose the result of find repository root through the string contract.
    { // Prepare the local state needed to produce the result of FindRepositoryRoot.
        DirectoryInfo? directory = // Keep the directory local to the operation that uses it below.
            new DirectoryInfo(AppContext.BaseDirectory); // Construct the value used for directory before invoking its consumers.

        while (directory is not null) // Recheck the continuation condition before performing another pass.
        { // Perform one pass while the loop condition still permits progress.
            if (File.Exists(Path.Combine(directory.FullName, "version.json")) && // Require all the stated predicates before taking this branch.
                Directory.Exists(Path.Combine(directory.FullName, "src"))) // Require this additional condition before taking the guarded path.
            { // Resolve this case immediately instead of running the rest of the operation.
                return directory.FullName; // Expose the resulting full name to the caller.
            } // Continue into the remaining work only when this early-return condition does not hold.

            directory = directory.Parent; // Set the directory for later work on this path.
        } // Return to the condition before attempting another pass.

        throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
            "Unable to locate the MetaheuristicsPlatform repository root."); // Supply this fixed value at argument 1 of InvalidOperationException.
    } // End FindRepositoryRoot after resolving its result or failure path.
} // End the fixture scope for V1PublicApiFreezeTests.