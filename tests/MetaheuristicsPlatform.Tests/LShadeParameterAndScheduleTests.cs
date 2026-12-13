using MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Bring the algorithm family under evaluation into scope.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class LShadeParameterAndScheduleTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for LShadeParameterAndScheduleTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void TunedPaperDefaultsResolveForTenDimensions()
    { // Set up the input and exercise the contract under test.
        var parameters = // Collect the settings used to define this fixture's search behavior.
            new LShadeParameters();

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            180, // Supply the expected value from the fixture's contract.
            parameters.ResolveInitialPopulationSize( // Read the observed result to compare against the expectation.
                dimension: 10));

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            468, // Supply the expected value from the fixture's contract.
            parameters.ResolveArchiveCapacity( // Read the observed result to compare against the expectation.
                populationSize: 180));

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            100_000, // Supply the expected value from the fixture's contract.
            parameters.ResolveMaximumFunctionEvaluations( // Read the observed result to compare against the expectation.
                dimension: 10));

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            4, // Supply the expected value from the fixture's contract.
            parameters.MinimumPopulationSize); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.11, // Supply the expected value from the fixture's contract.
            parameters.PBestFraction); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            6, // Supply the expected value from the fixture's contract.
            parameters.MemorySize); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void LpsrHitsInitialMiddleAndMinimumSizes()
    { // Set up the input and exercise the contract under test.
        var schedule =
            new LShadePopulationSchedule();

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            180, // Supply the expected value from the fixture's contract.
            schedule.GetTargetPopulationSize( // Read the observed result to compare against the expectation.
                initialPopulationSize: 180,
                currentPopulationSize: 180,
                minimumPopulationSize: 4,
                functionEvaluations: 0, // Supply the objective-call accounting for this operation or result.
                maximumFunctionEvaluations: 100_000)); // Supply the objective-call accounting for this operation or result.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            92, // Supply the expected value from the fixture's contract.
            schedule.GetTargetPopulationSize( // Read the observed result to compare against the expectation.
                initialPopulationSize: 180,
                currentPopulationSize: 180,
                minimumPopulationSize: 4,
                functionEvaluations: 50_000, // Supply the objective-call accounting for this operation or result.
                maximumFunctionEvaluations: 100_000)); // Supply the objective-call accounting for this operation or result.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            4, // Supply the expected value from the fixture's contract.
            schedule.GetTargetPopulationSize( // Read the observed result to compare against the expectation.
                initialPopulationSize: 180,
                currentPopulationSize: 180,
                minimumPopulationSize: 4,
                functionEvaluations: 100_000, // Supply the objective-call accounting for this operation or result.
                maximumFunctionEvaluations: 100_000)); // Supply the objective-call accounting for this operation or result.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ScheduleNeverIncreasesCurrentPopulation()
    { // Set up the input and exercise the contract under test.
        var schedule =
            new LShadePopulationSchedule();

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            20, // Supply the expected value from the fixture's contract.
            schedule.GetTargetPopulationSize( // Read the observed result to compare against the expectation.
                initialPopulationSize: 180,
                currentPopulationSize: 20,
                minimumPopulationSize: 4,
                functionEvaluations: 20_000, // Supply the objective-call accounting for this operation or result.
                maximumFunctionEvaluations: 100_000)); // Supply the objective-call accounting for this operation or result.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for LShadeParameterAndScheduleTests.