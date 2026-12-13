using MetaheuristicsPlatform.Algorithms.Multiobjective.Advanced; // Bring the MetaheuristicsPlatform.Algorithms.Multiobjective.Advanced contracts into scope for this file.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multiobjective; // Share the Pareto result and comparison contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Multiobjective.TwoArch2; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Multiobjective.TwoArch2 namespace.

/// <summary>Implements Two_Arch2 for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous native multiobjective Pareto optimization</remarks>
public sealed class TwoArch2Optimizer : // Keep the state and operations for TwoArch2Optimizer together.
    IMultiobjectiveOptimizer<TwoArch2Parameters> // Provide the IMultiobjectiveOptimizer<TwoArch2Parameters> contract through this implementation.
{ // Keep the implementation and owned state for TwoArch2Optimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.TwoArch2, // Set the id for later work on this path.
            Name = "Two_Arch2", // Set the constructed object's name before using it.
            Acronym = "Two_Arch2", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Evolutionary, // Classify the algorithm by its use of evolutionary search mechanisms.
            Mechanisms = MetaheuristicMechanism.Adaptive, // Set the constructed object's mechanisms before using it.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = new[] { TwoArch2References.WangJiaoYao2015 } // Set the constructed object's references before using it.
        }; // Complete the initialized value before exposing it to subsequent work.

    /// <summary>Runs this optimizer for the supplied problem and algorithm configuration.</summary>
    /// <param name="problem">Problem that supplies the objective and any domain-specific constraints.</param>
    /// <param name="parameters">Algorithm-specific configuration for this run.</param>
    /// <param name="options">Optional run-wide settings, including the seed where applicable.</param>
    /// <param name="cancellationToken">Token the optimizer can observe when cancellation is requested.</param>
    /// <returns>The recorded optimization outcome.</returns>
    public MultiobjectiveOptimizationResult Optimize( // Runs this optimizer for the supplied problem and algorithm configuration.
        IContinuousMultiobjectiveOptimizationProblem problem, // Problem that supplies the objective and any domain-specific constraints.
        TwoArch2Parameters parameters, // Algorithm-specific configuration for this run.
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

        List<MoCandidate> population = // Compute the parent population once for the operations that follow.
            MultiobjectiveToolkit.Initialize( // Compute the parent population using the operation and inputs below.
                problem, // Provide the objective and representation used to prepare the algorithm state.
                parameters.PopulationSize, // Use the configured population size when building the requested state or component.
                random, // Use the caller's random stream when building the requested state or component.
                ref evaluations); // Use the objective-evaluation count when building the requested state or component.

        List<MoCandidate> convergenceArchive = // Keep the convergence archive local to the operation that uses it below.
            UpdateConvergenceArchive( // Compute convergence archive from the inputs supplied in the following call.
                population, // Pass the parent population to UpdateConvergenceArchive.
                parameters.ConvergenceArchiveSize, // Use the configured convergence archive size for this operation.
                problem.ObjectiveSenses); // Compare each objective in the direction specified by the problem.

        List<MoCandidate> diversityArchive = // Keep the diversity archive local to the operation that uses it below.
            UpdateDiversityArchive( // Compute diversity archive from the inputs supplied in the following call.
                population, // Pass the parent population to UpdateDiversityArchive.
                convergenceArchive, // Carry the computed convergence archive into UpdateDiversityArchive.
                parameters.DiversityArchiveSize, // Use the configured diversity archive size for this operation.
                parameters.DiversityNormExponent, // Use the configured diversity norm exponent for this operation.
                problem.ObjectiveSenses); // Compare each objective in the direction specified by the problem.

        double mutationProbability = // Resolve how often the mutation step should act on eligible candidates.
            parameters.MutationProbability < 0 // Resolve mutation probability using the condition that selects the appropriate value.
                ? 1.0 / problem.SearchSpace.Dimension // Use this value when the preceding condition holds.
                : parameters.MutationProbability; // Use this alternative when the preceding condition fails.

        for (int generation = 0; // Index this pass using the configured generation limit as its boundary.
             generation < parameters.MaximumGenerations; // Keep this pass within the range ending at parameters.MaximumGenerations.
             generation++) // Advance the current generation index after accounting for the current item.
        { // Process the current item selected by the generation index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            List<MoCandidate> mating = // Keep the mating local to the operation that uses it below.
                new( // Construct the value used for mating before invoking its consumers.
                    convergenceArchive.Count + // Include this value in the accumulated sum.
                    diversityArchive.Count); // Include this value in the accumulated sum.

            mating.AddRange(convergenceArchive); // Append the supplied group of entries in one operation.
            mating.AddRange(diversityArchive); // Append the supplied group of entries in one operation.

            MultiobjectiveToolkit.SortFronts( // Perform the sort fronts operation before continuing with this path.
                mating, // Supply mating as input 1 to SortFronts.
                problem.ObjectiveSenses); // Compare each objective in the direction specified by the problem.

            List<MoCandidate> offspring = // Keep the offspring local to the operation that uses it below.
                new(parameters.PopulationSize); // Construct the value used for offspring before invoking its consumers.

            while (offspring.Count < // Recheck the continuation condition before performing another pass.
                   parameters.PopulationSize) // Use the configured population size on the right side of the range comparison.
            { // Perform one pass while the loop condition still permits progress.
                MoCandidate first = // Keep the first local to the operation that uses it below.
                    MultiobjectiveToolkit.Tournament( // Compute first from the inputs supplied in the following call.
                        mating, // Supply mating as input 1 to Tournament.
                        random); // Pass the caller's random stream to Tournament.

                MoCandidate second = // Keep the second local to the operation that uses it below.
                    MultiobjectiveToolkit.Tournament( // Compute second from the inputs supplied in the following call.
                        mating, // Supply mating as input 1 to Tournament.
                        random); // Pass the caller's random stream to Tournament.

                double[] child = // Keep the child local to the operation that uses it below.
                    MultiobjectiveToolkit.SbxChild( // Compute child from the inputs supplied in the following call.
                        first.Position, // Use first's position as an input to SbxChild.
                        second.Position, // Use second's position as an input to SbxChild.
                        problem.SearchSpace, // Use the representation and bounds attached to this problem instance.
                        random, // Pass the caller's random stream to SbxChild.
                        parameters.CrossoverProbability, // Use the configured crossover probability for this operation.
                        parameters.DistributionIndex); // Use the configured distribution index for this operation.

                MultiobjectiveToolkit.PolynomialMutate( // Perturb the offspring using the bounded polynomial mutation operator.
                    child, // Supply child as input 1 to PolynomialMutate.
                    problem.SearchSpace, // Use the representation and bounds attached to this problem instance.
                    random, // Pass the caller's random stream to PolynomialMutate.
                    mutationProbability, // Supply mutationProbability as input 4 to PolynomialMutate.
                    parameters.DistributionIndex); // Use the configured distribution index for this operation.

                problem.SearchSpace.Clamp(child); // Project the offspring coordinates back into the allowed representation.

                offspring.Add( // Retain the supplied entry in the destination collection.
                    MultiobjectiveToolkit.Evaluate( // Use the value computed by Evaluate as an input to Add.
                        problem, // Supply the problem definition to the evaluation operation.
                        child, // Supply child as input 2 to Evaluate.
                        ref evaluations)); // Supply the objective-evaluation count to the evaluation operation.
            } // Return to the condition before attempting another pass.

            List<MoCandidate> union = // Keep the union local to the operation that uses it below.
                new( // Construct the value used for union before invoking its consumers.
                    convergenceArchive.Count + // Include this value in the accumulated sum.
                    diversityArchive.Count + // Include this value in the accumulated sum.
                    offspring.Count); // Include this value in the accumulated sum.

            union.AddRange(convergenceArchive); // Append the supplied group of entries in one operation.
            union.AddRange(diversityArchive); // Append the supplied group of entries in one operation.
            union.AddRange(offspring); // Append the supplied group of entries in one operation.

            convergenceArchive = // Replace the convergence archive with the value returned by UpdateConvergenceArchive.
                UpdateConvergenceArchive( // Use the result of UpdateConvergenceArchive to refresh the convergence archive.
                    union, // Carry the computed union into UpdateConvergenceArchive.
                    parameters.ConvergenceArchiveSize, // Use the configured convergence archive size for this operation.
                    problem.ObjectiveSenses); // Compare each objective in the direction specified by the problem.

            diversityArchive = // Replace the diversity archive with the value returned by UpdateDiversityArchive.
                UpdateDiversityArchive( // Use the result of UpdateDiversityArchive to refresh the diversity archive.
                    union, // Carry the computed union into UpdateDiversityArchive.
                    convergenceArchive, // Carry the computed convergence archive into UpdateDiversityArchive.
                    parameters.DiversityArchiveSize, // Use the configured diversity archive size for this operation.
                    parameters.DiversityNormExponent, // Use the configured diversity norm exponent for this operation.
                    problem.ObjectiveSenses); // Compare each objective in the direction specified by the problem.

            population = offspring; // Update the parent population for the current search step.
        } // Finish the current indexed update before advancing generation.

        List<MoCandidate> final = // Keep the final local to the operation that uses it below.
            new( // Construct the value used for final before invoking its consumers.
                convergenceArchive.Count + // Include this value in the accumulated sum.
                diversityArchive.Count); // Include this value in the accumulated sum.

        final.AddRange(convergenceArchive); // Append the supplied group of entries in one operation.
        final.AddRange(diversityArchive); // Append the supplied group of entries in one operation.

        return new MultiobjectiveOptimizationResult( // Package this path's result using MultiobjectiveOptimizationResult.
            MultiobjectiveToolkit.ResultFront( // Use the value computed by ResultFront as an input to MultiobjectiveOptimizationResult.
                final, // Supply final as input 1 to ResultFront.
                problem.ObjectiveSenses), // Use problem's objective senses as an input to ResultFront.
            evaluations, // Pass the objective-evaluation count to MultiobjectiveOptimizationResult.
            parameters.MaximumGenerations, // Pass the configured generation limit to MultiobjectiveOptimizationResult.
            seed); // Pass the seed controlling the stochastic sequence to MultiobjectiveOptimizationResult.
    } // End the run after its result or stopping path has been resolved.

    private static List<MoCandidate> UpdateConvergenceArchive( // Apply the next convergence archive update within this operation.
        IReadOnlyList<MoCandidate> candidates, // Receive the candidates through the IReadOnlyList<MoCandidate> contract.
        int size, // Receive the size through the int contract.
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Keep the intermediate state for UpdateConvergenceArchive local to this update.
        List<MoCandidate> nondominated = // Keep the nondominated local to the operation that uses it below.
            MultiobjectiveAdvancedToolkit.Nondominated( // Compute nondominated from the inputs supplied in the following call.
                candidates, // Supply candidates as input 1 to Nondominated.
                senses); // Pass the directions for the objective coordinates to Nondominated.

        if (nondominated.Count <= size) // Enter this case when the value reaches the lower side of the comparison boundary.
            return nondominated // Return the result produced by ToList directly to the caller.
                .Select(MultiobjectiveToolkit.Clone) // Project each input entry to the form consumed by the next stage.
                .ToList(); // Materialize the sequence for stable indexed access or local changes.

        List<MoCandidate> working = // Keep the working local to the operation that uses it below.
            nondominated // Use the result of ToList as the working for subsequent work.
                .Select(MultiobjectiveToolkit.Clone) // Project each input entry to the form consumed by the next stage.
                .ToList(); // Materialize the sequence for stable indexed access or local changes.

        while (working.Count > size) // Recheck the continuation condition before performing another pass.
        { // Perform one pass while the loop condition still permits progress.
            double[] ideal = // Keep the ideal local to the operation that uses it below.
                MultiobjectiveAdvancedToolkit.IdealPoint( // Compute ideal from the inputs supplied in the following call.
                    working, // Supply working as input 1 to IdealPoint.
                    senses); // Pass the directions for the objective coordinates to IdealPoint.

            int remove = // Keep the remove local to the operation that uses it below.
                Enumerable.Range(0, working.Count) // Use the result of First as the remove for subsequent work.
                    .OrderByDescending( // Read or invoke the order by descending member on the value produced above.
                        index => // Supply a callback that the enclosing operation invokes with its current input.
                            MultiobjectiveAdvancedToolkit.RelativeObjectives( // Supply the final input to RelativeObjectives before using its outcome.
                                working[index], // Pass the selected entry from working to RelativeObjectives.
                                ideal, // Supply ideal as input 2 to RelativeObjectives.
                                senses) // Pass the directions for the objective coordinates to RelativeObjectives.
                            .Sum()) // Read or invoke the sum member on the value produced above.
                    .First(); // Read or invoke the first member on the value produced above.

            working.RemoveAt(remove); // Exclude the selected entry from the collection before later consumers inspect it.
        } // Return to the condition before attempting another pass.

        return working; // Pass the resulting working back to the caller.
    } // Finish the update before the next search step observes the resulting state.

    private static List<MoCandidate> UpdateDiversityArchive( // Apply the next diversity archive update within this operation.
        IReadOnlyList<MoCandidate> candidates, // Receive the candidates through the IReadOnlyList<MoCandidate> contract.
        IReadOnlyList<MoCandidate> convergenceArchive, // Receive the convergence archive through the IReadOnlyList<MoCandidate> contract.
        int size, // Receive the size through the int contract.
        double exponent, // Receive the exponent through the double contract.
        IReadOnlyList<OptimizationSense> senses) // Carry one optimization direction per objective coordinate.
    { // Keep the intermediate state for UpdateDiversityArchive local to this update.
        List<MoCandidate> pool = // Keep the pool local to the operation that uses it below.
            MultiobjectiveAdvancedToolkit.Nondominated( // Compute pool from the inputs supplied in the following call.
                candidates, // Supply candidates as input 1 to Nondominated.
                senses) // Pass the directions for the objective coordinates to Nondominated.
            .Select(MultiobjectiveToolkit.Clone) // Project each input entry to the form consumed by the next stage.
            .ToList(); // Materialize the sequence for stable indexed access or local changes.

        List<MoCandidate> selected = new(); // Keep the selected local to the operation that uses it below.

        if (pool.Count == 0) // Apply the case that requires these values to match.
            return selected; // Pass the resulting selected back to the caller.

        while (selected.Count < size && // Recheck the continuation condition before performing another pass.
               pool.Count > 0) // Finish the continuation test before attempting the next pass.
        { // Perform one pass while the loop condition still permits progress.
            int bestIndex = 0; // Keep the best index available while comparing subsequent candidates.
            double bestDistance = // Keep the best distance available while comparing subsequent candidates.
                double.NegativeInfinity; // Read the current negative infinity into the local best distance.

            for (int i = 0; i < pool.Count; i++) // Process the indexed range using i to select the current entry.
            { // Process the current item selected by the i index.
                double[] direction = // Keep the direction local to the operation that uses it below.
                    MultiobjectiveAdvancedToolkit.UnitDirection( // Compute direction from the inputs supplied in the following call.
                        pool[i], // Pass the selected entry from pool to UnitDirection.
                        candidates, // Supply candidates as input 2 to UnitDirection.
                        senses); // Pass the directions for the objective coordinates to UnitDirection.

                double nearest = // Keep the nearest local to the operation that uses it below.
                    double.PositiveInfinity; // Read the current positive infinity into the local nearest.

                IEnumerable<MoCandidate> anchors = // Keep the anchors local to the operation that uses it below.
                    convergenceArchive.Concat(selected); // Use the result of Concat as the anchors for subsequent work.

                foreach (MoCandidate anchor in anchors) // Process each anchor from the supplied sequence.
                { // Handle the current anchor from the input sequence.
                    double[] other = // Keep the other local to the operation that uses it below.
                        MultiobjectiveAdvancedToolkit.UnitDirection( // Compute other from the inputs supplied in the following call.
                            anchor, // Supply anchor as input 1 to UnitDirection.
                            candidates, // Supply candidates as input 2 to UnitDirection.
                            senses); // Pass the directions for the objective coordinates to UnitDirection.

                    double lp = 0.0; // Keep the lp local to the operation that uses it below.

                    for (int objective = 0; // Process the indexed range using objective to select the current entry.
                         objective < direction.Length; // Keep this pass within the range ending at direction.Length.
                         objective++) // Advance the objective value after accounting for the current item.
                        lp += // Accumulate this contribution in the lp.
                            Math.Pow( // Apply the specified exponent to the supplied base.
                                Math.Abs( // Use the magnitude so the sign does not affect this quantity.
                                    direction[objective] - // Use this value as the starting value of the difference.
                                    other[objective]), // Subtract this value from the first term.
                                exponent); // Supply exponent as input 2 to Pow.

                    lp = // Replace the lp with the value returned by Pow.
                        Math.Pow( // Apply the specified exponent to the supplied base.
                            lp, // Supply lp as input 1 to Pow.
                            1.0 / exponent); // Use the normalized result as input 2 to Pow.

                    nearest = // Replace the nearest with the value returned by Min.
                        Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                            nearest, // Use this as the first value in the min comparison.
                            lp); // Compare against this second value before choosing the min.
                } // Finish the current anchor before advancing the sequence.

                if (double.IsPositiveInfinity(nearest)) // Use the predicate's outcome to decide whether to enter the guarded work.
                    nearest = // Replace the nearest with the value returned by Sum.
                        MultiobjectiveAdvancedToolkit.NormalizeObjectives( // Use the result of Sum to refresh the nearest.
                            pool[i], // Pass the selected entry from pool to NormalizeObjectives.
                            candidates, // Supply candidates as input 2 to NormalizeObjectives.
                            senses) // Pass the directions for the objective coordinates to NormalizeObjectives.
                        .Sum(); // Read or invoke the sum member on the value produced above.

                if (nearest > bestDistance) // Enter this case when the value reaches the upper side of the comparison boundary.
                { // Keep the work that depends on this condition within the guarded path.
                    bestDistance = nearest; // Set the best distance for later work on this path.
                    bestIndex = i; // Set the best index for later work on this path.
                } // Rejoin the enclosing operation after handling this condition.
            } // Finish the current indexed update before advancing i.

            selected.Add(pool[bestIndex]); // Retain the supplied entry in the destination collection.
            pool.RemoveAt(bestIndex); // Exclude the selected entry from the collection before later consumers inspect it.
        } // Return to the condition before attempting another pass.

        return selected; // Pass the resulting selected back to the caller.
    } // Finish the update before the next search step observes the resulting state.
} // End the scope of the members that make up TwoArch2Optimizer.
