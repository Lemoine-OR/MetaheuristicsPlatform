using MetaheuristicsPlatform.Algorithms.DE; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class DifferentialEvolutionDescriptorTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for DifferentialEvolutionDescriptorTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void Descriptor_ClassifiesDeAsEvolutionaryPopulationMethod()
    { // Set up the input and exercise the contract under test.
        var descriptor =
            new DifferentialEvolutionOptimizer()
                .Descriptor;

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            MetaheuristicSolutionModel.Population, // Supply the expected value from the fixture's contract.
            descriptor.SolutionModel); // Read the observed result to compare against the expectation.

        Assert.True( // Require the predicate below to hold for the resulting state.
            descriptor.Families.HasFlag(
                MetaheuristicFamily.Evolutionary));

        Assert.True( // Require the predicate below to hold for the resulting state.
            descriptor.Mechanisms.HasFlag(
                MetaheuristicMechanism.EvolutionaryOperators));

        Assert.True( // Require the predicate below to hold for the resulting state.
            descriptor.SearchSpaces.HasFlag(
                SearchSpaceKind.Continuous));
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void Descriptor_ContainsStornPriceReference()
    { // Set up the input and exercise the contract under test.
        var descriptor =
            new DifferentialEvolutionOptimizer()
                .Descriptor;

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            descriptor.References, // Supply the value or collection used by this containment assertion.
            reference => // Match scientific reference evidence using the predicate that follows.
                reference.Doi == // Compare the recorded DOI against the publication identifier expected by this test.
                "10.1023/A:1008202821328");
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for DifferentialEvolutionDescriptorTests.