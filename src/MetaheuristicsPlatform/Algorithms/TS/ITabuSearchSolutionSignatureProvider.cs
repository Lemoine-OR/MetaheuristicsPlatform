namespace MetaheuristicsPlatform.Algorithms.TS; // Keep tabu search policies and trajectory implementations in the same family.

/// <summary>
/// Computes a stable 64-bit signature for a visited solution.
/// </summary>
/// <remarks>
/// Reactive Tabu Search uses the signature as the key of the configuration-repetition
/// memory. The provider is domain-owned: equal configurations must return the same signature,
/// and applications that require exact collision freedom should encode or verify that property
/// in the provider rather than assuming that an arbitrary hash is injective.
/// </remarks>
public interface ITabuSearchSolutionSignatureProvider<TSolution> // Define the contract that implementations of ITabuSearchSolutionSignatureProvider must supply.
{ // Keep the implementation and owned state for ITabuSearchSolutionSignatureProvider within this type.
    /// <summary>Computes the domain-owned repetition key for a solution.</summary>
    /// <param name="solution">Visited solution whose configuration is represented.</param>
    /// <returns>The stable 64-bit configuration signature.</returns>
    ulong GetSignature(in TSolution solution); // Computes the domain-owned repetition key for a solution.
} // End the scope of the members that make up ITabuSearchSolutionSignatureProvider.
