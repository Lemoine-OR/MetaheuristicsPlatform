using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multiobjective; // Share the Pareto result and comparison contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Multiobjective.Advanced; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Multiobjective.Advanced namespace.

internal static class MultiobjectiveAdvancedToolkit // Keep the state and operations for MultiobjectiveAdvancedToolkit together.
{ // Keep the implementation and owned state for MultiobjectiveAdvancedToolkit within this type.
    public static double[] NormalizeObjectives( // Expose the result of normalize objectives through the double[] contract.
        MoCandidate candidate, // Use the candidate solution supplied by the caller.
        IReadOnlyList<MoCandidate> population, // Use the parent population supplied by the caller.
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Prepare the local state needed to produce the result of NormalizeObjectives.
        int m = senses.Count; // Keep the m local to the operation that uses it below.
        double[] result = new double[m]; // Keep the result local to the operation that uses it below.

        for (int objective = 0; objective < m; objective++) // Process the indexed range using objective to select the current entry.
        { // Process the current item selected by the objective index.
            double minimum = double.PositiveInfinity; // Keep the minimum local to the operation that uses it below.
            double maximum = double.NegativeInfinity; // Keep the maximum local to the operation that uses it below.

            for (int i = 0; i < population.Count; i++) // Process the indexed range using i to select the current entry.
            { // Process the current item selected by the i index.
                double value = // Keep the value local to the operation that uses it below.
                    MultiobjectiveToolkit.Normalize( // Compute value from the inputs supplied in the following call.
                        population[i].Objectives[objective], // Pass the selected entry from population[i].Objectives to Normalize.
                        senses[objective]); // Pass the selected entry from senses to Normalize.

                minimum = Math.Min(minimum, value); // Replace the minimum with the value returned by Min.
                maximum = Math.Max(maximum, value); // Replace the maximum with the value returned by Max.
            } // Finish the current indexed update before advancing i.

            double current = // Compute the incumbent solution once for the operations that follow.
                MultiobjectiveToolkit.Normalize( // Compute the incumbent solution using the operation and inputs below.
                    candidate.Objectives[objective], // Pass the selected entry from candidate.Objectives to Normalize.
                    senses[objective]); // Pass the selected entry from senses to Normalize.

            result[objective] = // Store this step's value in the selected entry of result.
                (current - minimum) / // Use this value as the numerator.
                Math.Max(maximum - minimum, 1e-12); // Use this denominator to scale the numerator.
        } // Finish the current indexed update before advancing objective.

        return result; // Pass the resulting result back to the caller.
    } // End NormalizeObjectives after resolving its result or failure path.

    public static double ObjectiveDistance( // Expose the result of objective distance through the double contract.
        MoCandidate first, // Receive the first through the MoCandidate contract.
        MoCandidate second, // Receive the second through the MoCandidate contract.
        IReadOnlyList<MoCandidate> population, // Use the parent population supplied by the caller.
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Prepare the local state needed to produce the result of ObjectiveDistance.
        double[] a = // Keep the a local to the operation that uses it below.
            NormalizeObjectives( // Use the result of NormalizeObjectives as the a for subsequent work.
                first, // Supply first as input 1 to NormalizeObjectives.
                population, // Pass the parent population to NormalizeObjectives.
                senses); // Pass the directions for the objective coordinates to NormalizeObjectives.

        double[] b = // Keep the b local to the operation that uses it below.
            NormalizeObjectives( // Use the result of NormalizeObjectives as the b for subsequent work.
                second, // Supply second as input 1 to NormalizeObjectives.
                population, // Pass the parent population to NormalizeObjectives.
                senses); // Pass the directions for the objective coordinates to NormalizeObjectives.

        double sum = 0.0; // Initialize the running sum before accumulating contributions.

        for (int objective = 0; objective < a.Length; objective++) // Visit each element of a in index order.
        { // Process the current item selected by the objective index.
            double delta = a[objective] - b[objective]; // Keep the delta local to the operation that uses it below.
            sum += delta * delta; // Accumulate this contribution in the running sum.
        } // Finish the current indexed update before advancing objective.

        return Math.Sqrt(sum); // Return the result produced by Sqrt directly to the caller.
    } // End ObjectiveDistance after resolving its result or failure path.

