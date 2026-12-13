namespace MetaheuristicsPlatform.Evaluation; // Keep the following types in the MetaheuristicsPlatform.Evaluation namespace.

/// <summary>Decodes a metaheuristic candidate/encoding into a problem solution.</summary>
/// <typeparam name="TCandidate">Search representation accepted by the decoder.</typeparam>
/// <typeparam name="TSolution">Problem representation produced by decoding.</typeparam>
public interface ISolutionDecoder<in TCandidate, out TSolution> // Define the contract that implementations of ISolutionDecoder must supply.
{ // Keep the implementation and owned state for ISolutionDecoder within this type.
    /// <summary>Converts a candidate into a solution accepted by later evaluation stages.</summary>
    /// <param name="candidate">Search representation to decode.</param>
    /// <param name="cancellationToken">Token the decoding operation can observe.</param>
    /// <returns>The decoded solution.</returns>
    TSolution Decode( // Converts a candidate into a solution accepted by later evaluation stages.
        TCandidate candidate, // Search representation to decode.
        CancellationToken cancellationToken = default); // Token the decoding operation can observe.
} // End the scope of the members that make up ISolutionDecoder.