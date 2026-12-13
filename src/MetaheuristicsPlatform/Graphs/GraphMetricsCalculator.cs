namespace MetaheuristicsPlatform.Graphs; // Keep the following types in the MetaheuristicsPlatform.Graphs namespace.

/// <summary>Computes diagnostic structural metrics for undirected topology graphs.</summary>
public static class GraphMetricsCalculator // Computes diagnostic structural metrics for undirected topology graphs.
{ // Keep the implementation and owned state for GraphMetricsCalculator within this type.
    /// <summary>Computes graph metrics.</summary>
    public static GraphMetrics Compute(NeighborhoodGraph graph) // Computes graph metrics.
    { // Perform this calculation using local intermediate values.
        ArgumentNullException.ThrowIfNull(graph); // Apply the ThrowIfNull guard before using the current inputs.

        int n = graph.NodeCount; // Keep the n local to the operation that uses it below.
        int[] degrees = new int[n]; // Keep the degrees local to the operation that uses it below.
        int minDegree = int.MaxValue; // Keep the min degree local to the operation that uses it below.
        int maxDegree = int.MinValue; // Keep the max degree local to the operation that uses it below.
        long degreeSum = 0; // Keep the degree sum local to the operation that uses it below.

        for (int i = 0; i < n; i++) // Process all n indexed items in order.
        { // Process the current item selected by the i index.
            int degree = StructuralDegree(graph, i); // Keep the degree local to the operation that uses it below.
            degrees[i] = degree; // Store this step's value in the selected entry of degrees.
            minDegree = Math.Min(minDegree, degree); // Replace the min degree with the value returned by Min.
            maxDegree = Math.Max(maxDegree, degree); // Replace the max degree with the value returned by Max.
            degreeSum += degree; // Accumulate this contribution in the degree sum.
        } // Finish the current indexed update before advancing i.

        double averageDegree = degreeSum / (double)n; // Keep the average degree local to the operation that uses it below.

        double degreeVariance = 0.0; // Keep the degree variance local to the operation that uses it below.
        for (int i = 0; i < n; i++) // Process all n indexed items in order.
        { // Process the current item selected by the i index.
            double delta = degrees[i] - averageDegree; // Keep the delta local to the operation that uses it below.
            degreeVariance += delta * delta; // Accumulate this contribution in the degree variance.
        } // Finish the current indexed update before advancing i.
        degreeVariance /= n; // Normalize the degree variance by this divisor.

        int structuralEdges = graph.EdgeCount - graph.SelfLoopCount; // Keep the structural edges local to the operation that uses it below.
        double maximumEdges = n <= 1 ? 0.0 : n * (n - 1) / 2.0; // Keep the maximum edges local to the operation that uses it below.
        double density = maximumEdges > 0.0 ? structuralEdges / maximumEdges : 0.0; // Keep the density local to the operation that uses it below.

        int connectedComponents = CountConnectedComponents(graph); // Keep the connected components local to the operation that uses it below.

        (int diameter, double averagePathLength) = ComputePathMetrics(graph); // Store the updated value for later work in this operation.

        double clustering = ComputeAverageClustering(graph); // Keep the clustering local to the operation that uses it below.

        return new GraphMetrics( // Package this path's result using GraphMetrics.
            n, // Supply n as input 1 to GraphMetrics.
            graph.EdgeCount, // Read the edge count value for GraphMetrics.
            graph.SelfLoopCount, // Read the self loop count value for GraphMetrics.
            connectedComponents, // Supply connectedComponents as input 4 to GraphMetrics.
            minDegree, // Supply minDegree as input 5 to GraphMetrics.
            maxDegree, // Supply maxDegree as input 6 to GraphMetrics.
            averageDegree, // Supply averageDegree as input 7 to GraphMetrics.
            degreeVariance, // Supply degreeVariance as input 8 to GraphMetrics.
            density, // Supply density as input 9 to GraphMetrics.
            diameter, // Supply diameter as input 10 to GraphMetrics.
            averagePathLength, // Supply averagePathLength as input 11 to GraphMetrics.
            clustering); // Supply clustering as input 12 to GraphMetrics.
    } // Complete the calculation before returning to the surrounding algorithm.

