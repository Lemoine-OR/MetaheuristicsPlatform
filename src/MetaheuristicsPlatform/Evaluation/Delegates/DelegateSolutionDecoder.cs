namespace MetaheuristicsPlatform.Evaluation.Delegates; // Keep the following types in the MetaheuristicsPlatform.Evaluation.Delegates namespace.

/// <summary>Adapts a caller&apos;s decoding function to the evaluation pipeline.</summary>
/// <typeparam name="TCandidate">Candidate or encoding supplied to the operation.</typeparam>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
public sealed class DelegateSolutionDecoder<TCandidate, TSolution> : // Keep the state and operations for DelegateSolutionDecoder together.
    ISolutionDecoder<TCandidate, TSolution> // Provide the ISolutionDecoder<TCandidate, TSolution> contract through this implementation.
{ // Keep the implementation and owned state for DelegateSolutionDecoder within this type.
    private readonly SolutionDecoderDelegate<TCandidate, TSolution> _decode; // Keep the decode as state owned by this type.

    /// <summary>Creates an adapter around a caller-supplied callback.</summary>
    /// <param name="decode">Delegate that maps a candidate into a solution.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public DelegateSolutionDecoder( // Creates an adapter around a caller-supplied callback.
        SolutionDecoderDelegate<TCandidate, TSolution> decode) // Delegate that maps a candidate into a solution.
    { // Establish the initial state of DelegateSolutionDecoder.
        _decode = // Set the decode for later work on this path.
            decode ?? // Compute the next decode from the following expression.
            throw new ArgumentNullException( // Report the missing input before using it in this operation.
                nameof(decode)); // Use the value computed by nameof as an input to ArgumentNullException.
    } // Complete DelegateSolutionDecoder construction after its initialization steps.

    /// <summary>Converts a candidate into a solution accepted by later evaluation stages.</summary>
    /// <param name="candidate">Search representation to decode.</param>
    /// <param name="cancellationToken">Token the decoding operation can observe.</param>
    /// <returns>The decoded solution.</returns>
    public TSolution Decode( // Converts a candidate into a solution accepted by later evaluation stages.
        TCandidate candidate, // Search representation to decode.
        CancellationToken cancellationToken = default) => // Token the decoding operation can observe.
        _decode( // Produce the result of Decode from this expression.
            candidate, // Pass the candidate solution to _decode.
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.
} // End the scope of the members that make up DelegateSolutionDecoder.