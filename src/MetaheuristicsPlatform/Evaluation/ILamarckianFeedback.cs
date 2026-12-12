namespace MetaheuristicsPlatform.Evaluation;

/// <summary>
/// Projects an improved phenotype back into the metaheuristic candidate/encoding.
/// </summary>
/// <typeparam name="TCandidate">Search representation to update.</typeparam>
/// <typeparam name="TSolution">Decoded solution accepted by the feedback operator.</typeparam>
public interface ILamarckianFeedback<TCandidate, in TSolution>
{
    /// <summary>Writes an improvement back into the candidate representation.</summary>
    /// <param name="improvedSolution">Improved decoded solution to project.</param>
    /// <param name="candidate">Candidate that receives the projected state.</param>
    /// <param name="cancellationToken">Token the feedback operator can observe.</param>
    void Apply(
        TSolution improvedSolution,
        ref TCandidate candidate,
        CancellationToken cancellationToken = default);
}