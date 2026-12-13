using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Multimodal; // Use the shared result contract for searches reporting multiple optima.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.Multimodal.BiobjectiveMultimodalEa; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Multimodal.BiobjectiveMultimodalEa namespace.

/// <summary>Implements Bi-Objective Evolutionary Multimodal Optimizer for the platform.</summary>
/// <remarks>Catalog applicability: Bounded continuous multimodal optimization</remarks>
public sealed class BiobjectiveMultimodalEaOptimizer : // Keep the state and operations for BiobjectiveMultimodalEaOptimizer together.
    IMultimodalOptimizer<BiobjectiveMultimodalEaParameters> // Provide the IMultimodalOptimizer<BiobjectiveMultimodalEaParameters> contract through this implementation.
{ // Keep the implementation and owned state for BiobjectiveMultimodalEaOptimizer within this type.
    /// <summary>Gets the catalog identity, scientific references, and supported capabilities of this implementation.</summary>
    public MetaheuristicDescriptor Descriptor { get; } = // Expose the metadata used to identify the optimizer in catalog and run results.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            Id = MetaheuristicAlgorithmIds.BiobjectiveMultimodalEa, // Set the id for later work on this path.
            Name = "Bi-Objective Evolutionary Multimodal Optimizer", // Set the constructed object's name before using it.
            Acronym = "BiOMEA", // Set the constructed object's acronym before using it.
            SolutionModel = MetaheuristicSolutionModel.Population, // Classify the algorithm by its use of a population of candidates.
            Families = MetaheuristicFamily.Evolutionary, // Classify the algorithm by its use of evolutionary search mechanisms.
            Mechanisms = MetaheuristicMechanism.EvolutionaryOperators | MetaheuristicMechanism.Adaptive, // Set the constructed object's mechanisms before using it.
            SearchSpaces = SearchSpaceKind.Continuous, // Advertise support for continuous decision variables.
            IsStochastic = true, // Indicate that the algorithm consumes a random stream.
            References = // Associate the descriptor with its existing scientific reference records.
                new[] // Build the sequence from the typed elements supplied below.
                { // List the values in the order expected by the receiving operation.
                    BiobjectiveMultimodalEaOptimizerReferences.Primary // Set entry 0 in the ordered data supplied by this initializer.
                } // Keep the array entries together as one ordered input.
        }; // Complete the initialized value before exposing it to subsequent work.

