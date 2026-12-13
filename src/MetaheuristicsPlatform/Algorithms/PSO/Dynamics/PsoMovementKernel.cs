using System.Runtime.CompilerServices;
using MetaheuristicsPlatform.Algorithms.PSO.Execution;
using MetaheuristicsPlatform.Algorithms.PSO.Social;
using MetaheuristicsPlatform.Algorithms.PSO.State;
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.PSO.Dynamics;

/// <summary>
/// Fused particle movement kernels for built-in PSO influence policies.
/// </summary>
internal static class PsoMovementKernel
{ // Keep the implementation and owned state for PsoMovementKernel within this type.
    internal static void UpdateRange(
        int start,
        int end,
        PsoSwarmBuffers buffers,
        PsoSocialContext socialContext,
        IPsoInfluencePolicy influencePolicy,
        PsoVelocityCoefficients dynamics,
        PsoParticleRandomStreams randomStreams,
        int[] neighborhoodBestGuides,
        ReadOnlySpan<double> lowerBounds,
        ReadOnlySpan<double> upperBounds,
        ReadOnlySpan<double> velocityLimits,
        PsoBoundaryHandling boundaryHandling,
        double[] attractionScratch)
    { // Keep the intermediate state for UpdateRange local to this update.
        for (int particle = start;
             particle < end;
             particle++)
        { // Process the current item selected by the particle index.
            if (influencePolicy is
                CanonicalBestInfluencePolicy canonical)
            {
                UpdateCanonical(
                    particle,
                    buffers,
                    socialContext,
                    canonical,
                    dynamics,
                    randomStreams.Get(particle),
                    neighborhoodBestGuides[particle],
                    lowerBounds,
                    upperBounds,
                    velocityLimits,
                    boundaryHandling);

                continue;
            }

            if (influencePolicy is
                FullyInformedInfluencePolicy fips)
            {
                UpdateFips(
                    particle,
                    buffers,
                    socialContext,
                    fips,
                    dynamics,
                    randomStreams.Get(particle),
                    lowerBounds,
                    upperBounds,
                    velocityLimits,
                    boundaryHandling);

                continue;
            }

            Span<double> attraction =
                attractionScratch.AsSpan(
                    particle * buffers.Dimension,
                    buffers.Dimension);

            influencePolicy.ComputeAttraction(
                particle,
                socialContext,
                randomStreams.Get(particle),
                attraction);

            ApplyAttraction(
                particle,
                buffers,
                attraction,
                dynamics,
                lowerBounds,
                upperBounds,
                velocityLimits,
                boundaryHandling);
        } // Finish the current indexed update before advancing particle.
    } // Finish the update before the next search step observes the resulting state.

    private static void UpdateCanonical(
        int particle,
        PsoSwarmBuffers buffers,
        PsoSocialContext context,
        CanonicalBestInfluencePolicy policy,
        PsoVelocityCoefficients dynamics,
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        int guide,
        ReadOnlySpan<double> lowerBounds,
        ReadOnlySpan<double> upperBounds,
        ReadOnlySpan<double> velocityLimits,
        PsoBoundaryHandling boundaryHandling)
    { // Keep the intermediate state for UpdateCanonical local to this update.
        Span<double> position =
            buffers.GetPosition(particle);

        Span<double> velocity =
            buffers.GetVelocity(particle);

        ReadOnlySpan<double> personalBest =
            context.GetPersonalBestPosition(
                particle);

        ReadOnlySpan<double> guideBest =
            context.GetPersonalBestPosition(
                guide);

        for (int d = 0;
             d < position.Length;
             d++)
        { // Process the current item selected by the d index.
            double attraction =
                policy.CognitiveCoefficient *
                    random.NextDouble() *
                    (personalBest[d] -
                     position[d]) +
                policy.SocialCoefficient *
                    random.NextDouble() *
                    (guideBest[d] -
                     position[d]);

            double nextVelocity =
                dynamics.PreviousVelocityMultiplier *
                    velocity[d] +
                dynamics.AttractionMultiplier *
                    attraction;

            nextVelocity =
                LimitVelocity(
                    nextVelocity,
                    velocityLimits,
                    d);

            double nextPosition =
                position[d] +
                nextVelocity;

            ApplyBoundary(
                ref nextPosition,
                ref nextVelocity,
                lowerBounds[d],
                upperBounds[d],
                boundaryHandling);

            velocity[d] = nextVelocity;
            position[d] = nextPosition;
        } // Finish the current indexed update before advancing d.
    } // Finish the update before the next search step observes the resulting state.

