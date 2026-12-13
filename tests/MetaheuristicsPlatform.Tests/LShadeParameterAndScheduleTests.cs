using MetaheuristicsPlatform.Algorithms.DE.Adaptive; // Bring the algorithm family under evaluation into scope.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class LShadeParameterAndScheduleTests
{ // Keep scenario setup and checks for LShadeParameterAndScheduleTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void TunedPaperDefaultsResolveForTenDimensions()
    { // Set up the input and exercise the contract under test.
        var parameters =
            new LShadeParameters();

        Assert.Equal(
            180,
            parameters.ResolveInitialPopulationSize(
                dimension: 10));

        Assert.Equal(
            468,
            parameters.ResolveArchiveCapacity(
                populationSize: 180));

        Assert.Equal(
            100_000,
            parameters.ResolveMaximumFunctionEvaluations(
                dimension: 10));

        Assert.Equal(
            4,
            parameters.MinimumPopulationSize);

        Assert.Equal(
            0.11,
            parameters.PBestFraction);

        Assert.Equal(
            6,
            parameters.MemorySize);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void LpsrHitsInitialMiddleAndMinimumSizes()
    { // Set up the input and exercise the contract under test.
        var schedule =
            new LShadePopulationSchedule();

        Assert.Equal(
            180,
            schedule.GetTargetPopulationSize(
                initialPopulationSize: 180,
                currentPopulationSize: 180,
                minimumPopulationSize: 4,
                functionEvaluations: 0,
                maximumFunctionEvaluations: 100_000));

        Assert.Equal(
            92,
            schedule.GetTargetPopulationSize(
                initialPopulationSize: 180,
                currentPopulationSize: 180,
                minimumPopulationSize: 4,
                functionEvaluations: 50_000,
                maximumFunctionEvaluations: 100_000));

        Assert.Equal(
            4,
            schedule.GetTargetPopulationSize(
                initialPopulationSize: 180,
                currentPopulationSize: 180,
                minimumPopulationSize: 4,
                functionEvaluations: 100_000,
                maximumFunctionEvaluations: 100_000));
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ScheduleNeverIncreasesCurrentPopulation()
    { // Set up the input and exercise the contract under test.
        var schedule =
            new LShadePopulationSchedule();

        Assert.Equal(
            20,
            schedule.GetTargetPopulationSize(
                initialPopulationSize: 180,
                currentPopulationSize: 20,
                minimumPopulationSize: 4,
                functionEvaluations: 20_000,
                maximumFunctionEvaluations: 100_000));
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for LShadeParameterAndScheduleTests.