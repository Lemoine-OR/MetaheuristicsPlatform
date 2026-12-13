namespace MetaheuristicsPlatform.Evaluation.Delegates;

/// <summary>Adapts a caller&apos;s improvement operation to the evaluation pipeline.</summary>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
public sealed class DelegateSolutionImprover<TSolution> :
    ISolutionImprover<TSolution>
{
    private readonly SolutionMutationDelegate<TSolution>? _byValueImprove;
    private readonly RefSolutionMutationDelegate<TSolution>? _byRefImprove;

    /// <summary>
    /// Compatibility constructor for mutable reference-type solutions.
    /// </summary>
    public DelegateSolutionImprover( // Compatibility constructor for mutable reference-type solutions.
        SolutionMutationDelegate<TSolution> improve)
    { // Establish the initial state of DelegateSolutionImprover.
        ArgumentNullException.ThrowIfNull(improve);

        if (typeof(TSolution).IsValueType)
        {
            throw new ArgumentException(
                "Value-type solutions require RefSolutionMutationDelegate<TSolution> " +
                "so improved values propagate back to the pipeline.",
                nameof(improve));
        }

        _byValueImprove = improve;
    } // Complete DelegateSolutionImprover construction after its initialization steps.

    /// <summary>
    /// Preferred constructor. Correct for both reference and value types.
    /// </summary>
    public DelegateSolutionImprover( // Preferred constructor. Correct for both reference and value types.
        RefSolutionMutationDelegate<TSolution> improve)
    { // Establish the initial state of DelegateSolutionImprover.
        _byRefImprove =
            improve ??
            throw new ArgumentNullException(
                nameof(improve));
    } // Complete DelegateSolutionImprover construction after its initialization steps.

    /// <summary>Invokes the supplied improvement callback.</summary>
    /// <param name="solution">Solution passed to the operation.</param>
    /// <param name="cancellationToken">Token the operation may observe for cancellation.</param>
    /// <returns>Whether the callback reports a change.</returns>
    public bool Improve( // Invokes the supplied improvement callback.
        ref TSolution solution, // Solution passed to the operation.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    {
        if (_byRefImprove is not null)
        {
            return _byRefImprove(
                ref solution,
                cancellationToken);
        }

        return _byValueImprove!(
            solution,
            cancellationToken);
    }
}