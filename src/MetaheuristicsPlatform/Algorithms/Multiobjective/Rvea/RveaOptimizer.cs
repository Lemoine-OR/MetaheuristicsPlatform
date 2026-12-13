using MetaheuristicsPlatform.Algorithms.Multiobjective.NsgaIII; // Bring the MetaheuristicsPlatform.Algorithms.Multiobjective.NsgaIII contracts into scope for this file.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multiobjective; // Share the Pareto result and comparison contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
namespace MetaheuristicsPlatform.Algorithms.Multiobjective.Rvea; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Multiobjective.Rvea namespace.
/// <summary>Implements RVEA for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous native multiobjective Pareto optimization</remarks>
public sealed class RveaOptimizer : IMultiobjectiveOptimizer<RveaParameters> // Provide the IMultiobjectiveOptimizer<RveaParameters> contract through RveaOptimizer.
{ // Keep the implementation and owned state for RveaOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = new() // Expose the metadata used to identify the optimizer in catalog and run results.
    { // Supply the configuration values before the constructed object is used.
        Id = MetaheuristicAlgorithmIds.Rvea, // Set the id for later work on this path.
        Name = "Reference Vector Guided Evolutionary Algorithm", // Set the constructed object's name before using it.
        Acronym = "RVEA", // Set the constructed object's acronym before using it.
        SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
        Families = MetaheuristicFamily.Evolutionary | MetaheuristicFamily.DecompositionBased, // Set the constructed object's families before using it.
        Mechanisms = MetaheuristicMechanism.Adaptive, // Set the constructed object's mechanisms before using it.
        SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
        IsStochastic = true, // Indicate that the algorithm consumes a random stream.
        References = new[] { RveaReferences.ChengJinOlhoferSendhoff2016 } // Set the constructed object's references before using it.
    }; // Complete the initialized value before exposing it to subsequent work.
    /// <summary>Runs this optimizer for the supplied problem and algorithm configuration.</summary>
    /// <param name="problem">Problem that supplies the objective and any domain-specific constraints.</param>
    /// <param name="parameters">Algorithm-specific configuration for this run.</param>
    /// <param name="options">Optional run-wide settings, including the seed where applicable.</param>
    /// <param name="cancellationToken">Token the optimizer can observe when cancellation is requested.</param>
    /// <returns>The recorded optimization outcome.</returns>
    public MultiobjectiveOptimizationResult Optimize( // Runs this optimizer for the supplied problem and algorithm configuration.
        IContinuousMultiobjectiveOptimizationProblem problem, // Problem that supplies the objective and any domain-specific constraints.
        RveaParameters parameters, // Algorithm-specific configuration for this run.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    { // Enter the optimization pipeline for the supplied problem and controls.
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        parameters.Validate(); // Reject inconsistent search settings before using them.
        IRandomSource random = MultiobjectiveToolkit.CreateRandom(options, out ulong seed); // Compute the caller's random stream once for the operations that follow.
        int evaluations = 0; // Start local evaluation accounting before this operation makes any objective calls.
        List<MoCandidate> population = MultiobjectiveToolkit.Initialize(problem, parameters.PopulationSize, random, ref evaluations); // Compute the parent population once for the operations that follow.
        double[][] baseReferences = ReferenceDirectionUtilities.DasDennis(problem.ObjectiveCount, parameters.ReferenceDivisions); // Keep the base references local to the operation that uses it below.
        double[][] references = baseReferences.Select(vector => (double[])vector.Clone()).ToArray(); // Keep the references local to the operation that uses it below.
        double pm = parameters.MutationProbability < 0 ? 1.0 / problem.SearchSpace.Dimension : parameters.MutationProbability; // Keep the pm local to the operation that uses it below.
        for (int generation = 0; generation < parameters.MaximumGenerations; generation++) // Index this pass using the configured generation limit as its boundary.
        { // Process the current item selected by the generation index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.
            MultiobjectiveToolkit.SortFronts(population, problem.ObjectiveSenses); // Perform the sort fronts operation before continuing with this path.
            List<MoCandidate> children = new(parameters.PopulationSize); // Keep the children local to the operation that uses it below.
            while (children.Count < parameters.PopulationSize) // Recheck the continuation condition before performing another pass.
            { // Perform one pass while the loop condition still permits progress.
                MoCandidate first = MultiobjectiveToolkit.Tournament(population, random); // Keep the first local to the operation that uses it below.
                MoCandidate second = MultiobjectiveToolkit.Tournament(population, random); // Keep the second local to the operation that uses it below.
                double[] child = MultiobjectiveToolkit.SbxChild(first.Position, second.Position, problem.SearchSpace, random, parameters.CrossoverProbability, parameters.DistributionIndex); // Keep the child local to the operation that uses it below.
                MultiobjectiveToolkit.PolynomialMutate(child, problem.SearchSpace, random, pm, parameters.DistributionIndex); // Perform the polynomial mutate operation before continuing with this path.
                problem.SearchSpace.Clamp(child); // Project the offspring coordinates back into the allowed representation.
                children.Add(MultiobjectiveToolkit.Evaluate(problem, child, ref evaluations)); // Retain the supplied entry in the destination collection.
            } // Return to the condition before attempting another pass.
            population.AddRange(children); // Append the supplied group of entries in one operation.
            population = Select( // Update the parent population for the current search step.
                population, parameters.PopulationSize, problem.ObjectiveSenses, // Use the parent population when determining the next selection.
                references, parameters.Alpha, // Carry the computed references into Select.
                (generation + 1.0) / parameters.MaximumGenerations); // Use the normalized result as input 6 to Select.
            if ((generation + 1) % parameters.AdaptationFrequency == 0) // Apply the case that requires these values to match.
                references = Adapt(baseReferences, population, problem.ObjectiveSenses); // Replace the references with the value returned by Adapt.
        } // Finish the current indexed update before advancing generation.
        return new MultiobjectiveOptimizationResult( // Package this path's result using MultiobjectiveOptimizationResult.
            MultiobjectiveToolkit.ResultFront(population, problem.ObjectiveSenses), // Use the value computed by ResultFront as an input to MultiobjectiveOptimizationResult.
            evaluations, parameters.MaximumGenerations, seed); // Pass the objective-evaluation count to MultiobjectiveOptimizationResult.
    } // End the run after its result or stopping path has been resolved.
    private static List<MoCandidate> Select( // Expose the result of select through the List<MoCandidate> contract.
        IReadOnlyList<MoCandidate> candidates, // Receive the candidates through the IReadOnlyList<MoCandidate> contract.
        int size, // Receive the size through the int contract.
        IReadOnlyList<OptimizationSense> senses, // Carry one optimization direction per objective coordinate.
        double[][] references, // Receive the references through the double[][] contract.
        double alpha, // Receive the alpha through the double contract.
        double progress) // Receive the progress through the double contract.
    { // Keep the selection criteria and candidate bookkeeping local to this decision.
        double[][] normalized = ReferenceDirectionUtilities.NormalizeObjectives(candidates, senses); // Keep the normalized local to the operation that uses it below.
        Dictionary<int, (MoCandidate Candidate, double Apd)> best = new(); // Keep the best available while comparing subsequent candidates.
        for (int i = 0; i < candidates.Count; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            var association = ReferenceDirectionUtilities.Associate(normalized[i], references); // Keep the association local to the operation that uses it below.
            double magnitude = Math.Sqrt(normalized[i].Sum(value => value * value)); // Keep the magnitude local to the operation that uses it below.
            double ratio = association.Distance / Math.Max(magnitude, 1e-12); // Keep the ratio local to the operation that uses it below.
            double angle = Math.Asin(Math.Clamp(ratio, 0.0, 1.0)); // Keep the angle local to the operation that uses it below.
            double gamma = ReferenceGamma(references, association.Reference); // Keep the gamma local to the operation that uses it below.
            double apd = magnitude * ( // Keep the apd local to the operation that uses it below.
                1.0 + // Include this value in the accumulated sum.
                senses.Count * // Use this value as a factor in the product.
                Math.Pow(progress, alpha) * // Use this value as a factor in the product.
                angle / // Use the angle as a factor in the product.
                Math.Max(gamma, 1e-12)); // Use this denominator to scale the numerator.
            if (!best.TryGetValue(association.Reference, out var current) || // Take this branch when any of the stated alternatives holds.
                apd < current.Apd) // Allow this final alternative to satisfy the branch condition.
                best[association.Reference] = (candidates[i], apd); // Write the indexed entry from the best solution retained so far into its indexed slot.
        } // Finish the current indexed update before advancing i.
        List<MoCandidate> selected = best.Values // Keep the selected local to the operation that uses it below.
            .OrderBy(item => item.Apd) // Apply the stated ordering key to the sequence.
            .Select(item => item.Candidate) // Project each input entry to the form consumed by the next stage.
            .Take(size) // Restrict the sequence to the requested number of leading entries.
            .ToList(); // Materialize the sequence for stable indexed access or local changes.
        if (selected.Count < size) // Enter this case when the value reaches the lower side of the comparison boundary.
        { // Apply the case selected by the size of the inputs or current state.
            foreach (MoCandidate candidate in // Process each candidate from the supplied sequence.
                MultiobjectiveToolkit.NsgaEnvironmentalSelection(candidates, size, senses)) // Finish specifying the input sequence before processing its entries.
            { // Handle the current candidate from the input sequence.
                if (!selected.Contains(candidate) && selected.Count < size) // Require all the stated predicates before taking this branch.
                    selected.Add(candidate); // Retain the supplied entry in the destination collection.
            } // Finish the current candidate before advancing the sequence.
        } // Finish processing the size-dependent case.
        return selected; // Pass the resulting selected back to the caller.
    } // Return the selected item or outcome before the caller applies the next update.
    private static double ReferenceGamma(double[][] references, int index) // Expose the result of reference gamma through the double contract.
    { // Prepare the local state needed to produce the result of ReferenceGamma.
        double[] first = references[index]; // Keep the first local to the operation that uses it below.
        double firstNorm = Math.Sqrt(first.Sum(value => value * value)); // Keep the first norm local to the operation that uses it below.
        double best = double.PositiveInfinity; // Keep the best available while comparing subsequent candidates.
        for (int j = 0; j < references.Length; j++) // Visit each element of references in index order.
        { // Process the current item selected by the j index.
            if (j == index) continue; // Apply the case that requires these values to match.
            double[] second = references[j]; // Keep the second local to the operation that uses it below.
            double secondNorm = Math.Sqrt(second.Sum(value => value * value)); // Keep the second norm local to the operation that uses it below.
            double dot = 0.0; // Keep the dot local to the operation that uses it below.
            for (int k = 0; k < first.Length; k++) // Visit each element of first in index order.
                dot += first[k] * second[k]; // Accumulate this contribution in the dot.
            double cosine = dot / Math.Max(firstNorm * secondNorm, 1e-12); // Keep the cosine local to the operation that uses it below.
            double angle = Math.Acos(Math.Clamp(cosine, -1.0, 1.0)); // Keep the angle local to the operation that uses it below.
            if (angle < best) best = angle; // Enter this case when the value reaches the lower side of the comparison boundary.
        } // Finish the current indexed update before advancing j.
        return double.IsFinite(best) ? best : Math.PI / 2.0; // Choose the caller-visible result according to the condition below.
    } // End ReferenceGamma after resolving its result or failure path.
    private static double[][] Adapt( // Expose the result of adapt through the double[][] contract.
        double[][] baseReferences, // Receive the base references through the double[][] contract.
        IReadOnlyList<MoCandidate> population, // Use the parent population supplied by the caller.
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Prepare the local state needed to produce the result of Adapt.
        int objectives = senses.Count; // Keep the objectives local to the operation that uses it below.
        double[] ranges = new double[objectives]; // Keep the ranges local to the operation that uses it below.
        for (int objective = 0; objective < objectives; objective++) // Index this pass using the objective coordinates as its boundary.
        { // Process the current item selected by the objective index.
            double min = double.PositiveInfinity; // Keep the min local to the operation that uses it below.
            double max = double.NegativeInfinity; // Keep the max local to the operation that uses it below.
            for (int i = 0; i < population.Count; i++) // Process the indexed range using i to select the current entry.
            { // Process the current item selected by the i index.
                double value = MultiobjectiveToolkit.Normalize( // Keep the value local to the operation that uses it below.
                    population[i].Objectives[objective], senses[objective]); // Pass the selected entry from population[i].Objectives to Normalize.
                min = Math.Min(min, value); // Replace the min with the value returned by Min.
                max = Math.Max(max, value); // Replace the max with the value returned by Max.
            } // Finish the current indexed update before advancing i.
            ranges[objective] = Math.Max(max - min, 1e-12); // Store this step's value in the selected entry of ranges.
        } // Finish the current indexed update before advancing objective.
        double[][] adapted = new double[baseReferences.Length][]; // Keep the adapted local to the operation that uses it below.
        for (int i = 0; i < baseReferences.Length; i++) // Visit each element of baseReferences in index order.
        { // Process the current item selected by the i index.
            adapted[i] = new double[objectives]; // Store this step's value in the selected entry of adapted.
            double norm = 0.0; // Keep the norm local to the operation that uses it below.
            for (int objective = 0; objective < objectives; objective++) // Index this pass using the objective coordinates as its boundary.
            { // Process the current item selected by the objective index.
                adapted[i][objective] = baseReferences[i][objective] * ranges[objective]; // Store this step's value in the selected entry of adapted[i].
                norm += adapted[i][objective] * adapted[i][objective]; // Accumulate this contribution in the norm.
            } // Finish the current indexed update before advancing objective.
            norm = Math.Sqrt(norm); // Replace the norm with the value returned by Sqrt.
            if (norm > 0.0) // Enter this case when the value reaches the upper side of the comparison boundary.
                for (int objective = 0; objective < objectives; objective++) // Index this pass using the objective coordinates as its boundary.
                    adapted[i][objective] /= norm; // Normalize the selected buffer entry by this divisor.
        } // Finish the current indexed update before advancing i.
        return adapted; // Pass the resulting adapted back to the caller.
    } // End Adapt after resolving its result or failure path.
} // End the scope of the members that make up RveaOptimizer.
