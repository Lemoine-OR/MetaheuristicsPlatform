using MetaheuristicsPlatform.Core; // Use the shared problem abstraction in the factory signature.
using MetaheuristicsPlatform.Random; // Give the factory access to the run's random-source interface.

namespace MetaheuristicsPlatform.Algorithms.SA; // Group the adapter with the optimizer that consumes it.

/// <summary>Creates a domain-specific initial solution for simulated annealing.</summary>
/// <typeparam name="TSolution">Solution representation understood by the problem.</typeparam>
/// <param name="problem">The problem to initialize.</param>
/// <param name="random">The random stream owned by the run.</param>
/// <returns>The starting point to evaluate and explore.</returns>
public delegate TSolution SimulatedAnnealingInitialSolutionFactory<TSolution>( // Define the callable contract without prescribing how a point is built.
    IOptimizationProblem<TSolution> problem, // Let initialization inspect the problem through its interface.
    IRandomSource random); // Supply the stream so stochastic initialization can replay draws.

/// <summary>Adapts a caller-supplied factory to the annealing initialization interface.</summary>
/// <typeparam name="TSolution">Solution representation returned by the factory.</typeparam>
public sealed class DelegateSimulatedAnnealingInitialSolutionGenerator<TSolution> : // Adapt the delegate while preserving the original solution representation.
    ISimulatedAnnealingInitialSolutionGenerator<TSolution> // Expose the initialization entry point expected by the optimizer.
{ // The callback is the adapter's sole dependency.
    private readonly SimulatedAnnealingInitialSolutionFactory<TSolution> // Retain the callback's static signature for typed invocation.
        _factory; // Reuse the same callback for each initialization.

    /// <summary>Stores the initialization callback for subsequent runs.</summary>
    /// <param name="factory">Factory that produces the initial solution.</param>
    /// <exception cref="ArgumentNullException">The factory is null.</exception>
    public DelegateSimulatedAnnealingInitialSolutionGenerator( // Require the callback during construction.
        SimulatedAnnealingInitialSolutionFactory<TSolution> factory) // Accept a factory specialized to this solution type.
    { // Establish the non-null field invariant before any initialization call.
        _factory = // Keep the exact factory chosen by the caller.
            factory ?? // Validate at registration to avoid a missing-callback failure inside a run.
            throw new ArgumentNullException( // Reject null before storing the callback.
                nameof(factory)); // Name the dependency so callers can correct their configuration.
    } // The adapter can now forward requests to a valid callback.

    /// <summary>Invokes the factory with the problem and random source supplied by the optimizer.</summary>
    /// <param name="problem">The problem to initialize.</param>
    /// <param name="random">The run-owned random source supplied directly to the factory.</param>
    /// <returns>The solution returned by the factory.</returns>
    /// <exception cref="ArgumentNullException">The problem or random source is null.</exception>
    public TSolution Create( // Initialize a solution when the optimizer starts a trajectory.
        IOptimizationProblem<TSolution> problem, // Use the problem instance selected for this run.
        IRandomSource random) // Receive the same random source used by subsequent search stages.
    { // Validate dependencies before transferring control to the caller's code.
        ArgumentNullException.ThrowIfNull(problem); // Surface a missing problem at the API boundary.
        ArgumentNullException.ThrowIfNull(random); // Reject an absent random source even for a deterministic factory.

        return _factory( // Return the factory result directly without creating an additional copy.
            problem, // Forward the original problem interface instance.
            random); // Forward the existing stream to preserve its run-wide draw order.
    } // Initialization behavior comes from the supplied callback.
} // The adapter owns no additional run state.