    public static double DecisionDistance( // Expose the result of decision distance through the double contract.
        ReadOnlySpan<double> first, // Receive the first through the ReadOnlySpan<double> contract.
        ReadOnlySpan<double> second) // Receive the second through the ReadOnlySpan<double> contract.
    { // Prepare the local state needed to produce the result of DecisionDistance.
        double sum = 0.0; // Initialize the running sum before accumulating contributions.

        for (int coordinate = 0; coordinate < first.Length; coordinate++) // Visit each element of first in index order.
        { // Process the current item selected by the coordinate index.
            double delta = first[coordinate] - second[coordinate]; // Keep the delta local to the operation that uses it below.
            sum += delta * delta; // Accumulate this contribution in the running sum.
        } // Finish the current indexed update before advancing coordinate.

        return Math.Sqrt(sum); // Return the result produced by Sqrt directly to the caller.
    } // End DecisionDistance after resolving its result or failure path.

    public static List<MoCandidate> Nondominated( // Expose the result of nondominated through the List<MoCandidate> contract.
        IReadOnlyList<MoCandidate> candidates, // Receive the candidates through the IReadOnlyList<MoCandidate> contract.
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Prepare the local state needed to produce the result of Nondominated.
        List<MoCandidate> result = new(); // Keep the result local to the operation that uses it below.

        for (int i = 0; i < candidates.Count; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            bool dominated = false; // Keep the dominated local to the operation that uses it below.

            for (int j = 0; j < candidates.Count; j++) // Process the indexed range using j to select the current entry.
            { // Process the current item selected by the j index.
                if (i == j) // Apply the case that requires these values to match.
                    continue; // Leave this entry out of the remaining work for the current pass.

                if (ParetoDominance.Compare( // Enter this case when the value reaches the lower side of the comparison boundary.
                        candidates[j].Objectives, // Read the objectives value for Compare.
                        candidates[i].Objectives, // Read the objectives value for Compare.
                        senses) < 0) // Interpret each objective coordinate in its own optimization direction.
                { // Keep the work that depends on this condition within the guarded path.
                    dominated = true; // Set the dominated for later work on this path.
                    break; // End the current traversal once this branch establishes its outcome.
                } // Rejoin the enclosing operation after handling this condition.
            } // Finish the current indexed update before advancing j.

            if (!dominated) // Handle the case rejected by the predicate.
                result.Add(candidates[i]); // Retain the supplied entry in the destination collection.
        } // Finish the current indexed update before advancing i.

        return result; // Pass the resulting result back to the caller.
    } // End Nondominated after resolving its result or failure path.

