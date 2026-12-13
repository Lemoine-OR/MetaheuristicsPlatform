using MetaheuristicsPlatform.Algorithms.DE; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class DifferentialEvolutionDescriptorTests
{ // Keep scenario setup and checks for DifferentialEvolutionDescriptorTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void Descriptor_ClassifiesDeAsEvolutionaryPopulationMethod()
    { // Set up the input and exercise the contract under test.
        var descriptor =
            new DifferentialEvolutionOptimizer()
                .Descriptor;

        Assert.Equal(
            MetaheuristicSolutionModel.Population,
            descriptor.SolutionModel);

        Assert.True(
            descriptor.Families.HasFlag(
                MetaheuristicFamily.Evolutionary));

        Assert.True(
            descriptor.Mechanisms.HasFlag(
                MetaheuristicMechanism.EvolutionaryOperators));

        Assert.True(
            descriptor.SearchSpaces.HasFlag(
                SearchSpaceKind.Continuous));
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void Descriptor_ContainsStornPriceReference()
    { // Set up the input and exercise the contract under test.
        var descriptor =
            new DifferentialEvolutionOptimizer()
                .Descriptor;

        Assert.Contains(
            descriptor.References,
            reference =>
                reference.Doi ==
                "10.1023/A:1008202821328");
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for DifferentialEvolutionDescriptorTests.