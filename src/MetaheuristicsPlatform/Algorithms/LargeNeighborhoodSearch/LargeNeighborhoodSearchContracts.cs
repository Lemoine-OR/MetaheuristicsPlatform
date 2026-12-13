using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.LargeNeighborhoodSearch; // Keep the following types in the MetaheuristicsPlatform.Algorithms.LargeNeighborhoodSearch namespace.

/// <summary>
/// Destroys part of an owned candidate solution and returns domain-owned information
/// required by the matching repair operator.
/// </summary>
public interface ILargeNeighborhoodDestroyOperator<TSolution,TRemoved> // Define the contract that implementations of ILargeNeighborhoodDestroyOperator must supply.
{ // Keep the implementation and owned state for ILargeNeighborhoodDestroyOperator within this type.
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
} // End the scope of the members that make up ILargeNeighborhoodDestroyOperator.

/// <summary>
/// Restores a complete evaluable solution after a Large Neighborhood Search destruction.
/// </summary>
public interface ILargeNeighborhoodRepairOperator<TSolution,TRemoved> // Define the contract that implementations of ILargeNeighborhoodRepairOperator must supply.
{ // Keep the implementation and owned state for ILargeNeighborhoodRepairOperator within this type.
    /// <summary>Repairs the candidate after its destruction step.</summary>
    /// <param name="partialSolution">Partial solution passed to the operation.</param>
    /// <param name="removedComponents">Components removed during the preceding destruction.</param>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    void Repair( // Repairs the candidate after its destruction step.
        ref TSolution partialSolution, // Partial solution passed to the operation.
        in TRemoved removedComponents, // Components removed during the preceding destruction.
        IOptimizationProblem<TSolution> problem, // Problem supplying the objective and any domain-specific constraints.
        IRandomSource random); // Run-owned random source available to the operation.
} // End the scope of the members that make up ILargeNeighborhoodRepairOperator.

/// <summary>Delegate signature for a domain-defined LNS destruction operator.</summary>
public delegate TRemoved LargeNeighborhoodDestroyDelegate<TSolution,TRemoved>( // Declare the input and result contract for LargeNeighborhoodDestroyDelegate callbacks.
    ref TSolution partialSolution, // Receive the partial solution through the TSolution contract.
    int destructionSize, // Use the caller's destruction size to scope this operation.
    IOptimizationProblem<TSolution> problem, // Use the problem definition supplied by the caller.
    IRandomSource random); // Use the supplied random stream so this operation participates in the caller's stochastic sequence.

/// <summary>Delegate-backed LNS destruction operator.</summary>
public sealed class DelegateLargeNeighborhoodDestroyOperator<TSolution,TRemoved> : // Keep the state and operations for DelegateLargeNeighborhoodDestroyOperator together.
    ILargeNeighborhoodDestroyOperator<TSolution,TRemoved> // Provide the ILargeNeighborhoodDestroyOperator<TSolution,TRemoved> contract through this implementation.
{ // Keep the implementation and owned state for DelegateLargeNeighborhoodDestroyOperator within this type.
    private readonly LargeNeighborhoodDestroyDelegate<TSolution,TRemoved> _destroy; // Keep the destroy as state owned by this type.

    /// <summary>Creates an adapter around a caller-supplied callback.</summary>
    /// <param name="destroy">Operator used to remove parts of a candidate solution.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public DelegateLargeNeighborhoodDestroyOperator( // Creates an adapter around a caller-supplied callback.
        LargeNeighborhoodDestroyDelegate<TSolution,TRemoved> destroy) // Operator used to remove parts of a candidate solution.
    { // Establish the initial state of DelegateLargeNeighborhoodDestroyOperator.
        _destroy = // Set the destroy for later work on this path.
            destroy ?? // Compute the next destroy from the following expression.
            throw new ArgumentNullException(nameof(destroy)); // Supply the fallback when the preferred value is unavailable.
    } // Complete DelegateLargeNeighborhoodDestroyOperator construction after its initialization steps.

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
        _destroy( // Produce the result of Destroy from this expression.
            ref partialSolution, // Allow _destroy to update partialSolution in the caller's storage.
            destructionSize, // Use the current destruction size for _destroy.
            problem, // Pass the problem definition to _destroy.
            random); // Pass the caller's random stream to _destroy.
} // End the scope of the members that make up DelegateLargeNeighborhoodDestroyOperator.

/// <summary>Delegate signature for a domain-defined LNS repair operator.</summary>
public delegate void LargeNeighborhoodRepairDelegate<TSolution,TRemoved>( // Declare the input and result contract for LargeNeighborhoodRepairDelegate callbacks.
    ref TSolution partialSolution, // Receive the partial solution through the TSolution contract.
    in TRemoved removedComponents, // Receive the removed components through the TRemoved contract.
    IOptimizationProblem<TSolution> problem, // Use the problem definition supplied by the caller.
    IRandomSource random); // Use the supplied random stream so this operation participates in the caller's stochastic sequence.

