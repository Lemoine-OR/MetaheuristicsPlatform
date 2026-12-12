using BenchmarkDotNet.Attributes; // Declare benchmarks and setup through BenchmarkDotNet attributes.
using MetaheuristicsPlatform.Random; // Exercise the same random implementation used for optimizer streams.

namespace MetaheuristicsPlatform.Benchmarks; // Keep this benchmark available to the repository's benchmark runner.

[MemoryDiagnoser] // Collect allocation data alongside microbenchmark timings.
public class RandomSourceBenchmarks // Isolate the cost of random draws from optimizer work.
{ // Reuse one initialized stream within each benchmark case.
    private Xoshiro256StarStarRandomSource _random = null!; // Benchmark setup assigns the stream before any measured invocation.

    [GlobalSetup] // Initialize the generator outside the timed draw operations.
    public void Setup() // Create a reproducible state for each benchmark case.
    { // Keep construction out of the measured operations.
        _random = new Xoshiro256StarStarRandomSource(123456789UL); // Use an explicit seed so setup is repeatable.
    } // Subsequent invocations advance the initialized stream.

    [Benchmark] // Measure the raw integer draw independently.
    public ulong NextUInt64() => _random.NextUInt64(); // Return the drawn bits so the harness observes the result.

    [Benchmark] // Measure the floating-point conversion path independently.
    public double NextDouble() => _random.NextDouble(); // Return a sample from the generator's unit interval.

    [Benchmark] // Measure a bounded integer draw separately.
    public int NextInt32() => _random.NextInt32(1_000_000); // Use a fixed non-power-of-two bound to exercise bounded sampling.
} // The benchmark compares generator operations with the same setup policy.
