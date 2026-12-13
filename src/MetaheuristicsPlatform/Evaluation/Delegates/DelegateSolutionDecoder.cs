namespace MetaheuristicsPlatform.Evaluation.Delegates;

public sealed class DelegateSolutionDecoder<TCandidate, TSolution> :
    ISolutionDecoder<TCandidate, TSolution>
{
    private readonly SolutionDecoderDelegate<TCandidate, TSolution> _decode;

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