    public static List<MoCandidate> TruncateByClustering( // Expose the result of truncate by clustering through the List<MoCandidate> contract.
        IReadOnlyList<MoCandidate> candidates, // Receive the candidates through the IReadOnlyList<MoCandidate> contract.
        int size, // Receive the size through the int contract.
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Prepare the local state needed to produce the result of TruncateByClustering.
        List<List<MoCandidate>> clusters = // Keep the clusters local to the operation that uses it below.
            candidates // Use the result of ToList as the clusters for subsequent work.
                .Select( // Project each input entry to the form consumed by the next stage.
                    candidate => // Use the candidate solution supplied by the caller.
                        new List<MoCandidate> // Complete the type arguments selected for List.
                        { // Supply the configuration values before the constructed object is used.
                            MultiobjectiveToolkit.Clone(candidate) // Capture a copy for use independently of subsequent updates.
                        }) // Finish supplying this expression's values before proceeding to its consumer.
                .ToList(); // Materialize the sequence for stable indexed access or local changes.

        while (clusters.Count > size) // Recheck the continuation condition before performing another pass.
        { // Perform one pass while the loop condition still permits progress.
            int firstCluster = 0; // Keep the first cluster local to the operation that uses it below.
            int secondCluster = 1; // Keep the second cluster local to the operation that uses it below.
            double bestDistance = double.PositiveInfinity; // Keep the best distance available while comparing subsequent candidates.

            for (int first = 0; first < clusters.Count; first++) // Process the indexed range using first to select the current entry.
            { // Process the current item selected by the first index.
                for (int second = first + 1; // Process the indexed range using second to select the current entry.
                     second < clusters.Count; // Keep this pass within the range ending at clusters.Count.
                     second++) // Advance the traversal index only after processing the current entry.
                { // Process the current item selected by the second index.
                    double distance = // Compute the computed distance once for the operations that follow.
                        AverageClusterDistance( // Compute the computed distance using the operation and inputs below.
                            clusters[first], // Pass the selected entry from clusters to AverageClusterDistance.
                            clusters[second], // Pass the selected entry from clusters to AverageClusterDistance.
                            candidates, // Supply candidates as input 3 to AverageClusterDistance.
                            senses); // Use the directions for the objective coordinates as an input to the comparison.

                    if (distance < bestDistance) // Enter this case when the value reaches the lower side of the comparison boundary.
                    { // Keep the work that depends on this condition within the guarded path.
                        bestDistance = distance; // Set the best distance for later work on this path.
                        firstCluster = first; // Set the first cluster for later work on this path.
                        secondCluster = second; // Set the second cluster for later work on this path.
                    } // Rejoin the enclosing operation after handling this condition.
                } // Finish the current indexed update before advancing second.
            } // Finish the current indexed update before advancing first.

            clusters[firstCluster].AddRange( // Append the supplied group of entries in one operation.
                clusters[secondCluster]); // Pass the selected entry from clusters to AddRange.

            clusters.RemoveAt( // Exclude the selected entry from the collection before later consumers inspect it.
                secondCluster); // Supply secondCluster as input 1 to RemoveAt.
        } // Return to the condition before attempting another pass.

        List<MoCandidate> representatives = // Keep the representatives local to the operation that uses it below.
            new(size); // Construct the value used for representatives before invoking its consumers.

        foreach (List<MoCandidate> cluster in clusters) // Process each cluster from the supplied sequence.
        { // Handle the current cluster from the input sequence.
            MoCandidate representative = // Keep the representative local to the operation that uses it below.
                cluster // Use the result of First as the representative for subsequent work.
                    .OrderBy( // Apply the stated ordering key to the sequence.
                        candidate => // Use the candidate solution supplied by the caller.
                            cluster.Sum( // Supply the final input to Sum before using its outcome.
                                other => // Supply a callback that the enclosing operation invokes with its current input.
                                    MultiobjectiveAdvancedToolkit.ObjectiveDistance( // Supply the final input to ObjectiveDistance before using its outcome.
                                        candidate, // Use the candidate solution as an input to the comparison.
                                        other, // Supply other as input 2 to ObjectiveDistance.
                                        candidates, // Supply candidates as input 3 to ObjectiveDistance.
                                        senses))) // Use the directions for the objective coordinates as an input to the comparison.
                    .First(); // Read or invoke the first member on the value produced above.

            representatives.Add( // Retain the supplied entry in the destination collection.
                MultiobjectiveToolkit.Clone( // Capture a copy for use independently of subsequent updates.
                    representative)); // Supply representative as input 1 to Clone.
        } // Finish the current cluster before advancing the sequence.

        return representatives; // Pass the resulting representatives back to the caller.
    } // End TruncateByClustering after resolving its result or failure path.

