using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class MetaheuristicCatalogTests
{ // Keep scenario setup and checks for MetaheuristicCatalogTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void StableIdsAreUniqueAndNonEmpty()
    { // Set up the input and exercise the contract under test.
        string[] ids =
            MetaheuristicCatalog.All
                .Select(static entry => entry.Id)
                .ToArray();

        Assert.All(
            ids,
            static id =>
                Assert.False(
                    string.IsNullOrWhiteSpace(id)));

        Assert.Equal(
            ids.Length,
            ids.Distinct(
                    StringComparer.Ordinal)
                .Count());
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void CurrentPublicAlgorithmsAreCatalogued()
    { // Set up the input and exercise the contract under test.
        Assert.Contains(
            MetaheuristicCatalog.All,
            static entry =>
                entry.Id ==
                MetaheuristicAlgorithmIds.ParticleSwarm);

        Assert.Contains(
            MetaheuristicCatalog.All,
            static entry =>
                entry.Id ==
                MetaheuristicAlgorithmIds.DifferentialEvolution);

        Assert.Contains(
            MetaheuristicCatalog.All,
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
            replace: true);

        DummyAlgorithm algorithm =
            MetaheuristicFactory.Create<DummyAlgorithm>(
                MetaheuristicAlgorithmIds.SimulatedAnnealing);

        Assert.NotNull(
            algorithm);
    } // End the scenario after all assertions have been evaluated.

    private sealed class DummyAlgorithm
    { // Keep scenario setup and checks for DummyAlgorithm together.
    } // End the fixture scope for DummyAlgorithm.
} // End the fixture scope for MetaheuristicCatalogTests.
