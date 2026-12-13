using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Acceptance; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Acceptance namespace.

/// <summary>Creates the starting solution for stochastic acceptance-based trajectories.</summary>
public interface IAcceptanceTrajectoryInitialSolutionGenerator<TSolution> // Define the contract that implementations of IAcceptanceTrajectoryInitialSolutionGenerator must supply.
{ // Keep the implementation and owned state for IAcceptanceTrajectoryInitialSolutionGenerator within this type.
    /// <summary>Produces a starting solution for the supplied problem.</summary>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The starting solution.</returns>
    TSolution Create(IOptimizationProblem<TSolution> problem, IRandomSource random); // Produces a starting solution for the supplied problem.
} // End the scope of the members that make up IAcceptanceTrajectoryInitialSolutionGenerator.

/// <summary>Delegate-backed acceptance-trajectory initial-solution generator.</summary>
public sealed class DelegateAcceptanceTrajectoryInitialSolutionGenerator<TSolution> : // Keep the state and operations for DelegateAcceptanceTrajectoryInitialSolutionGenerator together.
    IAcceptanceTrajectoryInitialSolutionGenerator<TSolution> // Provide the IAcceptanceTrajectoryInitialSolutionGenerator<TSolution> contract through this implementation.
{ // Keep the implementation and owned state for DelegateAcceptanceTrajectoryInitialSolutionGenerator within this type.
    private readonly Func<IOptimizationProblem<TSolution>, IRandomSource, TSolution> _factory; // Keep the factory as state owned by this type.

    /// <summary>Creates an adapter around a caller-supplied callback.</summary>
    /// <param name="factory">Callback or factory used to create the requested run component.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public DelegateAcceptanceTrajectoryInitialSolutionGenerator( // Creates an adapter around a caller-supplied callback.
        Func<IOptimizationProblem<TSolution>, IRandomSource, TSolution> factory) // Callback or factory used to create the requested run component.
    { // Establish the initial state of DelegateAcceptanceTrajectoryInitialSolutionGenerator.
        _factory = factory ?? throw new ArgumentNullException(nameof(factory)); // Set the factory for later work on this path.
    } // Complete DelegateAcceptanceTrajectoryInitialSolutionGenerator construction after its initialization steps.

    /// <summary>Produces a starting solution for the supplied problem.</summary>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The starting solution.</returns>
    public TSolution Create(IOptimizationProblem<TSolution> problem, IRandomSource random) // Produces a starting solution for the supplied problem.
    { // Prepare the inputs and configuration assembled by Create.
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.
        return _factory(problem, random); // Return the result produced by _factory directly to the caller.
    } // Finish construction before returning the requested component or value.
} // End the scope of the members that make up DelegateAcceptanceTrajectoryInitialSolutionGenerator.