/// <summary>Delegate-backed LNS repair operator.</summary>
public sealed class DelegateLargeNeighborhoodRepairOperator<TSolution,TRemoved> : // Keep the state and operations for DelegateLargeNeighborhoodRepairOperator together.
    ILargeNeighborhoodRepairOperator<TSolution,TRemoved> // Provide the ILargeNeighborhoodRepairOperator<TSolution,TRemoved> contract through this implementation.
{ // Keep the implementation and owned state for DelegateLargeNeighborhoodRepairOperator within this type.
    private readonly LargeNeighborhoodRepairDelegate<TSolution,TRemoved> _repair; // Keep the repair as state owned by this type.

    /// <summary>Creates an adapter around a caller-supplied callback.</summary>
    /// <param name="repair">Operator that repairs or reconstructs a candidate.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public DelegateLargeNeighborhoodRepairOperator( // Creates an adapter around a caller-supplied callback.
        LargeNeighborhoodRepairDelegate<TSolution,TRemoved> repair) // Operator that repairs or reconstructs a candidate.
    { // Establish the initial state of DelegateLargeNeighborhoodRepairOperator.
        _repair = // Set the repair for later work on this path.
            repair ?? // Compute the next repair from the following expression.
            throw new ArgumentNullException(nameof(repair)); // Supply the fallback when the preferred value is unavailable.
    } // Complete DelegateLargeNeighborhoodRepairOperator construction after its initialization steps.

    /// <summary>Repairs the candidate after its destruction step.</summary>
    /// <param name="partialSolution">Partial solution passed to the operation.</param>
    /// <param name="removedComponents">Components removed during the preceding destruction.</param>
    /// <param name="problem">Problem supplying the objective and any domain-specific constraints.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    public void Repair( // Repairs the candidate after its destruction step.
        ref TSolution partialSolution, // Partial solution passed to the operation.
        in TRemoved removedComponents, // Components removed during the preceding destruction.
        IOptimizationProblem<TSolution> problem, // Problem supplying the objective and any domain-specific constraints.
        IRandomSource random) => // Run-owned random source available to the operation.
        _repair( // Produce the result of Repair from this expression.
            ref partialSolution, // Allow _repair to update partialSolution in the caller's storage.
            in removedComponents, // Pass removedComponents by read-only reference to _repair.
            problem, // Pass the problem definition to _repair.
            random); // Pass the caller's random stream to _repair.
} // End the scope of the members that make up DelegateLargeNeighborhoodRepairOperator.

/// <summary>Context supplied to an LNS incumbent-acceptance policy.</summary>
public readonly record struct LargeNeighborhoodAcceptanceContext( // Keep the supplied values together in the LargeNeighborhoodAcceptanceContext record.
    OptimizationSense Sense, // Interpret objective comparisons using the caller's direction.
    int Iteration, // Receive the iteration through the int contract.
    double CurrentObjective, // Receive the current objective through the double contract.
    double CandidateObjective, // Receive the candidate objective through the double contract.
    double BestObjective); // Receive the best objective through the double contract.

/// <summary>
/// Decides whether a fully repaired and evaluated LNS candidate replaces the incumbent.
/// </summary>
public interface ILargeNeighborhoodAcceptancePolicy // Define the contract that implementations of ILargeNeighborhoodAcceptancePolicy must supply.
{ // Keep the implementation and owned state for ILargeNeighborhoodAcceptancePolicy within this type.
    /// <summary>Decides whether to retain the proposed transition.</summary>
    /// <param name="context">Search state used by this operation.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>True when the policy accepts the transition.</returns>
    bool ShouldAccept( // Decides whether to retain the proposed transition.
        in LargeNeighborhoodAcceptanceContext context, // Search state used by this operation.
        IRandomSource random); // Run-owned random source available to the operation.
} // End the scope of the members that make up ILargeNeighborhoodAcceptancePolicy.

/// <summary>
/// Canonical deterministic LNS acceptance: replace the incumbent only on strict
/// objective improvement.
/// </summary>
public sealed class ImprovingOnlyLargeNeighborhoodAcceptancePolicy : // Keep the state and operations for ImprovingOnlyLargeNeighborhoodAcceptancePolicy together.
    ILargeNeighborhoodAcceptancePolicy // Provide the ILargeNeighborhoodAcceptancePolicy contract through this implementation.
{ // Keep the implementation and owned state for ImprovingOnlyLargeNeighborhoodAcceptancePolicy within this type.
    /// <summary>Shared instance exposed by the component.</summary>
    public static ImprovingOnlyLargeNeighborhoodAcceptancePolicy Instance { get; } = // Expose the instance through this member.
        new(); // Start with a freshly constructed value using its default configuration.

    private ImprovingOnlyLargeNeighborhoodAcceptancePolicy() // Initialize a ImprovingOnlyLargeNeighborhoodAcceptancePolicy with the state supplied by its caller.
    { // Establish the initial state of ImprovingOnlyLargeNeighborhoodAcceptancePolicy.
    } // Complete ImprovingOnlyLargeNeighborhoodAcceptancePolicy construction after its initialization steps.

    /// <summary>Decides whether to retain the proposed transition.</summary>
    /// <param name="context">Search state used by this operation.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>True when the policy accepts the transition.</returns>
    public bool ShouldAccept( // Decides whether to retain the proposed transition.
        in LargeNeighborhoodAcceptanceContext context, // Search state used by this operation.
        IRandomSource random) // Run-owned random source available to the operation.
    { // Prepare the local state needed to produce the result of ShouldAccept.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        return context.Sense.IsBetter( // Return the result of the operation configured by the following arguments.
            context.CandidateObjective, // Use context's candidate objective as an input to IsBetter.
            context.CurrentObjective); // Use context's current objective as an input to IsBetter.
    } // End ShouldAccept after resolving its result or failure path.
} // End the scope of the members that make up ImprovingOnlyLargeNeighborhoodAcceptancePolicy.
