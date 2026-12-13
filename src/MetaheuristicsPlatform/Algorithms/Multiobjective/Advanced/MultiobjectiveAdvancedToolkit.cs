using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multiobjective; // Share the Pareto result and comparison contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Multiobjective.Advanced;

internal static class MultiobjectiveAdvancedToolkit
{ // Keep the implementation and owned state for MultiobjectiveAdvancedToolkit within this type.
    public static double[] NormalizeObjectives(
        MoCandidate candidate,
        IReadOnlyList<MoCandidate> population,
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    {
        int m = senses.Count;
        double[] result = new double[m];

        for (int objective = 0; objective < m; objective++)
        { // Process the current item selected by the objective index.
            double minimum = double.PositiveInfinity;
            double maximum = double.NegativeInfinity;

            for (int i = 0; i < population.Count; i++)
            { // Process the current item selected by the i index.
                double value =
                    MultiobjectiveToolkit.Normalize(
                        population[i].Objectives[objective],
                        senses[objective]);

                minimum = Math.Min(minimum, value);
                maximum = Math.Max(maximum, value);
            } // Finish the current indexed update before advancing i.

            double current = // Compute the incumbent solution once for the operations that follow.
                MultiobjectiveToolkit.Normalize( // Compute the incumbent solution using the operation and inputs below.
                    candidate.Objectives[objective],
                    senses[objective]);

            result[objective] =
                (current - minimum) /
                Math.Max(maximum - minimum, 1e-12);
        } // Finish the current indexed update before advancing objective.

        return result;
    }

    public static double ObjectiveDistance(
        MoCandidate first,
        MoCandidate second,
        IReadOnlyList<MoCandidate> population,
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    {
        double[] a =
            NormalizeObjectives(
                first,
                population, // Pass the parent population to NormalizeObjectives.
                senses); // Pass the directions for the objective coordinates to NormalizeObjectives.

        double[] b =
            NormalizeObjectives(
                second,
                population, // Pass the parent population to NormalizeObjectives.
                senses); // Pass the directions for the objective coordinates to NormalizeObjectives.

        double sum = 0.0; // Initialize the running sum before accumulating contributions.

        for (int objective = 0; objective < a.Length; objective++) // Visit each element of a in index order.
        { // Process the current item selected by the objective index.
            double delta = a[objective] - b[objective];
            sum += delta * delta; // Accumulate this contribution in the running sum.
        } // Finish the current indexed update before advancing objective.

        return Math.Sqrt(sum);
    }

    public static double DecisionDistance(
        ReadOnlySpan<double> first,
        ReadOnlySpan<double> second)
    {
        double sum = 0.0; // Initialize the running sum before accumulating contributions.

        for (int coordinate = 0; coordinate < first.Length; coordinate++) // Visit each element of first in index order.
        { // Process the current item selected by the coordinate index.
            double delta = first[coordinate] - second[coordinate];
            sum += delta * delta; // Accumulate this contribution in the running sum.
        } // Finish the current indexed update before advancing coordinate.

        return Math.Sqrt(sum);
    }

    public static List<MoCandidate> Nondominated(
        IReadOnlyList<MoCandidate> candidates,
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    {
        List<MoCandidate> result = new();

        for (int i = 0; i < candidates.Count; i++)
        { // Process the current item selected by the i index.
            bool dominated = false;

            for (int j = 0; j < candidates.Count; j++)
            { // Process the current item selected by the j index.
                if (i == j)
                    continue;

                if (ParetoDominance.Compare(
                        candidates[j].Objectives,
                        candidates[i].Objectives,
                        senses) < 0) // Interpret each objective coordinate in its own optimization direction.
                {
                    dominated = true;
                    break;
                }
            } // Finish the current indexed update before advancing j.

            if (!dominated)
                result.Add(candidates[i]);
        } // Finish the current indexed update before advancing i.

        return result;
    }

    public static List<MoCandidate> TruncateByClustering(
        IReadOnlyList<MoCandidate> candidates,
        int size,
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    {
        List<List<MoCandidate>> clusters =
            candidates
                .Select(
                    candidate =>
                        new List<MoCandidate>
                        { // Supply the configuration values before the constructed object is used.
                            MultiobjectiveToolkit.Clone(candidate)
                        })
                .ToList(); // Materialize the sequence for stable indexed access or local changes.

        while (clusters.Count > size)
        { // Perform one pass while the loop condition still permits progress.
            int firstCluster = 0;
            int secondCluster = 1;
            double bestDistance = double.PositiveInfinity;

            for (int first = 0; first < clusters.Count; first++)
            { // Process the current item selected by the first index.
                for (int second = first + 1;
                     second < clusters.Count;
                     second++)
                { // Process the current item selected by the second index.
                    double distance = // Compute the computed distance once for the operations that follow.
                        AverageClusterDistance( // Compute the computed distance using the operation and inputs below.
                            clusters[first],
                            clusters[second],
                            candidates,
                            senses); // Use the directions for the objective coordinates as an input to the comparison.

                    if (distance < bestDistance)
                    {
                        bestDistance = distance;
                        firstCluster = first;
                        secondCluster = second;
                    }
                } // Finish the current indexed update before advancing second.
            } // Finish the current indexed update before advancing first.

            clusters[firstCluster].AddRange(
                clusters[secondCluster]);

            clusters.RemoveAt(
                secondCluster);
        } // Return to the condition before attempting another pass.

        List<MoCandidate> representatives =
            new(size);

        foreach (List<MoCandidate> cluster in clusters)
        { // Handle the current cluster from the input sequence.
            MoCandidate representative =
                cluster
                    .OrderBy(
                        candidate =>
                            cluster.Sum(
                                other =>
                                    MultiobjectiveAdvancedToolkit.ObjectiveDistance(
                                        candidate, // Use the candidate solution as an input to the comparison.
                                        other,
                                        candidates,
                                        senses))) // Use the directions for the objective coordinates as an input to the comparison.
                    .First();

            representatives.Add(
                MultiobjectiveToolkit.Clone(
                    representative));
        } // Finish the current cluster before advancing the sequence.

        return representatives;
    }

    public static List<MoCandidate> TruncateByNearestNeighbor(
        IReadOnlyList<MoCandidate> candidates,
        int size,
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    {
        List<MoCandidate> working =
            candidates
                .Select(MultiobjectiveToolkit.Clone)
                .ToList(); // Materialize the sequence for stable indexed access or local changes.

        while (working.Count > size)
        { // Perform one pass while the loop condition still permits progress.
            int removeIndex = 0;
            double[]? bestSignature = null;

            for (int i = 0; i < working.Count; i++)
            { // Process the current item selected by the i index.
                List<double> distances = new();

                for (int j = 0; j < working.Count; j++)
                { // Process the current item selected by the j index.
                    if (i == j)
                        continue;

                    distances.Add(
                        ObjectiveDistance(
                            working[i],
                            working[j],
                            working,
                            senses)); // Use the directions for the objective coordinates as an input to the comparison.
                } // Finish the current indexed update before advancing j.

                distances.Sort();
                double[] signature = distances.ToArray();

                if (bestSignature is null ||
                    LexicographicallySmaller(
                        signature,
                        bestSignature))
                {
                    bestSignature = signature;
                    removeIndex = i;
                }
            } // Finish the current indexed update before advancing i.

            working.RemoveAt(removeIndex);
        } // Return to the condition before attempting another pass.

        return working;
    }

    public static double VectorAngle(
        ReadOnlySpan<double> first,
        ReadOnlySpan<double> second)
    {
        double dot = 0.0;
        double firstNorm = 0.0;
        double secondNorm = 0.0;

        for (int i = 0; i < first.Length; i++) // Visit each element of first in index order.
        { // Process the current item selected by the i index.
            dot += first[i] * second[i];
            firstNorm += first[i] * first[i];
            secondNorm += second[i] * second[i];
        } // Finish the current indexed update before advancing i.

        double denominator =
            Math.Sqrt(firstNorm) *
            Math.Sqrt(secondNorm);

        if (denominator <= 1e-15)
            return Math.PI / 2.0;

        double cosine =
            Math.Clamp( // Project the value into the lower and upper limits supplied below.
                dot / denominator,
                -1.0,
                1.0);

        return Math.Acos(cosine);
    }

    public static double[] UnitDirection(
        MoCandidate candidate,
        IReadOnlyList<MoCandidate> population,
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    {
        double[] vector =
            NormalizeObjectives(
                candidate, // Pass the candidate solution to NormalizeObjectives.
                population, // Pass the parent population to NormalizeObjectives.
                senses); // Pass the directions for the objective coordinates to NormalizeObjectives.

        double norm =
            Math.Sqrt(
                vector.Sum(
                    value =>
                        value * value));

        if (norm <= 1e-15)
            return vector;

        for (int i = 0; i < vector.Length; i++) // Visit each element of vector in index order.
            vector[i] /= norm;

        return vector;
    }

    public static int TournamentByFitness(
        IReadOnlyList<MoCandidate> population,
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        bool smallerIsBetter = true)
    {
        int first =
            random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                population.Count);

        int second =
            random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                population.Count);

        double a = population[first].Fitness;
        double b = population[second].Fitness;

        if (a == b)
            return random.NextDouble() < 0.5
                ? first
                : second;

        if (smallerIsBetter)
            return a < b ? first : second;

        return a > b ? first : second;
    }

    public static double[] RandomWeights(
        int objectives,
        IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
    {
        double[] weights = // Allocate storage for the configured weight data before filling its entries.
            new double[objectives]; // Allocate the array that will hold the configured weight data.

        double sum = 0.0; // Initialize the running sum before accumulating contributions.

        for (int objective = 0; // Index this pass using the objective coordinates as its boundary.
             objective < objectives;
             objective++)
        { // Process the current item selected by the objective index.
            double value =
                -Math.Log(
                    Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                        random.NextDouble(),
                        1e-15));

            weights[objective] = value; // Write the indexed entry from the configured weight data into its indexed slot.
            sum += value; // Accumulate this contribution in the running sum.
        } // Finish the current indexed update before advancing objective.

        for (int objective = 0; // Index this pass using the objective coordinates as its boundary.
             objective < objectives;
             objective++)
            weights[objective] /= sum; // Normalize the indexed entry from the configured weight data by the supplied divisor.

        return weights; // Return the configured weight data to the caller.
    }

    public static double Pbi(
        ReadOnlySpan<double> normalizedObjectives,
        ReadOnlySpan<double> direction,
        double theta)
    {
        double norm = 0.0;

        for (int i = 0; i < direction.Length; i++) // Visit each element of direction in index order.
            norm += direction[i] * direction[i];

        norm =
            Math.Sqrt(
                Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                    norm,
                    1e-15));

        double d1 = 0.0;

        for (int i = 0; i < direction.Length; i++) // Visit each element of direction in index order.
            d1 +=
                normalizedObjectives[i] *
                direction[i] /
                norm;

        double d2Squared = 0.0;

        for (int i = 0; i < direction.Length; i++) // Visit each element of direction in index order.
        { // Process the current item selected by the i index.
            double projection =
                d1 *
                direction[i] /
                norm;

            double delta =
                normalizedObjectives[i] -
                projection;

            d2Squared += delta * delta;
        } // Finish the current indexed update before advancing i.

        return d1 +
            theta *
            Math.Sqrt(d2Squared);
    }

    public static double[] IdealPoint(
        IReadOnlyList<MoCandidate> population,
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    {
        double[] ideal =
            Enumerable.Repeat(
                double.PositiveInfinity,
                senses.Count)
            .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        foreach (MoCandidate candidate in population)
            for (int objective = 0;
                 objective < senses.Count;
                 objective++)
                ideal[objective] =
                    Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                        ideal[objective],
                        MultiobjectiveToolkit.Normalize(
                            candidate.Objectives[objective],
                            senses[objective]));

        return ideal;
    }

    public static double[] RelativeObjectives(
        MoCandidate candidate,
        ReadOnlySpan<double> ideal,
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    {
        double[] result =
            new double[senses.Count];

        for (int objective = 0;
             objective < senses.Count;
             objective++)
            result[objective] =
                Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                    0.0,
                    MultiobjectiveToolkit.Normalize(
                        candidate.Objectives[objective],
                        senses[objective]) -
                    ideal[objective]);

        return result;
    }

    public static double Determinant(double[,] matrix)
    {
        int n = matrix.GetLength(0);
        double[,] work =
            (double[,])matrix.Clone();

        double determinant = 1.0;

        for (int column = 0; column < n; column++)
        { // Process the current item selected by the column index.
            int pivot = column;

            for (int row = column + 1; row < n; row++)
                if (Math.Abs(work[row, column]) >
                    Math.Abs(work[pivot, column]))
                    pivot = row;

            if (Math.Abs(work[pivot, column]) <= 1e-15)
                return 0.0;

            if (pivot != column)
            {
                for (int j = 0; j < n; j++)
                { // Process the current item selected by the j index.
                    double temporary =
                        work[column, j];

                    work[column, j] =
                        work[pivot, j];

                    work[pivot, j] =
                        temporary;
                } // Finish the current indexed update before advancing j.

                determinant =
                    -determinant;
            }

            double diagonal =
                work[column, column];

            determinant *= diagonal;

            for (int row = column + 1; row < n; row++)
            { // Process the current item selected by the row index.
                double factor =
                    work[row, column] /
                    diagonal;

                for (int j = column + 1; j < n; j++)
                    work[row, j] -=
                        factor *
                        work[column, j];
            } // Finish the current indexed update before advancing row.
        } // Finish the current indexed update before advancing column.

        return determinant;
    }

    public static double[,] Cholesky(double[,] matrix)
    {
        int n = matrix.GetLength(0);
        double[,] lower = new double[n, n]; // Allocate storage for the lower bound before filling its entries.

        for (int i = 0; i < n; i++) // Process all n indexed items in order.
        { // Process the current item selected by the i index.
            for (int j = 0; j <= i; j++)
            { // Process the current item selected by the j index.
                double sum = // Read the running sum from the relevant indexed position.
                    matrix[i, j];

                for (int k = 0; k < j; k++)
                    sum -= // Deduct this contribution from the running sum.
                        lower[i, k] * // Use the indexed entry from the lower bound in the multiplicative term.
                        lower[j, k]; // Use the indexed entry from the lower bound in the multiplicative term.

                if (i == j)
                    lower[i, j] = // Write the indexed entry from the lower bound into its indexed slot.
                        Math.Sqrt(
                            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                                sum, // Pass the running sum to Max.
                                1e-12));
                else
                    lower[i, j] = // Write the indexed entry from the lower bound into its indexed slot.
                        sum /
                        Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                            lower[j, j],
                            1e-12);
            } // Finish the current indexed update before advancing j.
        } // Finish the current indexed update before advancing i.

        return lower; // Return the lower bound to the caller.
    }

    public static double NextGaussian(IRandomSource random)
    {
        double u1 =
            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                random.NextDouble(),
                1e-15);

        double u2 =
            random.NextDouble();

        return
            Math.Sqrt(
                -2.0 *
                Math.Log(u1)) *
            Math.Cos(
                2.0 *
                Math.PI *
                u2);
    }

