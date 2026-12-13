namespace MetaheuristicsPlatform.Evaluation.Delegates; // Keep the following types in the MetaheuristicsPlatform.Evaluation.Delegates namespace.

/// <summary>Maps a search candidate to a decoded solution.</summary>
/// <typeparam name="TCandidate">Candidate or encoding supplied to the operation.</typeparam>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
/// <param name="candidate">Candidate considered by the operation.</param>
/// <param name="cancellationToken">Token the operation may observe for cancellation.</param>
/// <returns>The decoded solution.</returns>
public delegate TSolution SolutionDecoderDelegate<in TCandidate, out TSolution>( // Declare the input and result contract for SolutionDecoderDelegate callbacks.
    TCandidate candidate, // Candidate considered by the operation.
    CancellationToken cancellationToken); // Token the operation may observe for cancellation.

/// <summary>
/// Compatibility delegate for mutable reference-type solutions.
/// </summary>
/// <remarks>
/// For value-type solutions use <see cref="RefSolutionMutationDelegate{TSolution}"/>
/// so changes propagate to the pipeline.
/// </remarks>
public delegate bool SolutionMutationDelegate<in TSolution>( // Declare the input and result contract for SolutionMutationDelegate callbacks.
    TSolution solution, // Use the solution representation supplied by the caller.
    CancellationToken cancellationToken); // Receive the cancellation signal owned by the caller.

/// <summary>
/// Mutation delegate with correct replacement semantics for both classes and structs.
/// </summary>
public delegate bool RefSolutionMutationDelegate<TSolution>( // Declare the input and result contract for RefSolutionMutationDelegate callbacks.
    ref TSolution solution, // Allow this operation to update the caller's incumbent solution reference or value.
    CancellationToken cancellationToken); // Receive the cancellation signal owned by the caller.

/// <summary>Computes the objective value of a decoded solution.</summary>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
/// <param name="solution">Solution passed to the operation.</param>
/// <param name="cancellationToken">Token the operation may observe for cancellation.</param>
/// <returns>The objective value of the decoded solution.</returns>
public delegate double SolutionEvaluatorDelegate<in TSolution>( // Declare the input and result contract for SolutionEvaluatorDelegate callbacks.
    TSolution solution, // Solution passed to the operation.
    CancellationToken cancellationToken); // Token the operation may observe for cancellation.

/// <summary>Projects an improved decoded solution back into the candidate.</summary>
/// <typeparam name="TCandidate">Candidate or encoding supplied to the operation.</typeparam>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
/// <param name="solution">Solution passed to the operation.</param>
/// <param name="candidate">Candidate considered by the operation.</param>
/// <param name="cancellationToken">Token the operation may observe for cancellation.</param>
public delegate void LamarckianFeedbackDelegate<TCandidate, in TSolution>( // Declare the input and result contract for LamarckianFeedbackDelegate callbacks.
    TSolution solution, // Solution passed to the operation.
    ref TCandidate candidate, // Candidate considered by the operation.
    CancellationToken cancellationToken); // Token the operation may observe for cancellation.