    private static int StructuralDegree(NeighborhoodGraph graph, int node) // Expose the result of structural degree through the int contract.
    { // Prepare the local state needed to produce the result of StructuralDegree.
        int degree = 0; // Keep the degree local to the operation that uses it below.
        foreach (int neighbor in graph.GetNeighbors(node)) // Process each neighbor from the supplied sequence.
        { // Handle the current neighbor from the input sequence.
            if (neighbor != node) // Handle the case where the compared values differ.
            { // Keep the work that depends on this condition within the guarded path.
                degree++; // Advance the degree after processing the current value.
            } // Rejoin the enclosing operation after handling this condition.
        } // Finish the current neighbor before advancing the sequence.

        return degree; // Pass the resulting degree back to the caller.
    } // End StructuralDegree after resolving its result or failure path.

    private static int CountConnectedComponents(NeighborhoodGraph graph) // Expose the result of count connected components through the int contract.
    { // Prepare the local state needed to produce the result of CountConnectedComponents.
        int n = graph.NodeCount; // Keep the n local to the operation that uses it below.
        bool[] visited = new bool[n]; // Keep the visited local to the operation that uses it below.
        int components = 0; // Keep the components local to the operation that uses it below.
        Queue<int> queue = new(); // Keep the queue local to the operation that uses it below.

        for (int start = 0; start < n; start++) // Process the indexed range using start to select the current entry.
        { // Process the current item selected by the start index.
            if (visited[start]) // Use the completed condition to select whether this branch may proceed.
            { // Exclude the current entry from the rest of this iteration.
                continue; // Leave this entry out of the remaining work for the current pass.
            } // Process only entries that survive this filter.

            components++; // Advance the components after processing the current value.
            visited[start] = true; // Store this step's value in the selected entry of visited.
            queue.Enqueue(start); // Perform the enqueue operation before continuing with this path.

            while (queue.Count > 0) // Recheck the continuation condition before performing another pass.
            { // Perform one pass while the loop condition still permits progress.
                int current = queue.Dequeue(); // Compute the incumbent solution once for the operations that follow.

                foreach (int neighbor in graph.GetNeighbors(current)) // Process each neighbor from the supplied sequence.
                { // Handle the current neighbor from the input sequence.
                    if (neighbor == current || visited[neighbor]) // Take this branch when any of the stated alternatives holds.
                    { // Exclude the current entry from the rest of this iteration.
                        continue; // Leave this entry out of the remaining work for the current pass.
                    } // Process only entries that survive this filter.

                    visited[neighbor] = true; // Store this step's value in the selected entry of visited.
                    queue.Enqueue(neighbor); // Perform the enqueue operation before continuing with this path.
                } // Finish the current neighbor before advancing the sequence.
            } // Return to the condition before attempting another pass.
        } // Finish the current indexed update before advancing start.

        return components; // Pass the resulting components back to the caller.
    } // End CountConnectedComponents after resolving its result or failure path.

    private static (int Diameter, double AveragePathLength) ComputePathMetrics( // Calculate the path metrics from the supplied inputs.
        NeighborhoodGraph graph) // Receive the graph through the NeighborhoodGraph contract.
    { // Perform this calculation using local intermediate values.
        int n = graph.NodeCount; // Keep the n local to the operation that uses it below.
        long reachablePairCount = 0; // Track the reachable pair count separately from the candidate data.
        long distanceSum = 0; // Keep the distance sum local to the operation that uses it below.
        int diameter = 0; // Keep the diameter local to the operation that uses it below.

        int[] distances = new int[n]; // Keep the distances local to the operation that uses it below.
        Queue<int> queue = new(); // Keep the queue local to the operation that uses it below.

        for (int source = 0; source < n; source++) // Process the indexed range using source to select the current entry.
        { // Process the current item selected by the source index.
            Array.Fill(distances, -1); // Initialize the selected region with a uniform value.
            distances[source] = 0; // Store this step's value in the selected entry of distances.
            queue.Clear(); // Discard the previous contents before this storage is reused.
            queue.Enqueue(source); // Perform the enqueue operation before continuing with this path.

            while (queue.Count > 0) // Recheck the continuation condition before performing another pass.
            { // Perform one pass while the loop condition still permits progress.
                int current = queue.Dequeue(); // Compute the incumbent solution once for the operations that follow.
                int nextDistance = distances[current] + 1; // Retain the next distance for the comparison or update below.

                foreach (int neighbor in graph.GetNeighbors(current)) // Process each neighbor from the supplied sequence.
                { // Handle the current neighbor from the input sequence.
                    if (neighbor == current || distances[neighbor] >= 0) // Take this branch when any of the stated alternatives holds.
                    { // Exclude the current entry from the rest of this iteration.
                        continue; // Leave this entry out of the remaining work for the current pass.
                    } // Process only entries that survive this filter.

                    distances[neighbor] = nextDistance; // Store this step's value in the selected entry of distances.
                    queue.Enqueue(neighbor); // Perform the enqueue operation before continuing with this path.
                } // Finish the current neighbor before advancing the sequence.
            } // Return to the condition before attempting another pass.

            for (int target = source + 1; target < n; target++) // Process one target candidate per pass of this generation loop.
            { // Process the current item selected by the target index.
                int distance = distances[target]; // Read the computed distance from the relevant indexed position.
                if (distance < 0) // Handle a negative value for the computed distance.
                { // Handle a negative value for the computed distance.
                    continue; // Leave this entry out of the remaining work for the current pass.
                } // Finish this branch before rejoining the enclosing control flow.

                reachablePairCount++; // Advance the reachable pair count before processing the next candidate.
                distanceSum += distance; // Accumulate this contribution in the distance sum.
                diameter = Math.Max(diameter, distance); // Replace the diameter with the value returned by Max.
            } // Finish the current indexed update before advancing target.
        } // Finish the current indexed update before advancing source.

        double average = reachablePairCount > 0 // Keep the average local to the operation that uses it below.
            ? distanceSum / (double)reachablePairCount // Use this value when the preceding condition holds.
            : 0.0; // Use this alternative when the preceding condition fails.

        return (diameter, average); // Return the result of this expression to the caller.
    } // Complete the calculation before returning to the surrounding algorithm.

