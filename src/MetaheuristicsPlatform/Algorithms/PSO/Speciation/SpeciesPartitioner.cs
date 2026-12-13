using System.Linq;
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.

namespace MetaheuristicsPlatform.Algorithms.PSO.Speciation;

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
        ArgumentNullException.ThrowIfNull(personalBestPositions);

        if (personalBestPositions.Count != personalBestFitness.Length ||
            personalBestPositions.Count == 0)
            throw new ArgumentException("Species state lengths must agree and be non-empty.");

        if (!double.IsFinite(speciesRadius) || speciesRadius <= 0.0)
            throw new ArgumentOutOfRangeException(nameof(speciesRadius));

        int count = personalBestPositions.Count;
        int[] order = Enumerable.Range(0, count).ToArray();
        double[] sortableFitness = personalBestFitness.ToArray();

        Array.Sort(
            order,
            (left, right) =>
            { // Keep the callback's work scoped to the current invocation.
                double a = sortableFitness[left];
                double b = sortableFitness[right];

                if (sense.IsBetter(a, b)) return -1;
                if (sense.IsBetter(b, a)) return 1;
                return left.CompareTo(right);
            });

        int[] seedForParticle = Enumerable.Repeat(-1, count).ToArray();
        double squaredRadius = speciesRadius * speciesRadius;

        foreach (int candidateSeed in order)
        { // Handle the current candidateSeed from the input sequence.
            if (seedForParticle[candidateSeed] >= 0)
                continue; // Leave this entry out of the remaining work for the current pass.

            seedForParticle[candidateSeed] = candidateSeed; // Store this step's value in the selected entry of seedForParticle.
            double[] seedPosition = personalBestPositions[candidateSeed];

            foreach (int particle in order)
            { // Handle the current particle from the input sequence.
                if (seedForParticle[particle] >= 0)
                    continue; // Leave this entry out of the remaining work for the current pass.

                if (SquaredDistance(seedPosition, personalBestPositions[particle]) <= squaredRadius)
                    seedForParticle[particle] = candidateSeed; // Store this step's value in the selected entry of seedForParticle.
            } // Finish the current particle before advancing the sequence.
        } // Finish the current candidateSeed before advancing the sequence.

        return seedForParticle; // Pass the resulting seed for particle back to the caller.
    } // End AssignSpeciesSeeds after resolving its result or failure path.

    private static double SquaredDistance(double[] left, double[] right)
    { // Prepare the local state needed to produce the result of SquaredDistance.
        if (left.Length != right.Length)
            throw new ArgumentException("Species positions must have the same dimension.");

        double sum = 0.0; // Initialize the running sum before accumulating contributions.

        for (int d = 0; d < left.Length; d++) // Visit each element of left in index order.
        { // Process the current item selected by the d index.
            double delta = left[d] - right[d];
            sum += delta * delta; // Accumulate this contribution in the running sum.
        } // Finish the current indexed update before advancing d.

        return sum; // Return the running sum to the caller.
    } // End SquaredDistance after resolving its result or failure path.
} // End the scope of the members that make up SpeciesPartitioner.
