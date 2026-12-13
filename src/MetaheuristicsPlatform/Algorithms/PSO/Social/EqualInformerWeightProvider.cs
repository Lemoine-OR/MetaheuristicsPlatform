namespace MetaheuristicsPlatform.Algorithms.PSO.Social;

/// <summary>Assigns the same relative weight to every informer.</summary>
public sealed class EqualInformerWeightProvider : IInformerWeightProvider
{
    private EqualInformerWeightProvider()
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
    {
        ArgumentNullException.ThrowIfNull(context); // Require the run state that accounts for evaluations and progress.

        if (weights.Length != informers.Length)
        {
            throw new ArgumentException(
                "Weight buffer length must equal informer count.",
                nameof(weights));
        }

        weights.Fill(1.0);
    }
}