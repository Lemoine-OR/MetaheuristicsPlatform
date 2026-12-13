namespace MetaheuristicsPlatform.Evaluation.Delegates; // Keep the following types in the MetaheuristicsPlatform.Evaluation.Delegates namespace.

/// <summary>Adapts a feedback delegate that writes a decoded improvement into the search candidate.</summary>
/// <typeparam name="TCandidate">Candidate or encoding supplied to the operation.</typeparam>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
public sealed class DelegateLamarckianFeedback<TCandidate, TSolution> : // Keep the state and operations for DelegateLamarckianFeedback together.
    ILamarckianFeedback<TCandidate, TSolution> // Provide the ILamarckianFeedback<TCandidate, TSolution> contract through this implementation.
{ // Keep the implementation and owned state for DelegateLamarckianFeedback within this type.
    private readonly LamarckianFeedbackDelegate<TCandidate, TSolution> _apply; // Keep the apply as state owned by this type.

    /// <summary>Creates an adapter around a caller-supplied callback.</summary>
    /// <param name="apply">Delegate that writes the improvement back into the candidate.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public DelegateLamarckianFeedback( // Creates an adapter around a caller-supplied callback.
        LamarckianFeedbackDelegate<TCandidate, TSolution> apply) // Delegate that writes the improvement back into the candidate.
    { // Establish the initial state of DelegateLamarckianFeedback.
        _apply = // Set the apply for later work on this path.
            apply ?? // Compute the next apply from the following expression.
            throw new ArgumentNullException( // Report the missing input before using it in this operation.
                nameof(apply)); // Use the value computed by nameof as an input to ArgumentNullException.
    } // Complete DelegateLamarckianFeedback construction after its initialization steps.

    /// <summary>Writes an improvement back into the candidate representation.</summary>
    /// <param name="improvedSolution">Improved decoded solution to project.</param>
    /// <param name="candidate">Candidate that receives the projected state.</param>
    /// <param name="cancellationToken">Token the feedback operator can observe.</param>
    public void Apply( // Writes an improvement back into the candidate representation.
        TSolution improvedSolution, // Improved decoded solution to project.
        ref TCandidate candidate, // Candidate that receives the projected state.
        CancellationToken cancellationToken = default) => // Token the feedback operator can observe.
        _apply( // Produce the result of Apply from this expression.
            improvedSolution, // Supply improvedSolution as input 1 to _apply.
            ref candidate, // Pass the candidate solution to _apply.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
} // End the scope of the members that make up DelegateLamarckianFeedback.