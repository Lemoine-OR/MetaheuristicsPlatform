using MetaheuristicsPlatform.ReferenceGrade; // Bring the MetaheuristicsPlatform.ReferenceGrade contracts into scope for this file.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class CrossFamilyCompositionContractTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for CrossFamilyCompositionContractTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void ValidateAcyclic_RejectsCycles() // Verify the scenario for validate acyclic rejects cycles.
    { // Set up the input and exercise the contract under test.
        var nodes = new[] // Keep the nodes local to the operation that uses it below.
        { // List the values in the order expected by the receiving operation.
            new ReferenceCompositionNode("search", "search-id", ReferenceCompositionRole.PrimarySearch),
            new ReferenceCompositionNode("repair", "repair-id", ReferenceCompositionRole.ExactRepair)
        }; // Complete the ordered fixture data before the next operation.

        var valid = new CrossFamilyCompositionContract( // Keep the valid local to the operation that uses it below.
            nodes, // Supply nodes as input 1 to CrossFamilyCompositionContract.
            new[] { new ReferenceCompositionEdge("search", "repair") });
        valid.ValidateAcyclic();

        Assert.Throws<ArgumentException>(() => new CrossFamilyCompositionContract( // Check how the operation rejects this invalid input or state.
            nodes, // Supply nodes as input 1 to CrossFamilyCompositionContract.
            new[] // Build the sequence from the typed elements supplied below.
            { // List the values in the order expected by the receiving operation.
                new ReferenceCompositionEdge("search", "repair"),
                new ReferenceCompositionEdge("repair", "search")
            }));
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for CrossFamilyCompositionContractTests.
