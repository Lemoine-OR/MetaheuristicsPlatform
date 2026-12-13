using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.LargeNeighborhoodSearch;

/// <summary>
/// Destroys part of an owned candidate solution and returns domain-owned information
/// required by the matching repair operator.
/// </summary>
public interface ILargeNeighborhoodDestroyOperator<TSolution,TRemoved>
{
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
}

/// <summary>
/// Restores a complete evaluable solution after a Large Neighborhood Search destruction.
/// </summary>
public interface ILargeNeighborhoodRepairOperator<TSolution,TRemoved>
{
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
}

/// <summary>Delegate signature for a domain-defined LNS destruction operator.</summary>
public delegate TRemoved LargeNeighborhoodDestroyDelegate<TSolution,TRemoved>(
    ref TSolution partialSolution,
    int destructionSize,
    IOptimizationProblem<TSolution> problem,
    IRandomSource random);

/// <summary>Delegate-backed LNS destruction operator.</summary>
public sealed class DelegateLargeNeighborhoodDestroyOperator<TSolution,TRemoved> :
    ILargeNeighborhoodDestroyOperator<TSolution,TRemoved>
{
    private readonly LargeNeighborhoodDestroyDelegate<TSolution,TRemoved> _destroy;

    /// <summary>Creates an adapter around a caller-supplied callback.</summary>
    /// <param name="destroy">Operator used to remove parts of a candidate solution.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public DelegateLargeNeighborhoodDestroyOperator( // Creates an adapter around a caller-supplied callback.
        LargeNeighborhoodDestroyDelegate<TSolution,TRemoved> destroy) // Operator used to remove parts of a candidate solution.
    { // Establish the initial state of DelegateLargeNeighborhoodDestroyOperator.
        _destroy =
            destroy ??
            throw new ArgumentNullException(nameof(destroy));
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
        _destroy(
            ref partialSolution,
            destructionSize,
            problem,
            random);
}

/// <summary>Delegate signature for a domain-defined LNS repair operator.</summary>
public delegate void LargeNeighborhoodRepairDelegate<TSolution,TRemoved>(
    ref TSolution partialSolution,
    in TRemoved removedComponents,
    IOptimizationProblem<TSolution> problem,
    IRandomSource random);

/// <summary>Delegate-backed LNS repair operator.</summary>
public sealed class DelegateLargeNeighborhoodRepairOperator<TSolution,TRemoved> :
    ILargeNeighborhoodRepairOperator<TSolution,TRemoved>
{
    private readonly LargeNeighborhoodRepairDelegate<TSolution,TRemoved> _repair;

    /// <summary>Creates an adapter around a caller-supplied callback.</summary>
    /// <param name="repair">Operator that repairs or reconstructs a candidate.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public DelegateLargeNeighborhoodRepairOperator( // Creates an adapter around a caller-supplied callback.
        LargeNeighborhoodRepairDelegate<TSolution,TRemoved> repair) // Operator that repairs or reconstructs a candidate.
    { // Establish the initial state of DelegateLargeNeighborhoodRepairOperator.
        _repair =
            repair ??
            throw new ArgumentNullException(nameof(repair));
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
        _repair(
            ref partialSolution,
            in removedComponents,
            problem,
            random);
}

/// <summary>Context supplied to an LNS incumbent-acceptance policy.</summary>
public readonly record struct LargeNeighborhoodAcceptanceContext(
    OptimizationSense Sense,
    int Iteration,
    double CurrentObjective,
    double CandidateObjective,
    double BestObjective);

/// <summary>
/// Decides whether a fully repaired and evaluated LNS candidate replaces the incumbent.
/// </summary>
public interface ILargeNeighborhoodAcceptancePolicy
{
    /// <summary>Decides whether to retain the proposed transition.</summary>
    /// <param name="context">Search state used by this operation.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>True when the policy accepts the transition.</returns>
    bool ShouldAccept( // Decides whether to retain the proposed transition.
        in LargeNeighborhoodAcceptanceContext context, // Search state used by this operation.
        IRandomSource random); // Run-owned random source available to the operation.
}

/// <summary>
/// Canonical deterministic LNS acceptance: replace the incumbent only on strict
/// objective improvement.
/// </summary>
public sealed class ImprovingOnlyLargeNeighborhoodAcceptancePolicy :
    ILargeNeighborhoodAcceptancePolicy
{
    /// <summary>Shared instance exposed by the component.</summary>
    public static ImprovingOnlyLargeNeighborhoodAcceptancePolicy Instance { get; } =
        new();

    private ImprovingOnlyLargeNeighborhoodAcceptancePolicy()
    { // Establish the initial state of ImprovingOnlyLargeNeighborhoodAcceptancePolicy.
    } // Complete ImprovingOnlyLargeNeighborhoodAcceptancePolicy construction after its initialization steps.

    /// <summary>Decides whether to retain the proposed transition.</summary>
    /// <param name="context">Search state used by this operation.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>True when the policy accepts the transition.</returns>
    public bool ShouldAccept( // Decides whether to retain the proposed transition.
        in LargeNeighborhoodAcceptanceContext context, // Search state used by this operation.
        IRandomSource random) // Run-owned random source available to the operation.
    {
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        return context.Sense.IsBetter(
            context.CandidateObjective,
            context.CurrentObjective);
    }
}
