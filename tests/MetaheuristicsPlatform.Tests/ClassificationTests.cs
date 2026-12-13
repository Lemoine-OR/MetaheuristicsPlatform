using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class ClassificationTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for ClassificationTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void Descriptor_AllowsMultidimensionalClassification() // Verify the scenario for descriptor allows multidimensional classification.
    { // Set up the input and exercise the contract under test.
        var descriptor = new MetaheuristicDescriptor // Keep the descriptor local to the operation that uses it below.
        { // Supply the configuration values before the constructed object is used.
            Id = "pso", // Set the id for later work on this path.
            Name = "Particle Swarm Optimization", // Set the constructed object's name before using it.
            Acronym = "PSO", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.SwarmIntelligence, // Classify the implementation as a swarm intelligence method.
            Mechanisms = MetaheuristicMechanism.Swarm | MetaheuristicMechanism.Adaptive, // Set the constructed object's mechanisms before using it.
            SearchSpaces = SearchSpaceKind.Continuous | SearchSpaceKind.Binary, // Set the constructed object's search spaces before using it.
            IsStochastic = true // Set the constructed object's is stochastic before using it.
        }; // Keep the completed fixture settings together as one input.

        Assert.True(descriptor.Mechanisms.HasFlag(MetaheuristicMechanism.Swarm)); // Require the predicate for this scenario to hold.
        Assert.True(descriptor.SearchSpaces.HasFlag(SearchSpaceKind.Continuous)); // Require the predicate for this scenario to hold.
        Assert.Equal(MetaheuristicSolutionModel.Population, descriptor.SolutionModel); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for ClassificationTests.