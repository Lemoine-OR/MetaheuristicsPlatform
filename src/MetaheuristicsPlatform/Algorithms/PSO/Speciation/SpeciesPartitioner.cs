using System.Linq; // Bring the System.Linq contracts into scope for this file.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.

namespace MetaheuristicsPlatform.Algorithms.PSO.Speciation; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Speciation namespace.

/// <summary>Groups particles into species using a distance rule and representative fitness.</summary>
public static class SpeciesPartitioner // Groups particles into species using a distance rule and representative fitness.
{ // Keep the implementation and owned state for SpeciesPartitioner within this type.
    /// <summary>Groups personal best positions around fitness-ranked seeds within the species radius.</summary>
    /// <param name="personalBestPositions">The coordinates of each particle&apos;s best historical position.</param>
    /// <param name="personalBestFitness">The objective values at the personal best positions.</param>
    /// <param name="sense">Direction in which objective values are compared.</param>
    /// <param name="speciesRadius">The distance limit used to assign a particle to a species seed.</param>
    /// <returns>The assigned seed index for each particle.</returns>
    public static int[] AssignSpeciesSeeds( // Groups personal best positions around fitness-ranked seeds within the species radius.
        IReadOnlyList<double[]> personalBestPositions, // The coordinates of each particle's best historical position.
        ReadOnlySpan<double> personalBestFitness, // The objective values at the personal best positions.
        OptimizationSense sense, // Direction in which objective values are compared.
        double speciesRadius) // The distance limit used to assign a particle to a species seed.
    { // Prepare the local state needed to produce the result of AssignSpeciesSeeds.
        ArgumentNullException.ThrowIfNull(personalBestPositions); // Apply the ThrowIfNull guard before using the current inputs.

        if (personalBestPositions.Count != personalBestFitness.Length || // Reject the invalid input or state before the remaining operation can use it.
            personalBestPositions.Count == 0) // Allow this final alternative to satisfy the branch condition.
            throw new ArgumentException("Species state lengths must agree and be non-empty."); // Stop this path and report the exception instead of returning a partial result.

        if (!double.IsFinite(speciesRadius) || speciesRadius <= 0.0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(speciesRadius)); // Stop this path and report the exception instead of returning a partial result.

        int count = personalBestPositions.Count; // Keep the count local to the operation that uses it below.
        int[] order = Enumerable.Range(0, count).ToArray(); // Keep the order local to the operation that uses it below.
        double[] sortableFitness = personalBestFitness.ToArray(); // Keep the sortable fitness local to the operation that uses it below.

        Array.Sort( // Order the supplied entries before the next selection or lookup.
            order, // Supply order as input 1 to Sort.
            (left, right) => // Supply a callback that the enclosing operation invokes with its current input.
            { // Keep the callback's work scoped to the current invocation.
                double a = sortableFitness[left]; // Keep the a local to the operation that uses it below.
                double b = sortableFitness[right]; // Keep the b local to the operation that uses it below.

                if (sense.IsBetter(a, b)) return -1; // Use the predicate's outcome to decide whether to enter the guarded work.
                if (sense.IsBetter(b, a)) return 1; // Use the predicate's outcome to decide whether to enter the guarded work.
                return left.CompareTo(right); // Return the result produced by CompareTo directly to the caller.
            }); // Finish supplying the callback before returning from the enclosing call.

        int[] seedForParticle = Enumerable.Repeat(-1, count).ToArray(); // Keep the seed for particle local to the operation that uses it below.
        double squaredRadius = speciesRadius * speciesRadius; // Keep the squared radius local to the operation that uses it below.

        foreach (int candidateSeed in order) // Process each candidate seed from the supplied sequence.
        { // Handle the current candidateSeed from the input sequence.
            if (seedForParticle[candidateSeed] >= 0) // Enter this case when the value reaches the upper side of the comparison boundary.
                continue; // Leave this entry out of the remaining work for the current pass.

            seedForParticle[candidateSeed] = candidateSeed; // Store this step's value in the selected entry of seedForParticle.
            double[] seedPosition = personalBestPositions[candidateSeed]; // Keep the seed position local to the operation that uses it below.

            foreach (int particle in order) // Process each particle from the supplied sequence.
            { // Handle the current particle from the input sequence.
                if (seedForParticle[particle] >= 0) // Enter this case when the value reaches the upper side of the comparison boundary.
                    continue; // Leave this entry out of the remaining work for the current pass.

                if (SquaredDistance(seedPosition, personalBestPositions[particle]) <= squaredRadius) // Enter this case when the value reaches the lower side of the comparison boundary.
                    seedForParticle[particle] = candidateSeed; // Store this step's value in the selected entry of seedForParticle.
            } // Finish the current particle before advancing the sequence.
        } // Finish the current candidateSeed before advancing the sequence.

        return seedForParticle; // Pass the resulting seed for particle back to the caller.
    } // End AssignSpeciesSeeds after resolving its result or failure path.

    private static double SquaredDistance(double[] left, double[] right) // Expose the result of squared distance through the double contract.
    { // Prepare the local state needed to produce the result of SquaredDistance.
        if (left.Length != right.Length) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentException("Species positions must have the same dimension."); // Stop this path and report the exception instead of returning a partial result.

        double sum = 0.0; // Initialize the running sum before accumulating contributions.

        for (int d = 0; d < left.Length; d++) // Visit each element of left in index order.
        { // Process the current item selected by the d index.
            double delta = left[d] - right[d]; // Keep the delta local to the operation that uses it below.
            sum += delta * delta; // Accumulate this contribution in the running sum.
        } // Finish the current indexed update before advancing d.

        return sum; // Return the running sum to the caller.
    } // End SquaredDistance after resolving its result or failure path.
} // End the scope of the members that make up SpeciesPartitioner.