    public static List<MoCandidate> TruncateByNearestNeighbor( // Expose the result of truncate by nearest neighbor through the List<MoCandidate> contract.
        IReadOnlyList<MoCandidate> candidates, // Receive the candidates through the IReadOnlyList<MoCandidate> contract.
        int size, // Receive the size through the int contract.
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Prepare the local state needed to produce the result of TruncateByNearestNeighbor.
        List<MoCandidate> working = // Keep the working local to the operation that uses it below.
            candidates // Use the result of ToList as the working for subsequent work.
                .Select(MultiobjectiveToolkit.Clone) // Project each input entry to the form consumed by the next stage.
                .ToList(); // Materialize the sequence for stable indexed access or local changes.

        while (working.Count > size) // Recheck the continuation condition before performing another pass.
        { // Perform one pass while the loop condition still permits progress.
            int removeIndex = 0; // Record the remove index for later lookup or update.
            double[]? bestSignature = null; // Keep the best signature available while comparing subsequent candidates.

            for (int i = 0; i < working.Count; i++) // Process the indexed range using i to select the current entry.
            { // Process the current item selected by the i index.
                List<double> distances = new(); // Keep the distances local to the operation that uses it below.

                for (int j = 0; j < working.Count; j++) // Process the indexed range using j to select the current entry.
                { // Process the current item selected by the j index.
                    if (i == j) // Apply the case that requires these values to match.
                        continue; // Leave this entry out of the remaining work for the current pass.

                    distances.Add( // Retain the supplied entry in the destination collection.
                        ObjectiveDistance( // Use the value computed by ObjectiveDistance as an input to Add.
                            working[i], // Pass the selected entry from working to ObjectiveDistance.
                            working[j], // Pass the selected entry from working to ObjectiveDistance.
                            working, // Supply working as input 3 to ObjectiveDistance.
                            senses)); // Use the directions for the objective coordinates as an input to the comparison.
                } // Finish the current indexed update before advancing j.

                distances.Sort(); // Order the supplied entries before the next selection or lookup.
                double[] signature = distances.ToArray(); // Keep the signature local to the operation that uses it below.

                if (bestSignature is null || // Take this branch when any of the stated alternatives holds.
                    LexicographicallySmaller( // Allow this alternative condition to satisfy the check.
                        signature, // Supply signature as input 1 to LexicographicallySmaller.
                        bestSignature)) // Supply bestSignature as input 2 to LexicographicallySmaller.
                { // Keep the work that depends on this condition within the guarded path.
                    bestSignature = signature; // Set the best signature for later work on this path.
                    removeIndex = i; // Set the remove index for later work on this path.
                } // Rejoin the enclosing operation after handling this condition.
            } // Finish the current indexed update before advancing i.

            working.RemoveAt(removeIndex); // Exclude the selected entry from the collection before later consumers inspect it.
        } // Return to the condition before attempting another pass.

        return working; // Pass the resulting working back to the caller.
    } // End TruncateByNearestNeighbor after resolving its result or failure path.

    public static double VectorAngle( // Expose the result of vector angle through the double contract.
        ReadOnlySpan<double> first, // Receive the first through the ReadOnlySpan<double> contract.
        ReadOnlySpan<double> second) // Receive the second through the ReadOnlySpan<double> contract.
    { // Prepare the local state needed to produce the result of VectorAngle.
        double dot = 0.0; // Keep the dot local to the operation that uses it below.
        double firstNorm = 0.0; // Keep the first norm local to the operation that uses it below.
        double secondNorm = 0.0; // Keep the second norm local to the operation that uses it below.

        for (int i = 0; i < first.Length; i++) // Visit each element of first in index order.
        { // Process the current item selected by the i index.
            dot += first[i] * second[i]; // Accumulate this contribution in the dot.
            firstNorm += first[i] * first[i]; // Accumulate this contribution in the first norm.
            secondNorm += second[i] * second[i]; // Accumulate this contribution in the second norm.
        } // Finish the current indexed update before advancing i.

        double denominator = // Keep the denominator local to the operation that uses it below.
            Math.Sqrt(firstNorm) * // Take the square root after computing the supplied expression.
            Math.Sqrt(secondNorm); // Take the square root after computing the supplied expression.

        if (denominator <= 1e-15) // Enter this case when the value reaches the lower side of the comparison boundary.
            return Math.PI / 2.0; // Return the computed value without retaining local intermediate state.

        double cosine = // Keep the cosine local to the operation that uses it below.
            Math.Clamp( // Project the value into the lower and upper limits supplied below.
                dot / denominator, // Project this proposed value into the permitted interval.
                -1.0, // Supply the smallest value admitted by the projection.
                1.0); // Supply the largest value admitted by the projection.

        return Math.Acos(cosine); // Return the result produced by Acos directly to the caller.
    } // End VectorAngle after resolving its result or failure path.