    private static double ComputeAverageClustering(NeighborhoodGraph graph) // Calculate the average clustering from the supplied inputs.
    { // Perform this calculation using local intermediate values.
        int n = graph.NodeCount; // Keep the n local to the operation that uses it below.
        double sum = 0.0; // Initialize the running sum before accumulating contributions.

        for (int node = 0; node < n; node++) // Process the indexed range using node to select the current entry.
        { // Process the current item selected by the node index.
            List<int> structuralNeighbors = []; // Keep the structural neighbors local to the operation that uses it below.
            foreach (int neighbor in graph.GetNeighbors(node)) // Process each neighbor from the supplied sequence.
            { // Handle the current neighbor from the input sequence.
                if (neighbor != node) // Handle the case where the compared values differ.
                { // Keep the work that depends on this condition within the guarded path.
                    structuralNeighbors.Add(neighbor); // Retain the supplied entry in the destination collection.
                } // Rejoin the enclosing operation after handling this condition.
            } // Finish the current neighbor before advancing the sequence.

            int degree = structuralNeighbors.Count; // Keep the degree local to the operation that uses it below.
            if (degree < 2) // Enter this case when the value reaches the lower side of the comparison boundary.
            { // Exclude the current entry from the rest of this iteration.
                continue; // Leave this entry out of the remaining work for the current pass.
            } // Process only entries that survive this filter.

            int connectedPairs = 0; // Keep the connected pairs local to the operation that uses it below.
            for (int i = 0; i < degree; i++) // Process the indexed range using i to select the current entry.
            { // Process the current item selected by the i index.
                for (int j = i + 1; j < degree; j++) // Process the indexed range using j to select the current entry.
                { // Process the current item selected by the j index.
                    if (graph.ContainsEdge( // Use the predicate's outcome to decide whether to enter the guarded work.
                        structuralNeighbors[i], // Pass the selected entry from structuralNeighbors to ContainsEdge.
                        structuralNeighbors[j])) // Pass the selected entry from structuralNeighbors to ContainsEdge.
                    { // Keep the work that depends on this condition within the guarded path.
                        connectedPairs++; // Advance the connected pairs after processing the current value.
                    } // Rejoin the enclosing operation after handling this condition.
                } // Finish the current indexed update before advancing j.
            } // Finish the current indexed update before advancing i.

            double possiblePairs = degree * (degree - 1) / 2.0; // Keep the possible pairs local to the operation that uses it below.
            sum += connectedPairs / possiblePairs; // Accumulate this contribution in the running sum.
        } // Finish the current indexed update before advancing node.

        return sum / n; // Return the computed value without retaining local intermediate state.
    } // Complete the calculation before returning to the surrounding algorithm.
} // End the scope of the members that make up GraphMetricsCalculator.