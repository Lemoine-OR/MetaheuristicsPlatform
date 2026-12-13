using MetaheuristicsPlatform.Algorithms.AntColony; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using Xunit; // Use xUnit's test discovery and assertion APIs.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class AntSystemTests
{ // Keep scenario setup and checks for AntSystemTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void DescriptorUsesStableCanonicalIdAndReference()
    { // Set up the input and exercise the contract under test.
        AntSystemOptimizer<int, int, int, ThreeCandidateEnumerator> optimizer =
            CreateOptimizer();

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "ant-system-dorigo-maniezzo-colorni-1996", // Supply the expected value from the fixture's contract.
            optimizer.Descriptor.Id); // Read the stable identifier advertised by the implementation.

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference =>
                reference.Doi == "10.1109/3477.484436");
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DefaultParametersAreValid()
    { // Set up the input and exercise the contract under test.
        new AntSystemParameters().Validate();
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void InvalidParametersAreRejected()
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => new AntSystemParameters { AntCount = 0 }.Validate());

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => new AntSystemParameters { MaximumIterations = 0 }.Validate());

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => new AntSystemParameters { Alpha = -1.0 }.Validate());

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => new AntSystemParameters { Beta = -1.0 }.Validate());

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => new AntSystemParameters { EvaporationRate = 0.0 }.Validate());

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => new AntSystemParameters { EvaporationRate = 1.0 }.Validate());

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => new AntSystemParameters { InitialPheromone = 0.0 }.Validate());

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => new AntSystemParameters { MaximumConstructionSteps = 0 }.Validate());
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void FullIterationsUseExactlyOneObjectiveEvaluationPerAnt()
    { // Set up the input and exercise the contract under test.
        AntSystemOptimizer<int, int, int, ThreeCandidateEnumerator> optimizer =
            CreateOptimizer();

        OptimizationResult<int> result =
            optimizer.Optimize(
                new TargetProblem(),
                new AntSystemParameters
                { // Supply the configuration values before the constructed object is used.
                    AntCount = 4,
                    MaximumIterations = 3,
                    Alpha = 1.0,
                    Beta = 1.0
                },
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                new OptimizationOptions { Seed = 42UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(12, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
        Assert.Equal(3, result.Statistics.Iterations); // Check how many iterations the run actually completed.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "MaximumAntSystemIterations", // Supply the expected value from the fixture's contract.
            result.StopDecision.Criterion); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void GlobalEvaluationBudgetStopsInsideColonyWithoutOvershoot()
    { // Set up the input and exercise the contract under test.
        AntSystemOptimizer<int, int, int, ThreeCandidateEnumerator> optimizer =
            CreateOptimizer();

        OptimizationResult<int> result =
            optimizer.Optimize(
                new TargetProblem(),
                new AntSystemParameters
                { // Supply the configuration values before the constructed object is used.
                    AntCount = 10,
                    MaximumIterations = 10
                },
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxEvaluationsStoppingCriterion(5),
                new OptimizationOptions { Seed = 7UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(5, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
        Assert.Equal("MaxEvaluations", result.StopDecision.Criterion);
        Assert.Equal(0, result.Statistics.Iterations); // Check how many iterations the run actually completed.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SameSeedProducesSameResult() // Exercise reproducibility when both runs use the same seed.
    { // Set up the input and exercise the contract under test.
        AntSystemOptimizer<int, int, int, ThreeCandidateEnumerator> first =
            CreateOptimizer();

        AntSystemOptimizer<int, int, int, ThreeCandidateEnumerator> second =
            CreateOptimizer();

        AntSystemParameters parameters =
            new()
            { // Supply the configuration values before the constructed object is used.
                AntCount = 8,
                MaximumIterations = 5,
                Alpha = 1.0,
                Beta = 2.0
            };

        OptimizationResult<int> a =
            first.Optimize(
                new TargetProblem(),
                parameters, // Apply the method-specific configuration selected by the caller.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                new OptimizationOptions { Seed = 123456UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        OptimizationResult<int> b =
            second.Optimize(
                new TargetProblem(),
                parameters, // Apply the method-specific configuration selected by the caller.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                new OptimizationOptions { Seed = 123456UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(a.BestSolution, b.BestSolution);
        Assert.Equal(a.BestFitness, b.BestFitness);
        Assert.Equal(a.Statistics.Evaluations, b.Statistics.Evaluations);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void PositiveInverseDepositRejectsUnsupportedObjectiveScales()
    { // Set up the input and exercise the contract under test.
        var policy =
            new PositiveInverseObjectiveAntSystemDepositPolicy<int>();

        Assert.Throws<InvalidOperationException>(
            () => policy.GetDeposit(
                1,
                1.0,
                0,
                1,
                new MaximizeProblem()));

        Assert.Throws<InvalidOperationException>(
            () => policy.GetDeposit(
                1,
                0.0,
                0,
                1,
                new TargetProblem()));
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void IncompleteConstructionWithoutCandidatesIsRejected()
    { // Set up the input and exercise the contract under test.
        var optimizer =
            new AntSystemOptimizer<int, int, int, EmptyCandidateEnumerator>(
                new EmptyModel(),
                new ConstantAntSystemDepositPolicy<int>());

        Assert.Throws<InvalidOperationException>(
            () => optimizer.Optimize(
                new TargetProblem(),
                new AntSystemParameters
                { // Supply the configuration values before the constructed object is used.
                    AntCount = 1,
                    MaximumIterations = 1
                },
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                new OptimizationOptions { Seed = 1UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: TestContext.Current.CancellationToken));
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void NonPositiveHeuristicIsRejectedWhenBetaIsPositive()
    { // Set up the input and exercise the contract under test.
        var optimizer =
            new AntSystemOptimizer<int, int, int, ThreeCandidateEnumerator>(
                new ZeroHeuristicModel(),
                new ConstantAntSystemDepositPolicy<int>());

        Assert.Throws<InvalidOperationException>(
            () => optimizer.Optimize(
                new TargetProblem(),
                new AntSystemParameters
                { // Supply the configuration values before the constructed object is used.
                    AntCount = 1,
                    MaximumIterations = 1,
                    Beta = 1.0
                },
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new NeverStoppingCriterion(), // Let the scenario's own budget determine when the search ends.
                new OptimizationOptions { Seed = 2UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: TestContext.Current.CancellationToken));
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void StableIdSupportsTypedFactoryRegistration()
    { // Set up the input and exercise the contract under test.
        AntSystemOptimizer<int, int, int, ThreeCandidateEnumerator> configured =
            CreateOptimizer();

        MetaheuristicFactory.Register(
            MetaheuristicAlgorithmIds.AntSystem,
            () => configured,
            replace: true);

        AntSystemOptimizer<int, int, int, ThreeCandidateEnumerator> created =
            MetaheuristicFactory.Create< // Resolve the registered optimizer through the production catalog to verify its wiring.
                AntSystemOptimizer<int, int, int, ThreeCandidateEnumerator>>(
                MetaheuristicAlgorithmIds.AntSystem);

        Assert.Same(configured, created);
    } // End the scenario after all assertions have been evaluated.

    private static AntSystemOptimizer<int, int, int, ThreeCandidateEnumerator>
        CreateOptimizer() =>
        new(
            new SumToTargetConstructionModel(),
            new ConstantAntSystemDepositPolicy<int>(1.0));

    private sealed class TargetProblem : IOptimizationProblem<int>
    { // Keep scenario setup and checks for TargetProblem together.
        public OptimizationSense Sense => OptimizationSense.Minimize; // Define the fixture objective so smaller values are preferred.

        public double Evaluate(int solution) =>
            Math.Abs(10 - solution) + 1.0;
    } // End the fixture scope for TargetProblem.

    private sealed class MaximizeProblem : IOptimizationProblem<int>
    { // Keep scenario setup and checks for MaximizeProblem together.
        public OptimizationSense Sense => OptimizationSense.Maximize; // Define the fixture objective so larger values are preferred.

        public double Evaluate(int solution) => solution;
    } // End the fixture scope for MaximizeProblem.

    private struct ThreeCandidateEnumerator :
        IAntColonyCandidateEnumerator<int>
    { // Keep scenario setup and checks for ThreeCandidateEnumerator together.
        private int _index;

        public bool MoveNext(out int component)
        {
            _index++;

            if (_index <= 3)
            {
                component = _index;
                return true;
            }

            component = default;
            return false;
        }
    } // End the fixture scope for ThreeCandidateEnumerator.

    private readonly struct EmptyCandidateEnumerator :
        IAntColonyCandidateEnumerator<int>
    { // Keep scenario setup and checks for EmptyCandidateEnumerator together.
        public bool MoveNext(out int component)
        {
            component = default;
            return false;
        }
    } // End the fixture scope for EmptyCandidateEnumerator.

    private sealed class SumToTargetConstructionModel :
        IAntColonyConstructionModel<int, int, int, ThreeCandidateEnumerator>
    { // Keep scenario setup and checks for SumToTargetConstructionModel together.
        public int CreateInitialSolution(
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) => 0; // Use the supplied random stream so this operation participates in the caller's stochastic sequence.

        public bool IsComplete(
            in int solution,
            IOptimizationProblem<int> problem) =>
            solution >= 10;

        public ThreeCandidateEnumerator GetCandidateEnumerator(
            in int solution,
            IOptimizationProblem<int> problem) =>
            new();

        public int GetPheromoneKey(
            in int solution,
            in int component,
            IOptimizationProblem<int> problem) =>
            (solution * 10) + component;

        public double EvaluateHeuristic(
            in int solution,
            in int component,
            IOptimizationProblem<int> problem) =>
            1.0 / (1.0 + Math.Abs(10 - (solution + component)));

        public void ApplyComponent(
            ref int solution,
            in int component,
            IOptimizationProblem<int> problem) =>
            solution += component;
    } // End the fixture scope for SumToTargetConstructionModel.

    private sealed class ZeroHeuristicModel :
        IAntColonyConstructionModel<int, int, int, ThreeCandidateEnumerator>
    { // Keep scenario setup and checks for ZeroHeuristicModel together.
        public int CreateInitialSolution(
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) => 0; // Use the supplied random stream so this operation participates in the caller's stochastic sequence.

        public bool IsComplete(
            in int solution,
            IOptimizationProblem<int> problem) =>
            solution > 0;

        public ThreeCandidateEnumerator GetCandidateEnumerator(
            in int solution,
            IOptimizationProblem<int> problem) =>
            new();

        public int GetPheromoneKey(
            in int solution,
            in int component,
            IOptimizationProblem<int> problem) =>
            component;

        public double EvaluateHeuristic(
            in int solution,
            in int component,
            IOptimizationProblem<int> problem) =>
            0.0;

        public void ApplyComponent(
            ref int solution,
            in int component,
            IOptimizationProblem<int> problem) =>
            solution = component;
    } // End the fixture scope for ZeroHeuristicModel.

    private sealed class EmptyModel :
        IAntColonyConstructionModel<int, int, int, EmptyCandidateEnumerator>
    { // Keep scenario setup and checks for EmptyModel together.
        public int CreateInitialSolution(
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) => 0; // Use the supplied random stream so this operation participates in the caller's stochastic sequence.

        public bool IsComplete(
            in int solution,
            IOptimizationProblem<int> problem) =>
            false;

        public EmptyCandidateEnumerator GetCandidateEnumerator(
            in int solution,
            IOptimizationProblem<int> problem) =>
            new();

        public int GetPheromoneKey(
            in int solution,
            in int component,
            IOptimizationProblem<int> problem) =>
            component;

        public double EvaluateHeuristic(
            in int solution,
            in int component,
            IOptimizationProblem<int> problem) =>
            1.0;

        public void ApplyComponent(
            ref int solution,
            in int component,
            IOptimizationProblem<int> problem)
        {
        }
    } // End the fixture scope for EmptyModel.

    private sealed class NeverStoppingCriterion : IStoppingCriterion
    { // Keep scenario setup and checks for NeverStoppingCriterion together.
        public string Name => "Never"; // Identify the fixture policy that never asks the run to stop.

        public StoppingDecision Evaluate(
            in OptimizationState state, // Read the current run snapshot without modifying it.
            OptimizationSense sense) => // Interpret objective comparisons using the caller's direction.
            StoppingDecision.Continue(Name); // Leave the run's termination decision to the other applicable limits.
    } // End the fixture scope for NeverStoppingCriterion.
} // End the fixture scope for AntSystemTests.
