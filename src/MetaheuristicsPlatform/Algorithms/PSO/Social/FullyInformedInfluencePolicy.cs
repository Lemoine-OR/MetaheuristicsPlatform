using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.PSO.Social;

/// <summary>
/// Fully Informed Particle Swarm (FIPS) attraction structure.
/// Every topology-defined informer contributes its personal-best position.
/// </summary>
/// <remarks>
/// Reference:
/// R. Mendes, J. Kennedy, J. Neves,
/// "The Fully Informed Particle Swarm: Simpler, Maybe Better",
/// IEEE Transactions on Evolutionary Computation 8(3), 204-210, 2004.
/// DOI: 10.1109/TEVC.2004.826074.
///
/// The total acceleration coefficient is distributed uniformly among the
/// particle's informers. Independent random multipliers are sampled per
/// informer and dimension.
/// </remarks>
public sealed class FullyInformedInfluencePolicy : IPsoInfluencePolicy
{ // Keep the implementation and owned state for FullyInformedInfluencePolicy within this type.
    /// <summary>Creates the policy with the supplied configuration.</summary>
    /// <param name="totalAccelerationCoefficient">Total acceleration assigned across informers.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public FullyInformedInfluencePolicy( // Creates the policy with the supplied configuration.
        double totalAccelerationCoefficient) // Total acceleration assigned across informers.
    { // Establish the initial state of FullyInformedInfluencePolicy.
        if (!double.IsFinite(totalAccelerationCoefficient) ||
            totalAccelerationCoefficient < 0.0)
        {
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(totalAccelerationCoefficient));
        }

        TotalAccelerationCoefficient =
            totalAccelerationCoefficient;
    } // Complete FullyInformedInfluencePolicy construction after its initialization steps.

    /// <summary>Total acceleration distributed across informers.</summary>
    public double TotalAccelerationCoefficient { get; } // Total acceleration distributed across informers.

    /// <summary>Metadata used to identify and classify the implementation.</summary>
    public PsoInfluenceDescriptor Descriptor { get; } = new()
    {
        Id = "fips-equal-informer",
        Name = "Fully Informed Particle Swarm (FIPS)",
        UsesOwnPersonalBest = false,
        UsesSingleNeighborhoodGuide = false,
        UsesAllInformers = true,
        IsPublishedExactStructure = true,
        Notes = "Equal coefficient allocation across topology-defined informers.",
        References = new[]
        {
            PsoSocialReferences.MendesKennedyNeves2004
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

        destination.Clear();

        double coefficientPerInformer =
            TotalAccelerationCoefficient / informers.Length;

        ReadOnlySpan<double> current =
            context.GetPosition(particle);

        foreach (int informer in informers)
        { // Handle the current informer from the input sequence.
            ReadOnlySpan<double> informerBest =
                context.GetPersonalBestPosition(informer);

            for (int d = 0; d < destination.Length; d++) // Visit each element of destination in index order.
            { // Process the current item selected by the d index.
                destination[d] +=
                    coefficientPerInformer *
                    random.NextDouble() *
                    (informerBest[d] - current[d]);
            } // Finish the current indexed update before advancing d.
        } // Finish the current informer before advancing the sequence.
    }
} // End the scope of the members that make up FullyInformedInfluencePolicy.