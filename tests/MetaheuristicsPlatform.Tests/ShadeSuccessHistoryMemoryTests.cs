using MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Bring the algorithm family under evaluation into scope.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class ShadeSuccessHistoryMemoryTests
{ // Keep scenario setup and checks for ShadeSuccessHistoryMemoryTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void MemoryInitializesEveryEntryToHalf()
    { // Set up the input and exercise the contract under test.
        var memory =
            new ShadeSuccessHistoryMemory(
                capacity: 100);

        Assert.All(
            memory.DifferentialWeights.ToArray(),
            value =>
                Assert.Equal(
                    0.5,
                    value));

        Assert.All(
            memory.CrossoverProbabilities.ToArray(),
            value =>
                Assert.Equal(
                    0.5,
                    value));

        Assert.Equal(
            0,
            memory.Position);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void UpdateWritesCurrentSlotAndWrapsCircularly()
    { // Set up the input and exercise the contract under test.
        var memory =
            new ShadeSuccessHistoryMemory(
                capacity: 2);

        memory.Update(
            weightedArithmeticMeanCr: 0.3,
            weightedLehmerMeanF: 0.7);

        Assert.Equal(
            0.3,
            memory.GetCrossoverProbability(0));

        Assert.Equal(
            0.7,
            memory.GetDifferentialWeight(0));

        Assert.Equal(
            1,
            memory.Position);

        memory.Update(
            weightedArithmeticMeanCr: 0.4,
            weightedLehmerMeanF: 0.8);

        Assert.Equal(
            0,
            memory.Position);

        memory.Update(
            weightedArithmeticMeanCr: 0.6,
            weightedLehmerMeanF: 0.9);

        Assert.Equal(
            0.6,
            memory.GetCrossoverProbability(0));

        Assert.Equal(
            0.9,
            memory.GetDifferentialWeight(0));
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for ShadeSuccessHistoryMemoryTests.