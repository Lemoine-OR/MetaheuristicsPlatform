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
        for (int particle = start; // Process the particle at the current swarm index.
             particle < end;
             particle++) // Advance the index of the particle being processed after accounting for the current item.
        { // Process the current item selected by the particle index.
            if (influencePolicy is
                CanonicalBestInfluencePolicy canonical)
            {
                UpdateCanonical(
                    particle, // Pass the index of the particle being processed to UpdateCanonical.
                    buffers, // Pass the search workspace to UpdateCanonical.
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
                    particle, // Pass the index of the particle being processed to UpdateFips.
                    buffers, // Pass the search workspace to UpdateFips.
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
                    particle * buffers.Dimension, // Use the index of the particle being processed in the multiplicative term.
                    buffers.Dimension); // Pass the number of decision coordinates to AsSpan.

            influencePolicy.ComputeAttraction(
                particle, // Pass the index of the particle being processed to ComputeAttraction.
                socialContext,
                randomStreams.Get(particle),
                attraction);

            ApplyAttraction(
                particle, // Pass the index of the particle being processed to the update or repair operation.
                buffers, // Pass the search workspace to the update or repair operation.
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

        Span<double> velocity = // Compute the particle velocity data once for the operations that follow.
            buffers.GetVelocity(particle); // Compute the particle velocity data using the operation and inputs below.

        ReadOnlySpan<double> personalBest = // Compute the particle's historical best state once for the operations that follow.
            context.GetPersonalBestPosition( // Compute the particle's historical best state using the operation and inputs below.
                particle); // Pass the index of the particle being processed to GetPersonalBestPosition.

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
                    velocity[d] + // Use the indexed entry from the particle velocity data in the multiplicative term.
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

            velocity[d] = nextVelocity; // Write the indexed entry from the particle velocity data into its indexed slot.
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

        Span<double> velocity = // Compute the particle velocity data once for the operations that follow.
            buffers.GetVelocity(particle); // Compute the particle velocity data using the operation and inputs below.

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
            double current = // Read the incumbent solution from the relevant indexed position.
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
                     current); // Use the incumbent solution as the reference being subtracted.
            } // Finish the current informer before advancing the sequence.

            double nextVelocity =
                dynamics.PreviousVelocityMultiplier *
                    velocity[d] + // Use the indexed entry from the particle velocity data in the multiplicative term.
                dynamics.AttractionMultiplier *
                    attraction;

            nextVelocity =
                LimitVelocity(
                    nextVelocity,
                    velocityLimits,
                    d);

            double nextPosition =
                current + // Include the incumbent solution as an additive contribution.
                nextVelocity;

            ApplyBoundary(
                ref nextPosition,
                ref nextVelocity,
                lowerBounds[d],
                upperBounds[d],
                boundaryHandling);

            velocity[d] = nextVelocity; // Write the indexed entry from the particle velocity data into its indexed slot.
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
    { // Apply the proposed operation to the supplied candidate or state.
        Span<double> position =
            buffers.GetPosition(particle);

        Span<double> velocity = // Compute the particle velocity data once for the operations that follow.
            buffers.GetVelocity(particle); // Compute the particle velocity data using the operation and inputs below.

        for (int d = 0;
             d < position.Length;
             d++)
        { // Process the current item selected by the d index.
            double nextVelocity =
                dynamics.PreviousVelocityMultiplier *
                    velocity[d] + // Use the indexed entry from the particle velocity data in the multiplicative term.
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

            velocity[d] = nextVelocity; // Write the indexed entry from the particle velocity data into its indexed slot.
            position[d] = nextPosition;
        } // Finish the current indexed update before advancing d.
    } // End the update before the surrounding search consumes the resulting state.

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static double LimitVelocity(
        double velocity,
        ReadOnlySpan<double> limits,
        int dimension) // Use the coordinate count of the representation processed by this operation.
    { // Prepare the local state needed to produce the result of LimitVelocity.
        if (limits.IsEmpty)
        {
            return velocity; // Return the particle velocity data to the caller.
        }

        double limit = limits[dimension];

        return Math.Clamp(
            velocity, // Pass the particle velocity data to Clamp.
            -limit,
            limit);
    } // End LimitVelocity after resolving its result or failure path.

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ApplyBoundary(
        ref double position,
        ref double velocity,
        double lower,
        double upper,
        PsoBoundaryHandling policy)
    { // Apply the proposed operation to the supplied candidate or state.
        if (position >= lower &&
            position <= upper)
        {
            return;
        }

        switch (policy)
        { // Dispatch the work using the requested mode or representation.
            case PsoBoundaryHandling.None:
                return;

            case PsoBoundaryHandling.Clamp:
                position =
                    Math.Clamp( // Project the value into the lower and upper limits supplied below.
                        position,
                        lower, // Pass the lower bound to Clamp.
                        upper); // Pass the upper bound to Clamp.
                return;

            case PsoBoundaryHandling.ClampAndZeroVelocity:
                position =
                    Math.Clamp( // Project the value into the lower and upper limits supplied below.
                        position,
                        lower, // Pass the lower bound to Clamp.
                        upper); // Pass the upper bound to Clamp.
                velocity = 0.0;
                return;

            case PsoBoundaryHandling.Reflect:
                Reflect(
                    ref position,
                    ref velocity, // Pass the particle velocity data to Reflect.
                    lower, // Pass the lower bound to Reflect.
                    upper); // Pass the upper bound to Reflect.
                return;

            default: // Handle values not matched by any explicit case.
                throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                    nameof(policy));
        } // Rejoin the common path after the selected case finishes.
    } // End the update before the surrounding search consumes the resulting state.

    private static void Reflect(
        ref double position,
        ref double velocity,
        double lower,
        double upper)
    { // Limit intermediate state for Reflect to the current operation.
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
        { // Keep the work that requires this condition separate from its alternative.
            position =
                lower + shifted; // Include the lower bound as an additive contribution.
        } // Finish the selected case before the common continuation.
        else
        { // Handle the complementary case after the preceding condition failed.
            position =
                upper -
                (shifted - width);
        } // Finish the alternative path before continuing.

        // Reflection changes the direction of travel at the boundary.
        velocity = -velocity; // Update the particle velocity data for the current search step.
    } // Return control to the caller after Reflect completes.
} // End the scope of the members that make up PsoMovementKernel.