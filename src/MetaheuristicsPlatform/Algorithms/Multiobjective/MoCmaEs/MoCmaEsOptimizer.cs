using MetaheuristicsPlatform.Algorithms.Multiobjective.Advanced;
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multiobjective; // Share the Pareto result and comparison contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Multiobjective.MoCmaEs;

/// <summary>Implements Multi-objective CMA-ES for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous native multiobjective Pareto optimization</remarks>
public sealed class MoCmaEsOptimizer :
    IMultiobjectiveOptimizer<MoCmaEsParameters>
{ // Keep the implementation and owned state for MoCmaEsOptimizer within this type.
    private sealed class StrategyState
    { // Keep the implementation and owned state for StrategyState within this type.
        public StrategyState(
            MoCandidate candidate,
            double[,] covariance,
            double sigma,
            double successProbability)
        { // Establish the initial state of StrategyState.
            Candidate = candidate;
            Covariance = covariance;
            Sigma = sigma;
            SuccessProbability = successProbability;
        } // Complete StrategyState construction after its initialization steps.

        public MoCandidate Candidate { get; }
        public double[,] Covariance { get; }
        public double Sigma { get; }
        public double SuccessProbability { get; }
    } // End the scope of the members that make up StrategyState.

    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.MoCmaEs,
            Name = "Multi-objective CMA-ES",
            Acronym = "MO-CMA-ES",
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Evolutionary, // Classify the algorithm by its use of evolutionary search mechanisms.
            Mechanisms = MetaheuristicMechanism.Adaptive,
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = new[] { MoCmaEsReferences.IgelHansenRoth2007 }
        };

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
                out ulong seed);

        int evaluations = 0; // Start local evaluation accounting before this operation makes any objective calls.
        int dimension = problem.SearchSpace.Dimension; // Read the representation dimension from the configured search space.

        List<MoCandidate> initial =
            MultiobjectiveToolkit.Initialize(
                problem, // Provide the objective and representation used to prepare the algorithm state.
                parameters.PopulationSize, // Use the configured population size when building the requested state or component.
                random, // Use the caller's random stream when building the requested state or component.
                ref evaluations); // Use the objective-evaluation count when building the requested state or component.

        double averageRange = 0.0;

        for (int coordinate = 0; coordinate < dimension; coordinate++) // Index this pass using the number of decision coordinates as its boundary.
            averageRange +=
                problem.SearchSpace.UpperBounds[coordinate] -
                problem.SearchSpace.LowerBounds[coordinate];

        averageRange /=
            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                dimension, // Pass the number of decision coordinates to Max.
                1);

        double initialSigma =
            parameters.InitialStepSizeFraction *
            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                averageRange,
                1e-12);

        List<StrategyState> states =
            initial
                .Select(
                    candidate =>
                        new StrategyState(
                            candidate, // Capture the candidate solution in the state snapshot.
                            Identity(dimension),
                            initialSigma,
                            parameters.SuccessTarget)) // Use the configured success target for this operation.
                .ToList(); // Materialize the sequence for stable indexed access or local changes.

        for (int generation = 0; // Index this pass using the configured generation limit as its boundary.
             generation < parameters.MaximumGenerations;
             generation++) // Advance the current generation index after accounting for the current item.
        { // Process the current item selected by the generation index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            List<StrategyState> offspring =
                new(states.Count);

            foreach (StrategyState parent in states)
            { // Handle the current parent from the input sequence.
                double[,] factor =
                    MultiobjectiveAdvancedToolkit.Cholesky(
                        parent.Covariance);

                double[] normal =
                    new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

                for (int coordinate = 0; // Index this pass using the number of decision coordinates as its boundary.
                     coordinate < dimension;
                     coordinate++)
                    normal[coordinate] =
                        MultiobjectiveAdvancedToolkit.NextGaussian(
                            random); // Pass the caller's random stream to NextGaussian.

                double[] step = // Allocate storage for the size of the proposed update before filling its entries.
                    new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

                double[] child =
                    (double[])parent.Candidate.Position.Clone();

                for (int row = 0; row < dimension; row++) // Index this pass using the number of decision coordinates as its boundary.
                { // Process the current item selected by the row index.
                    double value = 0.0;

                    for (int column = 0; column <= row; column++)
                        value +=
                            factor[row, column] *
                            normal[column];

                    step[row] = // Write the indexed entry from the size of the proposed update into its indexed slot.
                        parent.Sigma *
                        value;

                    child[row] += step[row];
                } // Finish the current indexed update before advancing row.

                problem.SearchSpace.Clamp(child);

                MoCandidate evaluated =
                    MultiobjectiveToolkit.Evaluate(
                        problem, // Supply the problem definition to the evaluation operation.
                        child,
                        ref evaluations); // Supply the objective-evaluation count to the evaluation operation.

                bool success =
                    ParetoDominance.Compare(
                        evaluated.Objectives,
                        parent.Candidate.Objectives,
                        problem.ObjectiveSenses) < 0;

                double successProbability =
                    0.9 *
                    parent.SuccessProbability +
                    0.1 *
                    (success ? 1.0 : 0.0);

                double sigma =
                    parent.Sigma *
                    Math.Exp(
                        (
                            successProbability -
                            parameters.SuccessTarget) /
                        (
                            parameters.StepSizeDamping *
                            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                                1.0 -
                                parameters.SuccessTarget,
                                1e-12)));

                double[,] covariance =
                    RankOneUpdate(
                        parent.Covariance,
                        step, // Pass the size of the proposed update to RankOneUpdate.
                        Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                            parent.Sigma,
                            1e-12),
                        parameters.CovarianceLearningRate); // Use the configured covariance learning rate for this operation.

                offspring.Add(
                    new StrategyState(
                        evaluated,
                        covariance,
                        sigma,
                        successProbability));
            } // Finish the current parent before advancing the sequence.

            List<StrategyState> union =
                new(states.Count + offspring.Count);

            union.AddRange(states);
            union.AddRange(offspring);

            List<MoCandidate> selected =
                MultiobjectiveToolkit.NsgaEnvironmentalSelection(
                    union
                        .Select(state => state.Candidate)
                        .ToList(),
                    parameters.PopulationSize, // Use the configured population size when determining the next selection.
                    problem.ObjectiveSenses); // Compare each objective in the direction specified by the problem.

            Dictionary<MoCandidate, StrategyState> map =
                union.ToDictionary(
                    state => state.Candidate,
                    state => state);

            states =
                selected
                    .Select(candidate => map[candidate])
                    .ToList(); // Materialize the sequence for stable indexed access or local changes.
        } // Finish the current indexed update before advancing generation.

        return new MultiobjectiveOptimizationResult( // Package this path's result using MultiobjectiveOptimizationResult.
            MultiobjectiveToolkit.ResultFront(
                states.Select(state => state.Candidate).ToList(),
                problem.ObjectiveSenses),
            evaluations, // Pass the objective-evaluation count to MultiobjectiveOptimizationResult.
            parameters.MaximumGenerations, // Pass the configured generation limit to MultiobjectiveOptimizationResult.
            seed); // Pass the seed controlling the stochastic sequence to MultiobjectiveOptimizationResult.
    } // End the run after its result or stopping path has been resolved.

    private static double[,] Identity(int dimension)
    { // Prepare the local state needed to produce the result of Identity.
        double[,] matrix =
            new double[dimension, dimension];

        for (int i = 0; i < dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
            matrix[i, i] = 1.0;

        return matrix;
    } // End Identity after resolving its result or failure path.

    private static double[,] RankOneUpdate(
        double[,] covariance,
        ReadOnlySpan<double> step,
        double sigma,
        double learningRate)
    { // Prepare the local state needed to produce the result of RankOneUpdate.
        int dimension = step.Length;

        double[,] result =
            new double[dimension, dimension];

        for (int row = 0; row < dimension; row++) // Index this pass using the number of decision coordinates as its boundary.
            for (int column = 0; column < dimension; column++) // Index this pass using the number of decision coordinates as its boundary.
            { // Process the current item selected by the column index.
                double normalizedOuter =
                    (step[row] / sigma) *
                    (step[column] / sigma);

                result[row, column] =
                    (1.0 - learningRate) *
                    covariance[row, column] +
                    learningRate *
                    normalizedOuter;
            } // Finish the current indexed update before advancing column.

        for (int i = 0; i < dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
            result[i, i] =
                Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                    result[i, i],
                    1e-12);

        return result;
    } // End RankOneUpdate after resolving its result or failure path.
} // End the scope of the members that make up MoCmaEsOptimizer.
