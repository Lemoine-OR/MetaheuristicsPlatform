using BenchmarkDotNet.Attributes; // Expose benchmark lifecycle and measurement metadata to the runner.
using MetaheuristicsPlatform.Algorithms.HyperHeuristics.ReinforcementLearningGreatDelugeHyperHeuristic; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.HyperHeuristics;
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Benchmarks; // Keep benchmark fixtures separate from the library's API.

[MemoryDiagnoser] // Record allocations alongside elapsed time to characterize the workload.
public class ReinforcementLearningGreatDelugeHyperHeuristicOptimizerBenchmarks
{ // Keep scenario setup and checks for ReinforcementLearningGreatDelugeHyperHeuristicOptimizerBenchmarks together.
    private readonly BenchmarkDomain _domain = new();

    [Benchmark] // Include this operation in the benchmark workload.
    public double Optimize() // Run the configured optimizer as the workload measured by the benchmark.
    {
        return new ReinforcementLearningGreatDelugeHyperHeuristicOptimizer()
            .Optimize( // Measure or verify the production search with the configured fixture.
                _domain,
                new ReinforcementLearningGreatDelugeHyperHeuristicParameters
                { // Supply the configuration values before the constructed object is used.
                    MaximumIterations = 40
                },
                new OptimizationOptions // Configure run-wide controls without changing the optimization method's parameters.
                { // Supply the configuration values before the constructed object is used.
                    Seed = 123456UL // Fix the random stream for repeatable execution of this fixture.
                })
            .BestObjective;
    }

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
            ((VectorSolution)solution).Value *= 0.5;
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
            VectorSolution vector = (VectorSolution)solution;

            vector.Value -=
                Math.Sign(vector.Value) *
                Math.Min(Math.Abs(vector.Value), 0.25);
        }
    } // End the fixture scope for NudgeHeuristic.

    private sealed class BenchmarkDomain :
        IHyperHeuristicDomain
    { // Keep scenario setup and checks for BenchmarkDomain together.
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
            new VectorSolution(8.0);

        public double Evaluate(
            IHyperHeuristicSolution solution)
        {
            VectorSolution vector = (VectorSolution)solution;
            return vector.Value * vector.Value;
        }

        public double[] Describe(
            IHyperHeuristicSolution solution)
        {
            VectorSolution vector = (VectorSolution)solution;
            return new[] { vector.Value, Math.Abs(vector.Value) };
        }
    } // End the fixture scope for BenchmarkDomain.
} // End the fixture scope for ReinforcementLearningGreatDelugeHyperHeuristicOptimizerBenchmarks.
