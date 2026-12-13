using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.IteratedGreedy; // Keep the following types in the MetaheuristicsPlatform.Algorithms.IteratedGreedy namespace.

/// <summary>
/// Partially destroys an owned complete solution and returns the information required
/// to reconstruct it. The partially destroyed solution is never evaluated by the core.
/// </summary>
public interface IIteratedGreedyDestruction<TSolution,TRemoved> // Define the contract that implementations of IIteratedGreedyDestruction must supply.
{ // Keep the implementation and owned state for IIteratedGreedyDestruction within this type.
    /// <summary>Removes selected components as part of the destruction phase.</summary>
    /// <param name="partialSolution">Partial solution passed to the operation.</param>
    /// <param name="destructionSize">Number of components requested for removal.</param>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The result of the destruction operation.</returns>
    TRemoved Destroy( // Removes selected components as part of the destruction phase.
        ref TSolution partialSolution, // Partial solution passed to the operation.
        int destructionSize, // Number of components requested for removal.
        IOptimizationProblem<TSolution> problem, // Problem supplying the objective and any domain-specific constraints.
        IRandomSource random); // Run-owned random source available to the operation.
} // End the scope of the members that make up IIteratedGreedyDestruction.

/// <summary>
/// Reconstructs a complete solution from a partially destroyed owned solution and the
/// removed-component state returned by the destruction operator.
/// </summary>
public interface IIteratedGreedyConstruction<TSolution,TRemoved> // Define the contract that implementations of IIteratedGreedyConstruction must supply.
{ // Keep the implementation and owned state for IIteratedGreedyConstruction within this type.
    /// <summary>Reconstructs a full solution after destruction.</summary>
    /// <param name="partialSolution">Partial solution passed to the operation.</param>
    /// <param name="removedComponents">Components removed during the preceding destruction.</param>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    void Reconstruct( // Reconstructs a full solution after destruction.
        ref TSolution partialSolution, // Partial solution passed to the operation.
        in TRemoved removedComponents, // Components removed during the preceding destruction.
        IOptimizationProblem<TSolution> problem, // Problem supplying the objective and any domain-specific constraints.
        IRandomSource random); // Run-owned random source available to the operation.
} // End the scope of the members that make up IIteratedGreedyConstruction.

/// <summary>Removes components from the supplied candidate for later reconstruction.</summary>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
/// <typeparam name="TRemoved">Information removed during destruction and retained for repair.</typeparam>
/// <param name="partialSolution">The candidate modified during destruction, improvement, or reconstruction.</param>
/// <param name="destructionSize">Number of components requested for removal.</param>
/// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
/// <param name="random">Run-owned random source available to the operation.</param>
/// <returns>The components removed during destruction.</returns>
public delegate TRemoved IteratedGreedyDestructionDelegate<TSolution,TRemoved>( // Declare the input and result contract for IteratedGreedyDestructionDelegate callbacks.
    ref TSolution partialSolution, // The candidate modified during destruction, improvement, or reconstruction.
    int destructionSize, // Number of components requested for removal.
    IOptimizationProblem<TSolution> problem, // Problem supplying the objective and any domain-specific constraints.
    IRandomSource random); // Run-owned random source available to the operation.

/// <summary>Reconstructs a full candidate from the partial candidate and removed components.</summary>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
/// <typeparam name="TRemoved">Information removed during destruction and retained for repair.</typeparam>
/// <param name="partialSolution">The candidate modified during destruction, improvement, or reconstruction.</param>
/// <param name="removedComponents">The removed information available to the reconstruction phase.</param>
/// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
/// <param name="random">Run-owned random source available to the operation.</param>
public delegate void IteratedGreedyConstructionDelegate<TSolution,TRemoved>( // Declare the input and result contract for IteratedGreedyConstructionDelegate callbacks.
    ref TSolution partialSolution, // The candidate modified during destruction, improvement, or reconstruction.
    in TRemoved removedComponents, // The removed information available to the reconstruction phase.
    IOptimizationProblem<TSolution> problem, // Problem supplying the objective and any domain-specific constraints.
    IRandomSource random); // Run-owned random source available to the operation.

