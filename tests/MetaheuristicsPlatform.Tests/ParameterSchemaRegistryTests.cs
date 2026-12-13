using MetaheuristicsPlatform.ReferenceGrade; // Bring the MetaheuristicsPlatform.ReferenceGrade contracts into scope for this file.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class ParameterSchemaRegistryTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for ParameterSchemaRegistryTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void Register_RejectsDuplicateParameterNames_AndDuplicateAlgorithmIds() // Verify the scenario for register rejects duplicate parameter names and duplicate algorithm ids.
    { // Set up the input and exercise the contract under test.
        ParameterSchemaRegistry registry = new(); // Keep the registry local to the operation that uses it below.
        var schema = new[] // Keep the schema local to the operation that uses it below.
        { // List the values in the order expected by the receiving operation.
            new ReferenceParameterDescriptor("iterations", "System.Int32", "100", "Maximum iterations.", 1, 10000) // Set entry 0 in the ordered data supplied by this initializer.
        }; // Complete the ordered fixture data before the next operation.

        registry.Register("algorithm-id", schema); // Perform the register operation before continuing with this path.
        Assert.Single(registry.Get("algorithm-id")); // Check the expected observation from this scenario.
        Assert.Throws<InvalidOperationException>(() => registry.Register("algorithm-id", schema)); // Check how the operation rejects this invalid input or state.
        Assert.Throws<ArgumentException>(() => registry.Register( // Check how the operation rejects this invalid input or state.
            "other-id", // Supply the fixture text expected by Register.
            new[] { schema[0], schema[0] })); // Supply the ordered entries as one input to the enclosing operation.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for ParameterSchemaRegistryTests.
