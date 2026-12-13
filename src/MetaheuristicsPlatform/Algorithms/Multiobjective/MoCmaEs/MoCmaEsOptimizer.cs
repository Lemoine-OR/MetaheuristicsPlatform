using MetaheuristicsPlatform.Algorithms.Multiobjective.Advanced; // Bring the MetaheuristicsPlatform.Algorithms.Multiobjective.Advanced contracts into scope for this file.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multiobjective; // Share the Pareto result and comparison contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Multiobjective.MoCmaEs; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Multiobjective.MoCmaEs namespace.

/// <summary>Implements Multi-objective CMA-ES for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous native multiobjective Pareto optimization</remarks>
public sealed class MoCmaEsOptimizer : // Keep the state and operations for MoCmaEsOptimizer together.
    IMultiobjectiveOptimizer<MoCmaEsParameters> // Provide the IMultiobjectiveOptimizer<MoCmaEsParameters> contract through this implementation.
{ // Keep the implementation and owned state for MoCmaEsOptimizer within this type.
    private sealed class StrategyState // Keep the state and operations for StrategyState together.
    { // Keep the implementation and owned state for StrategyState within this type.
        public StrategyState( // Initialize a StrategyState with the state supplied by its caller.
            MoCandidate candidate, // Use the candidate solution supplied by the caller.
            double[,] covariance, // Receive the covariance through the double[,] contract.
            double sigma, // Receive the sigma through the double contract.
            double successProbability) // Receive the success probability through the double contract.
        { // Establish the initial state of StrategyState.
            Candidate = candidate; // Set the candidate for later work on this path.
            Covariance = covariance; // Set the covariance for later work on this path.
            Sigma = sigma; // Set the sigma for later work on this path.
            SuccessProbability = successProbability; // Set the success probability for later work on this path.
        } // Complete StrategyState construction after its initialization steps.

        public MoCandidate Candidate { get; } // Expose the candidate through this member.
        public double[,] Covariance { get; } // Expose the covariance through this member.
        public double Sigma { get; } // Expose the sigma through this member.
        public double SuccessProbability { get; } // Expose the success probability through this member.
    } // End the scope of the members that make up StrategyState.

    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.MoCmaEs, // Set the id for later work on this path.
            Name = "Multi-objective CMA-ES", // Set the constructed object's name before using it.
            Acronym = "MO-CMA-ES", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Evolutionary, // Classify the algorithm by its use of evolutionary search mechanisms.
            Mechanisms = MetaheuristicMechanism.Adaptive, // Set the constructed object's mechanisms before using it.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = new[] { MoCmaEsReferences.IgelHansenRoth2007 } // Set the constructed object's references before using it.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Runs this optimizer for the supplied problem and algorithm configuration.</summary>
    /// <param name="problem">Problem that supplies the objective and any domain-specific constraints.</param>
    /// <param name="parameters">Algorithm-specific configuration for this run.</param>
    /// <param name="options">Optional run-wide settings, including the seed where applicable.</param>
    /// <param name="cancellationToken">Token the optimizer can observe when cancellation is requested.</param>
    /// <returns>The recorded optimization outcome.</returns>
    public MultiobjectiveOptimizationResult Optimize( // Runs this optimizer for the supplied problem and algorithm configuration.
        IContinuousMultiobjectiveOptimizationProblem problem, // Problem that supplies the objective and any domain-specific constraints.
        MoCmaEsParameters parameters, // Algorithm-specific configuration for this run.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    { // Enter the optimization pipeline for the supplied problem and controls.
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        parameters.Validate(); // Reject inconsistent search settings before using them.

        IRandomSource random = // Resolve the random source used by the operations that follow.
            MultiobjectiveToolkit.CreateRandom( // Compute the caller's random stream using the operation and inputs below.
                options, // Use the configured execution controls when building the requested state or component.
                out ulong seed); // Receive the seed produced by CreateRandom in this scope.

        int evaluations = 0; // Start local evaluation accounting before this operation makes any objective calls.
        int dimension = problem.SearchSpace.Dimension; // Read the representation dimension from the configured search space.

        List<MoCandidate> initial = // Keep the initial local to the operation that uses it below.
            MultiobjectiveToolkit.Initialize( // Compute initial from the inputs supplied in the following call.
                problem, // Provide the objective and representation used to prepare the algorithm state.
                parameters.PopulationSize, // Use the configured population size when building the requested state or component.
                random, // Use the caller's random stream when building the requested state or component.
                ref evaluations); // Use the objective-evaluation count when building the requested state or component.

        double averageRange = 0.0; // Keep the average range local to the operation that uses it below.

        for (int coordinate = 0; coordinate < dimension; coordinate++) // Index this pass using the number of decision coordinates as its boundary.
            averageRange += // Accumulate this contribution in the average range.
                problem.SearchSpace.UpperBounds[coordinate] - // Use this value as the starting value of the difference.
                problem.SearchSpace.LowerBounds[coordinate]; // Subtract this value from the first term.

        averageRange /= // Normalize the average range by this divisor.
            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                dimension, // Pass the number of decision coordinates to Max.
                1); // Compare against this second value before choosing the max.

        double initialSigma = // Keep the initial sigma local to the operation that uses it below.
            parameters.InitialStepSizeFraction * // Use this value as a factor in the product.
            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                averageRange, // Use this as the first value in the max comparison.
                1e-12); // Compare against this second value before choosing the max.

        List<StrategyState> states = // Keep the states local to the operation that uses it below.
            initial // Use the result of ToList as the states for subsequent work.
                .Select( // Project each input entry to the form consumed by the next stage.
                    candidate => // Use the candidate solution supplied by the caller.
                        new StrategyState( // Construct the StrategyState value consumed at this point.
                            candidate, // Capture the candidate solution in the state snapshot.
                            Identity(dimension), // Use the value computed by Identity as an input to StrategyState.
                            initialSigma, // Carry the computed initial sigma into StrategyState.
                            parameters.SuccessTarget)) // Use the configured success target for this operation.
                .ToList(); // Materialize the sequence for stable indexed access or local changes.

        for (int generation = 0; // Index this pass using the configured generation limit as its boundary.
             generation < parameters.MaximumGenerations; // Keep this pass within the range ending at parameters.MaximumGenerations.
             generation++) // Advance the current generation index after accounting for the current item.
        { // Process the current item selected by the generation index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            List<StrategyState> offspring = // Keep the offspring local to the operation that uses it below.
                new(states.Count); // Construct the value used for offspring before invoking its consumers.

            foreach (StrategyState parent in states) // Process each parent from the supplied sequence.
            { // Handle the current parent from the input sequence.
                double[,] factor = // Keep the factor local to the operation that uses it below.
                    MultiobjectiveAdvancedToolkit.Cholesky( // Compute factor from the inputs supplied in the following call.
                        parent.Covariance); // Use parent's covariance as an input to Cholesky.

                double[] normal = // Keep the normal local to the operation that uses it below.
                    new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

                for (int coordinate = 0; // Index this pass using the number of decision coordinates as its boundary.
                     coordinate < dimension; // Keep this pass within the range ending at dimension.
                     coordinate++) // Advance the traversal index only after processing the current entry.
                    normal[coordinate] = // Store this step's value in the selected entry of normal.
                        MultiobjectiveAdvancedToolkit.NextGaussian( // Use the result of NextGaussian to refresh the selected buffer entry.
                            random); // Pass the caller's random stream to NextGaussian.

                double[] step = // Allocate storage for the size of the proposed update before filling its entries.
                    new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

                double[] child = // Keep the child local to the operation that uses it below.
                    (double[])parent.Candidate.Position.Clone(); // Provide the initial value for the child.

                for (int row = 0; row < dimension; row++) // Index this pass using the number of decision coordinates as its boundary.
                { // Process the current item selected by the row index.
                    double value = 0.0; // Keep the value local to the operation that uses it below.

                    for (int column = 0; column <= row; column++) // Process the indexed range using column to select the current entry.
                        value += // Accumulate this contribution in the value.
                            factor[row, column] * // Use this value as a factor in the product.
                            normal[column]; // Use this value as a factor in the product.

                    step[row] = // Write the indexed entry from the size of the proposed update into its indexed slot.
                        parent.Sigma * // Use this value as a factor in the product.
                        value; // Use the value as a factor in the product.

                    child[row] += step[row]; // Accumulate the contribution in the selected entry of child.
                } // Finish the current indexed update before advancing row.

                problem.SearchSpace.Clamp(child); // Project the offspring coordinates back into the allowed representation.

                MoCandidate evaluated = // Keep the evaluated local to the operation that uses it below.
                    MultiobjectiveToolkit.Evaluate( // Compute evaluated from the inputs supplied in the following call.
                        problem, // Supply the problem definition to the evaluation operation.
                        child, // Supply child as input 2 to Evaluate.
                        ref evaluations); // Supply the objective-evaluation count to the evaluation operation.

                bool success = // Keep the success local to the operation that uses it below.
                    ParetoDominance.Compare( // Use this value on the left side of the range comparison.
                        evaluated.Objectives, // Use evaluated's objectives as an input to Compare.
                        parent.Candidate.Objectives, // Read the objectives value for Compare.
                        problem.ObjectiveSenses) < 0; // Use problem's objective senses as an input to Compare.

                double successProbability = // Keep the success probability local to the operation that uses it below.
                    0.9 * // Use this value as a factor in the product.
                    parent.SuccessProbability + // Use this value as a factor in the product.
                    0.1 * // Use this value as a factor in the product.
                    (success ? 1.0 : 0.0); // Use this value as a factor in the product.

                double sigma = // Keep the sigma local to the operation that uses it below.
                    parent.Sigma * // Use this value as a factor in the product.
                    Math.Exp( // Use this value as a factor in the product.
                        ( // Use this value as the numerator.
                            successProbability - // Use the success probability as the starting value of the difference.
                            parameters.SuccessTarget) / // Subtract this value from the first term.
                        ( // Use this denominator to scale the numerator.
                            parameters.StepSizeDamping * // Use this value as a factor in the product.
                            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                                1.0 - // Use this as the first value in the max comparison.
                                parameters.SuccessTarget, // Subtract this value from the first term.
                                1e-12))); // Compare against this second value before choosing the max.

                double[,] covariance = // Keep the covariance local to the operation that uses it below.
                    RankOneUpdate( // Compute covariance from the inputs supplied in the following call.
                        parent.Covariance, // Use parent's covariance as an input to RankOneUpdate.
                        step, // Pass the size of the proposed update to RankOneUpdate.
                        Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                            parent.Sigma, // Use this as the first value in the max comparison.
                            1e-12), // Compare against this second value before choosing the max.
                        parameters.CovarianceLearningRate); // Use the configured covariance learning rate for this operation.

                offspring.Add( // Retain the supplied entry in the destination collection.
                    new StrategyState( // Construct the value consumed as input 1 to Add.
                        evaluated, // Carry the computed evaluated into StrategyState.
                        covariance, // Carry the computed covariance into StrategyState.
                        sigma, // Carry the computed sigma into StrategyState.
                        successProbability)); // Carry the computed success probability into StrategyState.
            } // Finish the current parent before advancing the sequence.

            List<StrategyState> union = // Keep the union local to the operation that uses it below.
                new(states.Count + offspring.Count); // Construct the value used for union before invoking its consumers.

            union.AddRange(states); // Append the supplied group of entries in one operation.
            union.AddRange(offspring); // Append the supplied group of entries in one operation.

            List<MoCandidate> selected = // Keep the selected local to the operation that uses it below.
                MultiobjectiveToolkit.NsgaEnvironmentalSelection( // Compute selected from the inputs supplied in the following call.
                    union // Use the value computed by ToList as an input to NsgaEnvironmentalSelection.
                        .Select(state => state.Candidate) // Project each input entry to the form consumed by the next stage.
                        .ToList(), // Materialize the sequence for subsequent use as a list.
                    parameters.PopulationSize, // Use the configured population size when determining the next selection.
                    problem.ObjectiveSenses); // Compare each objective in the direction specified by the problem.

            Dictionary<MoCandidate, StrategyState> map = // Keep the map local to the operation that uses it below.
                union.ToDictionary( // Compute map from the inputs supplied in the following call.
                    state => state.Candidate, // Use the current algorithm state supplied by the caller.
                    state => state); // Use the current algorithm state supplied by the caller.

            states = // Replace the states with the value returned by ToList.
                selected // Use the result of ToList to refresh the states.
                    .Select(candidate => map[candidate]) // Project each input entry to the form consumed by the next stage.
                    .ToList(); // Materialize the sequence for stable indexed access or local changes.
        } // Finish the current indexed update before advancing generation.

        return new MultiobjectiveOptimizationResult( // Package this path's result using MultiobjectiveOptimizationResult.
            MultiobjectiveToolkit.ResultFront( // Use the value computed by ResultFront as an input to MultiobjectiveOptimizationResult.
                states.Select(state => state.Candidate).ToList(), // Use the value computed by ToList as an input to ResultFront.
                problem.ObjectiveSenses), // Use problem's objective senses as an input to ResultFront.
            evaluations, // Pass the objective-evaluation count to MultiobjectiveOptimizationResult.
            parameters.MaximumGenerations, // Pass the configured generation limit to MultiobjectiveOptimizationResult.
            seed); // Pass the seed controlling the stochastic sequence to MultiobjectiveOptimizationResult.
    } // End the run after its result or stopping path has been resolved.

    private static double[,] Identity(int dimension) // Expose the result of identity through the double[,] contract.
    { // Prepare the local state needed to produce the result of Identity.
        double[,] matrix = // Keep the matrix local to the operation that uses it below.
            new double[dimension, dimension]; // Reserve the ordered storage for matrix before its entries are used.

        for (int i = 0; i < dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
            matrix[i, i] = 1.0; // Store this step's value in the selected entry of matrix.

        return matrix; // Pass the resulting matrix back to the caller.
    } // End Identity after resolving its result or failure path.

    private static double[,] RankOneUpdate( // Expose the result of rank one update through the double[,] contract.
        double[,] covariance, // Receive the covariance through the double[,] contract.
        ReadOnlySpan<double> step, // Use the size of the proposed update supplied by the caller.
        double sigma, // Receive the sigma through the double contract.
        double learningRate) // Receive the learning rate through the double contract.
    { // Prepare the local state needed to produce the result of RankOneUpdate.
        int dimension = step.Length; // Keep the dimension local to the operation that uses it below.

        double[,] result = // Keep the result local to the operation that uses it below.
            new double[dimension, dimension]; // Reserve the ordered storage for result before its entries are used.

        for (int row = 0; row < dimension; row++) // Index this pass using the number of decision coordinates as its boundary.
            for (int column = 0; column < dimension; column++) // Index this pass using the number of decision coordinates as its boundary.
            { // Process the current item selected by the column index.
                double normalizedOuter = // Keep the normalized outer local to the operation that uses it below.
                    (step[row] / sigma) * // Use this value as a factor in the product.
                    (step[column] / sigma); // Use this value as a factor in the product.

                result[row, column] = // Store this step's value in the selected entry of result.
                    (1.0 - learningRate) * // Use this value as a factor in the product.
                    covariance[row, column] + // Use this value as a factor in the product.
                    learningRate * // Use the learning rate as a factor in the product.
                    normalizedOuter; // Use the normalized outer as a factor in the product.
            } // Finish the current indexed update before advancing column.

        for (int i = 0; i < dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
            result[i, i] = // Store this step's value in the selected entry of result.
                Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                    result[i, i], // Use this as the first value in the max comparison.
                    1e-12); // Compare against this second value before choosing the max.

        return result; // Pass the resulting result back to the caller.
    } // End RankOneUpdate after resolving its result or failure path.
} // End the scope of the members that make up MoCmaEsOptimizer.
