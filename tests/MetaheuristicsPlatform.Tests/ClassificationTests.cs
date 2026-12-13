using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class ClassificationTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for ClassificationTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void Descriptor_AllowsMultidimensionalClassification()
    { // Set up the input and exercise the contract under test.
        var descriptor = new MetaheuristicDescriptor
        { // Supply the configuration values before the constructed object is used.
            Id = "pso",
            Name = "Particle Swarm Optimization",
            Acronym = "PSO",
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.SwarmIntelligence, // Classify the implementation as a swarm intelligence method.
            Mechanisms = MetaheuristicMechanism.Swarm | MetaheuristicMechanism.Adaptive,
            SearchSpaces = SearchSpaceKind.Continuous | SearchSpaceKind.Binary,
            IsStochastic = true
        }; // Keep the completed fixture settings together as one input.

        Assert.True(descriptor.Mechanisms.HasFlag(MetaheuristicMechanism.Swarm));
        Assert.True(descriptor.SearchSpaces.HasFlag(SearchSpaceKind.Continuous));
        Assert.Equal(MetaheuristicSolutionModel.Population, descriptor.SolutionModel);
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for ClassificationTests.