namespace MetaheuristicsPlatform.Evaluation.Delegates;

/// <summary>Adapts a feedback delegate that writes a decoded improvement into the search candidate.</summary>
/// <typeparam name="TCandidate">Candidate or encoding supplied to the operation.</typeparam>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
public sealed class DelegateLamarckianFeedback<TCandidate, TSolution> :
    ILamarckianFeedback<TCandidate, TSolution>
{
    private readonly LamarckianFeedbackDelegate<TCandidate, TSolution> _apply;

    /// <summary>Creates an adapter around a caller-supplied callback.</summary>
    /// <param name="apply">Delegate that writes the improvement back into the candidate.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public DelegateLamarckianFeedback(
        LamarckianFeedbackDelegate<TCandidate, TSolution> apply)
    { // Establish the initial state of DelegateLamarckianFeedback.
        _apply =
            apply ??
            throw new ArgumentNullException(
                nameof(apply));
    } // Complete DelegateLamarckianFeedback construction after its initialization steps.

    /// <summary>Writes an improvement back into the candidate representation.</summary>
    /// <param name="improvedSolution">Improved decoded solution to project.</param>
    /// <param name="candidate">Candidate that receives the projected state.</param>
    /// <param name="cancellationToken">Token the feedback operator can observe.</param>
    public void Apply(
        TSolution improvedSolution,
        ref TCandidate candidate,
        CancellationToken cancellationToken = default) =>
        _apply(
            improvedSolution,
            ref candidate,
            cancellationToken);
}