using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.TA;

/// <summary>Creates the starting solution of a Threshold Accepting trajectory.</summary>
public interface IThresholdAcceptingInitialSolutionGenerator<TSolution>
{ // Keep the implementation and owned state for IThresholdAcceptingInitialSolutionGenerator within this type.
    /// <summary>Produces a starting solution for the supplied problem.</summary>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The starting solution.</returns>
    TSolution Create( // Produces a starting solution for the supplied problem.
        IOptimizationProblem<TSolution> problem, // Problem supplying the objective and any domain-specific constraints.
        IRandomSource random); // Run-owned random source available to the operation.
} // End the scope of the members that make up IThresholdAcceptingInitialSolutionGenerator.

/// <summary>Delegate-backed Threshold Accepting initial-solution generator.</summary>
public sealed class DelegateThresholdAcceptingInitialSolutionGenerator<TSolution> :
    IThresholdAcceptingInitialSolutionGenerator<TSolution>
{ // Keep the implementation and owned state for DelegateThresholdAcceptingInitialSolutionGenerator within this type.
    private readonly Func<
        IOptimizationProblem<TSolution>,
        IRandomSource,
        TSolution> _factory;

    /// <summary>Creates an adapter around a caller-supplied callback.</summary>
    /// <param name="factory">Callback or factory used to create the requested run component.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public DelegateThresholdAcceptingInitialSolutionGenerator( // Creates an adapter around a caller-supplied callback.
        Func< // Callback or factory used to create the requested run component.
            IOptimizationProblem<TSolution>, // Callback or factory used to create the requested run component.
            IRandomSource, // Callback or factory used to create the requested run component.
            TSolution> factory)
    { // Establish the initial state of DelegateThresholdAcceptingInitialSolutionGenerator.
        _factory =
            factory ?? throw new ArgumentNullException(nameof(factory));
    } // Complete DelegateThresholdAcceptingInitialSolutionGenerator construction after its initialization steps.

    /// <summary>Produces a starting solution for the supplied problem.</summary>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The starting solution.</returns>
    public TSolution Create( // Produces a starting solution for the supplied problem.
        IOptimizationProblem<TSolution> problem, // Problem supplying the objective and any domain-specific constraints.
        IRandomSource random) // Run-owned random source available to the operation.
    { // Prepare the inputs and configuration assembled by Create.
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        return
            _factory(
                problem, // Pass the problem definition to _factory.
                random); // Pass the caller's random stream to _factory.
    } // Finish construction before returning the requested component or value.
} // End the scope of the members that make up DelegateThresholdAcceptingInitialSolutionGenerator.