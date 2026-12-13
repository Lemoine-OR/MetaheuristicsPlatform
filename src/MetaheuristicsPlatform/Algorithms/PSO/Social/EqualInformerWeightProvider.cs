namespace MetaheuristicsPlatform.Algorithms.PSO.Social; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Social namespace.

/// <summary>Assigns the same relative weight to every informer.</summary>
public sealed class EqualInformerWeightProvider : IInformerWeightProvider // Provide the IInformerWeightProvider contract through EqualInformerWeightProvider.
{ // Keep the implementation and owned state for EqualInformerWeightProvider within this type.
    private EqualInformerWeightProvider() // Initialize a EqualInformerWeightProvider with the state supplied by its caller.
    { // Establish the initial state of EqualInformerWeightProvider.
    } // Complete EqualInformerWeightProvider construction after its initialization steps.

    /// <summary>Shared instance exposed by the component.</summary>
    public static EqualInformerWeightProvider Instance { get; } = new(); // Shared instance exposed by the component.

    /// <summary>Writes weights for the selected informers into caller-supplied storage.</summary>
    /// <param name="particle">Index of the particle being processed.</param>
    /// <param name="context">Search state used by this operation.</param>
    /// <param name="informers">Indices of the particles informing this update.</param>
    /// <param name="weights">Weights used or written by the operation.</param>
    public void GetWeights( // Writes weights for the selected informers into caller-supplied storage.
        int particle, // Index of the particle being processed.
        PsoSocialContext context, // Search state used by this operation.
        ReadOnlySpan<int> informers, // Indices of the particles informing this update.
        Span<double> weights) // Weights used or written by the operation.
    { // Resolve the requested value from the available inputs and state.
        ArgumentNullException.ThrowIfNull(context); // Require the run state that accounts for evaluations and progress.

        if (weights.Length != informers.Length) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Weight buffer length must equal informer count.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(weights)); // Use the value computed by nameof as an input to ArgumentException.
        } // Continue into the operation only when the guard permits it.

        weights.Fill(1.0); // Initialize the selected region with a uniform value.
    } // End the lookup after resolving the requested value or its failure path.
} // End the scope of the members that make up EqualInformerWeightProvider.