    private static double AverageClusterDistance(
        IReadOnlyList<MoCandidate> first,
        IReadOnlyList<MoCandidate> second,
        IReadOnlyList<MoCandidate> population,
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    {
        double total = 0.0; // Initialize the running sum before accumulating contributions.
        int count = 0;

        foreach (MoCandidate a in first)
            foreach (MoCandidate b in second)
            { // Handle the current b from the input sequence.
                total += // Accumulate this contribution in the running sum.
                    ObjectiveDistance(
                        a,
                        b,
                        population, // Use the parent population as an input to the comparison.
                        senses); // Use the directions for the objective coordinates as an input to the comparison.

                count++;
            } // Finish the current b before advancing the sequence.

        return total /
            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                count,
                1);
    }

    private static bool LexicographicallySmaller(
        IReadOnlyList<double> first,
        IReadOnlyList<double> second)
    {
        int length =
            Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                first.Count,
                second.Count);

        for (int i = 0; i < length; i++)
        { // Process the current item selected by the i index.
            if (first[i] < second[i] - 1e-15)
                return true;

            if (first[i] > second[i] + 1e-15)
                return false;
        } // Finish the current indexed update before advancing i.

        return first.Count < second.Count;
    }
} // End the scope of the members that make up MultiobjectiveAdvancedToolkit.
