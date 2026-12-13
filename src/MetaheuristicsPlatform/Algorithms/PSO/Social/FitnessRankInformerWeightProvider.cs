using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.

namespace MetaheuristicsPlatform.Algorithms.PSO.Social;

/// <summary>
/// Generic rank-based experimental informer weighting.
/// Better personal-best fitness receives a larger integer weight.
/// </summary>
/// <remarks>
/// This is a platform utility and is not claimed to reproduce SFIPSO or another
/// named published PSO variant.
/// </remarks>
public sealed class FitnessRankInformerWeightProvider : IInformerWeightProvider
{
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

        if (informers.IsEmpty)
        {
            return;
        }

        Span<int> order =
            informers.Length <= 128
                ? stackalloc int[informers.Length]
                : new int[informers.Length];

        for (int i = 0; i < order.Length; i++) // Visit each element of order in index order.
        {
            order[i] = i;
        }

        // Stable insertion sort avoids capturing ReadOnlySpan<int> in a lambda
        // and keeps the usual PSO neighborhood sizes allocation-free.
        for (int i = 1; i < order.Length; i++)
        {
            int key = order[i];
            int j = i - 1;

            while (j >= 0 &&
                   ComesBefore(
                       key,
                       order[j],
                       informers,
                       context))
            {
                order[j + 1] = order[j];
                j--;
            }

            order[j + 1] = key;
        }

        weights.Clear();

        for (int rank = 0; rank < order.Length; rank++) // Visit each element of order in index order.
        {
            weights[order[rank]] =
                order.Length - rank;
        }
    }

    private static bool ComesBefore(
        int leftOrderIndex,
        int rightOrderIndex,
        ReadOnlySpan<int> informers,
        PsoSocialContext context)
    {
        int leftInformer = informers[leftOrderIndex];
        int rightInformer = informers[rightOrderIndex];

        double leftFitness =
            context.GetPersonalBestFitness(leftInformer);

        double rightFitness =
            context.GetPersonalBestFitness(rightInformer);

        if (context.Sense.IsBetter(
            leftFitness,
            rightFitness))
        {
            return true;
        }

        if (context.Sense.IsBetter(
            rightFitness,
            leftFitness))
        {
            return false;
        }

        return leftInformer < rightInformer;
    }
}