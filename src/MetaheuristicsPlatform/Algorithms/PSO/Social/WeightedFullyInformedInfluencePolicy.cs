using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.PSO.Social;

/// <summary>
/// Generic weighted fully-informed attraction.
/// </summary>
/// <remarks>
/// This reusable mechanism is intentionally not named SFIPSO.
/// Exact SFIPSO requires additional population-state and topology-construction
/// mechanisms from Zhang &amp; Yi (2011).
/// </remarks>
public sealed class WeightedFullyInformedInfluencePolicy : IPsoInfluencePolicy
{ // Keep the implementation and owned state for WeightedFullyInformedInfluencePolicy within this type.
    private readonly IInformerWeightProvider _weightProvider;

    /// <summary>Creates the policy with the supplied configuration.</summary>
    /// <param name="totalAccelerationCoefficient">Total acceleration assigned across informers.</param>
    /// <param name="weightProvider">Component that supplies individual informer weights.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public WeightedFullyInformedInfluencePolicy( // Creates the policy with the supplied configuration.
        double totalAccelerationCoefficient, // Total acceleration assigned across informers.
        IInformerWeightProvider weightProvider) // Component that supplies individual informer weights.
    { // Establish the initial state of WeightedFullyInformedInfluencePolicy.
        if (!double.IsFinite(totalAccelerationCoefficient) ||
            totalAccelerationCoefficient < 0.0)
        {
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(totalAccelerationCoefficient));
        }

        TotalAccelerationCoefficient =
            totalAccelerationCoefficient;

        _weightProvider = weightProvider ??
            throw new ArgumentNullException(
                nameof(weightProvider));
    } // Complete WeightedFullyInformedInfluencePolicy construction after its initialization steps.

    /// <summary>Total acceleration distributed across informers.</summary>
    public double TotalAccelerationCoefficient { get; } // Total acceleration distributed across informers.

    /// <summary>Metadata used to identify and classify the implementation.</summary>
    public PsoInfluenceDescriptor Descriptor { get; } = new()
    {
        Id = "weighted-fully-informed-generic",
        Name = "Weighted Fully Informed (Generic)",
        UsesOwnPersonalBest = false,
        UsesSingleNeighborhoodGuide = false,
        UsesAllInformers = true,
        IsPublishedExactStructure = false,
        Notes = "Reusable weighted informer mechanism. Not the exact SFIPSO algorithm.",
        References = new[]
        {
            PsoSocialReferences.MendesKennedyNeves2004,
            PsoSocialReferences.ZhangYi2011
        }
    };

    /// <summary>Writes the social attraction contribution for a particle into caller-supplied storage.</summary>
    /// <param name="particle">Index of the particle being processed.</param>
    /// <param name="context">Search state used by this operation.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <param name="destination">Caller-owned buffer receiving the computed values.</param>
    public void ComputeAttraction( // Writes the social attraction contribution for a particle into caller-supplied storage.
        int particle, // Index of the particle being processed.
        PsoSocialContext context, // Search state used by this operation.
        IRandomSource random, // Run-owned random source available to the operation.
        Span<double> destination) // Caller-owned buffer receiving the computed values.
    {
        ArgumentNullException.ThrowIfNull(context); // Require the run state that accounts for evaluations and progress.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        if (destination.Length != context.Dimension)
        {
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                $"Expected destination dimension {context.Dimension}, " +
                $"received {destination.Length}.",
                nameof(destination));
        }

        ReadOnlySpan<int> informers =
            context.Graph.GetNeighbors(particle);

        if (informers.IsEmpty)
        {
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                $"Particle {particle} has no informers.");
        }

        Span<double> weights =
            informers.Length <= 128
                ? stackalloc double[informers.Length]
                : new double[informers.Length];

        _weightProvider.GetWeights(
            particle,
            context,
            informers,
            weights);

        double totalWeight = 0.0;

        for (int i = 0; i < weights.Length; i++) // Visit each element of weights in index order.
        { // Process the current item selected by the i index.
            double weight = weights[i];

            if (!double.IsFinite(weight) ||
                weight < 0.0)
            {
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Informer weights must be finite and non-negative.");
            }

            totalWeight += weight;
        } // Finish the current indexed update before advancing i.

        if (!(totalWeight > 0.0) ||
            !double.IsFinite(totalWeight))
        {
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "At least one strictly positive finite informer weight is required.");
        }

        destination.Clear();

        ReadOnlySpan<double> current =
            context.GetPosition(particle);

        for (int informerIndex = 0;
             informerIndex < informers.Length;
             informerIndex++)
        { // Process the current item selected by the informerIndex index.
            double normalizedCoefficient =
                TotalAccelerationCoefficient *
                (weights[informerIndex] / totalWeight);

            if (normalizedCoefficient == 0.0)
            {
                continue;
            }

            ReadOnlySpan<double> informerBest =
                context.GetPersonalBestPosition(
                    informers[informerIndex]);

            for (int d = 0;
                 d < destination.Length;
                 d++)
            { // Process the current item selected by the d index.
                destination[d] +=
                    normalizedCoefficient *
                    random.NextDouble() *
                    (informerBest[d] - current[d]);
            } // Finish the current indexed update before advancing d.
        } // Finish the current indexed update before advancing informerIndex.
    }
} // End the scope of the members that make up WeightedFullyInformedInfluencePolicy.