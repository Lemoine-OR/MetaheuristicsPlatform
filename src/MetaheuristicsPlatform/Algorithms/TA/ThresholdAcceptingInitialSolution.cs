using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.TA; // Keep the following types in the MetaheuristicsPlatform.Algorithms.TA namespace.

/// <summary>Creates the starting solution of a Threshold Accepting trajectory.</summary>
public interface IThresholdAcceptingInitialSolutionGenerator<TSolution> // Define the contract that implementations of IThresholdAcceptingInitialSolutionGenerator must supply.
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
public sealed class DelegateThresholdAcceptingInitialSolutionGenerator<TSolution> : // Keep the state and operations for DelegateThresholdAcceptingInitialSolutionGenerator together.
    IThresholdAcceptingInitialSolutionGenerator<TSolution> // Provide the IThresholdAcceptingInitialSolutionGenerator<TSolution> contract through this implementation.
{ // Keep the implementation and owned state for DelegateThresholdAcceptingInitialSolutionGenerator within this type.
    private readonly Func< // Keep the factory as state owned by this type.
        IOptimizationProblem<TSolution>, // Bind Func's generic slot 1 to IOptimizationProblem<TSolution>.
        IRandomSource, // Bind Func's generic slot 2 to IRandomSource.
        TSolution> _factory; // Bind Func's generic slot 3 to TSolution.

    /// <summary>Creates an adapter around a caller-supplied callback.</summary>
    /// <param name="factory">Callback or factory used to create the requested run component.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public DelegateThresholdAcceptingInitialSolutionGenerator( // Creates an adapter around a caller-supplied callback.
        Func< // Callback or factory used to create the requested run component.
            IOptimizationProblem<TSolution>, // Callback or factory used to create the requested run component.
            IRandomSource, // Callback or factory used to create the requested run component.
            TSolution> factory) // Bind Func's generic slot 3 to TSolution.
    { // Establish the initial state of DelegateThresholdAcceptingInitialSolutionGenerator.
        _factory = // Set the factory for later work on this path.
            factory ?? throw new ArgumentNullException(nameof(factory)); // Compute the next factory from the following expression.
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

        return // Return the result produced by _factory directly to the caller.
            _factory( // Compute the value returned to the caller at this exit point.
                problem, // Pass the problem definition to _factory.
                random); // Pass the caller's random stream to _factory.
    } // Finish construction before returning the requested component or value.
} // End the scope of the members that make up DelegateThresholdAcceptingInitialSolutionGenerator.