using System.Runtime.CompilerServices; // Bring the System.Runtime.CompilerServices contracts into scope for this file.
using MetaheuristicsPlatform.Algorithms.PSO.Execution; // Bring the MetaheuristicsPlatform.Algorithms.PSO.Execution contracts into scope for this file.
using MetaheuristicsPlatform.Algorithms.PSO.Social; // Bring the MetaheuristicsPlatform.Algorithms.PSO.Social contracts into scope for this file.
using MetaheuristicsPlatform.Algorithms.PSO.State; // Bring the MetaheuristicsPlatform.Algorithms.PSO.State contracts into scope for this file.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.PSO.Dynamics; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Dynamics namespace.

/// <summary>
/// Fused particle movement kernels for built-in PSO influence policies.
/// </summary>
internal static class PsoMovementKernel // Keep the state and operations for PsoMovementKernel together.
{ // Keep the implementation and owned state for PsoMovementKernel within this type.
    internal static void UpdateRange( // Apply the next range update within this operation.
        int start, // Receive the start through the int contract.
        int end, // Receive the end through the int contract.
        PsoSwarmBuffers buffers, // Use the search workspace supplied by the caller.
        PsoSocialContext socialContext, // Receive the social context through the PsoSocialContext contract.
        IPsoInfluencePolicy influencePolicy, // Receive the influence policy through the IPsoInfluencePolicy contract.
        PsoVelocityCoefficients dynamics, // Receive the dynamics through the PsoVelocityCoefficients contract.
        PsoParticleRandomStreams randomStreams, // Use the indexed random streams for this run supplied by the caller.
        int[] neighborhoodBestGuides, // Receive the neighborhood best guides through the int[] contract.
        ReadOnlySpan<double> lowerBounds, // Receive the lower bounds through the ReadOnlySpan<double> contract.
        ReadOnlySpan<double> upperBounds, // Receive the upper bounds through the ReadOnlySpan<double> contract.
        ReadOnlySpan<double> velocityLimits, // Receive the velocity limits through the ReadOnlySpan<double> contract.
        PsoBoundaryHandling boundaryHandling, // Receive the boundary handling through the PsoBoundaryHandling contract.
        double[] attractionScratch) // Receive the attraction scratch through the double[] contract.
    { // Keep the intermediate state for UpdateRange local to this update.
        for (int particle = start; // Process the particle at the current swarm index.
             particle < end; // Keep this pass within the range ending at end.
             particle++) // Advance the index of the particle being processed after accounting for the current item.
        { // Process the current item selected by the particle index.
            if (influencePolicy is // Use the specialized CanonicalBestInfluencePolicy path when the value supports that contract.
                CanonicalBestInfluencePolicy canonical) // Use the completed condition to select whether this branch may proceed.
            { // Keep the work that depends on this condition within the guarded path.
                UpdateCanonical( // Apply the change through UpdateCanonical before the following search work.
                    particle, // Pass the index of the particle being processed to UpdateCanonical.
                    buffers, // Pass the search workspace to UpdateCanonical.
                    socialContext, // Carry the computed social context into UpdateCanonical.
                    canonical, // Carry the computed canonical into UpdateCanonical.
                    dynamics, // Carry the computed dynamics into UpdateCanonical.
                    randomStreams.Get(particle), // Use the value computed by Get as an input to UpdateCanonical.
                    neighborhoodBestGuides[particle], // Pass the selected entry from neighborhoodBestGuides to UpdateCanonical.
                    lowerBounds, // Carry the computed lower bounds into UpdateCanonical.
                    upperBounds, // Carry the computed upper bounds into UpdateCanonical.
                    velocityLimits, // Carry the computed velocity limits into UpdateCanonical.
                    boundaryHandling); // Carry the computed boundary handling into UpdateCanonical.

                continue; // Leave this entry out of the remaining work for the current pass.
            } // Rejoin the enclosing operation after handling this condition.

            if (influencePolicy is // Use the specialized FullyInformedInfluencePolicy path when the value supports that contract.
                FullyInformedInfluencePolicy fips) // Use the completed condition to select whether this branch may proceed.
            { // Keep the work that depends on this condition within the guarded path.
                UpdateFips( // Apply the change through UpdateFips before the following search work.
                    particle, // Pass the index of the particle being processed to UpdateFips.
                    buffers, // Pass the search workspace to UpdateFips.
                    socialContext, // Carry the computed social context into UpdateFips.
                    fips, // Carry the computed fips into UpdateFips.
                    dynamics, // Carry the computed dynamics into UpdateFips.
                    randomStreams.Get(particle), // Use the value computed by Get as an input to UpdateFips.
                    lowerBounds, // Carry the computed lower bounds into UpdateFips.
                    upperBounds, // Carry the computed upper bounds into UpdateFips.
                    velocityLimits, // Carry the computed velocity limits into UpdateFips.
                    boundaryHandling); // Carry the computed boundary handling into UpdateFips.

                continue; // Leave this entry out of the remaining work for the current pass.
            } // Rejoin the enclosing operation after handling this condition.

            Span<double> attraction = // Keep the attraction local to the operation that uses it below.
                attractionScratch.AsSpan( // Compute attraction from the inputs supplied in the following call.
                    particle * buffers.Dimension, // Use the index of the particle being processed in the multiplicative term.
                    buffers.Dimension); // Pass the number of decision coordinates to AsSpan.

            influencePolicy.ComputeAttraction( // Perform the compute attraction operation before continuing with this path.
                particle, // Pass the index of the particle being processed to ComputeAttraction.
                socialContext, // Supply socialContext as input 2 to ComputeAttraction.
                randomStreams.Get(particle), // Use the value computed by Get as an input to ComputeAttraction.
                attraction); // Supply attraction as input 4 to ComputeAttraction.

            ApplyAttraction( // Apply the prepared operation through ApplyAttraction at this point.
                particle, // Pass the index of the particle being processed to the update or repair operation.
                buffers, // Pass the search workspace to the update or repair operation.
                attraction, // Supply attraction as input 3 to ApplyAttraction.
                dynamics, // Supply dynamics as input 4 to ApplyAttraction.
                lowerBounds, // Supply lowerBounds as input 5 to ApplyAttraction.
                upperBounds, // Supply upperBounds as input 6 to ApplyAttraction.
                velocityLimits, // Supply velocityLimits as input 7 to ApplyAttraction.
                boundaryHandling); // Supply boundaryHandling as input 8 to ApplyAttraction.
        } // Finish the current indexed update before advancing particle.
    } // Finish the update before the next search step observes the resulting state.

