using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class EvaluationExecutionPolicyTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for EvaluationExecutionPolicyTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void UnsupportedParallelEvaluation_IsAlwaysSequential()
    { // Set up the input and exercise the contract under test.
        var characteristics =
            new EvaluationCharacteristics(
                SupportsParallelEvaluation: false,
                EvaluationCostHint.Heavy,
                EvaluationVariabilityHint.High);

        Assert.False( // Require the scenario's rejection or negative predicate to hold.
            EvaluationExecutionPolicy.ShouldAutoParallelize(
                256,
                128,
                characteristics,
                16));
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void MediumEvaluation_ParallelizesEarlierThanCheapEvaluation()
    { // Set up the input and exercise the contract under test.
        var cheap =
            new EvaluationCharacteristics(
                true,
                EvaluationCostHint.Trivial,
                EvaluationVariabilityHint.Uniform);

        var medium =
            new EvaluationCharacteristics(
                true,
                EvaluationCostHint.Medium,
                EvaluationVariabilityHint.Uniform);

        Assert.False( // Require the scenario's rejection or negative predicate to hold.
            EvaluationExecutionPolicy.ShouldAutoParallelize(
                64,
                32,
                cheap,
                16));

        Assert.True( // Require the predicate below to hold for the resulting state.
            EvaluationExecutionPolicy.ShouldAutoParallelize(
                64,
                32,
                medium,
                16));
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void HeavyEvaluation_CanParallelizeSmallCandidateSets()
    { // Set up the input and exercise the contract under test.
        var heavy =
            new EvaluationCharacteristics(
                true,
                EvaluationCostHint.Heavy,
                EvaluationVariabilityHint.High);

        Assert.True( // Require the predicate below to hold for the resulting state.
            EvaluationExecutionPolicy.ShouldAutoParallelize(
                4,
                1,
                heavy,
                16));
    } // End the scenario after all assertions have been evaluated.
} // End the fixture scope for EvaluationExecutionPolicyTests.