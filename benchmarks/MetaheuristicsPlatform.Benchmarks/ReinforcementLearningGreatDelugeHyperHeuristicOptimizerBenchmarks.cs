using BenchmarkDotNet.Attributes; // Expose benchmark lifecycle and measurement metadata to the runner.
using MetaheuristicsPlatform.Algorithms.HyperHeuristics.ReinforcementLearningGreatDelugeHyperHeuristic; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.HyperHeuristics; // Use the shared domain, solution, and low-level operator contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Benchmarks; // Keep benchmark fixtures separate from the library's API.

[MemoryDiagnoser] // Record allocations alongside elapsed time to characterize the workload.
public class ReinforcementLearningGreatDelugeHyperHeuristicOptimizerBenchmarks // Group the optimizer workload with the deterministic domain and operator pool.
{ // Keep scenario setup and checks for ReinforcementLearningGreatDelugeHyperHeuristicOptimizerBenchmarks together.
    private readonly BenchmarkDomain _domain = new(); // Create the deterministic fixture once outside the timed benchmark iterations.

    [Benchmark] // Include this operation in the benchmark workload.
    public double Optimize() // Run the configured optimizer as the workload measured by the benchmark.
    { // Start the timed operation with the prepared domain.
        return new ReinforcementLearningGreatDelugeHyperHeuristicOptimizer() // Include construction of the selected optimizer in the benchmark operation.
            .Optimize( // Measure or verify the production search with the configured fixture.
                _domain, // Supply the objective, initial point, and pool of low-level operators.
                new ReinforcementLearningGreatDelugeHyperHeuristicParameters // Configure the method under test without changing the domain's objective or action pool.
                { // Supply the configuration values before the constructed object is used.
                    MaximumIterations = 40 // Keep the benchmark workload fixed at forty iterations.
                }, // Finish supplying the settings before the optimizer starts the run.
                new OptimizationOptions // Configure run-wide controls without changing the optimization method's parameters.
                { // Supply the configuration values before the constructed object is used.
                    Seed = 123456UL // Fix the random stream for repeatable execution of this fixture.
                }) // Finish supplying the settings before the optimizer starts the run.
            .BestObjective; // Return the best squared objective as the observable benchmark result.
    } // End the timed operation after extracting its best objective.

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
            ((VectorSolution)solution).Value *= 0.5; // Contract the coordinate toward zero while preserving its sign.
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
            VectorSolution vector = (VectorSolution)solution; // Access the scalar state through the representation produced by this domain.

            vector.Value -= // Move the coordinate toward zero using the bounded signed step below.
                Math.Sign(vector.Value) * // Choose the direction that reduces the absolute coordinate.
                Math.Min(Math.Abs(vector.Value), 0.25); // Cap the step at one quarter and avoid crossing the origin.
        } // Return control to the hyper-heuristic after updating the coordinate.
    } // End the fixture scope for NudgeHeuristic.

    private sealed class BenchmarkDomain : // Keep this small domain independent of the production optimizer implementation.
        IHyperHeuristicDomain // Supply the test objective, solution state, descriptors, and operator pool.
    { // Keep scenario setup and checks for BenchmarkDomain together.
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
            new VectorSolution(8.0); // Start each benchmark run at the same nonzero coordinate.

        public double Evaluate( // Measure distance from the origin using a squared scalar objective.
            IHyperHeuristicSolution solution) // Receive a solution created by this domain so its scalar state can be inspected.
        { // Evaluate the exact scalar state supplied by the caller.
            VectorSolution vector = (VectorSolution)solution; // Access the scalar state through the representation produced by this domain.
            return vector.Value * vector.Value; // Return the squared coordinate so either sign is penalized equally.
        } // Finish scoring the current coordinate.

        public double[] Describe( // Expose the signed coordinate and its magnitude to selection policies using features.
            IHyperHeuristicSolution solution) // Receive a solution created by this domain so its scalar state can be inspected.
        { // Compute features without modifying the solution.
            VectorSolution vector = (VectorSolution)solution; // Access the scalar state through the representation produced by this domain.
            return new[] { vector.Value, Math.Abs(vector.Value) }; // Return the direction-sensitive coordinate followed by its nonnegative magnitude.
        } // Finish describing the point for the policy consuming its features.
    } // End the fixture scope for BenchmarkDomain.
} // End the fixture scope for ReinforcementLearningGreatDelugeHyperHeuristicOptimizerBenchmarks.
