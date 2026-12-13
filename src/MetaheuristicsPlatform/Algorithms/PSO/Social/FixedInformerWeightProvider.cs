namespace MetaheuristicsPlatform.Algorithms.PSO.Social; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Social namespace.

/// <summary>
/// Uses caller-supplied per-particle informer weights.
/// Intended for experiments and custom algorithms.
/// </summary>
public sealed class FixedInformerWeightProvider : IInformerWeightProvider // Provide the IInformerWeightProvider contract through FixedInformerWeightProvider.
{ // Keep the implementation and owned state for FixedInformerWeightProvider within this type.
    private readonly Func<int, int, double> _weight; // Keep the weight as state owned by this type.

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="weight">Fixed weight supplied by the informer policy.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public FixedInformerWeightProvider( // Initializes the component with the supplied settings.
        Func<int, int, double> weight) // Fixed weight supplied by the informer policy.
    { // Establish the initial state of FixedInformerWeightProvider.
        _weight = weight ?? // Update the configured weight data for the current search step.
            throw new ArgumentNullException(nameof(weight)); // Supply the fallback when the preferred value is unavailable.
    } // Complete FixedInformerWeightProvider construction after its initialization steps.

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

        for (int i = 0; i < informers.Length; i++) // Visit each element of informers in index order.
        { // Process the current item selected by the i index.
            double value = _weight( // Keep the value local to the operation that uses it below.
                particle, // Pass the index of the particle being processed to _weight.
                informers[i]); // Pass the selected entry from informers to _weight.

            if (!double.IsFinite(value) || // Reject the invalid input or state before the remaining operation can use it.
                value < 0.0) // Allow this final alternative to satisfy the branch condition.
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Informer weights must be finite and non-negative."); // Supply this fixed value at argument 1 of InvalidOperationException.
            } // Keep the validation failure inside the guard condition.

            weights[i] = value; // Write the indexed entry from the configured weight data into its indexed slot.
        } // Finish the current indexed update before advancing i.
    } // End the lookup after resolving the requested value or its failure path.
} // End the scope of the members that make up FixedInformerWeightProvider.