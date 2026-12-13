using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class OptimizationContextExternalEvaluationTests
{ // Keep scenario setup and checks for OptimizationContextExternalEvaluationTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void NonImprovingExternalEvaluation_DoesNotNeedCandidate()
    { // Set up the input and exercise the contract under test.
        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            CreateContext();

        context.Start();

        context.RegisterExternalEvaluation(
            new[] { 1.0 },
            1.0);

        context.RegisterExternalEvaluation(
            2.0);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            2, // Supply the expected value from the fixture's contract.
            context.State.Evaluations); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            1.0, // Supply the expected value from the fixture's contract.
            context.State.BestFitness); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ImprovingExternalEvaluation_WithoutCandidateIsRejected()
    { // Set up the input and exercise the contract under test.
        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            CreateContext();

        context.Start();

        Assert.Throws<InvalidOperationException>(
            () =>
                context.RegisterExternalEvaluation(
                    1.0));
    } // End the scenario after all assertions have been evaluated.

    private static OptimizationContext<double[]>
        CreateContext()
    { // Assemble the fixture supplied by CreateContext.
        var descriptor =
            new MetaheuristicDescriptor
            { // Supply the configuration values before the constructed object is used.
                Id = "test",
                Name = "Test",
                SolutionModel =
                    MetaheuristicSolutionModel.Population
            };

        return new OptimizationContext<double[]>(
            descriptor,
            new ArrayProblem(),
            new ArraySolutionCloner<double>(), // Give the run independent snapshots of mutable arrays.
            new MaxIterationsStoppingCriterion(1));
    } // Keep fixture construction outside the assertions so the test can focus on the outcome.

    private sealed class ArrayProblem :
        IOptimizationProblem<double[]>
    { // Keep scenario setup and checks for ArrayProblem together.
        public OptimizationSense Sense =>
            OptimizationSense.Minimize;

        public double Evaluate(double[] solution) =>
            solution[0];
    } // End the fixture scope for ArrayProblem.
} // End the fixture scope for OptimizationContextExternalEvaluationTests.