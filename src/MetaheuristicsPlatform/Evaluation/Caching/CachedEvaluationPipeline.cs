using MetaheuristicsPlatform.Evaluation.Instrumentation; // Bring the MetaheuristicsPlatform.Evaluation.Instrumentation contracts into scope for this file.
using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.

namespace MetaheuristicsPlatform.Evaluation.Caching; // Keep the following types in the MetaheuristicsPlatform.Evaluation.Caching namespace.

/// <summary>
/// Complete-outcome caching decorator for an evaluation pipeline.
/// </summary>
/// <typeparam name="TCandidate">Search representation submitted to evaluation.</typeparam>
/// <typeparam name="TSolution">Decoded solution stored in each cached outcome.</typeparam>
/// <typeparam name="TKey">Non-null identity used to compare candidates for reuse.</typeparam>
public sealed class CachedEvaluationPipeline<TCandidate, TSolution, TKey> : // Keep the state and operations for CachedEvaluationPipeline together.
    IEvaluationPipeline<TCandidate, TSolution> // Provide the IEvaluationPipeline<TCandidate, TSolution> contract through this implementation.
    where TKey : notnull // Require TKey to satisfy the operations used by this generic implementation.
{ // Keep the implementation and owned state for CachedEvaluationPipeline within this type.
    private readonly IEvaluationPipeline<TCandidate, TSolution> _inner; // Keep the inner as state owned by this type.
    private readonly IEvaluationCacheKeySelector<TCandidate, TKey> _keySelector; // Keep the key selector as state owned by this type.
    private readonly IEvaluationCache< // Keep the cache as state owned by this type.
        TKey, // Bind IEvaluationCache's generic slot 1 to TKey.
        EvaluationCacheEntry<TCandidate, TSolution>> _cache; // Bind IEvaluationCache's generic slot 2 to EvaluationCacheEntry<TCandidate, TSolution>.
    private readonly IEvaluationSnapshotCloner<TSolution> _solutionCloner; // Keep the solution cloner as state owned by this type.
    private readonly IEvaluationSnapshotCloner<TCandidate>? _candidateCloner; // Keep the candidate cloner as state owned by this type.
    private readonly IEvaluationPipelineMetricsSink? _metricsSink; // Keep the metrics sink as state owned by this type.

    /// <summary>Wraps a pipeline with outcome caching and ownership-safe snapshots.</summary>
    /// <param name="inner">Pipeline used on a cache miss.</param>
    /// <param name="keySelector">Selector that maps each pre-evaluation candidate to its cache identity.</param>
    /// <param name="cache">Storage for complete evaluation outcomes.</param>
    /// <param name="solutionCloner">Cloner used to isolate stored and returned solutions.</param>
    /// <param name="candidateCloner">Cloner required when Lamarckian feedback updates the candidate.</param>
    /// <param name="metricsSink">Optional observer of cache hits and misses.</param>
    /// <exception cref="ArgumentNullException">The pipeline, key selector, cache, or solution cloner is null.</exception>
    /// <exception cref="ArgumentException">The pipeline uses Lamarckian feedback and no candidate cloner is supplied.</exception>
    /// <remarks>Callers using concurrent evaluation must provide thread-safe dependencies. Equal keys must have reusable outcomes and equivalent feedback.</remarks>
    public CachedEvaluationPipeline( // Wraps a pipeline with outcome caching and ownership-safe snapshots.
        IEvaluationPipeline<TCandidate, TSolution> inner, // Pipeline used on a cache miss.
        IEvaluationCacheKeySelector<TCandidate, TKey> keySelector, // Selector that maps each pre-evaluation candidate to its cache identity.
        IEvaluationCache< // Storage for complete evaluation outcomes.
            TKey, // Storage for complete evaluation outcomes.
            EvaluationCacheEntry<TCandidate, TSolution>> cache, // Bind IEvaluationCache's generic slot 2 to EvaluationCacheEntry<TCandidate, TSolution>.
        IEvaluationSnapshotCloner<TSolution> solutionCloner, // Cloner used to isolate stored and returned solutions.
        IEvaluationSnapshotCloner<TCandidate>? candidateCloner = null, // Cloner required when Lamarckian feedback updates the candidate.
        IEvaluationPipelineMetricsSink? metricsSink = null) // Optional observer of cache hits and misses.
    { // Establish the initial state of CachedEvaluationPipeline.
        _inner = // Set the inner for later work on this path.
            inner ?? // Compute the next inner from the following expression.
            throw new ArgumentNullException( // Report the missing input before using it in this operation.
                nameof(inner)); // Use the value computed by nameof as an input to ArgumentNullException.

        _keySelector = // Set the key selector for later work on this path.
            keySelector ?? // Compute the next key selector from the following expression.
            throw new ArgumentNullException( // Report the missing input before using it in this operation.
                nameof(keySelector)); // Use the value computed by nameof as an input to ArgumentNullException.

        _cache = // Set the cache for later work on this path.
            cache ?? // Compute the next cache from the following expression.
            throw new ArgumentNullException( // Report the missing input before using it in this operation.
                nameof(cache)); // Use the value computed by nameof as an input to ArgumentNullException.

        _solutionCloner = // Update the solution snapshot policy for the current search step.
            solutionCloner ?? // Compute the next solution cloner from the following expression.
            throw new ArgumentNullException( // Report the missing input before using it in this operation.
                nameof(solutionCloner)); // Use the value computed by nameof as an input to ArgumentNullException.

        _candidateCloner = candidateCloner; // Set the candidate cloner for later work on this path.
        _metricsSink = metricsSink; // Set the metrics sink for later work on this path.

        if (inner.FeedbackMode == // Reject the invalid input or state before the remaining operation can use it.
                ImprovementFeedbackMode.Lamarckian && // Compare the preceding value against this reference.
            candidateCloner is null) // Require this additional condition before taking the guarded path.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Lamarckian caching requires an independent candidate snapshot cloner.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(candidateCloner)); // Use the value computed by nameof as an input to ArgumentException.
        } // Continue into the operation only when the guard permits it.
    } // Complete CachedEvaluationPipeline construction after its initialization steps.

    /// <summary>Gets the feedback policy of the underlying evaluation pipeline.</summary>
    public ImprovementFeedbackMode FeedbackMode => // Expose the feedback mode through this member.
        _inner.FeedbackMode; // Resolve the value returned as the feedback mode.

    /// <summary>Gets the evaluation scheduling characteristics declared by the underlying pipeline.</summary>
    public EvaluationCharacteristics // Expose the evaluation characteristics through this member.
        EvaluationCharacteristics => // Expose the evaluation characteristics value through the expression below.
        _inner.EvaluationCharacteristics; // Resolve the value returned as the evaluation characteristics.

    /// <summary>Gets the current count reported by the configured cache.</summary>
    public int CachedOutcomeCount => // Expose the cached outcome count through this member.
        _cache.Count; // Resolve the value returned as the cached outcome count.

    /// <summary>Evaluates or reuses the complete outcome associated with the candidate's key.</summary>
    /// <param name="candidate">Candidate used for lookup. A stored Lamarckian snapshot replaces it when available.</param>
    /// <param name="cancellationToken">Token checked before lookup and passed to a newly executed evaluation.</param>
    /// <returns>Fitness, an isolated solution snapshot, and the original evaluation flags.</returns>
    /// <exception cref="OperationCanceledException">Cancellation is observed during lookup or evaluation.</exception>
    public EvaluationPipelineResult<TSolution> Evaluate( // Evaluates or reuses the complete outcome associated with the candidate's key.
        ref TCandidate candidate, // Candidate used for lookup. A stored Lamarckian snapshot replaces it when available.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    { // Keep the evaluation state and temporary results scoped to this call.
        cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

        // Select the key before feedback can replace or modify the candidate.
        TKey key = // Keep the key local to the operation that uses it below.
            _keySelector.GetKey( // Compute key from the inputs supplied in the following call.
                candidate); // Pass the candidate solution to GetKey.

        TCandidate inputCandidate = // Keep the input candidate local to the operation that uses it below.
            candidate; // Keep candidate as the initial input candidate for this operation.

        EvaluationCacheLookup< // Keep the lookup local to the operation that uses it below.
            EvaluationCacheEntry<TCandidate, TSolution>> lookup = // Bind EvaluationCacheLookup's generic slot 1 to EvaluationCacheEntry<TCandidate, TSolution>.
            _cache.GetOrAdd( // Compute lookup from the inputs supplied in the following call.
                key, // Supply key as input 1 to GetOrAdd.
                _ => // Supply a callback that the enclosing operation invokes with its current input.
                    EvaluateAndSnapshot( // Supply the final input to EvaluateAndSnapshot before using its outcome.
                        inputCandidate, // Supply inputCandidate as input 1 to EvaluateAndSnapshot.
                        cancellationToken)); // Supply the caller's cancellation signal to the evaluation operation.

        if (lookup.IsHit) // Use the completed condition to select whether this branch may proceed.
        { // Keep the work that requires this condition separate from its alternative.
            _metricsSink?.RecordCacheHit(); // Record the cache hit when instrumentation is enabled.
        } // Finish the selected case before the common continuation.
        else // Select the alternative path when the preceding guard does not hold.
        { // Handle the complementary case after the preceding condition failed.
            _metricsSink?.RecordCacheMiss(); // Record the cache miss when instrumentation is enabled.
        } // Finish the alternative path before continuing.

        EvaluationCacheEntry<TCandidate, TSolution> entry = // Keep the entry local to the operation that uses it below.
            lookup.Value; // Read the current value into the local entry.

        // Replay feedback using a fresh clone so caller edits cannot mutate the stored candidate.
        if (entry.HasCandidateSnapshot) // Use the completed condition to select whether this branch may proceed.
        { // Keep the work that depends on this condition within the guarded path.
            candidate = // Update the candidate solution for the current search step.
                _candidateCloner!.Clone( // Capture a copy for use independently of subsequent updates.
                    entry.CandidateSnapshot); // Use entry's candidate snapshot as an input to Clone.
        } // Rejoin the enclosing operation after handling this condition.

        // Isolate the returned solution even when this lookup just populated the cache.
        TSolution returnedSolution = // Keep the returned solution local to the operation that uses it below.
            _solutionCloner.Clone( // Compute returned solution from the inputs supplied in the following call.
                entry.SolutionSnapshot); // Use entry's solution snapshot as an input to Clone.

        return new EvaluationPipelineResult<TSolution>( // Package this path's result using EvaluationPipelineResult<TSolution>.
            entry.Fitness, // Read the fitness value for EvaluationPipelineResult<TSolution>.
            returnedSolution, // Supply returnedSolution as input 2 to EvaluationPipelineResult<TSolution>.
            entry.WasRepaired, // Read the was repaired value for EvaluationPipelineResult<TSolution>.
            entry.WasImproved, // Read the was improved value for EvaluationPipelineResult<TSolution>.
            entry.FeedbackApplied); // Read the feedback applied value for EvaluationPipelineResult<TSolution>.
    } // Finish this evaluation path before returning control to the caller.

    /// <summary>Invokes the configured cache's clear operation.</summary>
    public void ClearCache() => // Invokes the configured cache's clear operation.
        _cache.Clear(); // Discard the previous contents before this storage is reused.

    private EvaluationCacheEntry<TCandidate, TSolution> // Complete the type arguments selected for EvaluationCacheEntry.
        EvaluateAndSnapshot( // Expose the result of evaluate and snapshot through the EvaluationCacheEntry<TCandidate, TSolution> contract.
            TCandidate inputCandidate, // Receive the input candidate through the TCandidate contract.
            CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Keep the evaluation state and temporary results scoped to this call.
        TCandidate workingCandidate = // Keep the working candidate local to the operation that uses it below.
            FeedbackMode == // Resolve working candidate using the condition that selects the appropriate value.
                ImprovementFeedbackMode.Lamarckian // Compare the preceding value against this reference.
                ? _candidateCloner!.Clone( // Use this value when the preceding condition holds.
                    inputCandidate) // Supply inputCandidate as input 1 to Clone.
                : inputCandidate; // Use this alternative when the preceding condition fails.

        EvaluationPipelineResult<TSolution> result = // Keep the result local to the operation that uses it below.
            _inner.Evaluate( // Compute result from the inputs supplied in the following call.
                ref workingCandidate, // Allow Evaluate to update workingCandidate in the caller's storage.
                cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        TSolution solutionSnapshot = // Keep the solution snapshot local to the operation that uses it below.
            _solutionCloner.Clone( // Compute solution snapshot from the inputs supplied in the following call.
                result.Solution); // Use result's solution as an input to Clone.

        bool hasCandidateSnapshot = // Keep the has candidate snapshot local to the operation that uses it below.
            FeedbackMode == // Provide the initial value for the has candidate snapshot.
            ImprovementFeedbackMode.Lamarckian; // Compare the preceding value against this reference.

        TCandidate candidateSnapshot = // Keep the candidate snapshot local to the operation that uses it below.
            hasCandidateSnapshot // Resolve candidate snapshot using the condition that selects the appropriate value.
                ? _candidateCloner!.Clone( // Use this value when the preceding condition holds.
                    workingCandidate) // Supply workingCandidate as input 1 to Clone.
                : default!; // Use this alternative when the preceding condition fails.

        return new EvaluationCacheEntry<TCandidate, TSolution>( // Package this path's result using EvaluationCacheEntry<TCandidate, TSolution>.
            result.Fitness, // Read the fitness value for EvaluationCacheEntry<TCandidate, TSolution>.
            solutionSnapshot, // Supply solutionSnapshot as input 2 to EvaluationCacheEntry<TCandidate, TSolution>.
            candidateSnapshot, // Supply candidateSnapshot as input 3 to EvaluationCacheEntry<TCandidate, TSolution>.
            hasCandidateSnapshot, // Supply hasCandidateSnapshot as input 4 to EvaluationCacheEntry<TCandidate, TSolution>.
            result.WasRepaired, // Read the was repaired value for EvaluationCacheEntry<TCandidate, TSolution>.
            result.WasImproved, // Read the was improved value for EvaluationCacheEntry<TCandidate, TSolution>.
            result.FeedbackApplied); // Read the feedback applied value for EvaluationCacheEntry<TCandidate, TSolution>.
    } // Finish this evaluation path before returning control to the caller.
} // End the scope of the members that make up CachedEvaluationPipeline.