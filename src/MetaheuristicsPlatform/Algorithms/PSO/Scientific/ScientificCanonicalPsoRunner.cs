using MetaheuristicsPlatform.Algorithms.PSO.Dynamics;
using MetaheuristicsPlatform.Callbacks; // Use the shared hooks for recording optimization progress.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.SearchSpaces.Continuous; // Share bounded real-vector representations and problem adapters.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Algorithms.PSO.Scientific;

internal static class ScientificCanonicalPsoRunner
{ // Keep the implementation and owned state for ScientificCanonicalPsoRunner within this type.
    internal static OptimizationResult<double[]> Optimize(
        MetaheuristicDescriptor descriptor,
        string variant,
        IOptimizationProblem<double[]> problem,
        int swarmSize,
        int maximumIterations,
        double cognitiveCoefficient,
        double socialCoefficient,
        double initialVelocityRangeFraction,
        IPsoVelocityDynamics dynamics,
        ISolutionCloner<double[]> solutionCloner,
        IStoppingCriterion stoppingCriterion, // Receive the policy that decides when to stop at a checkpoint.
        OptimizationOptions? options,
        IOptimizationCallback<double[]>? callback,
        CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
    { // Enter the optimization pipeline for the supplied problem and controls.
        ArgumentNullException.ThrowIfNull(descriptor); // Require the metadata record before resolving the catalog entry.
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(dynamics);
        ArgumentNullException.ThrowIfNull(solutionCloner); // Require a snapshot policy before retaining mutable candidates.
        ArgumentNullException.ThrowIfNull(stoppingCriterion); // Require the policy that controls termination at search checkpoints.

        if (problem is not ISpanContinuousOptimizationProblem continuousProblem) // Require the bounded continuous span contract before using its representation-specific path.
            throw new NotSupportedException("Scientific PSO variants require ISpanContinuousOptimizationProblem.");

        IBoundedContinuousSearchSpace searchSpace = continuousProblem.SearchSpace;
        int dimension = searchSpace.Dimension;
        double[] lower = searchSpace.LowerBounds.ToArray();
        double[] upper = searchSpace.UpperBounds.ToArray();

        double[][] positions = CreateMatrix(swarmSize, dimension);
        double[][] velocities = CreateMatrix(swarmSize, dimension);
        double[][] personalBest = CreateMatrix(swarmSize, dimension);
        double[] personalBestFitness = new double[swarmSize];

        var context = new OptimizationContext<double[]>(
            descriptor,
            problem,
            solutionCloner,
            stoppingCriterion,
            options,
            callback,
            cancellationToken); // Propagate the cancellation signal to the operation instead of starting an independent cancellation scope.

        var state = new ScientificCanonicalPsoState(0, variant, swarmSize, null);
        context.Start(state); // Publish the initial state before advancing the search.

        for (int particle = 0; particle < swarmSize; particle++)
        { // Process the current item selected by the particle index.
            searchSpace.Sample(context.Random, positions[particle]);

            for (int d = 0; d < dimension; d++) // Visit each decision coordinate in representation order.
            { // Process the current item selected by the d index.
                double maxVelocity =
                    (upper[d] - lower[d]) *
                    initialVelocityRangeFraction;

                velocities[particle][d] =
                    (2.0 * context.Random.NextDouble() - 1.0) *
                    maxVelocity;
            } // Finish the current indexed update before advancing d.

            double fitness = context.Evaluate(positions[particle], state);
            RequireFinite(fitness);
            personalBestFitness[particle] = fitness;
            Array.Copy(positions[particle], personalBest[particle], dimension);

            StoppingDecision stop = context.EvaluateStopping(state); // Check whether the current evaluation counters or state require termination.
            if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
        } // Finish the current indexed update before advancing particle.

        double[] globalBest = new double[dimension];

        for (int iteration = 1; iteration <= maximumIterations; iteration++)
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            int bestIndex = BestIndex(personalBestFitness, problem.Sense);
            Array.Copy(personalBest[bestIndex], globalBest, dimension);

            PsoVelocityCoefficients coefficients =
                dynamics.GetCoefficients(iteration - 1L);

            state = new ScientificCanonicalPsoState(
                iteration - 1,
                variant,
                swarmSize,
                personalBestFitness[bestIndex]);

            for (int particle = 0; particle < swarmSize; particle++)
            { // Process the current item selected by the particle index.
                for (int d = 0; d < dimension; d++) // Visit each decision coordinate in representation order.
                { // Process the current item selected by the d index.
                    double attraction =
                        cognitiveCoefficient *
                            context.Random.NextDouble() *
                            (personalBest[particle][d] - positions[particle][d]) +
                        socialCoefficient *
                            context.Random.NextDouble() *
                            (globalBest[d] - positions[particle][d]);

                    velocities[particle][d] =
                        coefficients.PreviousVelocityMultiplier *
                            velocities[particle][d] +
                        coefficients.AttractionMultiplier *
                            attraction;

                    positions[particle][d] += velocities[particle][d];
                } // Finish the current indexed update before advancing d.

                searchSpace.Clamp(positions[particle]);

                double fitness = context.Evaluate(positions[particle], state);
                RequireFinite(fitness);

                if (problem.Sense.IsBetter(fitness, personalBestFitness[particle]))
                {
                    personalBestFitness[particle] = fitness;
                    Array.Copy(positions[particle], personalBest[particle], dimension);
                }

                StoppingDecision stop = context.EvaluateStopping(state); // Check whether the current evaluation counters or state require termination.
                if (stop.ShouldStop) // Branch on the stopping decision from the last checkpoint.
                    return context.Complete(stop, state); // Finalize the run with the recorded stop decision and final state.
            } // Finish the current indexed update before advancing particle.

            bestIndex = BestIndex(personalBestFitness, problem.Sense);
            state = new ScientificCanonicalPsoState(
                iteration,
                variant,
                swarmSize,
                personalBestFitness[bestIndex]);

            context.CompleteIteration(personalBestFitness[bestIndex], state);

            StoppingDecision iterationStop = context.EvaluateStopping(state);
            if (iterationStop.ShouldStop)
                return context.Complete(iterationStop, state);
        } // Finish the current indexed update before advancing iteration.

        return context.Complete( // Finalize the run using the stop decision and state supplied below.
            StoppingDecision.Stop(
                "MaximumScientificPsoIterations",
                "The configured scientific PSO iteration limit was reached."),
            state); // Supply the algorithm's state snapshot for this lifecycle operation.
    } // End the run after its result or stopping path has been resolved.

    private static double[][] CreateMatrix(int rows, int columns)
    { // Prepare the inputs and configuration assembled by CreateMatrix.
        double[][] result = new double[rows][];
        for (int row = 0; row < rows; row++)
            result[row] = new double[columns];
        return result;
    } // Finish construction before returning the requested component or value.

    private static int BestIndex(ReadOnlySpan<double> values, OptimizationSense sense)
    {
        int best = 0;
        for (int i = 1; i < values.Length; i++)
            if (sense.IsBetter(values[i], values[best]))
                best = i;
        return best;
    }

    private static void RequireFinite(double value)
    {
        if (!double.IsFinite(value))
            throw new InvalidOperationException("Scientific PSO variants require finite objective values.");
    }
} // End the scope of the members that make up ScientificCanonicalPsoRunner.
