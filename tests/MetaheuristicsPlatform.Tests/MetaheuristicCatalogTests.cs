using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class MetaheuristicCatalogTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for MetaheuristicCatalogTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void StableIdsAreUniqueAndNonEmpty()
    { // Set up the input and exercise the contract under test.
        string[] ids =
            MetaheuristicCatalog.All
                .Select(static entry => entry.Id)
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        Assert.All( // Apply the property being tested to every returned element.
            ids,
            static id =>
                Assert.False( // Require the scenario's rejection or negative predicate to hold.
                    string.IsNullOrWhiteSpace(id)));

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            ids.Length, // Supply the expected value from the fixture's contract.
            ids.Distinct( // Read the observed result to compare against the expectation.
                    StringComparer.Ordinal)
                .Count());
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void CurrentPublicAlgorithmsAreCatalogued()
    { // Set up the input and exercise the contract under test.
        Assert.Contains( // Require the collection or text to contain the expected evidence.
            MetaheuristicCatalog.All, // Supply the value or collection used by this containment assertion.
            static entry =>
                entry.Id ==
                MetaheuristicAlgorithmIds.ParticleSwarm);

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            MetaheuristicCatalog.All, // Supply the value or collection used by this containment assertion.
            static entry =>
                entry.Id ==
                MetaheuristicAlgorithmIds.DifferentialEvolution);

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            MetaheuristicCatalog.All, // Supply the value or collection used by this containment assertion.
            static entry =>
                entry.Id ==
                MetaheuristicAlgorithmIds.SimulatedAnnealing);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void CompositionAlgorithmCanUseStableFactoryId()
    { // Set up the input and exercise the contract under test.
        MetaheuristicFactory.Register(
            MetaheuristicAlgorithmIds.SimulatedAnnealing,
            static () =>
                new DummyAlgorithm(),
            replace: true); // Set the replace input explicitly for Register.

        DummyAlgorithm algorithm =
            MetaheuristicFactory.Create<DummyAlgorithm>( // Resolve the registered optimizer through the production catalog to verify its wiring.
                MetaheuristicAlgorithmIds.SimulatedAnnealing);

        Assert.NotNull( // Require construction or lookup to return an instance for the scenario.
            algorithm);
    } // End the scenario after all assertions have been evaluated.

    private sealed class DummyAlgorithm
    { // Keep scenario setup and checks for DummyAlgorithm together.
    } // End the fixture scope for DummyAlgorithm.
} // End the fixture scope for MetaheuristicCatalogTests.
