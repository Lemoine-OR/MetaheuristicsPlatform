using MetaheuristicsPlatform.Algorithms.DE; // Bring the algorithm family under evaluation into scope.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class DifferentialEvolutionParametersTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for DifferentialEvolutionParametersTests together.
    [Theory] // Run the scenario for each supplied input case.
    [InlineData(DeMutationStrategy.Rand1, 4)] // Supply one fixed input case to the parameterized test.
    [InlineData(DeMutationStrategy.Best1, 4)] // Supply one fixed input case to the parameterized test.
    [InlineData(DeMutationStrategy.CurrentToBest1, 4)] // Supply one fixed input case to the parameterized test.
    [InlineData(DeMutationStrategy.Rand2, 6)] // Supply one fixed input case to the parameterized test.
    public void MutationStrategy_HasExpectedMinimumPopulation( // Verify the scenario for mutation strategy has expected minimum population.
        DeMutationStrategy strategy, // Receive the strategy through the DeMutationStrategy contract.
        int expected) // Receive the expected through the int contract.
    { // Set up the input and exercise the contract under test.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            expected, // Supply the expected value from the fixture's contract.
            DifferentialEvolutionParameters // Read the observed result to compare against the expectation.
                .MinimumPopulationSizeFor( // Read or invoke the minimum population size for member on the value produced above.
                    strategy)); // Supply strategy as input 1 to MinimumPopulationSizeFor.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void Rand2RejectsPopulationBelowSix() // Verify the scenario for rand2 rejects population below six.
    { // Set up the input and exercise the contract under test.
        var parameters = // Collect the settings used to define this fixture's search behavior.
            new DifferentialEvolutionParameters // Construct the value used for the method-specific settings before invoking its consumers.
            { // Supply the configuration values before the constructed object is used.
                PopulationSize = 5, // Fix the initial population size for this scenario.
                MutationStrategy = // Set the constructed object's mutation strategy before using it.
                    DeMutationStrategy.Rand2 // Use this value for the mutation strategy update.
            }; // Keep the completed fixture settings together as one input.

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            parameters.Validate); // Use the configured validate for this operation.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for DifferentialEvolutionParametersTests.