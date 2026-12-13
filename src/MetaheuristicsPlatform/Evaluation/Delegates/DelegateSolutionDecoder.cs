namespace MetaheuristicsPlatform.Evaluation.Delegates;

/// <summary>Adapts a caller&apos;s decoding function to the evaluation pipeline.</summary>
/// <typeparam name="TCandidate">Candidate or encoding supplied to the operation.</typeparam>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
public sealed class DelegateSolutionDecoder<TCandidate, TSolution> :
    ISolutionDecoder<TCandidate, TSolution>
{
    private readonly SolutionDecoderDelegate<TCandidate, TSolution> _decode;

    /// <summary>Creates an adapter around a caller-supplied callback.</summary>
    /// <param name="decode">Delegate that maps a candidate into a solution.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public DelegateSolutionDecoder(
        SolutionDecoderDelegate<TCandidate, TSolution> decode)
    {
        _decode =
            decode ??
            throw new ArgumentNullException(
                nameof(decode));
    }

    /// <summary>Converts a candidate into a solution accepted by later evaluation stages.</summary>
    /// <param name="candidate">Search representation to decode.</param>
    /// <param name="cancellationToken">Token the decoding operation can observe.</param>
    /// <returns>The decoded solution.</returns>
    public TSolution Decode(
        TCandidate candidate,
        CancellationToken cancellationToken = default) =>
        _decode(
            candidate,
            cancellationToken);
}