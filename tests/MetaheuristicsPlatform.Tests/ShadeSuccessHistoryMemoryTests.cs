using MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Bring the algorithm family under evaluation into scope.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class ShadeSuccessHistoryMemoryTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for ShadeSuccessHistoryMemoryTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void MemoryInitializesEveryEntryToHalf() // Verify the scenario for memory initializes every entry to half.
    { // Set up the input and exercise the contract under test.
        var memory = // Keep the memory local to the operation that uses it below.
            new ShadeSuccessHistoryMemory( // Construct the value used for memory before invoking its consumers.
                capacity: 100); // Set the capacity input explicitly for ShadeSuccessHistoryMemory.

        Assert.All( // Apply the property being tested to every returned element.
            memory.DifferentialWeights.ToArray(), // Materialize the current sequence as an array for subsequent use.
            value => // Supply a callback that the enclosing operation invokes with its current input.
                Assert.Equal( // Compare the observed result with the value required by this scenario.
                    0.5, // Supply the expected value from the fixture's contract.
                    value)); // Read the observed result to compare against the expectation.

        Assert.All( // Apply the property being tested to every returned element.
            memory.CrossoverProbabilities.ToArray(), // Materialize the current sequence as an array for subsequent use.
            value => // Supply a callback that the enclosing operation invokes with its current input.
                Assert.Equal( // Compare the observed result with the value required by this scenario.
                    0.5, // Supply the expected value from the fixture's contract.
                    value)); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0, // Supply the expected value from the fixture's contract.
            memory.Position); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void UpdateWritesCurrentSlotAndWrapsCircularly() // Verify the scenario for update writes current slot and wraps circularly.
    { // Set up the input and exercise the contract under test.
        var memory = // Keep the memory local to the operation that uses it below.
            new ShadeSuccessHistoryMemory( // Construct the value used for memory before invoking its consumers.
                capacity: 2); // Set the capacity input explicitly for ShadeSuccessHistoryMemory.

        memory.Update( // Apply the change through Update before the following search work.
            weightedArithmeticMeanCr: 0.3, // Set the weighted arithmetic mean cr input explicitly for Update.
            weightedLehmerMeanF: 0.7); // Set the weighted lehmer mean f input explicitly for Update.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.3, // Supply the expected value from the fixture's contract.
            memory.GetCrossoverProbability(0)); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.7, // Supply the expected value from the fixture's contract.
            memory.GetDifferentialWeight(0)); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            1, // Supply the expected value from the fixture's contract.
            memory.Position); // Read the observed result to compare against the expectation.

        memory.Update( // Apply the change through Update before the following search work.
            weightedArithmeticMeanCr: 0.4, // Set the weighted arithmetic mean cr input explicitly for Update.
            weightedLehmerMeanF: 0.8); // Set the weighted lehmer mean f input explicitly for Update.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0, // Supply the expected value from the fixture's contract.
            memory.Position); // Read the observed result to compare against the expectation.

        memory.Update( // Apply the change through Update before the following search work.
            weightedArithmeticMeanCr: 0.6, // Set the weighted arithmetic mean cr input explicitly for Update.
            weightedLehmerMeanF: 0.9); // Set the weighted lehmer mean f input explicitly for Update.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.6, // Supply the expected value from the fixture's contract.
            memory.GetCrossoverProbability(0)); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.9, // Supply the expected value from the fixture's contract.
            memory.GetDifferentialWeight(0)); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for ShadeSuccessHistoryMemoryTests.