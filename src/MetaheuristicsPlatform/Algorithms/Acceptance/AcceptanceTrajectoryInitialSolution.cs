using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Acceptance;

/// <summary>Creates the starting solution for stochastic acceptance-based trajectories.</summary>
public interface IAcceptanceTrajectoryInitialSolutionGenerator<TSolution>
{
    /// <summary>Produces a starting solution for the supplied problem.</summary>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The starting solution.</returns>
    TSolution Create(IOptimizationProblem<TSolution> problem, IRandomSource random); // Produces a starting solution for the supplied problem.
}

/// <summary>Delegate-backed acceptance-trajectory initial-solution generator.</summary>
public sealed class DelegateAcceptanceTrajectoryInitialSolutionGenerator<TSolution> :
    IAcceptanceTrajectoryInitialSolutionGenerator<TSolution>
{
    private readonly Func<IOptimizationProblem<TSolution>, IRandomSource, TSolution> _factory;

    /// <summary>Creates an adapter around a caller-supplied callback.</summary>
    /// <param name="factory">Callback or factory used to create the requested run component.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public DelegateAcceptanceTrajectoryInitialSolutionGenerator( // Creates an adapter around a caller-supplied callback.
        Func<IOptimizationProblem<TSolution>, IRandomSource, TSolution> factory) // Callback or factory used to create the requested run component.
    { // Establish the initial state of DelegateAcceptanceTrajectoryInitialSolutionGenerator.
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
    } // Complete DelegateAcceptanceTrajectoryInitialSolutionGenerator construction after its initialization steps.

    /// <summary>Produces a starting solution for the supplied problem.</summary>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The starting solution.</returns>
    public TSolution Create(IOptimizationProblem<TSolution> problem, IRandomSource random) // Produces a starting solution for the supplied problem.
    {
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.
        return _factory(problem, random);
    }
}