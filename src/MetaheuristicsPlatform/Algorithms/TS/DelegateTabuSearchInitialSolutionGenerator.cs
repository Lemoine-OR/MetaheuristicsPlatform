using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.TS; // Keep tabu search policies and trajectory implementations in the same family.

/// <summary>Creates the starting point of a tabu trajectory.</summary>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
/// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
/// <param name="random">Run-owned random source available to the operation.</param>
/// <returns>The initial solution of the trajectory.</returns>
public delegate TSolution TabuSearchInitialSolutionFactory<TSolution>( // Declare the input and result contract for TabuSearchInitialSolutionFactory callbacks.
    IOptimizationProblem<TSolution> problem, // Problem supplying the objective and any domain-specific constraints.
    IRandomSource random); // Run-owned random source available to the operation.

/// <summary>Adapts a caller&apos;s initialization function to the tabu trajectory.</summary>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
public sealed class DelegateTabuSearchInitialSolutionGenerator<TSolution> : // Keep the state and operations for DelegateTabuSearchInitialSolutionGenerator together.
    ITabuSearchInitialSolutionGenerator<TSolution> // Provide the ITabuSearchInitialSolutionGenerator<TSolution> contract through this implementation.
{ // Keep the implementation and owned state for DelegateTabuSearchInitialSolutionGenerator within this type.
    private readonly TabuSearchInitialSolutionFactory<TSolution> _factory; // Keep the factory as state owned by this type.

    /// <summary>Creates an adapter around a caller-supplied callback.</summary>
    /// <param name="factory">Callback or factory used to create the requested run component.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public DelegateTabuSearchInitialSolutionGenerator( // Creates an adapter around a caller-supplied callback.
        TabuSearchInitialSolutionFactory<TSolution> factory) // Callback or factory used to create the requested run component.
    { // Establish the initial state of DelegateTabuSearchInitialSolutionGenerator.
        _factory = factory ?? throw new ArgumentNullException(nameof(factory)); // Set the factory for later work on this path.
    } // Complete DelegateTabuSearchInitialSolutionGenerator construction after its initialization steps.

    /// <summary>Produces the solution used to start the tabu trajectory.</summary>
    /// <param name="problem">Problem whose domain and objective define the search.</param>
    /// <param name="random">Run-owned source available for stochastic initialization.</param>
    /// <returns>The candidate used as the trajectory's starting point.</returns>
    public TSolution Create( // Produces the solution used to start the tabu trajectory.
        IOptimizationProblem<TSolution> problem, // Problem whose domain and objective define the search.
        IRandomSource random) // Run-owned source available for stochastic initialization.
    { // Prepare the inputs and configuration assembled by Create.
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.
        return _factory(problem, random); // Return the result produced by _factory directly to the caller.
    } // Finish construction before returning the requested component or value.
} // End the scope of the members that make up DelegateTabuSearchInitialSolutionGenerator.
