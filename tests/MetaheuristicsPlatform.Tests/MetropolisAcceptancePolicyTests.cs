using MetaheuristicsPlatform.Algorithms.SA; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class MetropolisAcceptancePolicyTests
{ // Keep scenario setup and checks for MetropolisAcceptancePolicyTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    // Equal loss and temperature make the expected exponent exactly -1.
    public void AcceptanceProbabilityMatchesMetropolisEquation()
    { // Set up the input and exercise the contract under test.
        double probability =
            MetropolisAcceptancePolicy.AcceptanceProbability(
                degradation: 2.0,
                temperature: 2.0);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            Math.Exp(-1.0), // Supply the expected value from the fixture's contract.
            probability, // Read the observed result to compare against the expectation.
            precision: 12);
    } // End the scenario after all assertions have been evaluated.

    // Mirrored comparisons verify sign reversal and zero loss for improving moves.
    [Theory] // Run the scenario for each supplied input case.
    [InlineData(
        OptimizationSense.Minimize, // Treat lower objective values as preferable.
        10.0,
        13.0,
        3.0)]
    [InlineData(
        OptimizationSense.Maximize, // Treat higher objective values as preferable.
        10.0,
        7.0,
        3.0)]
    [InlineData(
        OptimizationSense.Minimize, // Treat lower objective values as preferable.
        10.0,
        7.0,
        0.0)]
    [InlineData(
        OptimizationSense.Maximize, // Treat higher objective values as preferable.
        10.0,
        13.0,
        0.0)]
    public void DegradationIsSenseAware(
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        double current,
        double candidate,
        double expected)
    { // Set up the input and exercise the contract under test.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            expected, // Supply the expected value from the fixture's contract.
            MetropolisAcceptancePolicy.ComputeDegradation( // Read the observed result to compare against the expectation.
                sense,
                current,
                candidate));
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    // Check temperature calibration by recovering the target probability at the same loss.
    public void TargetProbabilityTemperatureIsExactInverse()
    { // Set up the input and exercise the contract under test.
        double temperature =
            SimulatedAnnealingTemperature
                .FromWorseningAcceptanceProbability(
                    degradation: 5.0,
                    targetAcceptanceProbability: 0.8);

        double recovered =
            MetropolisAcceptancePolicy
                .AcceptanceProbability(
                    degradation: 5.0,
                    temperature);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.8, // Supply the expected value from the fixture's contract.
            recovered, // Read the observed result to compare against the expectation.
            precision: 12);
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for MetropolisAcceptancePolicyTests.