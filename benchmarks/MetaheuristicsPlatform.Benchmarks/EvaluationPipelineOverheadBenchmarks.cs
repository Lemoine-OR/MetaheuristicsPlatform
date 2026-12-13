using BenchmarkDotNet.Attributes; // Expose benchmark lifecycle and measurement metadata to the runner.
using MetaheuristicsPlatform.Evaluation; // Use shared objective evaluation and result-handling services.
using MetaheuristicsPlatform.Evaluation.Delegates; // Bring the MetaheuristicsPlatform.Evaluation.Delegates contracts into scope for this file.
using MetaheuristicsPlatform.Evaluation.Instrumentation; // Bring the MetaheuristicsPlatform.Evaluation.Instrumentation contracts into scope for this file.
using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.

namespace MetaheuristicsPlatform.Benchmarks; // Keep benchmark fixtures separate from the library's API.

[MemoryDiagnoser] // Record allocations alongside elapsed time to characterize the workload.
public class EvaluationPipelineOverheadBenchmarks // Keep the benchmark operation with the reusable inputs that define its workload.
{ // Keep scenario setup and checks for EvaluationPipelineOverheadBenchmarks together.
    private readonly EvaluationPipeline<int, Box> _plain; // Retain the fixture's plain for use across its operations.
    private readonly EvaluationPipeline<int, Box> _instrumented; // Retain the fixture's instrumented for use across its operations.

    public EvaluationPipelineOverheadBenchmarks() // Initialize a EvaluationPipelineOverheadBenchmarks with the state supplied by its caller.
    { // Establish the initial state of EvaluationPipelineOverheadBenchmarks.
        var characteristics = // Keep the characteristics local to the operation that uses it below.
            new EvaluationCharacteristics( // Construct the value used for characteristics before invoking its consumers.
                SupportsParallelEvaluation: false, // Set the supports parallel evaluation input explicitly for EvaluationCharacteristics.
                CostHint: EvaluationCostHint.Trivial, // Set the cost hint input explicitly for EvaluationCharacteristics.
                VariabilityHint: EvaluationVariabilityHint.Uniform); // Set the variability hint input explicitly for EvaluationCharacteristics.

        _plain = // Set the plain for later work on this path.
            new EvaluationPipeline<int, Box>( // Use this value for the plain update.
                new DelegateSolutionDecoder<int, Box>( // Construct the value consumed as input 1 to EvaluationPipeline<int, Box>.
                    static (candidate, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        new Box(candidate)), // Supply the EvaluationPipeline<int, Box> instance constructed for this argument.
                new DelegateSolutionEvaluator<Box>( // Construct the value consumed as input 2 to EvaluationPipeline<int, Box>.
                    static (solution, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        solution.Value * solution.Value), // Supply the EvaluationPipeline<int, Box> instance constructed for this argument.
                characteristics); // Supply characteristics as input 3 to EvaluationPipeline<int, Box>.

        _instrumented = // Set the instrumented for later work on this path.
            new EvaluationPipeline<int, Box>( // Use this value for the instrumented update.
                new DelegateSolutionDecoder<int, Box>( // Construct the value consumed as input 1 to EvaluationPipeline<int, Box>.
                    static (candidate, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        new Box(candidate)), // Supply the EvaluationPipeline<int, Box> instance constructed for this argument.
                new DelegateSolutionEvaluator<Box>( // Construct the value consumed as input 2 to EvaluationPipeline<int, Box>.
                    static (solution, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        solution.Value * solution.Value), // Supply the EvaluationPipeline<int, Box> instance constructed for this argument.
                characteristics, // Supply characteristics as input 3 to EvaluationPipeline<int, Box>.
                metricsSink: // Set the metrics sink input explicitly for EvaluationPipeline<int, Box>.
                    new EvaluationPipelineMetrics()); // Store the updated value for later work in this operation.
    } // Complete EvaluationPipelineOverheadBenchmarks construction after its initialization steps.

    [Benchmark(Baseline = true)] // Use this workload as the benchmark ratio reference.
    public double PlainPipeline() // Expose the result of plain pipeline through the double contract.
    { // Enter the measured operation after fixture setup.
        int candidate = 17; // Keep the candidate local to the operation that uses it below.

        return _plain // Expose the resulting fitness to the caller.
            .Evaluate( // Evaluate this input using the supplied objective contract.
                ref candidate) // Supply the candidate solution to the evaluation operation.
            .Fitness; // Read or invoke the fitness member on the value produced above.
    } // Finish the measurement workload after returning its observable result.

    [Benchmark] // Include this operation in the benchmark workload.
    public double InstrumentedPipeline() // Expose the result of instrumented pipeline through the double contract.
    { // Enter the measured operation after fixture setup.
        int candidate = 17; // Keep the candidate local to the operation that uses it below.

        return _instrumented // Expose the resulting fitness to the caller.
            .Evaluate( // Evaluate this input using the supplied objective contract.
                ref candidate) // Supply the candidate solution to the evaluation operation.
            .Fitness; // Read or invoke the fitness member on the value produced above.
    } // Finish the measurement workload after returning its observable result.

    private sealed class Box // Keep the fixture inputs and operations supplied by Box together.
    { // Keep scenario setup and checks for Box together.
        internal Box(int value) // Initialize a Box with the state supplied by its caller.
        { // Establish the initial state of Box.
            Value = value; // Set the value for later work on this path.
        } // Complete Box construction after its initialization steps.

        internal int Value { get; } // Expose the value through this member.
    } // End the fixture scope for Box.
} // End the fixture scope for EvaluationPipelineOverheadBenchmarks.