namespace MetaheuristicsPlatform.Algorithms.TS; // Keep tabu search policies and trajectory implementations in the same family.

/// <summary>Computes a stable signature for a visited configuration.</summary>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
/// <param name="solution">Solution passed to the operation.</param>
/// <returns>The configuration signature.</returns>
public delegate ulong TabuSearchSolutionSignatureFactory<TSolution>( // Declare the input and result contract for TabuSearchSolutionSignatureFactory callbacks.
    in TSolution solution); // Solution passed to the operation.

/// <summary>
/// Delegate adapter for reactive-search configuration signatures.
/// </summary>
public sealed class DelegateTabuSearchSolutionSignatureProvider<TSolution> : // Keep the state and operations for DelegateTabuSearchSolutionSignatureProvider together.
    ITabuSearchSolutionSignatureProvider<TSolution> // Provide the ITabuSearchSolutionSignatureProvider<TSolution> contract through this implementation.
{ // Keep the implementation and owned state for DelegateTabuSearchSolutionSignatureProvider within this type.
    private readonly TabuSearchSolutionSignatureFactory<TSolution> _factory; // Keep the factory as state owned by this type.

    /// <summary>Creates an adapter around a caller-supplied callback.</summary>
    /// <param name="factory">Callback or factory used to create the requested run component.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public DelegateTabuSearchSolutionSignatureProvider( // Creates an adapter around a caller-supplied callback.
        TabuSearchSolutionSignatureFactory<TSolution> factory) // Callback or factory used to create the requested run component.
    { // Establish the initial state of DelegateTabuSearchSolutionSignatureProvider.
        _factory = factory ?? throw new ArgumentNullException(nameof(factory)); // Set the factory for later work on this path.
    } // Complete DelegateTabuSearchSolutionSignatureProvider construction after its initialization steps.

    /// <summary>Computes the domain-owned repetition key for a solution.</summary>
    /// <param name="solution">Visited solution whose configuration is represented.</param>
    /// <returns>The stable 64-bit configuration signature.</returns>
    public ulong GetSignature(in TSolution solution) => // Computes the domain-owned repetition key for a solution.
        _factory(in solution); // Produce the result of GetSignature from this expression.
} // End the scope of the members that make up DelegateTabuSearchSolutionSignatureProvider.
