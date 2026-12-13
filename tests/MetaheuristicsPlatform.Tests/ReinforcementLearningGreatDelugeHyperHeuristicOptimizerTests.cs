using MetaheuristicsPlatform.Algorithms.HyperHeuristics.ReinforcementLearningGreatDelugeHyperHeuristic; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.HyperHeuristics; // Use the shared domain, solution, and low-level operator contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class ReinforcementLearningGreatDelugeHyperHeuristicOptimizerTests // Group the optimizer workload with the deterministic domain and operator pool.
{ // Keep scenario setup and checks for ReinforcementLearningGreatDelugeHyperHeuristicOptimizerTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void Optimize_UsesDomainHeuristicPool_AndFactoryCreatesCanonicalType() // Verify that search selects from the supplied operator pool and resolves through the catalog.
    { // Set up the input and exercise the contract under test.
        TestDomain domain = new(); // Create an independent one-dimensional search problem for this test.

        HyperHeuristicOptimizationResult result = // Retain the returned objective, evaluations, and heuristic trace for inspection.
            new ReinforcementLearningGreatDelugeHyperHeuristicOptimizer().Optimize( // Run the concrete implementation with the scenario configured below.
                domain, // Supply the objective, initial point, and pool of low-level operators.
                new ReinforcementLearningGreatDelugeHyperHeuristicParameters // Configure the method under test without changing the domain's objective or action pool.
                { // Supply the configuration values before the constructed object is used.
                    MaximumIterations = 24 // Bound the test trajectory to twenty-four iterations.
                }, // Finish supplying the settings before the optimizer starts the run.
                new OptimizationOptions // Configure run-wide controls without changing the optimization method's parameters.
                { // Supply the configuration values before the constructed object is used.
                    Seed = 44556677UL // Fix the random stream for repeatable execution of this fixture.
                }, // Finish supplying the settings before the optimizer starts the run.
                cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.True(result.Evaluations > 0); // Check that the run performed objective evaluations.
        Assert.True(double.IsFinite(result.BestObjective)); // Require a finite best objective from the heuristic sequence.
        Assert.NotEmpty(result.HeuristicTrace); // Verify that low-level heuristic selections were recorded.
        Assert.True(result.BestObjective <= 16.0); // Check that the best result does not exceed the initial point's squared objective.

        Assert.IsType<ReinforcementLearningGreatDelugeHyperHeuristicOptimizer>( // Verify that the returned instance has the expected concrete implementation type.
            MetaheuristicFactory.Create<ReinforcementLearningGreatDelugeHyperHeuristicOptimizer>( // Resolve the registered optimizer through the production catalog to verify its wiring.
                MetaheuristicAlgorithmIds.ReinforcementLearningGreatDelugeHyperHeuristic)); // Resolve the variant using its stable catalog identifier.
    } // End the scenario after all assertions have been evaluated.

    private sealed class VectorSolution : // Keep the scalar representation local to the fixture.
        IHyperHeuristicSolution // Expose a copyable solution through the generic search contract.
    { // Keep scenario setup and checks for VectorSolution together.
        public VectorSolution(double value) { Value = value; } // Wrap the scalar coordinate as mutable search state.
        public double Value { get; set; } // Allow the low-level operators to modify the scalar coordinate in place.
        public IHyperHeuristicSolution Clone() => new VectorSolution(Value); // Copy the scalar state so search snapshots do not share a mutable instance.
    } // End the fixture scope for VectorSolution.

    private sealed class ScaleHeuristic : // Model an action that halves the distance to the origin at each application.
        ILowLevelHeuristic // Participate in the domain's pool through the shared low-level action contract.
    { // Keep scenario setup and checks for ScaleHeuristic together.
        public string Id => "scale-half"; // Use a stable trace key for the operator that halves the coordinate.

        public void Apply( // Implement this low-level action as an in-place update of the fixture solution.
            IHyperHeuristicSolution solution, // Receive the mutable solution whose coordinate this action will change.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Keep the mutation scoped to this single action.
            VectorSolution vector = // Validate the domain's scalar solution before accessing its coordinate.
                Assert.IsType<VectorSolution>(solution); // Require that the decoded representation preserves the fixture's vector type.

            vector.Value *= 0.5; // Contract the coordinate toward zero while preserving its sign.
        } // Return control to the hyper-heuristic after updating the coordinate.
    } // End the fixture scope for ScaleHeuristic.

    private sealed class NudgeHeuristic : // Model an action that moves toward zero by a bounded additive amount.
        ILowLevelHeuristic // Participate in the domain's pool through the shared low-level action contract.
    { // Keep scenario setup and checks for NudgeHeuristic together.
        public string Id => "nudge-zero"; // Use a stable trace key for the bounded step toward the origin.

        public void Apply( // Implement this low-level action as an in-place update of the fixture solution.
            IHyperHeuristicSolution solution, // Receive the mutable solution whose coordinate this action will change.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Keep the mutation scoped to this single action.
            VectorSolution vector = // Validate the domain's scalar solution before accessing its coordinate.
                Assert.IsType<VectorSolution>(solution); // Require that the decoded representation preserves the fixture's vector type.

            vector.Value -= // Move the coordinate toward zero using the bounded signed step below.
                Math.Sign(vector.Value) * // Choose the direction that reduces the absolute coordinate.
                Math.Min(Math.Abs(vector.Value), 0.25); // Cap the step at one quarter and avoid crossing the origin.
        } // Return control to the hyper-heuristic after updating the coordinate.
    } // End the fixture scope for NudgeHeuristic.

    private sealed class TestDomain : // Keep this small domain independent of the production optimizer implementation.
        IHyperHeuristicDomain // Supply the test objective, solution state, descriptors, and operator pool.
    { // Keep scenario setup and checks for TestDomain together.
        private readonly ILowLevelHeuristic[] _heuristics = // Keep the two fixture actions available for operator selection.
            new ILowLevelHeuristic[] // Construct the fixed action pool in a deterministic order.
            { // List the values in the order expected by the receiving operation.
                new ScaleHeuristic(), // Include a multiplicative contraction toward the origin.
                new NudgeHeuristic() // Include an additive bounded step toward the origin.
            }; // Finish defining the fixed operator pool in selection order.

        public OptimizationSense Sense => OptimizationSense.Minimize; // Define the fixture objective so smaller values are preferred.
        public IReadOnlyList<ILowLevelHeuristic> Heuristics => _heuristics; // Present the shared fixed pool to the hyper-heuristic for selection.

        public IHyperHeuristicSolution CreateInitial( // Create the deterministic starting state for this domain.
            IRandomSource random) => // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            new VectorSolution(4.0); // Start the test at a coordinate whose squared objective is sixteen.

        public double Evaluate( // Measure distance from the origin using a squared scalar objective.
            IHyperHeuristicSolution solution) // Receive a solution created by this domain so its scalar state can be inspected.
        { // Evaluate the exact scalar state supplied by the caller.
            VectorSolution vector = // Validate the domain's scalar solution before accessing its coordinate.
                Assert.IsType<VectorSolution>(solution); // Require that the decoded representation preserves the fixture's vector type.

            return vector.Value * vector.Value; // Return the squared coordinate so either sign is penalized equally.
        } // Finish scoring the current coordinate.

        public double[] Describe( // Expose the signed coordinate and its magnitude to selection policies using features.
            IHyperHeuristicSolution solution) // Receive a solution created by this domain so its scalar state can be inspected.
        { // Compute features without modifying the solution.
            VectorSolution vector = // Validate the domain's scalar solution before accessing its coordinate.
                Assert.IsType<VectorSolution>(solution); // Require that the decoded representation preserves the fixture's vector type.

            return new[] { vector.Value, Math.Abs(vector.Value) }; // Return the direction-sensitive coordinate followed by its nonnegative magnitude.
        } // Finish describing the point for the policy consuming its features.
    } // End the fixture scope for TestDomain.
} // End the fixture scope for ReinforcementLearningGreatDelugeHyperHeuristicOptimizerTests.
