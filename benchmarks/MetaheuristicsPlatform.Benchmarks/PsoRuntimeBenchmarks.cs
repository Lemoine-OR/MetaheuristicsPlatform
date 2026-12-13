using BenchmarkDotNet.Attributes; // Expose benchmark lifecycle and measurement metadata to the runner.
using MetaheuristicsPlatform.Algorithms.PSO.Execution; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.State; // Bring the algorithm family under evaluation into scope.

namespace MetaheuristicsPlatform.Benchmarks; // Keep benchmark fixtures separate from the library's API.

[MemoryDiagnoser] // Record allocations alongside elapsed time to characterize the workload.
public class PsoRuntimeBenchmarks
{ // Keep scenario setup and checks for PsoRuntimeBenchmarks together.
    private PsoSwarmBuffers _buffers = null!;
    private double[] _result = null!;

    [Params(32, 128)]
    public int Dimension { get; set; }

    [Params(32, 256, 1024)]
    public int SwarmSize { get; set; }

    [GlobalSetup] // Prepare fixture state outside the timed benchmark iterations.
    public void Setup()
    { // Prepare reusable inputs outside the timed benchmark iterations.
        _buffers =
            new PsoSwarmBuffers(
                SwarmSize,
                Dimension);

        _result =
            new double[SwarmSize];

        for (int particle = 0;
             particle < SwarmSize;
             particle++)
        { // Process the current item selected by the particle index.
            Span<double> position =
                _buffers.GetPosition(particle);

            for (int d = 0;
                 d < Dimension;
                 d++)
            { // Process the current item selected by the d index.
                position[d] =
                    particle + d * 0.001;
            } // Finish the current indexed update before advancing d.
        } // Finish the current indexed update before advancing particle.
    } // Leave the timed benchmark with its prepared inputs.

    [Benchmark(Baseline = true)]
    public void SequentialFlatTraversal()
    {
        for (int particle = 0;
             particle < SwarmSize;
             particle++)
        { // Process the current item selected by the particle index.
            ReadOnlySpan<double> position =
                _buffers.GetPositionReadOnly(
                    particle);

            double sum = 0.0;

            for (int d = 0;
                 d < position.Length;
                 d++)
            { // Process the current item selected by the d index.
                sum += position[d] *
                    position[d];
            } // Finish the current indexed update before advancing d.

            _result[particle] = sum;
        } // Finish the current indexed update before advancing particle.
    }

    [Benchmark] // Include this operation in the benchmark workload.
    public void ParallelRangeTraversal()
    {
        PsoRangeExecutor.ForParticles(
            SwarmSize,
            Dimension,
            new PsoExecutionOptions
            { // Supply the configuration values before the constructed object is used.
                Mode = PsoExecutionMode.Parallel
            },
            (start, end) =>
            {
                for (int particle = start;
                     particle < end;
                     particle++)
                { // Process the current item selected by the particle index.
                    ReadOnlySpan<double> position =
                        _buffers.GetPositionReadOnly(
                            particle);

                    double sum = 0.0;

                    for (int d = 0;
                         d < position.Length;
                         d++)
                    { // Process the current item selected by the d index.
                        sum += position[d] *
                            position[d];
                    } // Finish the current indexed update before advancing d.

                    _result[particle] = sum;
                } // Finish the current indexed update before advancing particle.
            });
    }
} // End the fixture scope for PsoRuntimeBenchmarks.