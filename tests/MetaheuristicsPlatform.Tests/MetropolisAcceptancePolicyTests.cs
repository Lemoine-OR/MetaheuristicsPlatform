using MetaheuristicsPlatform.Algorithms.SA; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class MetropolisAcceptancePolicyTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for MetropolisAcceptancePolicyTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    // Equal loss and temperature make the expected exponent exactly -1.
    public void AcceptanceProbabilityMatchesMetropolisEquation() // Verify the scenario for acceptance probability matches metropolis equation.
    { // Set up the input and exercise the contract under test.
        double probability = // Keep the probability local to the operation that uses it below.
            MetropolisAcceptancePolicy.AcceptanceProbability( // Compute probability from the inputs supplied in the following call.
                degradation: 2.0, // Set the degradation input explicitly for AcceptanceProbability.
                temperature: 2.0); // Set the temperature input explicitly for AcceptanceProbability.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            Math.Exp(-1.0), // Supply the expected value from the fixture's contract.
            probability, // Read the observed result to compare against the expectation.
            precision: 12); // Use this decimal precision when comparing the expected floating-point values.
    } // End the scenario after all assertions have been evaluated.

    // Mirrored comparisons verify sign reversal and zero loss for improving moves.
    [Theory] // Run the scenario for each supplied input case.
    [InlineData( // Supply one fixed input case to the parameterized test.
        OptimizationSense.Minimize, // Treat lower objective values as preferable.
        10.0, // Supply metadata arguments for the attribute applied to this declaration.
        13.0, // Supply metadata arguments for the attribute applied to this declaration.
        3.0)] // Provide a fixed case for the parameterized test.
    [InlineData( // Supply one fixed input case to the parameterized test.
        OptimizationSense.Maximize, // Treat higher objective values as preferable.
        10.0, // Supply metadata arguments for the attribute applied to this declaration.
        7.0, // Supply metadata arguments for the attribute applied to this declaration.
        3.0)] // Provide a fixed case for the parameterized test.
    [InlineData( // Supply one fixed input case to the parameterized test.
        OptimizationSense.Minimize, // Treat lower objective values as preferable.
        10.0, // Supply metadata arguments for the attribute applied to this declaration.
        7.0, // Supply metadata arguments for the attribute applied to this declaration.
        0.0)] // Provide a fixed case for the parameterized test.
    [InlineData( // Supply one fixed input case to the parameterized test.
        OptimizationSense.Maximize, // Treat higher objective values as preferable.
        10.0, // Supply metadata arguments for the attribute applied to this declaration.
        13.0, // Supply metadata arguments for the attribute applied to this declaration.
        0.0)] // Provide a fixed case for the parameterized test.
    public void DegradationIsSenseAware( // Verify the scenario for degradation is sense aware.
        OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
        double current, // Use the incumbent solution supplied by the caller.
        double candidate, // Use the candidate solution supplied by the caller.
        double expected) // Receive the expected through the double contract.
    { // Set up the input and exercise the contract under test.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            expected, // Supply the expected value from the fixture's contract.
            MetropolisAcceptancePolicy.ComputeDegradation( // Read the observed result to compare against the expectation.
                sense, // Pass the objective direction to ComputeDegradation.
                current, // Pass the incumbent solution to ComputeDegradation.
                candidate)); // Pass the candidate solution to ComputeDegradation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    // Check temperature calibration by recovering the target probability at the same loss.
    public void TargetProbabilityTemperatureIsExactInverse() // Verify the scenario for target probability temperature is exact inverse.
    { // Set up the input and exercise the contract under test.
        double temperature = // Compute the current temperature once for the operations that follow.
            SimulatedAnnealingTemperature // Compute the current temperature using the operation and inputs below.
                .FromWorseningAcceptanceProbability( // Read or invoke the from worsening acceptance probability member on the value produced above.
                    degradation: 5.0, // Set the degradation input explicitly for FromWorseningAcceptanceProbability.
                    targetAcceptanceProbability: 0.8); // Set the target acceptance probability input explicitly for FromWorseningAcceptanceProbability.

        double recovered = // Keep the recovered local to the operation that uses it below.
            MetropolisAcceptancePolicy // Use the result of AcceptanceProbability as the recovered for subsequent work.
                .AcceptanceProbability( // Read or invoke the acceptance probability member on the value produced above.
                    degradation: 5.0, // Set the degradation input explicitly for AcceptanceProbability.
                    temperature); // Pass the current temperature to AcceptanceProbability.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.8, // Supply the expected value from the fixture's contract.
            recovered, // Read the observed result to compare against the expectation.
            precision: 12); // Use this decimal precision when comparing the expected floating-point values.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for MetropolisAcceptancePolicyTests.