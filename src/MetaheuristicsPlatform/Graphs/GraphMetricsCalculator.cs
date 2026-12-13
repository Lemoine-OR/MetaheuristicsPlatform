namespace MetaheuristicsPlatform.Graphs;

/// <summary>Computes diagnostic structural metrics for undirected topology graphs.</summary>
public static class GraphMetricsCalculator // Computes diagnostic structural metrics for undirected topology graphs.
{ // Keep the implementation and owned state for GraphMetricsCalculator within this type.
    /// <summary>Computes graph metrics.</summary>
    public static GraphMetrics Compute(NeighborhoodGraph graph) // Computes graph metrics.
    { // Perform this calculation using local intermediate values.
        ArgumentNullException.ThrowIfNull(graph);

        int n = graph.NodeCount;
        int[] degrees = new int[n];
        int minDegree = int.MaxValue;
        int maxDegree = int.MinValue;
        long degreeSum = 0;

        for (int i = 0; i < n; i++) // Process all n indexed items in order.
        { // Process the current item selected by the i index.
            int degree = StructuralDegree(graph, i);
            degrees[i] = degree; // Store this step's value in the selected entry of degrees.
            minDegree = Math.Min(minDegree, degree);
            maxDegree = Math.Max(maxDegree, degree);
            degreeSum += degree;
        } // Finish the current indexed update before advancing i.

        double averageDegree = degreeSum / (double)n;

        double degreeVariance = 0.0;
        for (int i = 0; i < n; i++) // Process all n indexed items in order.
        { // Process the current item selected by the i index.
            double delta = degrees[i] - averageDegree;
            degreeVariance += delta * delta;
        } // Finish the current indexed update before advancing i.
        degreeVariance /= n;

        int structuralEdges = graph.EdgeCount - graph.SelfLoopCount;
        double maximumEdges = n <= 1 ? 0.0 : n * (n - 1) / 2.0;
        double density = maximumEdges > 0.0 ? structuralEdges / maximumEdges : 0.0;

        int connectedComponents = CountConnectedComponents(graph);

        (int diameter, double averagePathLength) = ComputePathMetrics(graph);

        double clustering = ComputeAverageClustering(graph);

        return new GraphMetrics( // Package this path's result using GraphMetrics.
            n,
            graph.EdgeCount,
            graph.SelfLoopCount,
            connectedComponents,
            minDegree,
            maxDegree,
            averageDegree,
            degreeVariance,
            density,
            diameter,
            averagePathLength,
            clustering);
    } // Complete the calculation before returning to the surrounding algorithm.

    private static int StructuralDegree(NeighborhoodGraph graph, int node)
    { // Prepare the local state needed to produce the result of StructuralDegree.
        int degree = 0;
        foreach (int neighbor in graph.GetNeighbors(node))
        { // Handle the current neighbor from the input sequence.
            if (neighbor != node)
            {
                degree++;
            }
        } // Finish the current neighbor before advancing the sequence.

        return degree; // Pass the resulting degree back to the caller.
    } // End StructuralDegree after resolving its result or failure path.

    private static int CountConnectedComponents(NeighborhoodGraph graph)
    { // Prepare the local state needed to produce the result of CountConnectedComponents.
        int n = graph.NodeCount;
        bool[] visited = new bool[n];
        int components = 0;
        Queue<int> queue = new();

        for (int start = 0; start < n; start++)
        { // Process the current item selected by the start index.
            if (visited[start])
            {
                continue; // Leave this entry out of the remaining work for the current pass.
            }

            components++;
            visited[start] = true; // Store this step's value in the selected entry of visited.
            queue.Enqueue(start);

            while (queue.Count > 0)
            { // Perform one pass while the loop condition still permits progress.
                int current = queue.Dequeue(); // Compute the incumbent solution once for the operations that follow.

                foreach (int neighbor in graph.GetNeighbors(current))
                { // Handle the current neighbor from the input sequence.
                    if (neighbor == current || visited[neighbor])
                    {
                        continue; // Leave this entry out of the remaining work for the current pass.
                    }

                    visited[neighbor] = true; // Store this step's value in the selected entry of visited.
                    queue.Enqueue(neighbor);
                } // Finish the current neighbor before advancing the sequence.
            } // Return to the condition before attempting another pass.
        } // Finish the current indexed update before advancing start.

        return components; // Pass the resulting components back to the caller.
    } // End CountConnectedComponents after resolving its result or failure path.

    private static (int Diameter, double AveragePathLength) ComputePathMetrics(
        NeighborhoodGraph graph)
    { // Perform this calculation using local intermediate values.
        int n = graph.NodeCount;
        long reachablePairCount = 0; // Track the reachable pair count separately from the candidate data.
        long distanceSum = 0;
        int diameter = 0;

        int[] distances = new int[n];
        Queue<int> queue = new();

        for (int source = 0; source < n; source++)
        { // Process the current item selected by the source index.
            Array.Fill(distances, -1);
            distances[source] = 0; // Store this step's value in the selected entry of distances.
            queue.Clear();
            queue.Enqueue(source);

            while (queue.Count > 0)
            { // Perform one pass while the loop condition still permits progress.
                int current = queue.Dequeue(); // Compute the incumbent solution once for the operations that follow.
                int nextDistance = distances[current] + 1; // Retain the next distance for the comparison or update below.

                foreach (int neighbor in graph.GetNeighbors(current))
                { // Handle the current neighbor from the input sequence.
                    if (neighbor == current || distances[neighbor] >= 0)
                    {
                        continue; // Leave this entry out of the remaining work for the current pass.
                    }

                    distances[neighbor] = nextDistance; // Store this step's value in the selected entry of distances.
                    queue.Enqueue(neighbor);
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
                distanceSum += distance;
                diameter = Math.Max(diameter, distance);
            } // Finish the current indexed update before advancing target.
        } // Finish the current indexed update before advancing source.

        double average = reachablePairCount > 0
            ? distanceSum / (double)reachablePairCount
            : 0.0;

        return (diameter, average);
    } // Complete the calculation before returning to the surrounding algorithm.

    private static double ComputeAverageClustering(NeighborhoodGraph graph)
    { // Perform this calculation using local intermediate values.
        int n = graph.NodeCount;
        double sum = 0.0; // Initialize the running sum before accumulating contributions.

        for (int node = 0; node < n; node++)
        { // Process the current item selected by the node index.
            List<int> structuralNeighbors = [];
            foreach (int neighbor in graph.GetNeighbors(node))
            { // Handle the current neighbor from the input sequence.
                if (neighbor != node)
                {
                    structuralNeighbors.Add(neighbor);
                }
            } // Finish the current neighbor before advancing the sequence.

            int degree = structuralNeighbors.Count;
            if (degree < 2)
            {
                continue; // Leave this entry out of the remaining work for the current pass.
            }

            int connectedPairs = 0;
            for (int i = 0; i < degree; i++)
            { // Process the current item selected by the i index.
                for (int j = i + 1; j < degree; j++)
                { // Process the current item selected by the j index.
                    if (graph.ContainsEdge(
                        structuralNeighbors[i],
                        structuralNeighbors[j]))
                    {
                        connectedPairs++;
                    }
                } // Finish the current indexed update before advancing j.
            } // Finish the current indexed update before advancing i.

            double possiblePairs = degree * (degree - 1) / 2.0;
            sum += connectedPairs / possiblePairs; // Accumulate this contribution in the running sum.
        } // Finish the current indexed update before advancing node.

        return sum / n;
    } // Complete the calculation before returning to the surrounding algorithm.
} // End the scope of the members that make up GraphMetricsCalculator.