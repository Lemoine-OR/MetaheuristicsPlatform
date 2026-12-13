using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multiobjective; // Share the Pareto result and comparison contracts.
namespace MetaheuristicsPlatform.Algorithms.Multiobjective.SmsEmoa; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Multiobjective.SmsEmoa namespace.
internal static class HypervolumeUtilities // Keep the state and operations for HypervolumeUtilities together.
{ // Keep the implementation and owned state for HypervolumeUtilities within this type.
    public static double Contribution( // Expose the result of contribution through the double contract.
        IReadOnlyList<MoCandidate> front, // Receive the front through the IReadOnlyList<MoCandidate> contract.
        int index, // Receive the index through the int contract.
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Prepare the local state needed to produce the result of Contribution.
        double total = Hypervolume(front, senses); // Compute the running sum once for the operations that follow.
        List<MoCandidate> reduced = new(front.Count - 1); // Keep the reduced local to the operation that uses it below.
        for (int i = 0; i < front.Count; i++) // Process the indexed range using i to select the current entry.
            if (i != index) reduced.Add(front[i]); // Handle the case where the compared values differ.
        return Math.Max(0.0, total - Hypervolume(reduced, senses)); // Return the result produced by Max directly to the caller.
    } // End Contribution after resolving its result or failure path.
    private static double Hypervolume( // Expose the result of hypervolume through the double contract.
        IReadOnlyList<MoCandidate> points, // Receive the points through the IReadOnlyList<MoCandidate> contract.
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Prepare the local state needed to produce the result of Hypervolume.
        if (points.Count == 0) return 0.0; // Apply the case that requires these values to match.
        int dimensions = senses.Count; // Keep the dimensions local to the operation that uses it below.
        double[][] normalized = new double[points.Count][]; // Keep the normalized local to the operation that uses it below.
        double[] reference = new double[dimensions]; // Keep the reference local to the operation that uses it below.
        for (int i = 0; i < points.Count; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            normalized[i] = new double[dimensions]; // Store this step's value in the selected entry of normalized.
            for (int objective = 0; objective < dimensions; objective++) // Index this pass using the number of decision coordinates as its boundary.
                normalized[i][objective] = // Store this step's value in the selected entry of normalized[i].
                    MultiobjectiveToolkit.Normalize(points[i].Objectives[objective], senses[objective]); // Use the result of Normalize to refresh the selected buffer entry.
        } // Finish the current indexed update before advancing i.
        for (int objective = 0; objective < dimensions; objective++) // Index this pass using the number of decision coordinates as its boundary.
        { // Process the current item selected by the objective index.
            double min = double.PositiveInfinity; // Keep the min local to the operation that uses it below.
            double max = double.NegativeInfinity; // Keep the max local to the operation that uses it below.
            for (int i = 0; i < normalized.Length; i++) // Visit each element of normalized in index order.
            { // Process the current item selected by the i index.
                min = Math.Min(min, normalized[i][objective]); // Replace the min with the value returned by Min.
                max = Math.Max(max, normalized[i][objective]); // Replace the max with the value returned by Max.
            } // Finish the current indexed update before advancing i.
            reference[objective] = max + Math.Max(1e-9, 0.1 * Math.Max(max - min, 1e-9)); // Store this step's value in the selected entry of reference.
        } // Finish the current indexed update before advancing objective.
        return Recursive(normalized, reference, dimensions); // Return the result produced by Recursive directly to the caller.
    } // End Hypervolume after resolving its result or failure path.
    private static double Recursive(double[][] points, double[] reference, int dimensions) // Expose the result of recursive through the double contract.
    { // Prepare the local state needed to produce the result of Recursive.
        if (points.Length == 0) return 0.0; // Apply the case that requires these values to match.
        if (dimensions == 1) // Apply the case that requires these values to match.
        { // Keep the work that depends on this condition within the guarded path.
            double best = points.Min(point => point[0]); // Compute the best solution retained so far once for the operations that follow.
            return Math.Max(0.0, reference[0] - best); // Return the result produced by Max directly to the caller.
        } // Rejoin the enclosing operation after handling this condition.
        double volume = 0.0; // Keep the volume local to the operation that uses it below.
        double bound = reference[dimensions - 1]; // Keep the bound local to the operation that uses it below.
        double[][] ordered = points.OrderBy(point => point[dimensions - 1]).ToArray(); // Keep the ordered local to the operation that uses it below.
        for (int i = ordered.Length - 1; i >= 0; i--) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            double value = ordered[i][dimensions - 1]; // Keep the value local to the operation that uses it below.
            double height = bound - value; // Keep the height local to the operation that uses it below.
            if (height > 0.0) // Enter this case when the value reaches the upper side of the comparison boundary.
            { // Keep the work that depends on this condition within the guarded path.
                double[][] slice = new double[i + 1][]; // Keep the slice local to the operation that uses it below.
                for (int row = 0; row <= i; row++) // Process the indexed range using row to select the current entry.
                { // Process the current item selected by the row index.
                    slice[row] = new double[dimensions - 1]; // Store this step's value in the selected entry of slice.
                    Array.Copy(ordered[row], slice[row], dimensions - 1); // Perform the copy operation before continuing with this path.
                } // Finish the current indexed update before advancing row.
                double[] subReference = new double[dimensions - 1]; // Keep the sub reference local to the operation that uses it below.
                Array.Copy(reference, subReference, dimensions - 1); // Perform the copy operation before continuing with this path.
                volume += Recursive(slice, subReference, dimensions - 1) * height; // Accumulate this contribution in the volume.
                bound = value; // Set the bound for later work on this path.
            } // Rejoin the enclosing operation after handling this condition.
        } // Finish the current indexed update before advancing i.
        return volume; // Pass the resulting volume back to the caller.
    } // End Recursive after resolving its result or failure path.
} // End the scope of the members that make up HypervolumeUtilities.
