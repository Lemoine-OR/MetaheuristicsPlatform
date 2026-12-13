using MetaheuristicsPlatform.Algorithms.HyperHeuristics.ReinforcementLearningGreatDelugeHyperHeuristic; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.HyperHeuristics;
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class ReinforcementLearningGreatDelugeHyperHeuristicOptimizerTests
{ // Keep scenario setup and checks for ReinforcementLearningGreatDelugeHyperHeuristicOptimizerTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void Optimize_UsesDomainHeuristicPool_AndFactoryCreatesCanonicalType()
    { // Set up the input and exercise the contract under test.
        TestDomain domain = new();

        HyperHeuristicOptimizationResult result =
            new ReinforcementLearningGreatDelugeHyperHeuristicOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                domain,
                new ReinforcementLearningGreatDelugeHyperHeuristicParameters
                { // Supply the configuration values before the constructed object is used.
                    MaximumIterations = 24
                },
                new OptimizationOptions // Configure run-wide controls without changing the optimization method's parameters.
                { // Supply the configuration values before the constructed object is used.
                    Seed = 44556677UL // Fix the random stream for repeatable execution of this fixture.
                },
                cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.True(result.Evaluations > 0); // Check that the run performed objective evaluations.
        Assert.True(double.IsFinite(result.BestObjective));
        Assert.NotEmpty(result.HeuristicTrace);
        Assert.True(result.BestObjective <= 16.0);

        Assert.IsType<ReinforcementLearningGreatDelugeHyperHeuristicOptimizer>( // Verify that the returned instance has the expected concrete implementation type.
            MetaheuristicFactory.Create<ReinforcementLearningGreatDelugeHyperHeuristicOptimizer>( // Resolve the registered optimizer through the production catalog to verify its wiring.
                MetaheuristicAlgorithmIds.ReinforcementLearningGreatDelugeHyperHeuristic));
    } // End the scenario after all assertions have been evaluated.

    private sealed class VectorSolution :
        IHyperHeuristicSolution
    { // Keep scenario setup and checks for VectorSolution together.
        public VectorSolution(double value) { Value = value; }
        public double Value { get; set; }
        public IHyperHeuristicSolution Clone() => new VectorSolution(Value);
    } // End the fixture scope for VectorSolution.

    private sealed class ScaleHeuristic :
        ILowLevelHeuristic
    { // Keep scenario setup and checks for ScaleHeuristic together.
        public string Id => "scale-half";

        public void Apply(
            IHyperHeuristicSolution solution,
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        {
            VectorSolution vector =
                Assert.IsType<VectorSolution>(solution); // Require that the decoded representation preserves the fixture's vector type.

            vector.Value *= 0.5;
        }
    } // End the fixture scope for ScaleHeuristic.

    private sealed class NudgeHeuristic :
        ILowLevelHeuristic
    { // Keep scenario setup and checks for NudgeHeuristic together.
        public string Id => "nudge-zero";

        public void Apply(
            IHyperHeuristicSolution solution,
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        {
            VectorSolution vector =
                Assert.IsType<VectorSolution>(solution); // Require that the decoded representation preserves the fixture's vector type.

            vector.Value -=
                Math.Sign(vector.Value) *
                Math.Min(Math.Abs(vector.Value), 0.25);
        }
    } // End the fixture scope for NudgeHeuristic.

    private sealed class TestDomain :
        IHyperHeuristicDomain
    { // Keep scenario setup and checks for TestDomain together.
        private readonly ILowLevelHeuristic[] _heuristics =
            new ILowLevelHeuristic[]
            { // List the values in the order expected by the receiving operation.
                new ScaleHeuristic(),
                new NudgeHeuristic()
            };

        public OptimizationSense Sense => OptimizationSense.Minimize; // Define the fixture objective so smaller values are preferred.
        public IReadOnlyList<ILowLevelHeuristic> Heuristics => _heuristics;

        public IHyperHeuristicSolution CreateInitial(
            IRandomSource random) => // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            new VectorSolution(4.0);

        public double Evaluate(
            IHyperHeuristicSolution solution)
        {
            VectorSolution vector =
                Assert.IsType<VectorSolution>(solution); // Require that the decoded representation preserves the fixture's vector type.

            return vector.Value * vector.Value;
        }

        public double[] Describe(
            IHyperHeuristicSolution solution)
        {
            VectorSolution vector =
                Assert.IsType<VectorSolution>(solution); // Require that the decoded representation preserves the fixture's vector type.

            return new[] { vector.Value, Math.Abs(vector.Value) };
        }
    } // End the fixture scope for TestDomain.
} // End the fixture scope for ReinforcementLearningGreatDelugeHyperHeuristicOptimizerTests.