    private static void UpdateCanonical( // Apply the next canonical update within this operation.
        int particle, // Use the index of the particle being processed supplied by the caller.
        PsoSwarmBuffers buffers, // Use the search workspace supplied by the caller.
        PsoSocialContext context, // Use the context carrying run state and services supplied by the caller.
        CanonicalBestInfluencePolicy policy, // Receive the policy through the CanonicalBestInfluencePolicy contract.
        PsoVelocityCoefficients dynamics, // Receive the dynamics through the PsoVelocityCoefficients contract.
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        int guide, // Receive the guide through the int contract.
        ReadOnlySpan<double> lowerBounds, // Receive the lower bounds through the ReadOnlySpan<double> contract.
        ReadOnlySpan<double> upperBounds, // Receive the upper bounds through the ReadOnlySpan<double> contract.
        ReadOnlySpan<double> velocityLimits, // Receive the velocity limits through the ReadOnlySpan<double> contract.
        PsoBoundaryHandling boundaryHandling) // Receive the boundary handling through the PsoBoundaryHandling contract.
    { // Keep the intermediate state for UpdateCanonical local to this update.
        Span<double> position = // Keep the position local to the operation that uses it below.
            buffers.GetPosition(particle); // Use the result of GetPosition as the position for subsequent work.

        Span<double> velocity = // Compute the particle velocity data once for the operations that follow.
            buffers.GetVelocity(particle); // Compute the particle velocity data using the operation and inputs below.

        ReadOnlySpan<double> personalBest = // Compute the particle's historical best state once for the operations that follow.
            context.GetPersonalBestPosition( // Compute the particle's historical best state using the operation and inputs below.
                particle); // Pass the index of the particle being processed to GetPersonalBestPosition.

        ReadOnlySpan<double> guideBest = // Keep the guide best local to the operation that uses it below.
            context.GetPersonalBestPosition( // Compute guide best from the inputs supplied in the following call.
                guide); // Supply guide as input 1 to GetPersonalBestPosition.

        for (int d = 0; // Process the indexed range using d to select the current entry.
             d < position.Length; // Keep this pass within the range ending at position.Length.
             d++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the d index.
            double attraction = // Keep the attraction local to the operation that uses it below.
                policy.CognitiveCoefficient * // Use this value as a factor in the product.
                    random.NextDouble() * // Draw the stochastic input from the current random source.
                    (personalBest[d] - // Use this value as a factor in the product.
                     position[d]) + // Subtract this value from the first term.
                policy.SocialCoefficient * // Use this value as a factor in the product.
                    random.NextDouble() * // Draw the stochastic input from the current random source.
                    (guideBest[d] - // Use this value as a factor in the product.
                     position[d]); // Subtract this value from the first term.

            double nextVelocity = // Keep the next velocity local to the operation that uses it below.
                dynamics.PreviousVelocityMultiplier * // Use this value as a factor in the product.
                    velocity[d] + // Use the indexed entry from the particle velocity data in the multiplicative term.
                dynamics.AttractionMultiplier * // Use this value as a factor in the product.
                    attraction; // Use the attraction as a factor in the product.

            nextVelocity = // Replace the next velocity with the value returned by LimitVelocity.
                LimitVelocity( // Use the result of LimitVelocity to refresh the next velocity.
                    nextVelocity, // Supply nextVelocity as input 1 to LimitVelocity.
                    velocityLimits, // Supply velocityLimits as input 2 to LimitVelocity.
                    d); // Supply d as input 3 to LimitVelocity.

            double nextPosition = // Keep the next position local to the operation that uses it below.
                position[d] + // Include this value in the accumulated sum.
                nextVelocity; // Include the next velocity in the accumulated sum.

            ApplyBoundary( // Apply the prepared operation through ApplyBoundary at this point.
                ref nextPosition, // Allow ApplyBoundary to update nextPosition in the caller's storage.
                ref nextVelocity, // Allow ApplyBoundary to update nextVelocity in the caller's storage.
                lowerBounds[d], // Pass the selected entry from lowerBounds to ApplyBoundary.
                upperBounds[d], // Pass the selected entry from upperBounds to ApplyBoundary.
                boundaryHandling); // Supply boundaryHandling as input 5 to ApplyBoundary.

            velocity[d] = nextVelocity; // Write the indexed entry from the particle velocity data into its indexed slot.
            position[d] = nextPosition; // Store this step's value in the selected entry of position.
        } // Finish the current indexed update before advancing d.
    } // Finish the update before the next search step observes the resulting state.

