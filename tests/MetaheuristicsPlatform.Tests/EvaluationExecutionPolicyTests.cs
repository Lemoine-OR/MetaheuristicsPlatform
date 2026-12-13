using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class EvaluationExecutionPolicyTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for EvaluationExecutionPolicyTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void UnsupportedParallelEvaluation_IsAlwaysSequential() // Verify the scenario for unsupported parallel evaluation is always sequential.
    { // Set up the input and exercise the contract under test.
        var characteristics = // Keep the characteristics local to the operation that uses it below.
            new EvaluationCharacteristics( // Construct the value used for characteristics before invoking its consumers.
                SupportsParallelEvaluation: false, // Set the supports parallel evaluation input explicitly for EvaluationCharacteristics.
                EvaluationCostHint.Heavy, // Read the heavy value for EvaluationCharacteristics.
                EvaluationVariabilityHint.High); // Read the high value for EvaluationCharacteristics.

        Assert.False( // Require the scenario's rejection or negative predicate to hold.
            EvaluationExecutionPolicy.ShouldAutoParallelize( // Use the value computed by ShouldAutoParallelize as an input to False.
                256, // Use this fixed numeric input at argument 1 of ShouldAutoParallelize.
                128, // Use this fixed numeric input at argument 2 of ShouldAutoParallelize.
                characteristics, // Supply characteristics as input 3 to ShouldAutoParallelize.
                16)); // Use this fixed numeric input at argument 4 of ShouldAutoParallelize.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void MediumEvaluation_ParallelizesEarlierThanCheapEvaluation() // Verify the scenario for medium evaluation parallelizes earlier than cheap evaluation.
    { // Set up the input and exercise the contract under test.
        var cheap = // Keep the cheap local to the operation that uses it below.
            new EvaluationCharacteristics( // Construct the value used for cheap before invoking its consumers.
                true, // Supply this fixed value at argument 1 of EvaluationCharacteristics.
                EvaluationCostHint.Trivial, // Read the trivial value for EvaluationCharacteristics.
                EvaluationVariabilityHint.Uniform); // Read the uniform value for EvaluationCharacteristics.

        var medium = // Keep the medium local to the operation that uses it below.
            new EvaluationCharacteristics( // Construct the value used for medium before invoking its consumers.
                true, // Supply this fixed value at argument 1 of EvaluationCharacteristics.
                EvaluationCostHint.Medium, // Read the medium value for EvaluationCharacteristics.
                EvaluationVariabilityHint.Uniform); // Read the uniform value for EvaluationCharacteristics.

        Assert.False( // Require the scenario's rejection or negative predicate to hold.
            EvaluationExecutionPolicy.ShouldAutoParallelize( // Use the value computed by ShouldAutoParallelize as an input to False.
                64, // Use this fixed numeric input at argument 1 of ShouldAutoParallelize.
                32, // Use this fixed numeric input at argument 2 of ShouldAutoParallelize.
                cheap, // Supply cheap as input 3 to ShouldAutoParallelize.
                16)); // Use this fixed numeric input at argument 4 of ShouldAutoParallelize.

        Assert.True( // Require the predicate below to hold for the resulting state.
            EvaluationExecutionPolicy.ShouldAutoParallelize( // Use the value computed by ShouldAutoParallelize as an input to True.
                64, // Use this fixed numeric input at argument 1 of ShouldAutoParallelize.
                32, // Use this fixed numeric input at argument 2 of ShouldAutoParallelize.
                medium, // Supply medium as input 3 to ShouldAutoParallelize.
                16)); // Use this fixed numeric input at argument 4 of ShouldAutoParallelize.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void HeavyEvaluation_CanParallelizeSmallCandidateSets() // Verify the scenario for heavy evaluation can parallelize small candidate sets.
    { // Set up the input and exercise the contract under test.
        var heavy = // Keep the heavy local to the operation that uses it below.
            new EvaluationCharacteristics( // Construct the value used for heavy before invoking its consumers.
                true, // Supply this fixed value at argument 1 of EvaluationCharacteristics.
                EvaluationCostHint.Heavy, // Read the heavy value for EvaluationCharacteristics.
                EvaluationVariabilityHint.High); // Read the high value for EvaluationCharacteristics.

        Assert.True( // Require the predicate below to hold for the resulting state.
            EvaluationExecutionPolicy.ShouldAutoParallelize( // Use the value computed by ShouldAutoParallelize as an input to True.
                4, // Use this fixed numeric input at argument 1 of ShouldAutoParallelize.
                1, // Use this fixed numeric input at argument 2 of ShouldAutoParallelize.
                heavy, // Supply heavy as input 3 to ShouldAutoParallelize.
                16)); // Use this fixed numeric input at argument 4 of ShouldAutoParallelize.
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for EvaluationExecutionPolicyTests.