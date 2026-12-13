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
        {
            Span<double> position =
                _buffers.GetPosition(particle);

            for (int d = 0;
                 d < Dimension;
                 d++)
            {
                position[d] =
                    particle + d * 0.001;
            }
        }
    } // Leave the timed benchmark with its prepared inputs.

    [Benchmark(Baseline = true)]
    public void SequentialFlatTraversal()
    {
        for (int particle = 0;
             particle < SwarmSize;
             particle++)
        {
            ReadOnlySpan<double> position =
                _buffers.GetPositionReadOnly(
                    particle);

            double sum = 0.0;

            for (int d = 0;
                 d < position.Length;
                 d++)
            {
                sum += position[d] *
                    position[d];
            }

            _result[particle] = sum;
        }
    }

    [Benchmark] // Include this operation in the benchmark workload.
    public void ParallelRangeTraversal()
    {
        PsoRangeExecutor.ForParticles(
            SwarmSize,
            Dimension,
            new PsoExecutionOptions
            {
                Mode = PsoExecutionMode.Parallel
            },
            (start, end) =>
            {
                for (int particle = start;
                     particle < end;
                     particle++)
                {
                    ReadOnlySpan<double> position =
                        _buffers.GetPositionReadOnly(
                            particle);

                    double sum = 0.0;

                    for (int d = 0;
                         d < position.Length;
                         d++)
                    {
                        sum += position[d] *
                            position[d];
                    }

                    _result[particle] = sum;
                }
            });
    }
} // End the fixture scope for PsoRuntimeBenchmarks.