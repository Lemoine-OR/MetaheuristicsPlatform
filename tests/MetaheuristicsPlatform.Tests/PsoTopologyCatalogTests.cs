using MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Bring the algorithm family under evaluation into scope.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class PsoTopologyCatalogTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for PsoTopologyCatalogTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void DefaultCatalog_UsesUniqueIds()
    { // Set up the input and exercise the contract under test.
        IReadOnlyList<IPsoTopology> topologies =
            PsoTopologyCatalog.CreateDefaults(); // Use the result of CreateDefaults as the topologies for subsequent work.

        string[] ids = topologies
            .Select(static topology => topology.Descriptor.Id) // Project each input entry to the form consumed by the next stage.
            .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        Assert.Equal(ids.Length, ids.Distinct().Count()); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void EveryLiteratureBackedDefault_HasReference()
    { // Set up the input and exercise the contract under test.
        foreach (IPsoTopology topology in // Process each topology from the supplied sequence.
                 PsoTopologyCatalog.CreateDefaults())
        { // Handle the current topology from the input sequence.
            if (topology is CustomGraphTopology)
            { // Exclude the current entry from the rest of this iteration.
                continue; // Leave this entry out of the remaining work for the current pass.
            } // Process only entries that survive this filter.

            Assert.NotEmpty(topology.Descriptor.References); // Require the returned sequence to contain at least one entry.
        } // Finish the current topology before advancing the sequence.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for PsoTopologyCatalogTests.