    private static void UpdateFips( // Apply the next fips update within this operation.
        int particle, // Use the index of the particle being processed supplied by the caller.
        PsoSwarmBuffers buffers, // Use the search workspace supplied by the caller.
        PsoSocialContext context, // Use the context carrying run state and services supplied by the caller.
        FullyInformedInfluencePolicy policy, // Receive the policy through the FullyInformedInfluencePolicy contract.
        PsoVelocityCoefficients dynamics, // Receive the dynamics through the PsoVelocityCoefficients contract.
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        ReadOnlySpan<double> lowerBounds, // Receive the lower bounds through the ReadOnlySpan<double> contract.
        ReadOnlySpan<double> upperBounds, // Receive the upper bounds through the ReadOnlySpan<double> contract.
        ReadOnlySpan<double> velocityLimits, // Receive the velocity limits through the ReadOnlySpan<double> contract.
        PsoBoundaryHandling boundaryHandling) // Receive the boundary handling through the PsoBoundaryHandling contract.
    { // Keep the intermediate state for UpdateFips local to this update.
        Span<double> position = // Keep the position local to the operation that uses it below.
            buffers.GetPosition(particle); // Use the result of GetPosition as the position for subsequent work.

        Span<double> velocity = // Compute the particle velocity data once for the operations that follow.
            buffers.GetVelocity(particle); // Compute the particle velocity data using the operation and inputs below.

        ReadOnlySpan<int> informers = // Keep the informers local to the operation that uses it below.
            context.Graph.GetNeighbors(particle); // Use the result of GetNeighbors as the informers for subsequent work.

        if (informers.IsEmpty) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                $"Particle {particle} has no informers."); // Report the diagnostic that identifies why this path cannot proceed.
        } // Continue into the operation only when the guard permits it.

        double coefficient = // Keep the coefficient local to the operation that uses it below.
            policy.TotalAccelerationCoefficient / // Use this value as the numerator.
            informers.Length; // Use this denominator to scale the numerator.

        for (int d = 0; // Process the indexed range using d to select the current entry.
             d < position.Length; // Keep this pass within the range ending at position.Length.
             d++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the d index.
            double current = // Read the incumbent solution from the relevant indexed position.
                position[d]; // Provide the initial value for the current.

            double attraction = 0.0; // Keep the attraction local to the operation that uses it below.

            foreach (int informer in informers) // Process each informer from the supplied sequence.
            { // Handle the current informer from the input sequence.
                ReadOnlySpan<double> informerBest = // Keep the informer best local to the operation that uses it below.
                    context.GetPersonalBestPosition( // Compute informer best from the inputs supplied in the following call.
                        informer); // Supply informer as input 1 to GetPersonalBestPosition.

                attraction += // Accumulate this contribution in the attraction.
                    coefficient * // Use the coefficient as a factor in the product.
                    random.NextDouble() * // Draw the stochastic input from the current random source.
                    (informerBest[d] - // Use this value as a factor in the product.
                     current); // Use the incumbent solution as the reference being subtracted.
            } // Finish the current informer before advancing the sequence.

            double nextVelocity = // Keep the next velocity local to the operation that uses it below.
                dynamics.PreviousVelocityMultiplier * // Use this value as a factor in the product.
                    velocity[d] + // Use the indexed entry from the particle velocity data in the multiplicative term.
                dynamics.AttractionMultiplier * // Use this value as a factor in the product.
                    attraction; // Use the attraction as a factor in the product.

            nextVelocity = // Replace the next velocity with the value returned by LimitVelocity.
                LimitVelocity( // Use the result of LimitVelocity to refresh the next velocity.
                    nextVelocity, // Supply nextVelocity as input 1 to LimitVelocity.
                    velocityLimits, // Supply velocityLimits as input 2 to LimitVelocity.
                    d); // Supply d as input 3 to LimitVelocity.

            double nextPosition = // Keep the next position local to the operation that uses it below.
                current + // Include the incumbent solution as an additive contribution.
                nextVelocity; // Include the next velocity in the accumulated sum.

            ApplyBoundary( // Apply the prepared operation through ApplyBoundary at this point.
                ref nextPosition, // Allow ApplyBoundary to update nextPosition in the caller's storage.
                ref nextVelocity, // Allow ApplyBoundary to update nextVelocity in the caller's storage.
                lowerBounds[d], // Pass the selected entry from lowerBounds to ApplyBoundary.
                upperBounds[d], // Pass the selected entry from upperBounds to ApplyBoundary.
                boundaryHandling); // Supply boundaryHandling as input 5 to ApplyBoundary.

            velocity[d] = nextVelocity; // Write the indexed entry from the particle velocity data into its indexed slot.
            position[d] = nextPosition; // Store this step's value in the selected entry of position.
        } // Finish the current indexed update before advancing d.
    } // Finish the update before the next search step observes the resulting state.

    private static void ApplyAttraction( // Perform apply attraction using the supplied inputs.
        int particle, // Use the index of the particle being processed supplied by the caller.
        PsoSwarmBuffers buffers, // Use the search workspace supplied by the caller.
        ReadOnlySpan<double> attraction, // Receive the attraction through the ReadOnlySpan<double> contract.
        PsoVelocityCoefficients dynamics, // Receive the dynamics through the PsoVelocityCoefficients contract.
        ReadOnlySpan<double> lowerBounds, // Receive the lower bounds through the ReadOnlySpan<double> contract.
        ReadOnlySpan<double> upperBounds, // Receive the upper bounds through the ReadOnlySpan<double> contract.
        ReadOnlySpan<double> velocityLimits, // Receive the velocity limits through the ReadOnlySpan<double> contract.
        PsoBoundaryHandling boundaryHandling) // Receive the boundary handling through the PsoBoundaryHandling contract.
    { // Apply the proposed operation to the supplied candidate or state.
        Span<double> position = // Keep the position local to the operation that uses it below.
            buffers.GetPosition(particle); // Use the result of GetPosition as the position for subsequent work.

        Span<double> velocity = // Compute the particle velocity data once for the operations that follow.
            buffers.GetVelocity(particle); // Compute the particle velocity data using the operation and inputs below.

        for (int d = 0; // Process the indexed range using d to select the current entry.
             d < position.Length; // Keep this pass within the range ending at position.Length.
             d++) // Advance the traversal index only after processing the current entry.
        { // Process the current item selected by the d index.
            double nextVelocity = // Keep the next velocity local to the operation that uses it below.
                dynamics.PreviousVelocityMultiplier * // Use this value as a factor in the product.
                    velocity[d] + // Use the indexed entry from the particle velocity data in the multiplicative term.
                dynamics.AttractionMultiplier * // Use this value as a factor in the product.
                    attraction[d]; // Use this value as a factor in the product.

            nextVelocity = // Replace the next velocity with the value returned by LimitVelocity.
                LimitVelocity( // Use the result of LimitVelocity to refresh the next velocity.
                    nextVelocity, // Supply nextVelocity as input 1 to LimitVelocity.
                    velocityLimits, // Supply velocityLimits as input 2 to LimitVelocity.
                    d); // Supply d as input 3 to LimitVelocity.

            double nextPosition = // Keep the next position local to the operation that uses it below.
                position[d] + // Include this value in the accumulated sum.
                nextVelocity; // Include the next velocity in the accumulated sum.

            ApplyBoundary( // Apply the prepared operation through ApplyBoundary at this point.
                ref nextPosition, // Allow ApplyBoundary to update nextPosition in the caller's storage.
                ref nextVelocity, // Allow ApplyBoundary to update nextVelocity in the caller's storage.
                lowerBounds[d], // Pass the selected entry from lowerBounds to ApplyBoundary.
                upperBounds[d], // Pass the selected entry from upperBounds to ApplyBoundary.
                boundaryHandling); // Supply boundaryHandling as input 5 to ApplyBoundary.

            velocity[d] = nextVelocity; // Write the indexed entry from the particle velocity data into its indexed slot.
            position[d] = nextPosition; // Store this step's value in the selected entry of position.
        } // Finish the current indexed update before advancing d.
    } // End the update before the surrounding search consumes the resulting state.

    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Specify the runtime implementation policy for this operation.
    private static double LimitVelocity( // Expose the result of limit velocity through the double contract.
        double velocity, // Use the particle velocity data supplied by the caller.
        ReadOnlySpan<double> limits, // Receive the limits through the ReadOnlySpan<double> contract.
        int dimension) // Use the coordinate count of the representation processed by this operation.
    { // Prepare the local state needed to produce the result of LimitVelocity.
        if (limits.IsEmpty) // Use the completed condition to select whether this branch may proceed.
        { // Resolve this case immediately instead of running the rest of the operation.
            return velocity; // Return the particle velocity data to the caller.
        } // Continue into the remaining work only when this early-return condition does not hold.

        double limit = limits[dimension]; // Keep the limit local to the operation that uses it below.

        return Math.Clamp( // Return the result of the operation configured by the following arguments.
            velocity, // Pass the particle velocity data to Clamp.
            -limit, // Supply the smallest value admitted by the projection.
            limit); // Supply the largest value admitted by the projection.
    } // End LimitVelocity after resolving its result or failure path.

    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Specify the runtime implementation policy for this operation.
    private static void ApplyBoundary( // Perform apply boundary using the supplied inputs.
        ref double position, // Receive the position through the double contract.
        ref double velocity, // Allow this operation to update the particle velocity data in the caller.
        double lower, // Use the lower bound supplied by the caller.
        double upper, // Use the upper bound supplied by the caller.
        PsoBoundaryHandling policy) // Receive the policy through the PsoBoundaryHandling contract.
    { // Apply the proposed operation to the supplied candidate or state.
        if (position >= lower && // Require all the stated predicates before taking this branch.
            position <= upper) // Require this additional predicate before entering the guarded branch.
        { // Resolve this case immediately instead of running the rest of the operation.
            return; // Exit this path before performing the remaining work of the operation.
        } // Continue into the remaining work only when this early-return condition does not hold.

        switch (policy) // Select the case or result associated with the current selector value.
        { // Dispatch the work using the requested mode or representation.
            case PsoBoundaryHandling.None: // Select this branch when the selector matches the specified value.
                return; // Leave the operation without executing the remaining statements.

            case PsoBoundaryHandling.Clamp: // Select this branch when the selector matches the specified value.
                position = // Replace the position with the value returned by Clamp.
                    Math.Clamp( // Project the value into the lower and upper limits supplied below.
                        position, // Project this proposed value into the permitted interval.
                        lower, // Pass the lower bound to Clamp.
                        upper); // Pass the upper bound to Clamp.
                return; // Leave the operation without executing the remaining statements.

            case PsoBoundaryHandling.ClampAndZeroVelocity: // Select this branch when the selector matches the specified value.
                position = // Replace the position with the value returned by Clamp.
                    Math.Clamp( // Project the value into the lower and upper limits supplied below.
                        position, // Project this proposed value into the permitted interval.
                        lower, // Pass the lower bound to Clamp.
                        upper); // Pass the upper bound to Clamp.
                velocity = 0.0; // Set the velocity for later work on this path.
                return; // Leave the operation without executing the remaining statements.

            case PsoBoundaryHandling.Reflect: // Select this branch when the selector matches the specified value.
                Reflect( // Perform the reflect operation before continuing with this path.
                    ref position, // Allow Reflect to update position in the caller's storage.
                    ref velocity, // Pass the particle velocity data to Reflect.
                    lower, // Pass the lower bound to Reflect.
                    upper); // Pass the upper bound to Reflect.
                return; // Leave the operation without executing the remaining statements.

            default: // Handle values not matched by any explicit case.
                throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                    nameof(policy)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Rejoin the common path after the selected case finishes.
    } // End the update before the surrounding search consumes the resulting state.

    private static void Reflect( // Perform reflect using the supplied inputs.
        ref double position, // Receive the position through the double contract.
        ref double velocity, // Allow this operation to update the particle velocity data in the caller.
        double lower, // Use the lower bound supplied by the caller.
        double upper) // Use the upper bound supplied by the caller.
    { // Limit intermediate state for Reflect to the current operation.
        double width = // Keep the width local to the operation that uses it below.
            upper - lower; // Provide the initial value for the width.

        if (!(width > 0.0)) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Search-space width must be strictly positive."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Continue into the operation only when the guard permits it.

        double period = // Keep the period local to the operation that uses it below.
            2.0 * width; // Provide the initial value for the period.

        double shifted = // Keep the shifted local to the operation that uses it below.
            (position - lower) % // Provide the initial value for the shifted.
            period; // Use this divisor to determine the remainder.

        if (shifted < 0.0) // Enter this case when the value reaches the lower side of the comparison boundary.
        { // Keep the work that depends on this condition within the guarded path.
            shifted += period; // Accumulate this contribution in the shifted.
        } // Rejoin the enclosing operation after handling this condition.

        if (shifted <= width) // Enter this case when the value reaches the lower side of the comparison boundary.
        { // Keep the work that requires this condition separate from its alternative.
            position = // Set the position for later work on this path.
                lower + shifted; // Include the lower bound as an additive contribution.
        } // Finish the selected case before the common continuation.
        else // Select the alternative path when the preceding guard does not hold.
        { // Handle the complementary case after the preceding condition failed.
            position = // Set the position for later work on this path.
                upper - // Use the upper bound as the starting value of the difference.
                (shifted - width); // Subtract this value from the first term.
        } // Finish the alternative path before continuing.

        // Reflection changes the direction of travel at the boundary.
        velocity = -velocity; // Update the particle velocity data for the current search step.
    } // Return control to the caller after Reflect completes.
} // End the scope of the members that make up PsoMovementKernel.