    public static double[] UnitDirection( // Expose the result of unit direction through the double[] contract.
        MoCandidate candidate, // Use the candidate solution supplied by the caller.
        IReadOnlyList<MoCandidate> population, // Use the parent population supplied by the caller.
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Prepare the local state needed to produce the result of UnitDirection.
        double[] vector = // Keep the vector local to the operation that uses it below.
            NormalizeObjectives( // Compute vector from the inputs supplied in the following call.
                candidate, // Pass the candidate solution to NormalizeObjectives.
                population, // Pass the parent population to NormalizeObjectives.
                senses); // Pass the directions for the objective coordinates to NormalizeObjectives.

        double norm = // Keep the norm local to the operation that uses it below.
            Math.Sqrt( // Take the square root of the expression assembled below.
                vector.Sum( // Use the value computed by Sum as an input to Sqrt.
                    value => // Supply a callback that the enclosing operation invokes with its current input.
                        value * value)); // Finish establishing the local norm before using it below.

        if (norm <= 1e-15) // Enter this case when the value reaches the lower side of the comparison boundary.
            return vector; // Pass the resulting vector back to the caller.

        for (int i = 0; i < vector.Length; i++) // Visit each element of vector in index order.
            vector[i] /= norm; // Normalize the selected buffer entry by this divisor.

        return vector; // Pass the resulting vector back to the caller.
    } // End UnitDirection after resolving its result or failure path.

    public static int TournamentByFitness( // Expose the result of tournament by fitness through the int contract.
        IReadOnlyList<MoCandidate> population, // Use the parent population supplied by the caller.
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        bool smallerIsBetter = true) // Receive the smaller is better through the bool contract.
    { // Prepare the local state needed to produce the result of TournamentByFitness.
        int first = // Keep the first local to the operation that uses it below.
            random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                population.Count); // Set the exclusive upper endpoint of the integer draw.

