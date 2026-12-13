namespace MetaheuristicsPlatform.Evaluation; // Keep the following types in the MetaheuristicsPlatform.Evaluation namespace.

/// <summary>
/// Projects an improved phenotype back into the metaheuristic candidate/encoding.
/// </summary>
/// <typeparam name="TCandidate">Search representation to update.</typeparam>
/// <typeparam name="TSolution">Decoded solution accepted by the feedback operator.</typeparam>
public interface ILamarckianFeedback<TCandidate, in TSolution> // Define the contract that implementations of ILamarckianFeedback must supply.
{ // Keep the implementation and owned state for ILamarckianFeedback within this type.
    /// <summary>Writes an improvement back into the candidate representation.</summary>
    /// <param name="improvedSolution">Improved decoded solution to project.</param>
    /// <param name="candidate">Candidate that receives the projected state.</param>
    /// <param name="cancellationToken">Token the feedback operator can observe.</param>
    void Apply( // Writes an improvement back into the candidate representation.
        TSolution improvedSolution, // Improved decoded solution to project.
        ref TCandidate candidate, // Candidate that receives the projected state.
        CancellationToken cancellationToken = default); // Token the feedback operator can observe.
} // End the scope of the members that make up ILamarckianFeedback.