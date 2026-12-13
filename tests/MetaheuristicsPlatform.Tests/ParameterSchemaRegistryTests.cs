using MetaheuristicsPlatform.ReferenceGrade; // Bring the MetaheuristicsPlatform.ReferenceGrade contracts into scope for this file.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class ParameterSchemaRegistryTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for ParameterSchemaRegistryTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void Register_RejectsDuplicateParameterNames_AndDuplicateAlgorithmIds()
    { // Set up the input and exercise the contract under test.
        ParameterSchemaRegistry registry = new();
        var schema = new[]
        { // List the values in the order expected by the receiving operation.
            new ReferenceParameterDescriptor("iterations", "System.Int32", "100", "Maximum iterations.", 1, 10000)
        }; // Complete the ordered fixture data before the next operation.

        registry.Register("algorithm-id", schema);
        Assert.Single(registry.Get("algorithm-id"));
        Assert.Throws<InvalidOperationException>(() => registry.Register("algorithm-id", schema)); // Check how the operation rejects this invalid input or state.
        Assert.Throws<ArgumentException>(() => registry.Register( // Check how the operation rejects this invalid input or state.
            "other-id", // Supply the fixture text expected by Register.
            new[] { schema[0], schema[0] }));
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for ParameterSchemaRegistryTests.
