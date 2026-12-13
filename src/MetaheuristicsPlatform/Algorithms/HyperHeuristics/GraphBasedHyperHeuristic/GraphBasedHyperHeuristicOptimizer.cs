using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.HyperHeuristics;
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.HyperHeuristics.GraphBasedHyperHeuristic;

/// <summary>Implements Graph-Based Hyper-Heuristic for the platform.</summary>
/// <remarks>Catalog applicability: Reusable cross-domain heuristic selection and adaptive operator control</remarks>
public sealed class GraphBasedHyperHeuristicOptimizer :
    IHyperHeuristicOptimizer<GraphBasedHyperHeuristicParameters>
{ // Keep the implementation and owned state for GraphBasedHyperHeuristicOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new()
        {
            Id = MetaheuristicAlgorithmIds.GraphBasedHyperHeuristic,
            Name = "Graph-Based Hyper-Heuristic",
            Acronym = "GB-HH",
            SolutionModel = MetaheuristicSolutionModel.SingleSolution, // Identify this search by its one active solution trajectory.
            Families =
                MetaheuristicFamily.Other |
                MetaheuristicFamily.Hybrid,
            Mechanisms = // Record the operational mechanisms exposed in the descriptor.
                MetaheuristicMechanism.MemoryBased |
                MetaheuristicMechanism.Adaptive |
                MetaheuristicMechanism.Hybrid,
            SearchSpaces =
                SearchSpaceKind.Continuous |
                SearchSpaceKind.Binary |
                SearchSpaceKind.Integer |
                SearchSpaceKind.Permutation |
                SearchSpaceKind.Combinatorial |
                SearchSpaceKind.Mixed,
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
                new[]
                {
                    GraphBasedHyperHeuristicOptimizerReferences.Primary
                }
        };

/// <summary>Runs the optimizer for the supplied problem or domain.</summary>
/// <param name="domain">Domain that supplies objective evaluation and low-level heuristics.</param>
/// <param name="parameters">Algorithm-specific settings for this run.</param>
/// <param name="options">Optional common run settings, including the seed where applicable.</param>
/// <param name="cancellationToken">Token used to observe cancellation during the run.</param>
/// <returns>The result, including the outcome recorded by the implementation.</returns>
public HyperHeuristicOptimizationResult Optimize( // Runs the optimizer for the supplied problem or domain.
        IHyperHeuristicDomain domain, // Domain that supplies objective evaluation and low-level heuristics.
        GraphBasedHyperHeuristicParameters parameters, // Algorithm-specific settings for this run.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    { // Enter the optimization pipeline for the supplied problem and controls.
        ArgumentNullException.ThrowIfNull(domain);
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        parameters.Validate(); // Reject inconsistent search settings before using them.
        HyperHeuristicToolkit.ValidateDomain(domain);

        IRandomSource random =
            HyperHeuristicToolkit.CreateRandom(options, out ulong seed);

        int evaluations = 0;
        int count = domain.Heuristics.Count;
        int[] permutation = Enumerable.Range(0, count).ToArray();
        Shuffle(permutation, random);
        SequenceEvaluation best =
            EvaluateHeuristicPermutation(domain, permutation, random, ref evaluations);
        SequenceEvaluation current = best;
        Dictionary<string,int> tabuUntil = new(StringComparer.Ordinal);
        List<string> trace = new();

        for (int iteration=0; iteration<parameters.MaximumIterations; iteration++)
        { // Process the current item selected by the iteration index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.
            SequenceEvaluation? chosen = null;
            string? chosenMove = null;

            for (int trial=0; trial<Math.Max(4,count); trial++)
            { // Process the current item selected by the trial index.
                int i=random.NextInt32(count);
                int j;
                do { j=random.NextInt32(count); } while(j==i);
                int[] candidatePermutation=(int[])permutation.Clone();
                (candidatePermutation[i],candidatePermutation[j])=(candidatePermutation[j],candidatePermutation[i]);
                string move=MoveKey(candidatePermutation[i],candidatePermutation[j]);
                SequenceEvaluation candidate=EvaluateHeuristicPermutation(domain,candidatePermutation,random,ref evaluations);
                bool tabu=tabuUntil.TryGetValue(move,out int until) && until>iteration;
                bool aspiration=HyperHeuristicToolkit.Better(candidate.Objective,best.Objective,domain.Sense);
                if(tabu && !aspiration) continue;
                if(chosen is null || HyperHeuristicToolkit.Better(candidate.Objective,chosen.Objective,domain.Sense))
                { chosen=candidate; chosenMove=move; }
            } // Finish the current indexed update before advancing trial.

            if(chosen is null || chosenMove is null) continue;
            current=chosen;
            permutation=(int[])chosen.Permutation.Clone();
            tabuUntil[chosenMove]=iteration+parameters.TabuTenure;
            if(HyperHeuristicToolkit.Better(current.Objective,best.Objective,domain.Sense)) best=current;
            foreach(int index in permutation) trace.Add(domain.Heuristics[index].Id);
        } // Finish the current indexed update before advancing iteration.

        return new HyperHeuristicOptimizationResult(
            best.Solution,best.Objective,trace,evaluations,parameters.MaximumIterations,seed);
    } // End the run after its result or stopping path has been resolved.

    private static SequenceEvaluation EvaluateHeuristicPermutation(
        IHyperHeuristicDomain domain,
        IReadOnlyList<int> permutation,
        IRandomSource random,
        ref int evaluations)
    { // Keep the evaluation state and temporary results scoped to this call.
        IHyperHeuristicSolution solution=domain.CreateInitial(random);
        foreach(int index in permutation) domain.Heuristics[index].Apply(solution,random);
        double objective=domain.Evaluate(solution);
        if(!double.IsFinite(objective)) throw new InvalidOperationException("Graph-based hyper-heuristic evaluation must be finite.");
        evaluations++;
        return new SequenceEvaluation(permutation.ToArray(),solution,objective);
    } // Finish this evaluation path before returning control to the caller.

    private static void Shuffle(Span<int> values, IRandomSource random)
    {
        for(int i=values.Length-1;i>0;i--)
        { // Process the current item selected by the i index.
            int j=random.NextInt32(i+1);
            (values[i],values[j])=(values[j],values[i]);
        } // Finish the current indexed update before advancing i.
    }

    private static string MoveKey(int first,int second)
    {
        int low=Math.Min(first,second);
        int high=Math.Max(first,second);
        return low.ToString(System.Globalization.CultureInfo.InvariantCulture)+":"+high.ToString(System.Globalization.CultureInfo.InvariantCulture);
    }

    private sealed class SequenceEvaluation
    { // Keep the implementation and owned state for SequenceEvaluation within this type.
        public SequenceEvaluation(int[] permutation,IHyperHeuristicSolution solution,double objective)
        { // Establish the initial state of SequenceEvaluation.
            Permutation=permutation; Solution=solution.Clone(); Objective=objective;
        } // Complete SequenceEvaluation construction after its initialization steps.
        public int[] Permutation { get; }
        public IHyperHeuristicSolution Solution { get; }
        public double Objective { get; }
    } // End the scope of the members that make up SequenceEvaluation.
} // End the scope of the members that make up GraphBasedHyperHeuristicOptimizer.