/// <summary>Delegate-backed Iterated Greedy destruction operator.</summary>
public sealed class DelegateIteratedGreedyDestruction<TSolution,TRemoved> : // Keep the state and operations for DelegateIteratedGreedyDestruction together.
    IIteratedGreedyDestruction<TSolution,TRemoved> // Provide the IIteratedGreedyDestruction<TSolution,TRemoved> contract through this implementation.
{ // Keep the implementation and owned state for DelegateIteratedGreedyDestruction within this type.
    private readonly IteratedGreedyDestructionDelegate<TSolution,TRemoved> _destruction; // Keep the destruction as state owned by this type.

    /// <summary>Creates an adapter around a caller-supplied callback.</summary>
    /// <param name="destruction">Procedure that removes selected components from a solution.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public DelegateIteratedGreedyDestruction( // Creates an adapter around a caller-supplied callback.
        IteratedGreedyDestructionDelegate<TSolution,TRemoved> destruction) // Procedure that removes selected components from a solution.
    { // Establish the initial state of DelegateIteratedGreedyDestruction.
        _destruction = destruction ?? throw new ArgumentNullException(nameof(destruction)); // Set the destruction for later work on this path.
    } // Complete DelegateIteratedGreedyDestruction construction after its initialization steps.

    /// <summary>Removes selected components as part of the destruction phase.</summary>
    /// <param name="partialSolution">Partial solution passed to the operation.</param>
    /// <param name="destructionSize">Number of components requested for removal.</param>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>The result of the destruction operation.</returns>
    public TRemoved Destroy( // Removes selected components as part of the destruction phase.
        ref TSolution partialSolution, // Partial solution passed to the operation.
        int destructionSize, // Number of components requested for removal.
        IOptimizationProblem<TSolution> problem, // Problem supplying the objective and any domain-specific constraints.
        IRandomSource random) => // Run-owned random source available to the operation.
        _destruction(ref partialSolution, destructionSize, problem, random); // Produce the result of Destroy from this expression.
} // End the scope of the members that make up DelegateIteratedGreedyDestruction.

/// <summary>Delegate-backed Iterated Greedy reconstruction operator.</summary>
public sealed class DelegateIteratedGreedyConstruction<TSolution,TRemoved> : // Keep the state and operations for DelegateIteratedGreedyConstruction together.
    IIteratedGreedyConstruction<TSolution,TRemoved> // Provide the IIteratedGreedyConstruction<TSolution,TRemoved> contract through this implementation.
{ // Keep the implementation and owned state for DelegateIteratedGreedyConstruction within this type.
    private readonly IteratedGreedyConstructionDelegate<TSolution,TRemoved> _construction; // Keep the construction as state owned by this type.

    /// <summary>Creates an adapter around a caller-supplied callback.</summary>
    /// <param name="construction">Construction method used to assemble a solution.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public DelegateIteratedGreedyConstruction( // Creates an adapter around a caller-supplied callback.
        IteratedGreedyConstructionDelegate<TSolution,TRemoved> construction) // Construction method used to assemble a solution.
    { // Establish the initial state of DelegateIteratedGreedyConstruction.
        _construction = construction ?? throw new ArgumentNullException(nameof(construction)); // Set the construction for later work on this path.
    } // Complete DelegateIteratedGreedyConstruction construction after its initialization steps.

    /// <summary>Reconstructs a full solution after destruction.</summary>
    /// <param name="partialSolution">Partial solution passed to the operation.</param>
    /// <param name="removedComponents">Components removed during the preceding destruction.</param>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    public void Reconstruct( // Reconstructs a full solution after destruction.
        ref TSolution partialSolution, // Partial solution passed to the operation.
        in TRemoved removedComponents, // Components removed during the preceding destruction.
        IOptimizationProblem<TSolution> problem, // Problem supplying the objective and any domain-specific constraints.
        IRandomSource random) => // Run-owned random source available to the operation.
        _construction(ref partialSolution, in removedComponents, problem, random); // Produce the result of Reconstruct from this expression.
} // End the scope of the members that make up DelegateIteratedGreedyConstruction.
