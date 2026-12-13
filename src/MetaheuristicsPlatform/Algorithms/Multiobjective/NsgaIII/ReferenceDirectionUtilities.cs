using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multiobjective; // Share the Pareto result and comparison contracts.
namespace MetaheuristicsPlatform.Algorithms.Multiobjective.NsgaIII;
internal static class ReferenceDirectionUtilities
{ // Keep the implementation and owned state for ReferenceDirectionUtilities within this type.
    public static double[][] DasDennis(int objectives, int divisions)
    { // Prepare the local state needed to produce the result of DasDennis.
        if (objectives < 2) throw new ArgumentOutOfRangeException(nameof(objectives));
        if (divisions < 1) throw new ArgumentOutOfRangeException(nameof(divisions));
        List<double[]> result = new();
        int[] current = new int[objectives]; // Allocate storage for the incumbent solution before filling its entries.
        Generate(result, current, 0, divisions, divisions);
        return result.ToArray();
    } // End DasDennis after resolving its result or failure path.
    public static double[][] NormalizeObjectives(
        IReadOnlyList<MoCandidate> candidates,
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Prepare the local state needed to produce the result of NormalizeObjectives.
        int n = candidates.Count;
        int m = senses.Count;
        double[] ideal = new double[m];
        for (int objective = 0; objective < m; objective++)
        { // Process the current item selected by the objective index.
            ideal[objective] = double.PositiveInfinity;
            for (int i = 0; i < n; i++) // Process all n indexed items in order.
                ideal[objective] = Math.Min(
                    ideal[objective],
                    MultiobjectiveToolkit.Normalize(candidates[i].Objectives[objective], senses[objective]));
        } // Finish the current indexed update before advancing objective.
        double[][] translated = new double[n][];
        double[] maxima = new double[m];
        for (int i = 0; i < n; i++) // Process all n indexed items in order.
        { // Process the current item selected by the i index.
            translated[i] = new double[m];
            for (int objective = 0; objective < m; objective++)
            { // Process the current item selected by the objective index.
                translated[i][objective] =
                    MultiobjectiveToolkit.Normalize(candidates[i].Objectives[objective], senses[objective]) -
                    ideal[objective];
                maxima[objective] = Math.Max(maxima[objective], translated[i][objective]);
            } // Finish the current indexed update before advancing objective.
        } // Finish the current indexed update before advancing i.
        for (int i = 0; i < n; i++) // Process all n indexed items in order.
            for (int objective = 0; objective < m; objective++)
                translated[i][objective] /= Math.Max(maxima[objective], 1e-12);
        return translated;
    } // End NormalizeObjectives after resolving its result or failure path.
    public static (int Reference, double Distance) Associate(
        ReadOnlySpan<double> point,
        IReadOnlyList<double[]> directions)
    { // Prepare the local state needed to produce the result of Associate.
        int bestReference = 0; // Keep the best reference available while comparing subsequent candidates.
        double bestDistance = double.PositiveInfinity; // Keep the best distance available while comparing subsequent candidates.
        for (int reference = 0; reference < directions.Count; reference++)
        { // Process the current item selected by the reference index.
            double dot = 0.0;
            double norm = 0.0;
            for (int objective = 0; objective < point.Length; objective++) // Visit each element of point in index order.
            { // Process the current item selected by the objective index.
                dot += point[objective] * directions[reference][objective];
                norm += directions[reference][objective] * directions[reference][objective];
            } // Finish the current indexed update before advancing objective.
            double scale = norm <= 0.0 ? 0.0 : dot / norm;
            double distance = 0.0; // Initialize the computed distance before accumulating contributions.
            for (int objective = 0; objective < point.Length; objective++) // Visit each element of point in index order.
            { // Process the current item selected by the objective index.
                double delta = point[objective] - scale * directions[reference][objective];
                distance += delta * delta; // Accumulate this contribution in the computed distance.
            } // Finish the current indexed update before advancing objective.
            distance = Math.Sqrt(distance); // Update the computed distance for the current search step.
            if (distance < bestDistance)
            {
                bestDistance = distance;
                bestReference = reference;
            }
        } // Finish the current indexed update before advancing reference.
        return (bestReference, bestDistance);
    } // End Associate after resolving its result or failure path.
    private static void Generate(
        List<double[]> output,
        int[] current,
        int index,
        int remaining,
        int divisions)
    { // Limit intermediate state for Generate to the current operation.
        if (index == current.Length - 1)
        { // Apply the case selected by the size of the inputs or current state.
            current[index] = remaining; // Write the indexed entry from the incumbent solution into its indexed slot.
            double[] vector = new double[current.Length];
            for (int objective = 0; objective < current.Length; objective++) // Visit each element of current in index order.
                vector[objective] = current[objective] / (double)divisions;
            output.Add(vector);
            return;
        } // Finish processing the size-dependent case.
        for (int value = 0; value <= remaining; value++)
        { // Process the current item selected by the value index.
            current[index] = value; // Write the indexed entry from the incumbent solution into its indexed slot.
            Generate(output, current, index + 1, remaining - value, divisions);
        } // Finish the current indexed update before advancing value.
    } // Return control to the caller after Generate completes.
} // End the scope of the members that make up ReferenceDirectionUtilities.
