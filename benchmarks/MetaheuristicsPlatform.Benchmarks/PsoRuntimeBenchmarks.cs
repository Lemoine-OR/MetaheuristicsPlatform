using BenchmarkDotNet.Attributes; // Expose benchmark lifecycle and measurement metadata to the runner.
using MetaheuristicsPlatform.Algorithms.PSO.Execution; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.State; // Bring the algorithm family under evaluation into scope.

namespace MetaheuristicsPlatform.Benchmarks; // Keep benchmark fixtures separate from the library's API.

[MemoryDiagnoser] // Record allocations alongside elapsed time to characterize the workload.
public class PsoRuntimeBenchmarks // Keep the benchmark operation with the reusable inputs that define its workload.
{ // Keep scenario setup and checks for PsoRuntimeBenchmarks together.
    private PsoSwarmBuffers _buffers = null!; // Retain the fixture's buffers for use across its operations.
    private double[] _result = null!; // Retain the fixture's result for use across its operations.

    [Params(32, 128)] // Measure separate cases for the supplied parameter values.
    public int Dimension { get; set; } // Allow the benchmark runner to set the representation dimension for each case.

    [Params(32, 256, 1024)] // Measure separate cases for the supplied parameter values.
    public int SwarmSize { get; set; } // Expose the swarm size through the declared property accessors.

    [GlobalSetup] // Prepare fixture state outside the timed benchmark iterations.
    public void Setup() // Prepare reusable input outside the measured workload.
    { // Prepare reusable inputs outside the timed benchmark iterations.
        _buffers = // Update the search workspace for the current search step.
            new PsoSwarmBuffers( // Use this value for the buffers update.
                SwarmSize, // Use the current swarm size for PsoSwarmBuffers.
                Dimension); // Supply Dimension as input 2 to PsoSwarmBuffers.

        _result = // Set the result for later work on this path.
            new double[SwarmSize]; // Use this value for the result update.

        for (int particle = 0; // Process the particle at the current swarm index.
             particle < SwarmSize; // Keep this pass within the range ending at SwarmSize.
             particle++) // Advance the index of the particle being processed after accounting for the current item.
        { // Process the current item selected by the particle index.
            Span<double> position = // Keep the position local to the operation that uses it below.
                _buffers.GetPosition(particle); // Use the result of GetPosition as the position for subsequent work.

            for (int d = 0; // Process the indexed range using d to select the current entry.
                 d < Dimension; // Keep this pass within the range ending at Dimension.
                 d++) // Advance the traversal index only after processing the current entry.
            { // Process the current item selected by the d index.
                position[d] = // Store this step's value in the selected entry of position.
                    particle + d * 0.001; // Include the index of the particle being processed as an additive contribution.
            } // Finish the current indexed update before advancing d.
        } // Finish the current indexed update before advancing particle.
    } // Leave the timed benchmark with its prepared inputs.

    [Benchmark(Baseline = true)] // Use this workload as the benchmark ratio reference.
    public void SequentialFlatTraversal() // Perform sequential flat traversal using the supplied inputs.
    { // Enter the measured operation after fixture setup.
        for (int particle = 0; // Process the particle at the current swarm index.
             particle < SwarmSize; // Keep this pass within the range ending at SwarmSize.
             particle++) // Advance the index of the particle being processed after accounting for the current item.
        { // Process the current item selected by the particle index.
            ReadOnlySpan<double> position = // Keep the position local to the operation that uses it below.
                _buffers.GetPositionReadOnly( // Compute position from the inputs supplied in the following call.
                    particle); // Pass the index of the particle being processed to GetPositionReadOnly.

            double sum = 0.0; // Initialize the running sum before accumulating contributions.

            for (int d = 0; // Process the indexed range using d to select the current entry.
                 d < position.Length; // Keep this pass within the range ending at position.Length.
                 d++) // Advance the traversal index only after processing the current entry.
            { // Process the current item selected by the d index.
                sum += position[d] * // Accumulate this contribution in the running sum.
                    position[d]; // Use this value as a factor in the product.
            } // Finish the current indexed update before advancing d.

            _result[particle] = sum; // Store this step's value in the selected entry of _result.
        } // Finish the current indexed update before advancing particle.
    } // Finish the measurement workload after returning its observable result.

    [Benchmark] // Include this operation in the benchmark workload.
    public void ParallelRangeTraversal() // Perform parallel range traversal using the supplied inputs.
    { // Enter the measured operation after fixture setup.
        PsoRangeExecutor.ForParticles( // Perform the for particles operation before continuing with this path.
            SwarmSize, // Use the current swarm size for ForParticles.
            Dimension, // Supply Dimension as input 2 to ForParticles.
            new PsoExecutionOptions // Construct the value consumed as input 3 to ForParticles.
            { // Supply the configuration values before the constructed object is used.
                Mode = PsoExecutionMode.Parallel // Select the behavior branch that this fixture is intended to exercise.
            }, // Keep the completed fixture settings together as one input.
            (start, end) => // Supply a callback that the enclosing operation invokes with its current input.
            { // Keep the callback's work scoped to the current invocation.
                for (int particle = start; // Process the particle at the current swarm index.
                     particle < end; // Keep this pass within the range ending at end.
                     particle++) // Advance the index of the particle being processed after accounting for the current item.
                { // Process the current item selected by the particle index.
                    ReadOnlySpan<double> position = // Keep the position local to the operation that uses it below.
                        _buffers.GetPositionReadOnly( // Compute position from the inputs supplied in the following call.
                            particle); // Pass the index of the particle being processed to GetPositionReadOnly.

                    double sum = 0.0; // Initialize the running sum before accumulating contributions.

                    for (int d = 0; // Process the indexed range using d to select the current entry.
                         d < position.Length; // Keep this pass within the range ending at position.Length.
                         d++) // Advance the traversal index only after processing the current entry.
                    { // Process the current item selected by the d index.
                        sum += position[d] * // Accumulate this contribution in the running sum.
                            position[d]; // Use this value as a factor in the product.
                    } // Finish the current indexed update before advancing d.

                    _result[particle] = sum; // Store this step's value in the selected entry of _result.
                } // Finish the current indexed update before advancing particle.
            }); // Finish supplying the callback before returning from the enclosing call.
    } // Finish the measurement workload after returning its observable result.
} // End the fixture scope for PsoRuntimeBenchmarks.