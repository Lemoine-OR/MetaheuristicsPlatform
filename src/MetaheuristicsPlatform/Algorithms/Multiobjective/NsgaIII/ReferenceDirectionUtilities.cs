using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multiobjective; // Share the Pareto result and comparison contracts.
namespace MetaheuristicsPlatform.Algorithms.Multiobjective.NsgaIII; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Multiobjective.NsgaIII namespace.
internal static class ReferenceDirectionUtilities // Keep the state and operations for ReferenceDirectionUtilities together.
{ // Keep the implementation and owned state for ReferenceDirectionUtilities within this type.
    public static double[][] DasDennis(int objectives, int divisions) // Expose the result of das dennis through the double[][] contract.
    { // Prepare the local state needed to produce the result of DasDennis.
        if (objectives < 2) throw new ArgumentOutOfRangeException(nameof(objectives)); // Reject the invalid input or state before the remaining operation can use it.
        if (divisions < 1) throw new ArgumentOutOfRangeException(nameof(divisions)); // Reject the invalid input or state before the remaining operation can use it.
        List<double[]> result = new(); // Keep the result local to the operation that uses it below.
        int[] current = new int[objectives]; // Allocate storage for the incumbent solution before filling its entries.
        Generate(result, current, 0, divisions, divisions); // Perform the generate operation before continuing with this path.
        return result.ToArray(); // Return the result produced by ToArray directly to the caller.
    } // End DasDennis after resolving its result or failure path.
    public static double[][] NormalizeObjectives( // Expose the result of normalize objectives through the double[][] contract.
        IReadOnlyList<MoCandidate> candidates, // Receive the candidates through the IReadOnlyList<MoCandidate> contract.
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Prepare the local state needed to produce the result of NormalizeObjectives.
        int n = candidates.Count; // Keep the n local to the operation that uses it below.
        int m = senses.Count; // Keep the m local to the operation that uses it below.
        double[] ideal = new double[m]; // Keep the ideal local to the operation that uses it below.
        for (int objective = 0; objective < m; objective++) // Process the indexed range using objective to select the current entry.
        { // Process the current item selected by the objective index.
            ideal[objective] = double.PositiveInfinity; // Store this step's value in the selected entry of ideal.
            for (int i = 0; i < n; i++) // Process all n indexed items in order.
                ideal[objective] = Math.Min( // Store this step's value in the selected entry of ideal.
                    ideal[objective], // Use this as the first value in the min comparison.
                    MultiobjectiveToolkit.Normalize(candidates[i].Objectives[objective], senses[objective])); // Compare against this second value before choosing the min.
        } // Finish the current indexed update before advancing objective.
        double[][] translated = new double[n][]; // Keep the translated local to the operation that uses it below.
        double[] maxima = new double[m]; // Keep the maxima local to the operation that uses it below.
        for (int i = 0; i < n; i++) // Process all n indexed items in order.
        { // Process the current item selected by the i index.
            translated[i] = new double[m]; // Store this step's value in the selected entry of translated.
            for (int objective = 0; objective < m; objective++) // Process the indexed range using objective to select the current entry.
            { // Process the current item selected by the objective index.
                translated[i][objective] = // Store this step's value in the selected entry of translated[i].
                    MultiobjectiveToolkit.Normalize(candidates[i].Objectives[objective], senses[objective]) - // Use this value as the starting value of the difference.
                    ideal[objective]; // Subtract this value from the first term.
                maxima[objective] = Math.Max(maxima[objective], translated[i][objective]); // Store this step's value in the selected entry of maxima.
            } // Finish the current indexed update before advancing objective.
        } // Finish the current indexed update before advancing i.
        for (int i = 0; i < n; i++) // Process all n indexed items in order.
            for (int objective = 0; objective < m; objective++) // Process the indexed range using objective to select the current entry.
                translated[i][objective] /= Math.Max(maxima[objective], 1e-12); // Normalize the selected buffer entry by this divisor.
        return translated; // Pass the resulting translated back to the caller.
    } // End NormalizeObjectives after resolving its result or failure path.
    public static (int Reference, double Distance) Associate( // Expose the result of associate through the (int Reference, double Distance) contract.
        ReadOnlySpan<double> point, // Receive the point through the ReadOnlySpan<double> contract.
        IReadOnlyList<double[]> directions) // Receive the directions through the IReadOnlyList<double[]> contract.
    { // Prepare the local state needed to produce the result of Associate.
        int bestReference = 0; // Keep the best reference available while comparing subsequent candidates.
        double bestDistance = double.PositiveInfinity; // Keep the best distance available while comparing subsequent candidates.
        for (int reference = 0; reference < directions.Count; reference++) // Process the indexed range using reference to select the current entry.
        { // Process the current item selected by the reference index.
            double dot = 0.0; // Keep the dot local to the operation that uses it below.
            double norm = 0.0; // Keep the norm local to the operation that uses it below.
            for (int objective = 0; objective < point.Length; objective++) // Visit each element of point in index order.
            { // Process the current item selected by the objective index.
                dot += point[objective] * directions[reference][objective]; // Accumulate this contribution in the dot.
                norm += directions[reference][objective] * directions[reference][objective]; // Accumulate this contribution in the norm.
            } // Finish the current indexed update before advancing objective.
            double scale = norm <= 0.0 ? 0.0 : dot / norm; // Keep the scale local to the operation that uses it below.
            double distance = 0.0; // Initialize the computed distance before accumulating contributions.
            for (int objective = 0; objective < point.Length; objective++) // Visit each element of point in index order.
            { // Process the current item selected by the objective index.
                double delta = point[objective] - scale * directions[reference][objective]; // Keep the delta local to the operation that uses it below.
                distance += delta * delta; // Accumulate this contribution in the computed distance.
            } // Finish the current indexed update before advancing objective.
            distance = Math.Sqrt(distance); // Update the computed distance for the current search step.
            if (distance < bestDistance) // Enter this case when the value reaches the lower side of the comparison boundary.
            { // Keep the work that depends on this condition within the guarded path.
                bestDistance = distance; // Set the best distance for later work on this path.
                bestReference = reference; // Set the best reference for later work on this path.
            } // Rejoin the enclosing operation after handling this condition.
        } // Finish the current indexed update before advancing reference.
        return (bestReference, bestDistance); // Return the result of this expression to the caller.
    } // End Associate after resolving its result or failure path.
    private static void Generate( // Perform generate using the supplied inputs.
        List<double[]> output, // Receive the output through the List<double[]> contract.
        int[] current, // Use the incumbent solution supplied by the caller.
        int index, // Receive the index through the int contract.
        int remaining, // Receive the remaining through the int contract.
        int divisions) // Receive the divisions through the int contract.
    { // Limit intermediate state for Generate to the current operation.
        if (index == current.Length - 1) // Apply the case that requires these values to match.
        { // Apply the case selected by the size of the inputs or current state.
            current[index] = remaining; // Write the indexed entry from the incumbent solution into its indexed slot.
            double[] vector = new double[current.Length]; // Keep the vector local to the operation that uses it below.
            for (int objective = 0; objective < current.Length; objective++) // Visit each element of current in index order.
                vector[objective] = current[objective] / (double)divisions; // Store this step's value in the selected entry of vector.
            output.Add(vector); // Retain the supplied entry in the destination collection.
            return; // Exit this path before performing the remaining work of the operation.
        } // Finish processing the size-dependent case.
        for (int value = 0; value <= remaining; value++) // Process the indexed range using value to select the current entry.
        { // Process the current item selected by the value index.
            current[index] = value; // Write the indexed entry from the incumbent solution into its indexed slot.
            Generate(output, current, index + 1, remaining - value, divisions); // Perform the generate operation before continuing with this path.
        } // Finish the current indexed update before advancing value.
    } // Return control to the caller after Generate completes.
} // End the scope of the members that make up ReferenceDirectionUtilities.
