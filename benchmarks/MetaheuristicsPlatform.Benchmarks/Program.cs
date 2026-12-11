using BenchmarkDotNet.Running; // Use BenchmarkDotNet's assembly-based command-line runner.

BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args); // Discover the benchmarks from this assembly and forward the user's selection arguments unchanged.
