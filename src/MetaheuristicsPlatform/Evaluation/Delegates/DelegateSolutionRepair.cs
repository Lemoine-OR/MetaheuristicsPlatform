namespace MetaheuristicsPlatform.Evaluation.Delegates;

/// <summary>Adapts a caller&apos;s repair operation to the evaluation pipeline.</summary>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
public sealed class DelegateSolutionRepair<TSolution> :
    ISolutionRepair<TSolution>
{ // Keep the implementation and owned state for DelegateSolutionRepair within this type.
    private readonly SolutionMutationDelegate<TSolution>? _byValueRepair;
    private readonly RefSolutionMutationDelegate<TSolution>? _byRefRepair;

    /// <summary>
    /// Compatibility constructor for mutable reference-type solutions.
    /// </summary>
    public DelegateSolutionRepair( // Compatibility constructor for mutable reference-type solutions.
        SolutionMutationDelegate<TSolution> repair)
    { // Establish the initial state of DelegateSolutionRepair.
        ArgumentNullException.ThrowIfNull(repair);

        if (typeof(TSolution).IsValueType)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Value-type solutions require RefSolutionMutationDelegate<TSolution> " +
                "so repaired values propagate back to the pipeline.",
                nameof(repair));
        } // Continue into the operation only when the guard permits it.

        _byValueRepair = repair;
    } // Complete DelegateSolutionRepair construction after its initialization steps.

    /// <summary>
    /// Preferred constructor. Correct for both reference and value types.
    /// </summary>
    public DelegateSolutionRepair( // Preferred constructor. Correct for both reference and value types.
        RefSolutionMutationDelegate<TSolution> repair)
    { // Establish the initial state of DelegateSolutionRepair.
        _byRefRepair =
            repair ??
            throw new ArgumentNullException(
                nameof(repair));
    } // Complete DelegateSolutionRepair construction after its initialization steps.

    /// <summary>Invokes the supplied repair callback.</summary>
    /// <param name="solution">Solution passed to the operation.</param>
    /// <param name="cancellationToken">Token the operation may observe for cancellation.</param>
    /// <returns>Whether the callback reports a change.</returns>
    public bool Repair( // Invokes the supplied repair callback.
        ref TSolution solution, // Solution passed to the operation.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    {
        if (_byRefRepair is not null)
        {
            return _byRefRepair(
                ref solution,
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
        }

        return _byValueRepair!(
            solution,
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
    }
} // End the scope of the members that make up DelegateSolutionRepair.