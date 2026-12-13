namespace MetaheuristicsPlatform.Evaluation.Delegates;

public sealed class DelegateLamarckianFeedback<TCandidate, TSolution> :
    ILamarckianFeedback<TCandidate, TSolution>
{
    private readonly LamarckianFeedbackDelegate<TCandidate, TSolution> _apply;

    public DelegateLamarckianFeedback(
        LamarckianFeedbackDelegate<TCandidate, TSolution> apply)
    {
        _apply =
            apply ??
            throw new ArgumentNullException(
                nameof(apply));
    }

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