/// <summary>Runs this optimizer for the supplied problem and algorithm configuration.</summary>
/// <param name="problem">Problem that supplies the objective and any domain-specific constraints.</param>
/// <param name="parameters">Algorithm-specific configuration for this run.</param>
/// <param name="options">Optional run-wide settings, including the seed where applicable.</param>
/// <param name="cancellationToken">Token the optimizer can observe when cancellation is requested.</param>
/// <returns>The recorded optimization outcome.</returns>
public MultimodalOptimizationResult Optimize( // Runs this optimizer for the supplied problem and algorithm configuration.
        IContinuousMultimodalOptimizationProblem problem, // Problem that supplies the objective and any domain-specific constraints.
        BiobjectiveMultimodalEaParameters parameters, // Algorithm-specific configuration for this run.
        OptimizationOptions? options = null, // Accept optional run-wide settings such as the random seed.
        CancellationToken cancellationToken = default) // Allow callers to request cancellation without requiring a token for normal runs.
    { // Enter the optimization pipeline for the supplied problem and controls.
        ArgumentNullException.ThrowIfNull(problem); // Require a problem to supply the objective and its optimization direction.
        ArgumentNullException.ThrowIfNull(parameters); // Require an algorithm configuration before validating or reading its settings.
        parameters.Validate(); // Reject inconsistent search settings before using them.

        IRandomSource random = // Resolve the random source used by the operations that follow.
            MultimodalToolkit.CreateRandom( // Compute the caller's random stream using the operation and inputs below.
                options, // Use the configured execution controls when building the requested state or component.
                out ulong seed); // Receive the seed produced by CreateRandom in this scope.

        int evaluations = 0; // Start local evaluation accounting before this operation makes any objective calls.
        List<MultimodalCandidate> population = // Compute the parent population once for the operations that follow.
            MultimodalToolkit.Initialize( // Compute the parent population using the operation and inputs below.
                problem, // Provide the objective and representation used to prepare the algorithm state.
                parameters.PopulationSize, // Use the configured population size when building the requested state or component.
                random, // Use the caller's random stream when building the requested state or component.
                ref evaluations); // Use the objective-evaluation count when building the requested state or component.

        double mutationProbability = // Resolve how often the mutation step should act on eligible candidates.
            parameters.MutationProbability < 0.0 // Resolve mutation probability using the condition that selects the appropriate value.
                ? 1.0 / problem.SearchSpace.Dimension // Use this value when the preceding condition holds.
                : parameters.MutationProbability; // Use this alternative when the preceding condition fails.

        for (int generation = 0; // Index this pass using the configured generation limit as its boundary.
             generation < parameters.MaximumGenerations; // Keep this pass within the range ending at parameters.MaximumGenerations.
             generation++) // Advance the current generation index after accounting for the current item.
        { // Process the current item selected by the generation index.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            List<MultimodalCandidate> offspring = // Keep the offspring local to the operation that uses it below.
                new(parameters.PopulationSize); // Construct the value used for offspring before invoking its consumers.

            while (offspring.Count < parameters.PopulationSize) // Recheck the continuation condition before performing another pass.
            { // Perform one pass while the loop condition still permits progress.
                MultimodalCandidate first = // Keep the first local to the operation that uses it below.
                    population[ // Provide the initial value for the first.
                        random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                            population.Count)]; // Set the exclusive upper endpoint of the integer draw.

                MultimodalCandidate second = // Keep the second local to the operation that uses it below.
                    population[ // Provide the initial value for the second.
                        random.NextInt32( // Select an integer index using the supplied random stream and bounds.
                            population.Count)]; // Set the exclusive upper endpoint of the integer draw.

                double[] child = // Keep the child local to the operation that uses it below.
                    MultimodalToolkit.SbxChild( // Compute child from the inputs supplied in the following call.
                        first.Position, // Use first's position as an input to SbxChild.
                        second.Position, // Use second's position as an input to SbxChild.
                        problem.SearchSpace, // Use the representation and bounds attached to this problem instance.
                        random, // Pass the caller's random stream to SbxChild.
                        parameters.CrossoverProbability, // Use the configured crossover probability for this operation.
                        parameters.DistributionIndex); // Use the configured distribution index for this operation.

                MultimodalToolkit.PolynomialMutate( // Perform the polynomial mutate operation before continuing with this path.
                    child, // Supply child as input 1 to PolynomialMutate.
                    problem.SearchSpace, // Use the representation and bounds attached to this problem instance.
                    random, // Pass the caller's random stream to PolynomialMutate.
                    mutationProbability, // Supply mutationProbability as input 4 to PolynomialMutate.
                    parameters.DistributionIndex); // Use the configured distribution index for this operation.

                offspring.Add( // Retain the supplied entry in the destination collection.
                    MultimodalToolkit.Evaluate( // Use the value computed by Evaluate as an input to Add.
                        problem, // Supply the problem definition to the evaluation operation.
                        child, // Supply child as input 2 to Evaluate.
                        ref evaluations)); // Supply the objective-evaluation count to the evaluation operation.
            } // Return to the condition before attempting another pass.

            List<MultimodalCandidate> union = // Keep the union local to the operation that uses it below.
                new(population.Count + offspring.Count); // Construct the value used for union before invoking its consumers.

            union.AddRange(population); // Append the supplied group of entries in one operation.
            union.AddRange(offspring); // Append the supplied group of entries in one operation.

            population = // Update the parent population for the current search step.
                BuildBiobjectiveScores( // Use the result of BuildBiobjectiveScores to refresh the population.
                    union, // Supply union as input 1 to BuildBiobjectiveScores.
                    parameters.PopulationSize, // Pass the configured population size to BuildBiobjectiveScores.
                    problem, // Pass the problem definition to BuildBiobjectiveScores.
                    parameters.GradientStep, // Use the configured gradient step for this operation.
                    ref evaluations); // Pass the objective-evaluation count to BuildBiobjectiveScores.
        } // Finish the current indexed update before advancing generation.

        return new MultimodalOptimizationResult( // Package this path's result using MultimodalOptimizationResult.
            MultimodalToolkit.ExtractDistinctOptima( // Use the value computed by ExtractDistinctOptima as an input to MultimodalOptimizationResult.
                population, // Pass the parent population to ExtractDistinctOptima.
                problem.Sense, // Carry the problem's minimize or maximize direction into this operation.
                parameters.NicheRadius, // Use the configured niche radius for this operation.
                parameters.MaximumOptima), // Use the configured maximum optima for this operation.
            evaluations, // Pass the objective-evaluation count to MultimodalOptimizationResult.
            parameters.MaximumGenerations, // Pass the configured generation limit to MultimodalOptimizationResult.
            seed); // Pass the seed controlling the stochastic sequence to MultimodalOptimizationResult.
    } // End the run after its result or stopping path has been resolved.

    private static List<MultimodalCandidate> BuildBiobjectiveScores( // Expose the result of build biobjective scores through the List<MultimodalCandidate> contract.
        IReadOnlyList<MultimodalCandidate> candidates, // Receive the candidates through the IReadOnlyList<MultimodalCandidate> contract.
        int populationSize, // Use the number of active candidates rather than the allocated population capacity.
        IContinuousMultimodalOptimizationProblem problem, // Use the problem definition supplied by the caller.
        double gradientStep, // Receive the gradient step through the double contract.
        ref int evaluations) // Allow this operation to update the objective-evaluation count in the caller.
    { // Prepare the local state needed to produce the result of BuildBiobjectiveScores.
        double[] gradientNorm = // Keep the gradient norm local to the operation that uses it below.
            new double[candidates.Count]; // Reserve the ordered storage for gradient norm before its entries are used.

        for (int i = 0; i < candidates.Count; i++) // Process the indexed range using i to select the current entry.
            gradientNorm[i] = // Store this step's value in the selected entry of gradientNorm.
                GradientNorm( // Use the result of GradientNorm to refresh the selected buffer entry.
                    candidates[i].Position, // Read the position value for GradientNorm.
                    problem, // Pass the problem definition to GradientNorm.
                    gradientStep, // Supply gradientStep as input 3 to GradientNorm.
                    ref evaluations); // Pass the objective-evaluation count to GradientNorm.

        List<int> remaining = // Keep the remaining local to the operation that uses it below.
            Enumerable.Range(0, candidates.Count) // Use the result of ToList as the remaining for subsequent work.
                .ToList(); // Materialize the sequence for stable indexed access or local changes.

        List<MultimodalCandidate> selected = // Keep the selected local to the operation that uses it below.
            new(populationSize); // Construct the value used for selected before invoking its consumers.

        while (remaining.Count > 0 && // Recheck the continuation condition before performing another pass.
               selected.Count < populationSize) // Finish the continuation test before attempting the next pass.
        { // Perform one pass while the loop condition still permits progress.
            List<int> front = new(); // Keep the front local to the operation that uses it below.

            foreach (int i in remaining) // Process each i from the supplied sequence.
            { // Handle the current i from the input sequence.
                bool dominated = false; // Keep the dominated local to the operation that uses it below.

                foreach (int j in remaining) // Process each j from the supplied sequence.
                { // Handle the current j from the input sequence.
                    if (i == j) // Apply the case that requires these values to match.
                        continue; // Leave this entry out of the remaining work for the current pass.

                    double leftObjective = // Keep the left objective local to the operation that uses it below.
                        MultimodalToolkit.Key( // Compute left objective from the inputs supplied in the following call.
                            candidates[j].Objective, // Read the objective value for Key.
                            problem.Sense); // Carry the problem's minimize or maximize direction into this operation.

                    double rightObjective = // Keep the right objective local to the operation that uses it below.
                        MultimodalToolkit.Key( // Compute right objective from the inputs supplied in the following call.
                            candidates[i].Objective, // Read the objective value for Key.
                            problem.Sense); // Carry the problem's minimize or maximize direction into this operation.

                    bool noWorseObjective = // Keep the no worse objective local to the operation that uses it below.
                        leftObjective <= rightObjective; // Provide the initial value for the no worse objective.

                    bool noWorseGradient = // Keep the no worse gradient local to the operation that uses it below.
                        gradientNorm[j] <= // Use this value on the left side of the range comparison.
                        gradientNorm[i]; // Use this value on the right side of the range comparison.

                    bool strictlyBetter = // Keep the strictly better local to the operation that uses it below.
                        leftObjective < rightObjective || // Provide the initial value for the strictly better.
                        gradientNorm[j] < // Use this value on the left side of the range comparison.
                        gradientNorm[i]; // Use this value on the right side of the range comparison.

                    if (noWorseObjective && // Require all the stated predicates before taking this branch.
                        noWorseGradient && // Require this additional condition before taking the guarded path.
                        strictlyBetter) // Require this additional condition before taking the guarded path.
                    { // Keep the work that depends on this condition within the guarded path.
                        dominated = true; // Set the dominated for later work on this path.
                        break; // End the current traversal once this branch establishes its outcome.
                    } // Rejoin the enclosing operation after handling this condition.
                } // Finish the current j before advancing the sequence.

                if (!dominated) // Handle the case rejected by the predicate.
                    front.Add(i); // Retain the supplied entry in the destination collection.
            } // Finish the current i before advancing the sequence.

            foreach (int i in // Process each i from the supplied sequence.
                front // Use the current nondominated front in the selection that follows.
                    .OrderBy(index => // Apply the stated ordering key to the sequence.
                        gradientNorm[index]) // Finish passing the inputs required by this operation.
                    .ThenBy(index => // Apply the stated ordering key to the sequence.
                        MultimodalToolkit.Key( // Supply the final input to Key before using its outcome.
                            candidates[index].Objective, // Read the objective value for Key.
                            problem.Sense))) // Carry the problem's minimize or maximize direction into this operation.
            { // Handle the current i from the input sequence.
                if (selected.Count >= populationSize) // Enter this case when the value reaches the upper side of the comparison boundary.
                    break; // End the current traversal once this branch establishes its outcome.

                selected.Add(candidates[i]); // Retain the supplied entry in the destination collection.
            } // Finish the current i before advancing the sequence.

            foreach (int i in front) // Process each i from the supplied sequence.
                remaining.Remove(i); // Exclude the selected entry from the collection before later consumers inspect it.
        } // Return to the condition before attempting another pass.

        return selected; // Pass the resulting selected back to the caller.
    } // End BuildBiobjectiveScores after resolving its result or failure path.

    private static double GradientNorm( // Expose the result of gradient norm through the double contract.
        ReadOnlySpan<double> position, // Receive the position through the ReadOnlySpan<double> contract.
        IContinuousMultimodalOptimizationProblem problem, // Use the problem definition supplied by the caller.
        double relativeStep, // Receive the relative step through the double contract.
        ref int evaluations) // Allow this operation to update the objective-evaluation count in the caller.
    { // Prepare the local state needed to produce the result of GradientNorm.
        ReadOnlySpan<double> lower = // Read the lower endpoints through a non-owning view of the configured bounds.
            problem.SearchSpace.LowerBounds; // Read the current lower bounds into the local lower.

        ReadOnlySpan<double> upper = // Read the upper endpoints through a non-owning view of the configured bounds.
            problem.SearchSpace.UpperBounds; // Read the current upper bounds into the local upper.

        double squaredNorm = 0.0; // Keep the squared norm local to the operation that uses it below.

        for (int d = 0; d < position.Length; d++) // Visit each element of position in index order.
        { // Process the current item selected by the d index.
            double width = // Keep the width local to the operation that uses it below.
                upper[d] - lower[d]; // Provide the initial value for the width.

            double step = // Compute the size of the proposed update once for the operations that follow.
                Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                    relativeStep * width, // Use this as the first value in the max comparison.
                    1e-12); // Compare against this second value before choosing the max.

            double[] plus = position.ToArray(); // Keep the plus local to the operation that uses it below.
            double[] minus = position.ToArray(); // Keep the minus local to the operation that uses it below.

            plus[d] = // Store this step's value in the selected entry of plus.
                Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                    upper[d], // Use this as the first value in the min comparison.
                    position[d] + step); // Compare against this second value before choosing the min.

            minus[d] = // Store this step's value in the selected entry of minus.
                Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                    lower[d], // Use this as the first value in the max comparison.
                    position[d] - step); // Compare against this second value before choosing the max.

            double denominator = // Keep the denominator local to the operation that uses it below.
                plus[d] - minus[d]; // Provide the initial value for the denominator.

            if (denominator <= 0.0) // Enter this case when the value reaches the lower side of the comparison boundary.
                continue; // Leave this entry out of the remaining work for the current pass.

            double fPlus = // Keep the f plus local to the operation that uses it below.
                problem.Evaluate(plus); // Use the result of Evaluate as the f plus for subsequent work.

            double fMinus = // Keep the f minus local to the operation that uses it below.
                problem.Evaluate(minus); // Use the result of Evaluate as the f minus for subsequent work.

            evaluations += 2; // Accumulate this contribution in the objective-evaluation count.

            double derivative = // Keep the derivative local to the operation that uses it below.
                (fPlus - fMinus) / // Use this value as the numerator.
                denominator; // Use this denominator to scale the numerator.

            squaredNorm += // Accumulate this contribution in the squared norm.
                derivative * derivative; // Compute the next squared norm from the following expression.
        } // Finish the current indexed update before advancing d.

        return Math.Sqrt(squaredNorm); // Return the result produced by Sqrt directly to the caller.
    } // End GradientNorm after resolving its result or failure path.

} // End the scope of the members that make up BiobjectiveMultimodalEaOptimizer.
