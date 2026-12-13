using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multimodal;
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Multimodal.AdaptiveNichingPso;

/// <summary>Implements Adaptive Niching Particle Swarm Optimization for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous multimodal optimization</remarks>
public sealed class AdaptiveNichingPsoOptimizer :
    IMultimodalOptimizer<AdaptiveNichingPsoParameters>
{ // Keep the implementation and owned state for AdaptiveNichingPsoOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.AdaptiveNichingPso,
            Name = "Adaptive Niching Particle Swarm Optimization",
            Acronym = "ANPSO",
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.SwarmIntelligence,
            Mechanisms = MetaheuristicMechanism.Swarm | MetaheuristicMechanism.Adaptive,
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
                new[]
                { // List the values in the order expected by the receiving operation.
                    AdaptiveNichingPsoOptimizerReferences.Primary
                } // Keep the array entries together as one ordered input.
        };

/// <summary>Runs this optimizer for the supplied problem and algorithm configuration.</summary>
/// <param name="problem">Problem that supplies the objective and any domain-specific constraints.</param>
/// <param name="parameters">Algorithm-specific configuration for this run.</param>
/// <param name="options">Optional run-wide settings, including the seed where applicable.</param>
/// <param name="cancellationToken">Token the optimizer can observe when cancellation is requested.</param>
/// <returns>The recorded optimization outcome.</returns>
public MultimodalOptimizationResult Optimize( // Runs this optimizer for the supplied problem and algorithm configuration.
    IContinuousMultimodalOptimizationProblem problem, // Problem that supplies the objective and any domain-specific constraints.
    AdaptiveNichingPsoParameters parameters, // Algorithm-specific configuration for this run.
    OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
    CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
{ // Enter the optimization pipeline for the supplied problem and controls.
    ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
    ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
    parameters.Validate(); // Reject inconsistent search settings before using them.

    IRandomSource random = // Resolve the random source used by the operations that follow.
        MultimodalToolkit.CreateRandom(
            options,
            out ulong seed);

    int evaluations = 0; // Start local evaluation accounting before this operation makes any objective calls.
    List<MultimodalCandidate> swarm =
        MultimodalToolkit.Initialize(
            problem,
            parameters.SwarmSize,
            random,
            ref evaluations);

    ReadOnlySpan<double> lower =
        problem.SearchSpace.LowerBounds;

    ReadOnlySpan<double> upper =
        problem.SearchSpace.UpperBounds;

    for (int iteration = 0;
         iteration < parameters.MaximumIterations;
         iteration++)
    { // Process the current item selected by the iteration index.
        cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

        double adaptiveRadius =
        AdaptiveNicheRadius(swarm);

        for (int i = 0; i < swarm.Count; i++)
        { // Process the current item selected by the i index.
            double[] leaderPosition =
                swarm[AdaptiveLeader(swarm, i, adaptiveRadius, problem.Sense)].PersonalBest;

            for (int d = 0;
                 d < swarm[i].Position.Length;
                 d++)
            { // Process the current item selected by the d index.
                swarm[i].Velocity[d] =
                    parameters.Inertia *
                    swarm[i].Velocity[d] +
                    parameters.Cognitive *
                    random.NextDouble() *
                    (swarm[i].PersonalBest[d] -
                     swarm[i].Position[d]) +
                    parameters.Social *
                    random.NextDouble() *
                    (leaderPosition[d] -
                     swarm[i].Position[d]);

                swarm[i].Position[d] =
                    Math.Clamp( // Project the value into the lower and upper limits supplied below.
                        swarm[i].Position[d] +
                        swarm[i].Velocity[d],
                        lower[d],
                        upper[d]);
            } // Finish the current indexed update before advancing d.

            swarm[i].Objective =
                problem.Evaluate(
                    swarm[i].Position);

            evaluations++;

            if (MultimodalToolkit.Better(
                    swarm[i].Objective,
                    swarm[i].PersonalBestObjective,
                    problem.Sense)) // Carry the problem's minimize or maximize direction into this operation.
            {
                swarm[i].PersonalBestObjective =
                    swarm[i].Objective;

                Array.Copy(
                    swarm[i].Position,
                    swarm[i].PersonalBest,
                    swarm[i].Position.Length);
            }
        } // Finish the current indexed update before advancing i.
    } // Finish the current indexed update before advancing iteration.

    List<MultimodalCandidate> archive =
        swarm
            .Select(candidate =>
                new MultimodalCandidate(
                    (double[])candidate.PersonalBest.Clone(),
                    candidate.PersonalBestObjective))
            .ToList();

    double resultRadius =
        Math.Max(AdaptiveNicheRadius(swarm), parameters.NicheRadius);

    return new MultimodalOptimizationResult(
        MultimodalToolkit.ExtractDistinctOptima(
            archive,
            problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
            resultRadius,
            parameters.MaximumOptima),
        evaluations,
        parameters.MaximumIterations,
        seed);
} // End the run after its result or stopping path has been resolved.

    private static double AdaptiveNicheRadius(
        IReadOnlyList<MultimodalCandidate> swarm)
    {
        return Math.Max(
            MultimodalToolkit.MedianNearestNeighborDistance(
                swarm),
            1e-12);
    }

    private static int AdaptiveLeader(
        IReadOnlyList<MultimodalCandidate> swarm,
        int index,
        double radius,
        OptimizationSense sense) // Interpret objective comparisons using the caller's direction.
    {
        int best = index;
        double bestKey =
            MultimodalToolkit.Key(
                swarm[index].PersonalBestObjective,
                sense);

        for (int j = 0; j < swarm.Count; j++)
        { // Process the current item selected by the j index.
            if (MultimodalToolkit.Distance(
                    swarm[index].Position,
                    swarm[j].Position) > radius)
                continue;

            double key =
                MultimodalToolkit.Key(
                    swarm[j].PersonalBestObjective,
                    sense);

            if (key < bestKey)
            {
                best = j;
                bestKey = key;
            }
        } // Finish the current indexed update before advancing j.

        return best;
    }

} // End the scope of the members that make up AdaptiveNichingPsoOptimizer.