        int second = // Keep the second local to the operation that uses it below.
            random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                population.Count); // Set the exclusive upper endpoint of the integer draw.

        double a = population[first].Fitness; // Keep the a local to the operation that uses it below.
        double b = population[second].Fitness; // Keep the b local to the operation that uses it below.

        if (a == b) // Apply the case that requires these values to match.
            return random.NextDouble() < 0.5 // Choose the caller-visible result according to the condition below.
                ? first // Use this value when the preceding condition holds.
                : second; // Use this alternative when the preceding condition fails.

        if (smallerIsBetter) // Use the smaller is better flag to select this path.
            return a < b ? first : second; // Choose the caller-visible result according to the condition below.

        return a > b ? first : second; // Choose the caller-visible result according to the condition below.
    } // End TournamentByFitness after resolving its result or failure path.

    public static double[] RandomWeights( // Expose the result of random weights through the double[] contract.
        int objectives, // Use the objective coordinates supplied by the caller.
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    { // Prepare the local state needed to produce the result of RandomWeights.
        double[] weights = // Allocate storage for the configured weight data before filling its entries.
            new double[objectives]; // Allocate the array that will hold the configured weight data.

        double sum = 0.0; // Initialize the running sum before accumulating contributions.

        for (int objective = 0; // Index this pass using the objective coordinates as its boundary.
             objective < objectives; // Keep this pass within the range ending at objectives.
             objective++) // Advance the objective value after accounting for the current item.
        { // Process the current item selected by the objective index.
            double value = // Keep the value local to the operation that uses it below.
                -Math.Log( // Compute the initial value with the indicated sign or logical test.
                    Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                        random.NextDouble(), // Use this as the first value in the max comparison.
                        1e-15)); // Compare against this second value before choosing the max.

            weights[objective] = value; // Write the indexed entry from the configured weight data into its indexed slot.
            sum += value; // Accumulate this contribution in the running sum.
        } // Finish the current indexed update before advancing objective.

        for (int objective = 0; // Index this pass using the objective coordinates as its boundary.
             objective < objectives; // Keep this pass within the range ending at objectives.
             objective++) // Advance the objective value after accounting for the current item.
            weights[objective] /= sum; // Normalize the indexed entry from the configured weight data by the supplied divisor.

        return weights; // Return the configured weight data to the caller.
    } // End RandomWeights after resolving its result or failure path.

    public static double Pbi( // Expose the result of pbi through the double contract.
        ReadOnlySpan<double> normalizedObjectives, // Receive the normalized objectives through the ReadOnlySpan<double> contract.
        ReadOnlySpan<double> direction, // Receive the direction through the ReadOnlySpan<double> contract.
        double theta) // Receive the theta through the double contract.
    { // Prepare the local state needed to produce the result of Pbi.
        double norm = 0.0; // Keep the norm local to the operation that uses it below.

        for (int i = 0; i < direction.Length; i++) // Visit each element of direction in index order.
            norm += direction[i] * direction[i]; // Accumulate this contribution in the norm.

        norm = // Replace the norm with the value returned by Sqrt.
            Math.Sqrt( // Take the square root of the expression assembled below.
                Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                    norm, // Use this as the first value in the max comparison.
                    1e-15)); // Compare against this second value before choosing the max.

        double d1 = 0.0; // Keep the d1 local to the operation that uses it below.

        for (int i = 0; i < direction.Length; i++) // Visit each element of direction in index order.
            d1 += // Accumulate this contribution in the d1.
                normalizedObjectives[i] * // Use this value as a factor in the product.
                direction[i] / // Use this value as a factor in the product.
                norm; // Use this denominator to scale the numerator.

        double d2Squared = 0.0; // Keep the d2 squared local to the operation that uses it below.

        for (int i = 0; i < direction.Length; i++) // Visit each element of direction in index order.
        { // Process the current item selected by the i index.
            double projection = // Keep the projection local to the operation that uses it below.
                d1 * // Use this value as a factor in the product.
                direction[i] / // Use this value as a factor in the product.
                norm; // Use this denominator to scale the numerator.

            double delta = // Keep the delta local to the operation that uses it below.
                normalizedObjectives[i] - // Use this value as the starting value of the difference.
                projection; // Subtract the projection from the first term.

            d2Squared += delta * delta; // Accumulate this contribution in the d2 squared.
        } // Finish the current indexed update before advancing i.

        return d1 + // Return the computed value without retaining local intermediate state.
            theta * // Use the theta as a factor in the product.
            Math.Sqrt(d2Squared); // Take the square root after computing the supplied expression.
    } // End Pbi after resolving its result or failure path.

    public static double[] IdealPoint( // Expose the result of ideal point through the double[] contract.
        IReadOnlyList<MoCandidate> population, // Use the parent population supplied by the caller.
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Prepare the local state needed to produce the result of IdealPoint.
        double[] ideal = // Keep the ideal local to the operation that uses it below.
            Enumerable.Repeat( // Compute ideal from the inputs supplied in the following call.
                double.PositiveInfinity, // Read the positive infinity value for Repeat.
                senses.Count) // Use senses's count as an input to Repeat.
            .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        foreach (MoCandidate candidate in population) // Process each candidate from the supplied sequence.
            for (int objective = 0; // Process the indexed range using objective to select the current entry.
                 objective < senses.Count; // Keep this pass within the range ending at senses.Count.
                 objective++) // Advance the objective value after accounting for the current item.
                ideal[objective] = // Store this step's value in the selected entry of ideal.
                    Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                        ideal[objective], // Use this as the first value in the min comparison.
                        MultiobjectiveToolkit.Normalize( // Compare against this second value before choosing the min.
                            candidate.Objectives[objective], // Pass the selected entry from candidate.Objectives to Normalize.
                            senses[objective])); // Pass the selected entry from senses to Normalize.

        return ideal; // Pass the resulting ideal back to the caller.
    } // End IdealPoint after resolving its result or failure path.

    public static double[] RelativeObjectives( // Expose the result of relative objectives through the double[] contract.
        MoCandidate candidate, // Use the candidate solution supplied by the caller.
        ReadOnlySpan<double> ideal, // Receive the ideal through the ReadOnlySpan<double> contract.
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Prepare the local state needed to produce the result of RelativeObjectives.
        double[] result = // Keep the result local to the operation that uses it below.
            new double[senses.Count]; // Reserve the ordered storage for result before its entries are used.

        for (int objective = 0; // Process the indexed range using objective to select the current entry.
             objective < senses.Count; // Keep this pass within the range ending at senses.Count.
             objective++) // Advance the objective value after accounting for the current item.
            result[objective] = // Store this step's value in the selected entry of result.
                Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                    0.0, // Use this as the first value in the max comparison.
                    MultiobjectiveToolkit.Normalize( // Compare against this second value before choosing the max.
                        candidate.Objectives[objective], // Pass the selected entry from candidate.Objectives to Normalize.
                        senses[objective]) - // Pass the selected entry from senses to Normalize.
                    ideal[objective]); // Subtract this value from the first term.

        return result; // Pass the resulting result back to the caller.
    } // End RelativeObjectives after resolving its result or failure path.

    public static double Determinant(double[,] matrix) // Expose the result of determinant through the double contract.
    { // Prepare the local state needed to produce the result of Determinant.
        int n = matrix.GetLength(0); // Keep the n local to the operation that uses it below.
        double[,] work = // Keep the work local to the operation that uses it below.
            (double[,])matrix.Clone(); // Provide the initial value for the work.

        double determinant = 1.0; // Keep the determinant local to the operation that uses it below.

        for (int column = 0; column < n; column++) // Process the indexed range using column to select the current entry.
        { // Process the current item selected by the column index.
            int pivot = column; // Keep the pivot local to the operation that uses it below.

            for (int row = column + 1; row < n; row++) // Process the indexed range using row to select the current entry.
                if (Math.Abs(work[row, column]) > // Enter this case when the value reaches the upper side of the comparison boundary.
                    Math.Abs(work[pivot, column])) // Use the magnitude so the sign does not affect this quantity.
                    pivot = row; // Set the pivot for later work on this path.

            if (Math.Abs(work[pivot, column]) <= 1e-15) // Enter this case when the value reaches the lower side of the comparison boundary.
                return 0.0; // Report the fixed numeric outcome for this case.

            if (pivot != column) // Handle the case where the compared values differ.
            { // Keep the work that depends on this condition within the guarded path.
                for (int j = 0; j < n; j++) // Process the indexed range using j to select the current entry.
                { // Process the current item selected by the j index.
                    double temporary = // Keep the temporary local to the operation that uses it below.
                        work[column, j]; // Provide the initial value for the temporary.

                    work[column, j] = // Store this step's value in the selected entry of work.
                        work[pivot, j]; // Read the selected indexed value into the selected buffer entry.

                    work[pivot, j] = // Store this step's value in the selected entry of work.
                        temporary; // Store the updated value for later work in this operation.
                } // Finish the current indexed update before advancing j.

                determinant = // Set the determinant for later work on this path.
                    -determinant; // Use this value for the determinant update.
            } // Rejoin the enclosing operation after handling this condition.

            double diagonal = // Keep the diagonal local to the operation that uses it below.
                work[column, column]; // Provide the initial value for the diagonal.

            determinant *= diagonal; // Scale the determinant before using it again.

            for (int row = column + 1; row < n; row++) // Process the indexed range using row to select the current entry.
            { // Process the current item selected by the row index.
                double factor = // Keep the factor local to the operation that uses it below.
                    work[row, column] / // Use this value as the numerator.
                    diagonal; // Use this denominator to scale the numerator.

                for (int j = column + 1; j < n; j++) // Process the indexed range using j to select the current entry.
                    work[row, j] -= // Remove the contribution from the selected entry of work.
                        factor * // Use the factor as a factor in the product.
                        work[column, j]; // Use this value as a factor in the product.
            } // Finish the current indexed update before advancing row.
        } // Finish the current indexed update before advancing column.

        return determinant; // Pass the resulting determinant back to the caller.
    } // End Determinant after resolving its result or failure path.

    public static double[,] Cholesky(double[,] matrix) // Expose the result of cholesky through the double[,] contract.
    { // Prepare the local state needed to produce the result of Cholesky.
        int n = matrix.GetLength(0); // Keep the n local to the operation that uses it below.
        double[,] lower = new double[n, n]; // Allocate storage for the lower bound before filling its entries.

        for (int i = 0; i < n; i++) // Process all n indexed items in order.
        { // Process the current item selected by the i index.
            for (int j = 0; j <= i; j++) // Process the indexed range using j to select the current entry.
            { // Process the current item selected by the j index.
                double sum = // Read the running sum from the relevant indexed position.
                    matrix[i, j]; // Provide the initial value for the sum.

                for (int k = 0; k < j; k++) // Process the indexed range using k to select the current entry.
                    sum -= // Deduct this contribution from the running sum.
                        lower[i, k] * // Use the indexed entry from the lower bound in the multiplicative term.
                        lower[j, k]; // Use the indexed entry from the lower bound in the multiplicative term.

                if (i == j) // Apply the case that requires these values to match.
                    lower[i, j] = // Write the indexed entry from the lower bound into its indexed slot.
                        Math.Sqrt( // Take the square root of the expression assembled below.
                            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                                sum, // Pass the running sum to Max.
                                1e-12)); // Compare against this second value before choosing the max.
                else // Select the alternative path when the preceding guard does not hold.
                    lower[i, j] = // Write the indexed entry from the lower bound into its indexed slot.
                        sum / // Use the running sum as the numerator.
                        Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                            lower[j, j], // Use this as the first value in the max comparison.
                            1e-12); // Compare against this second value before choosing the max.
            } // Finish the current indexed update before advancing j.
        } // Finish the current indexed update before advancing i.

        return lower; // Return the lower bound to the caller.
    } // End Cholesky after resolving its result or failure path.

    public static double NextGaussian(IRandomSource random) // Expose the result of next gaussian through the double contract.
    { // Prepare the local state needed to produce the result of NextGaussian.
        double u1 = // Keep the u1 local to the operation that uses it below.
            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                random.NextDouble(), // Use this as the first value in the max comparison.
                1e-15); // Compare against this second value before choosing the max.

        double u2 = // Keep the u2 local to the operation that uses it below.
            random.NextDouble(); // Draw the stochastic input from the current random source.

        return // Return the computed value without retaining local intermediate state.
            Math.Sqrt( // Take the square root of the expression assembled below.
                -2.0 * // Use this value as a factor in the product.
                Math.Log(u1)) * // Use this value as a factor in the product.
            Math.Cos( // Use this value as a factor in the product.
                2.0 * // Use this value as a factor in the product.
                Math.PI * // Use this value as a factor in the product.
                u2); // Use this value as a factor in the product.
    } // End NextGaussian after resolving its result or failure path.

    private static double AverageClusterDistance( // Expose the result of average cluster distance through the double contract.
        IReadOnlyList<MoCandidate> first, // Receive the first through the IReadOnlyList<MoCandidate> contract.
        IReadOnlyList<MoCandidate> second, // Receive the second through the IReadOnlyList<MoCandidate> contract.
        IReadOnlyList<MoCandidate> population, // Use the parent population supplied by the caller.
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Prepare the local state needed to produce the result of AverageClusterDistance.
        double total = 0.0; // Initialize the running sum before accumulating contributions.
        int count = 0; // Keep the count local to the operation that uses it below.

        foreach (MoCandidate a in first) // Process each a from the supplied sequence.
            foreach (MoCandidate b in second) // Process each b from the supplied sequence.
            { // Handle the current b from the input sequence.
                total += // Accumulate this contribution in the running sum.
                    ObjectiveDistance( // Use the result of ObjectiveDistance to refresh the total.
                        a, // Supply a as input 1 to ObjectiveDistance.
                        b, // Supply b as input 2 to ObjectiveDistance.
                        population, // Use the parent population as an input to the comparison.
                        senses); // Use the directions for the objective coordinates as an input to the comparison.

                count++; // Advance the count after processing the current value.
            } // Finish the current b before advancing the sequence.

        return total / // Return the computed value without retaining local intermediate state.
            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                count, // Use this as the first value in the max comparison.
                1); // Compare against this second value before choosing the max.
    } // End AverageClusterDistance after resolving its result or failure path.

    private static bool LexicographicallySmaller( // Expose the result of lexicographically smaller through the bool contract.
        IReadOnlyList<double> first, // Receive the first through the IReadOnlyList<double> contract.
        IReadOnlyList<double> second) // Receive the second through the IReadOnlyList<double> contract.
    { // Prepare the local state needed to produce the result of LexicographicallySmaller.
        int length = // Keep the length local to the operation that uses it below.
            Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                first.Count, // Use this as the first value in the min comparison.
                second.Count); // Compare against this second value before choosing the min.

        for (int i = 0; i < length; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            if (first[i] < second[i] - 1e-15) // Enter this case when the value reaches the lower side of the comparison boundary.
                return true; // Report the affirmative outcome for this path.

            if (first[i] > second[i] + 1e-15) // Enter this case when the value reaches the upper side of the comparison boundary.
                return false; // Report the negative outcome for this path.
        } // Finish the current indexed update before advancing i.

        return first.Count < second.Count; // Use the comparison outcome as the method's result.
    } // End LexicographicallySmaller after resolving its result or failure path.
} // End the scope of the members that make up MultiobjectiveAdvancedToolkit.
