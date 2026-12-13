using BenchmarkDotNet.Attributes; // Expose benchmark lifecycle and measurement metadata to the runner.
using MetaheuristicsPlatform.Evaluation; // Use shared objective evaluation and result-handling services.
using MetaheuristicsPlatform.Evaluation.Delegates;
using MetaheuristicsPlatform.Evaluation.Instrumentation;
using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.

namespace MetaheuristicsPlatform.Benchmarks; // Keep benchmark fixtures separate from the library's API.

[MemoryDiagnoser] // Record allocations alongside elapsed time to characterize the workload.
public class EvaluationPipelineOverheadBenchmarks // Keep the benchmark operation with the reusable inputs that define its workload.
{ // Keep scenario setup and checks for EvaluationPipelineOverheadBenchmarks together.
    private readonly EvaluationPipeline<int, Box> _plain;
    private readonly EvaluationPipeline<int, Box> _instrumented;

    public EvaluationPipelineOverheadBenchmarks()
    { // Establish the initial state of EvaluationPipelineOverheadBenchmarks.
        var characteristics =
            new EvaluationCharacteristics( // Construct the value used for characteristics before invoking its consumers.
                SupportsParallelEvaluation: false, // Set the supports parallel evaluation input explicitly for EvaluationCharacteristics.
                CostHint: EvaluationCostHint.Trivial, // Set the cost hint input explicitly for EvaluationCharacteristics.
                VariabilityHint: EvaluationVariabilityHint.Uniform); // Set the variability hint input explicitly for EvaluationCharacteristics.

        _plain =
            new EvaluationPipeline<int, Box>(
                new DelegateSolutionDecoder<int, Box>(
                    static (candidate, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        new Box(candidate)),
                new DelegateSolutionEvaluator<Box>(
                    static (solution, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        solution.Value * solution.Value),
                characteristics);

        _instrumented =
            new EvaluationPipeline<int, Box>(
                new DelegateSolutionDecoder<int, Box>(
                    static (candidate, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        new Box(candidate)),
                new DelegateSolutionEvaluator<Box>(
                    static (solution, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        solution.Value * solution.Value),
                characteristics,
                metricsSink: // Set the metrics sink input explicitly for EvaluationPipeline<int, Box>.
                    new EvaluationPipelineMetrics());
    } // Complete EvaluationPipelineOverheadBenchmarks construction after its initialization steps.

    [Benchmark(Baseline = true)] // Use this workload as the benchmark ratio reference.
    public double PlainPipeline()
    { // Enter the measured operation after fixture setup.
        int candidate = 17;

        return _plain
            .Evaluate(
                ref candidate) // Supply the candidate solution to the evaluation operation.
            .Fitness;
    } // Finish the measurement workload after returning its observable result.

    [Benchmark] // Include this operation in the benchmark workload.
    public double InstrumentedPipeline()
    { // Enter the measured operation after fixture setup.
        int candidate = 17;

        return _instrumented
            .Evaluate(
                ref candidate) // Supply the candidate solution to the evaluation operation.
            .Fitness;
    } // Finish the measurement workload after returning its observable result.

    private sealed class Box
    { // Keep scenario setup and checks for Box together.
        internal Box(int value)
        { // Establish the initial state of Box.
            Value = value;
        } // Complete Box construction after its initialization steps.

        internal int Value { get; }
    } // End the fixture scope for Box.
} // End the fixture scope for EvaluationPipelineOverheadBenchmarks.