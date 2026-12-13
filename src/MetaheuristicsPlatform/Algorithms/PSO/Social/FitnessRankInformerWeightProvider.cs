using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.

namespace MetaheuristicsPlatform.Algorithms.PSO.Social; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Social namespace.

/// <summary>
/// Generic rank-based experimental informer weighting.
/// Better personal-best fitness receives a larger integer weight.
/// </summary>
/// <remarks>
/// This is a platform utility and is not claimed to reproduce SFIPSO or another
/// named published PSO variant.
/// </remarks>
public sealed class FitnessRankInformerWeightProvider : IInformerWeightProvider // Provide the IInformerWeightProvider contract through FitnessRankInformerWeightProvider.
{ // Keep the implementation and owned state for FitnessRankInformerWeightProvider within this type.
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

        if (informers.IsEmpty) // Use the completed condition to select whether this branch may proceed.
        { // Resolve this case immediately instead of running the rest of the operation.
            return; // Exit this path before performing the remaining work of the operation.
        } // Continue into the remaining work only when this early-return condition does not hold.

        Span<int> order = // Keep the order local to the operation that uses it below.
            informers.Length <= 128 // Resolve order using the condition that selects the appropriate value.
                ? stackalloc int[informers.Length] // Use this value when the preceding condition holds.
                : new int[informers.Length]; // Use this alternative when the preceding condition fails.

        for (int i = 0; i < order.Length; i++) // Visit each element of order in index order.
        { // Process the current item selected by the i index.
            order[i] = i; // Store this step's value in the selected entry of order.
        } // Finish the current indexed update before advancing i.

        // Stable insertion sort avoids capturing ReadOnlySpan<int> in a lambda
        // and keeps the usual PSO neighborhood sizes allocation-free.
        for (int i = 1; i < order.Length; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            int key = order[i]; // Keep the key local to the operation that uses it below.
            int j = i - 1; // Keep the j local to the operation that uses it below.

            while (j >= 0 && // Recheck the continuation condition before performing another pass.
                   ComesBefore( // Require this additional condition before taking the guarded path.
                       key, // Supply key as input 1 to ComesBefore.
                       order[j], // Pass the selected entry from order to ComesBefore.
                       informers, // Supply informers as input 3 to ComesBefore.
                       context)) // Pass the context carrying run state and services to ComesBefore.
            { // Perform one pass while the loop condition still permits progress.
                order[j + 1] = order[j]; // Store this step's value in the selected entry of order.
                j--; // Reduce the j after the current step.
            } // Return to the condition before attempting another pass.

            order[j + 1] = key; // Store this step's value in the selected entry of order.
        } // Finish the current indexed update before advancing i.

        weights.Clear(); // Discard the previous contents before this storage is reused.

        for (int rank = 0; rank < order.Length; rank++) // Visit each element of order in index order.
        { // Process the current item selected by the rank index.
            weights[order[rank]] = // Write the indexed entry from the configured weight data into its indexed slot.
                order.Length - rank; // Compute the next selected buffer entry from the following expression.
        } // Finish the current indexed update before advancing rank.
    } // End the lookup after resolving the requested value or its failure path.

    private static bool ComesBefore( // Expose the result of comes before through the bool contract.
        int leftOrderIndex, // Use the caller's left order index to scope this operation.
        int rightOrderIndex, // Use the caller's right order index to scope this operation.
        ReadOnlySpan<int> informers, // Receive the informers through the ReadOnlySpan<int> contract.
        PsoSocialContext context) // Use the context carrying run state and services supplied by the caller.
    { // Prepare the local state needed to produce the result of ComesBefore.
        int leftInformer = informers[leftOrderIndex]; // Keep the left informer local to the operation that uses it below.
        int rightInformer = informers[rightOrderIndex]; // Keep the right informer local to the operation that uses it below.

        double leftFitness = // Keep the left fitness local to the operation that uses it below.
            context.GetPersonalBestFitness(leftInformer); // Use the result of GetPersonalBestFitness as the left fitness for subsequent work.

        double rightFitness = // Keep the right fitness local to the operation that uses it below.
            context.GetPersonalBestFitness(rightInformer); // Use the result of GetPersonalBestFitness as the right fitness for subsequent work.

        if (context.Sense.IsBetter( // Use the predicate's outcome to decide whether to enter the guarded work.
            leftFitness, // Supply leftFitness as input 1 to IsBetter.
            rightFitness)) // Supply rightFitness as input 2 to IsBetter.
        { // Enter the replacement path only for a better objective under the configured sense.
            return true; // Report the affirmative outcome for this path.
        } // Keep the improvement update within the successful comparison branch.

        if (context.Sense.IsBetter( // Use the predicate's outcome to decide whether to enter the guarded work.
            rightFitness, // Supply rightFitness as input 1 to IsBetter.
            leftFitness)) // Supply leftFitness as input 2 to IsBetter.
        { // Enter the replacement path only for a better objective under the configured sense.
            return false; // Report the negative outcome for this path.
        } // Keep the improvement update within the successful comparison branch.

        return leftInformer < rightInformer; // Use the comparison outcome as the method's result.
    } // End ComesBefore after resolving its result or failure path.
} // End the scope of the members that make up FitnessRankInformerWeightProvider.