    private static void UpdateFips(
        int particle,
        PsoSwarmBuffers buffers,
        PsoSocialContext context,
        FullyInformedInfluencePolicy policy,
        PsoVelocityCoefficients dynamics,
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        ReadOnlySpan<double> lowerBounds,
        ReadOnlySpan<double> upperBounds,
        ReadOnlySpan<double> velocityLimits,
        PsoBoundaryHandling boundaryHandling)
    { // Keep the intermediate state for UpdateFips local to this update.
        Span<double> position =
            buffers.GetPosition(particle);

        Span<double> velocity =
            buffers.GetVelocity(particle);

        ReadOnlySpan<int> informers =
            context.Graph.GetNeighbors(particle);

        if (informers.IsEmpty)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                $"Particle {particle} has no informers.");
        } // Continue into the operation only when the guard permits it.

        double coefficient =
            policy.TotalAccelerationCoefficient /
            informers.Length;

        for (int d = 0;
             d < position.Length;
             d++)
        { // Process the current item selected by the d index.
            double current =
                position[d];

            double attraction = 0.0;

            foreach (int informer in informers)
            { // Handle the current informer from the input sequence.
                ReadOnlySpan<double> informerBest =
                    context.GetPersonalBestPosition(
                        informer);

                attraction +=
                    coefficient *
                    random.NextDouble() *
                    (informerBest[d] -
                     current);
            } // Finish the current informer before advancing the sequence.

            double nextVelocity =
                dynamics.PreviousVelocityMultiplier *
                    velocity[d] +
                dynamics.AttractionMultiplier *
                    attraction;

            nextVelocity =
                LimitVelocity(
                    nextVelocity,
                    velocityLimits,
                    d);

            double nextPosition =
                current +
                nextVelocity;

            ApplyBoundary(
                ref nextPosition,
                ref nextVelocity,
                lowerBounds[d],
                upperBounds[d],
                boundaryHandling);

            velocity[d] = nextVelocity;
            position[d] = nextPosition;
        } // Finish the current indexed update before advancing d.
    } // Finish the update before the next search step observes the resulting state.

    private static void ApplyAttraction(
        int particle,
        PsoSwarmBuffers buffers,
        ReadOnlySpan<double> attraction,
        PsoVelocityCoefficients dynamics,
        ReadOnlySpan<double> lowerBounds,
        ReadOnlySpan<double> upperBounds,
        ReadOnlySpan<double> velocityLimits,
        PsoBoundaryHandling boundaryHandling)
    {
        Span<double> position =
            buffers.GetPosition(particle);

        Span<double> velocity =
            buffers.GetVelocity(particle);

        for (int d = 0;
             d < position.Length;
             d++)
        { // Process the current item selected by the d index.
            double nextVelocity =
                dynamics.PreviousVelocityMultiplier *
                    velocity[d] +
                dynamics.AttractionMultiplier *
                    attraction[d];

            nextVelocity =
                LimitVelocity(
                    nextVelocity,
                    velocityLimits,
                    d);

            double nextPosition =
                position[d] +
                nextVelocity;

            ApplyBoundary(
                ref nextPosition,
                ref nextVelocity,
                lowerBounds[d],
                upperBounds[d],
                boundaryHandling);

            velocity[d] = nextVelocity;
            position[d] = nextPosition;
        } // Finish the current indexed update before advancing d.
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static double LimitVelocity(
        double velocity,
        ReadOnlySpan<double> limits,
        int dimension)
    {
        if (limits.IsEmpty)
        {
            return velocity;
        }

        double limit = limits[dimension];

        return Math.Clamp(
            velocity,
            -limit,
            limit);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ApplyBoundary(
        ref double position,
        ref double velocity,
        double lower,
        double upper,
        PsoBoundaryHandling policy)
    {
        if (position >= lower &&
            position <= upper)
        {
            return;
        }

        switch (policy)
        {
            case PsoBoundaryHandling.None:
                return;

            case PsoBoundaryHandling.Clamp:
                position =
                    Math.Clamp( // Project the value into the lower and upper limits supplied below.
                        position,
                        lower,
                        upper);
                return;

            case PsoBoundaryHandling.ClampAndZeroVelocity:
                position =
                    Math.Clamp( // Project the value into the lower and upper limits supplied below.
                        position,
                        lower,
                        upper);
                velocity = 0.0;
                return;

            case PsoBoundaryHandling.Reflect:
                Reflect(
                    ref position,
                    ref velocity,
                    lower,
                    upper);
                return;

            default:
                throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                    nameof(policy));
        }
    }

    private static void Reflect(
        ref double position,
        ref double velocity,
        double lower,
        double upper)
    {
        double width =
            upper - lower;

        if (!(width > 0.0))
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Search-space width must be strictly positive.");
        } // Continue into the operation only when the guard permits it.

        double period =
            2.0 * width;

        double shifted =
            (position - lower) %
            period;

        if (shifted < 0.0)
        {
            shifted += period;
        }

        if (shifted <= width)
        {
            position =
                lower + shifted;
        }
        else
        { // Handle the complementary case after the preceding condition failed.
            position =
                upper -
                (shifted - width);
        }

        // Reflection changes the direction of travel at the boundary.
        velocity = -velocity;
    }
} // End the scope of the members that make up PsoMovementKernel.