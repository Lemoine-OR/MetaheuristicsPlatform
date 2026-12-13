using MetaheuristicsPlatform.Algorithms.GeneticAlgorithm; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class GeneticAlgorithmTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for GeneticAlgorithmTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void DescriptorUsesStableIdAndEvolutionaryClassification() // Verify the scenario for descriptor uses stable id and evolutionary classification.
    { // Set up the input and exercise the contract under test.
        GenerationalGeneticAlgorithmOptimizer<int> optimizer = // Keep the optimizer local to the operation that uses it below.
            CreateIntOptimizer(); // Use the result of CreateIntOptimizer as the optimizer for subsequent work.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            MetaheuristicAlgorithmIds.GeneticAlgorithm, // Supply the expected value from the fixture's contract.
            optimizer.Descriptor.Id); // Read the stable identifier advertised by the implementation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            MetaheuristicSolutionModel.Population, // Supply the expected value from the fixture's contract.
            optimizer.Descriptor.SolutionModel); // Read the observed result to compare against the expectation.

        Assert.True( // Require the predicate below to hold for the resulting state.
            optimizer.Descriptor.Families.HasFlag( // Use the value computed by HasFlag as an input to True.
                MetaheuristicFamily.Evolutionary)); // Use MetaheuristicFamily's evolutionary as an input to HasFlag.

        Assert.True( // Require the predicate below to hold for the resulting state.
            optimizer.Descriptor.Mechanisms.HasFlag( // Use the value computed by HasFlag as an input to True.
                MetaheuristicMechanism.EvolutionaryOperators)); // Use MetaheuristicMechanism's evolutionary operators as an input to HasFlag.

        Assert.True(optimizer.Descriptor.IsStochastic); // Require the predicate for this scenario to hold.
        Assert.Equal(3, optimizer.Descriptor.References.Count); // Compare the observed result with the fixture's expectation.
        Assert.Contains( // Require the collection or text to contain the expected evidence.
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference => // Match scientific reference evidence using the predicate that follows.
                reference.Doi == // Compare the recorded DOI against the publication identifier expected by this test.
                "10.1007/978-3-662-05094-1_3"); // Compare the preceding value against this reference.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DefaultParametersAreValid() // Verify the scenario for default parameters are valid.
    { // Set up the input and exercise the contract under test.
        new GeneticAlgorithmParameters().Validate(); // Check the preconditions enforced by Validate before continuing.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ParametersRejectInvalidValues() // Verify the scenario for parameters reject invalid values.
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GeneticAlgorithmParameters // Check the preconditions enforced by Validate before continuing.
            { // Supply the configuration values before the constructed object is used.
                PopulationSize = 1 // Fix the initial population size for this scenario.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GeneticAlgorithmParameters // Check the preconditions enforced by Validate before continuing.
            { // Supply the configuration values before the constructed object is used.
                MaximumGenerations = 0 // Bound the number of generations used by this verification workload.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GeneticAlgorithmParameters // Check the preconditions enforced by Validate before continuing.
            { // Supply the configuration values before the constructed object is used.
                CrossoverProbability = double.NaN // Set the constructed object's crossover probability before using it.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GeneticAlgorithmParameters // Check the preconditions enforced by Validate before continuing.
            { // Supply the configuration values before the constructed object is used.
                MutationProbability = 1.01 // Set the constructed object's mutation probability before using it.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GeneticAlgorithmParameters // Check the preconditions enforced by Validate before continuing.
            { // Supply the configuration values before the constructed object is used.
                PopulationSize = 4, // Fix the initial population size for this scenario.
                EliteCount = 4 // Set the constructed object's elite count before using it.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void TournamentSelectionHonorsMinimization() // Verify the scenario for tournament selection honors minimization.
    { // Set up the input and exercise the contract under test.
        var selector = // Keep the selector local to the operation that uses it below.
            new TournamentGeneticParentSelectionMethod<int>( // Construct the value used for selector before invoking its consumers.
                tournamentSize: 2); // Set the tournament size input explicitly for TournamentGeneticParentSelectionMethod<int>.

        var population = // Allocate storage for the parent population before filling its entries.
            new[] // Construct the value that holds the parent population.
            { // List the values in the order expected by the receiving operation.
                new GeneticPopulationMember<int>(0, 10.0), // Set entry 0 in the ordered data supplied by this initializer.
                new GeneticPopulationMember<int>(1, 5.0) // Set entry 1 in the ordered data supplied by this initializer.
            }; // Complete the ordered fixture data before the next operation.

        int selected = // Keep the selected local to the operation that uses it below.
            selector.SelectParent( // Compute selected from the inputs supplied in the following call.
                population, // Use the parent population when determining the next selection.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                new SequenceRandomSource(0, 1)); // Construct the value consumed as input 3 to SelectParent.

        Assert.Equal(1, selected); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void TournamentSelectionHonorsMaximization() // Verify the scenario for tournament selection honors maximization.
    { // Set up the input and exercise the contract under test.
        var selector = // Keep the selector local to the operation that uses it below.
            new TournamentGeneticParentSelectionMethod<int>( // Construct the value used for selector before invoking its consumers.
                tournamentSize: 2); // Set the tournament size input explicitly for TournamentGeneticParentSelectionMethod<int>.

        var population = // Allocate storage for the parent population before filling its entries.
            new[] // Construct the value that holds the parent population.
            { // List the values in the order expected by the receiving operation.
                new GeneticPopulationMember<int>(0, 10.0), // Set entry 0 in the ordered data supplied by this initializer.
                new GeneticPopulationMember<int>(1, 5.0) // Set entry 1 in the ordered data supplied by this initializer.
            }; // Complete the ordered fixture data before the next operation.

        int selected = // Keep the selected local to the operation that uses it below.
            selector.SelectParent( // Compute selected from the inputs supplied in the following call.
                population, // Use the parent population when determining the next selection.
                OptimizationSense.Maximize, // Treat higher objective values as preferable.
                new SequenceRandomSource(0, 1)); // Construct the value consumed as input 3 to SelectParent.

        Assert.Equal(0, selected); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void InitializationStopsAtEvaluationBudgetAndReturnsBest() // Verify the scenario for initialization stops at evaluation budget and returns best.
    { // Set up the input and exercise the contract under test.
        var initializer = // Keep the initializer local to the operation that uses it below.
            new CountingInitializer( // Construct the value used for initializer before invoking its consumers.
                5, 3, 8, 1, 7); // Supply this fixed value at argument 1 of CountingInitializer.

        GenerationalGeneticAlgorithmOptimizer<int> optimizer = // Keep the optimizer local to the operation that uses it below.
            CreateIntOptimizer(initializer); // Use the result of CreateIntOptimizer as the optimizer for subsequent work.

        OptimizationResult<int> result = // Retain the integer optimization result for the assertions that follow.
            optimizer.Optimize( // Exercise the configured search through its usual entry point.
                new LinearProblem(OptimizationSense.Minimize), // Construct the value consumed as input 1 to Optimize.
                new GeneticAlgorithmParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    PopulationSize = 5, // Fix the initial population size for this scenario.
                    MaximumGenerations = 10 // Bound the number of generations used by this verification workload.
                }, // Keep the completed fixture settings together as one input.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxEvaluationsStoppingCriterion(3), // Construct the value consumed as input 4 to Optimize.
                cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(3L, result.Statistics.Evaluations); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0L, result.Statistics.Iterations); // Compare the observed result with the fixture's expectation.
        Assert.Equal(3.0, result.BestFitness); // Compare the observed result with the fixture's expectation.
        Assert.Equal(3, result.BestSolution); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void OneGenerationWithoutElitismEvaluatesFullOffspringPopulation() // Verify the scenario for one generation without elitism evaluates full offspring population.
    { // Set up the input and exercise the contract under test.
        GenerationalGeneticAlgorithmOptimizer<int> optimizer = // Keep the optimizer local to the operation that uses it below.
            CreateIntOptimizer( // Compute optimizer from the inputs supplied in the following call.
                new CountingInitializer(0, 1, 2, 3)); // Construct the value consumed as input 1 to CreateIntOptimizer.

        OptimizationResult<int> result = // Retain the integer optimization result for the assertions that follow.
            RunOneGeneration( // Compute result from the inputs supplied in the following call.
                optimizer, // Supply optimizer as input 1 to RunOneGeneration.
                populationSize: 4, // Set the population size input explicitly for RunOneGeneration.
                eliteCount: 0); // Set the elite count input explicitly for RunOneGeneration.

        Assert.Equal(8L, result.Statistics.Evaluations); // Compare the observed result with the fixture's expectation.
        Assert.Equal(1L, result.Statistics.Iterations); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ElitismCopiesMembersWithoutReevaluation() // Verify the scenario for elitism copies members without reevaluation.
    { // Set up the input and exercise the contract under test.
        GenerationalGeneticAlgorithmOptimizer<int> optimizer = // Keep the optimizer local to the operation that uses it below.
            CreateIntOptimizer( // Compute optimizer from the inputs supplied in the following call.
                new CountingInitializer(0, 1, 2, 3)); // Construct the value consumed as input 1 to CreateIntOptimizer.

        OptimizationResult<int> result = // Retain the integer optimization result for the assertions that follow.
            RunOneGeneration( // Compute result from the inputs supplied in the following call.
                optimizer, // Supply optimizer as input 1 to RunOneGeneration.
                populationSize: 4, // Set the population size input explicitly for RunOneGeneration.
                eliteCount: 1); // Set the elite count input explicitly for RunOneGeneration.

        Assert.Equal(7L, result.Statistics.Evaluations); // Compare the observed result with the fixture's expectation.
        Assert.Equal(1L, result.Statistics.Iterations); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void OddPopulationSizeIsFilledExactly() // Verify the scenario for odd population size is filled exactly.
    { // Set up the input and exercise the contract under test.
        GenerationalGeneticAlgorithmOptimizer<int> optimizer = // Keep the optimizer local to the operation that uses it below.
            CreateIntOptimizer( // Compute optimizer from the inputs supplied in the following call.
                new CountingInitializer(0, 1, 2, 3, 4)); // Construct the value consumed as input 1 to CreateIntOptimizer.

        OptimizationResult<int> result = // Retain the integer optimization result for the assertions that follow.
            RunOneGeneration( // Compute result from the inputs supplied in the following call.
                optimizer, // Supply optimizer as input 1 to RunOneGeneration.
                populationSize: 5, // Set the population size input explicitly for RunOneGeneration.
                eliteCount: 0); // Set the elite count input explicitly for RunOneGeneration.

        Assert.Equal(10L, result.Statistics.Evaluations); // Compare the observed result with the fixture's expectation.
        Assert.Equal(1L, result.Statistics.Iterations); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ZeroCrossoverProbabilitySkipsCrossover() // Verify the scenario for zero crossover probability skips crossover.
    { // Set up the input and exercise the contract under test.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new GenerationalGeneticAlgorithmOptimizer<int>( // Construct the value used for optimizer before invoking its consumers.
                new CountingInitializer(0, 1, 2, 3), // Construct the value consumed as input 1 to GenerationalGeneticAlgorithmOptimizer<int>.
                new FixedParentSelection(), // Construct the value consumed as input 2 to GenerationalGeneticAlgorithmOptimizer<int>.
                new ThrowingCrossover(), // Construct the value consumed as input 3 to GenerationalGeneticAlgorithmOptimizer<int>.
                new NoOpMutation()); // Construct the value consumed as input 4 to GenerationalGeneticAlgorithmOptimizer<int>.

        OptimizationResult<int> result = // Retain the integer optimization result for the assertions that follow.
            optimizer.Optimize( // Exercise the configured search through its usual entry point.
                new LinearProblem(OptimizationSense.Minimize), // Construct the value consumed as input 1 to Optimize.
                new GeneticAlgorithmParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    PopulationSize = 4, // Fix the initial population size for this scenario.
                    MaximumGenerations = 1, // Bound the number of generations used by this verification workload.
                    CrossoverProbability = 0.0, // Set the constructed object's crossover probability before using it.
                    MutationProbability = 0.0 // Set the constructed object's mutation probability before using it.
                }, // Keep the completed fixture settings together as one input.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxIterationsStoppingCriterion(1), // Construct the value consumed as input 4 to Optimize.
                cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(8L, result.Statistics.Evaluations); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ZeroMutationProbabilitySkipsMutation() // Verify the scenario for zero mutation probability skips mutation.
    { // Set up the input and exercise the contract under test.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new GenerationalGeneticAlgorithmOptimizer<int>( // Construct the value used for optimizer before invoking its consumers.
                new CountingInitializer(0, 1, 2, 3), // Construct the value consumed as input 1 to GenerationalGeneticAlgorithmOptimizer<int>.
                new FixedParentSelection(), // Construct the value consumed as input 2 to GenerationalGeneticAlgorithmOptimizer<int>.
                new CountingCrossover(), // Construct the value consumed as input 3 to GenerationalGeneticAlgorithmOptimizer<int>.
                new ThrowingMutation()); // Construct the value consumed as input 4 to GenerationalGeneticAlgorithmOptimizer<int>.

        OptimizationResult<int> result = // Retain the integer optimization result for the assertions that follow.
            optimizer.Optimize( // Exercise the configured search through its usual entry point.
                new LinearProblem(OptimizationSense.Minimize), // Construct the value consumed as input 1 to Optimize.
                new GeneticAlgorithmParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    PopulationSize = 4, // Fix the initial population size for this scenario.
                    MaximumGenerations = 1, // Bound the number of generations used by this verification workload.
                    CrossoverProbability = 1.0, // Set the constructed object's crossover probability before using it.
                    MutationProbability = 0.0 // Set the constructed object's mutation probability before using it.
                }, // Keep the completed fixture settings together as one input.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxIterationsStoppingCriterion(1), // Construct the value consumed as input 4 to Optimize.
                cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(8L, result.Statistics.Evaluations); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void UnitProbabilitiesInvokeExpectedVariationCounts() // Verify the scenario for unit probabilities invoke expected variation counts.
    { // Set up the input and exercise the contract under test.
        var crossover = // Keep the crossover local to the operation that uses it below.
            new CountingCrossover(); // Construct the value used for crossover before invoking its consumers.

        var mutation = // Keep the mutation local to the operation that uses it below.
            new CountingMutation( // Construct the value used for mutation before invoking its consumers.
                static value => value - 1); // Provide the callback that supplies this argument's behavior when invoked.

        var selection = // Keep the selection local to the operation that uses it below.
            new FixedParentSelection(); // Construct the value used for selection before invoking its consumers.

        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new GenerationalGeneticAlgorithmOptimizer<int>( // Construct the value used for optimizer before invoking its consumers.
                new CountingInitializer(0, 1, 2, 3), // Construct the value consumed as input 1 to GenerationalGeneticAlgorithmOptimizer<int>.
                selection, // Supply selection as input 2 to GenerationalGeneticAlgorithmOptimizer<int>.
                crossover, // Supply crossover as input 3 to GenerationalGeneticAlgorithmOptimizer<int>.
                mutation); // Supply mutation as input 4 to GenerationalGeneticAlgorithmOptimizer<int>.

        OptimizationResult<int> result = // Retain the integer optimization result for the assertions that follow.
            optimizer.Optimize( // Exercise the configured search through its usual entry point.
                new LinearProblem(OptimizationSense.Minimize), // Construct the value consumed as input 1 to Optimize.
                new GeneticAlgorithmParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    PopulationSize = 4, // Fix the initial population size for this scenario.
                    MaximumGenerations = 1, // Bound the number of generations used by this verification workload.
                    CrossoverProbability = 1.0, // Set the constructed object's crossover probability before using it.
                    MutationProbability = 1.0 // Set the constructed object's mutation probability before using it.
                }, // Keep the completed fixture settings together as one input.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxIterationsStoppingCriterion(1), // Construct the value consumed as input 4 to Optimize.
                cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(4, selection.Calls); // Compare the observed result with the fixture's expectation.
        Assert.Equal(2, crossover.Calls); // Compare the observed result with the fixture's expectation.
        Assert.Equal(4, mutation.Calls); // Compare the observed result with the fixture's expectation.
        Assert.Equal(8L, result.Statistics.Evaluations); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SameSeedProducesSameResult() // Exercise reproducibility when both runs use the same seed.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<int> first = // Keep the first local to the operation that uses it below.
            RunSeeded(seed: 123456789UL); // Use the result of RunSeeded as the first for subsequent work.

        OptimizationResult<int> second = // Keep the second local to the operation that uses it below.
            RunSeeded(seed: 123456789UL); // Use the result of RunSeeded as the second for subsequent work.

        Assert.Equal(first.BestFitness, second.BestFitness); // Check that both runs reach the same best objective value.
        Assert.Equal(first.BestSolution, second.BestSolution); // Check that both runs retain the same best solution.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            first.Statistics.Evaluations, // Supply the expected value from the fixture's contract.
            second.Statistics.Evaluations); // Read the observed result to compare against the expectation.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            first.Statistics.Iterations, // Supply the expected value from the fixture's contract.
            second.Statistics.Iterations); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void PopulationOwnsInitializerSnapshots() // Verify the scenario for population owns initializer snapshots.
    { // Set up the input and exercise the contract under test.
        var initializer = // Keep the initializer local to the operation that uses it below.
            new ReusingArrayInitializer(); // Construct the value used for initializer before invoking its consumers.

        var selection = // Keep the selection local to the operation that uses it below.
            new FixedArrayParentSelection(); // Construct the value used for selection before invoking its consumers.

        var crossover = // Keep the crossover local to the operation that uses it below.
            new RecordingArrayCrossover(); // Construct the value used for crossover before invoking its consumers.

        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new GenerationalGeneticAlgorithmOptimizer<int[]>( // Construct the value used for optimizer before invoking its consumers.
                initializer, // Supply initializer as input 1 to GenerationalGeneticAlgorithmOptimizer<int[]>.
                selection, // Supply selection as input 2 to GenerationalGeneticAlgorithmOptimizer<int[]>.
                crossover, // Supply crossover as input 3 to GenerationalGeneticAlgorithmOptimizer<int[]>.
                new NoOpArrayMutation()); // Construct the value consumed as input 4 to GenerationalGeneticAlgorithmOptimizer<int[]>.

        _ = optimizer.Optimize( // Replace the  with the value returned by Optimize.
            new ArrayLinearProblem(), // Construct the value consumed as input 1 to Optimize.
            new GeneticAlgorithmParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                PopulationSize = 4, // Fix the initial population size for this scenario.
                MaximumGenerations = 1, // Bound the number of generations used by this verification workload.
                CrossoverProbability = 1.0, // Set the constructed object's crossover probability before using it.
                MutationProbability = 0.0 // Set the constructed object's mutation probability before using it.
            }, // Keep the completed fixture settings together as one input.
            new ArraySolutionCloner<int>(), // Construct the value consumed as input 3 to Optimize.
            new MaxIterationsStoppingCriterion(1), // Construct the value consumed as input 4 to Optimize.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        int[] observedParents = // Keep the observed parents local to the operation that uses it below.
            Assert.IsType<int[]>( // Verify that the returned instance has the expected concrete implementation type.
                crossover.FirstObservedParents); // Use crossover's first observed parents as an input to IsType.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            new[] { 1, 2 }, // Supply the expected value from the fixture's contract.
            observedParents); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void StableIdSupportsTypedFactoryRegistration() // Verify the scenario for stable id supports typed factory registration.
    { // Set up the input and exercise the contract under test.
        GenerationalGeneticAlgorithmOptimizer<int> optimizer = // Keep the optimizer local to the operation that uses it below.
            CreateIntOptimizer(); // Use the result of CreateIntOptimizer as the optimizer for subsequent work.

        MetaheuristicFactory.Register( // Perform the register operation before continuing with this path.
            MetaheuristicAlgorithmIds.GeneticAlgorithm, // Use MetaheuristicAlgorithmIds's genetic algorithm as an input to Register.
            () => optimizer, // Provide the callback that supplies this argument's behavior when invoked.
            replace: true); // Set the replace input explicitly for Register.

        GenerationalGeneticAlgorithmOptimizer<int> created = // Keep the created local to the operation that uses it below.
            MetaheuristicFactory.Create< // Resolve the registered optimizer through the production catalog to verify its wiring.
                GenerationalGeneticAlgorithmOptimizer<int>>( // Bind Create's generic slot 1 to GenerationalGeneticAlgorithmOptimizer<int>.
                MetaheuristicAlgorithmIds.GeneticAlgorithm); // Use MetaheuristicAlgorithmIds's genetic algorithm as an input to Create.

        Assert.Same(optimizer, created); // Verify that the operation preserves reference identity.
    } // End the scenario after all assertions have been evaluated.

    private static OptimizationResult<int> RunOneGeneration( // Expose the result of run one generation through the OptimizationResult<int> contract.
        GenerationalGeneticAlgorithmOptimizer<int> optimizer, // Receive the optimizer through the GenerationalGeneticAlgorithmOptimizer<int> contract.
        int populationSize, // Use the number of active candidates rather than the allocated population capacity.
        int eliteCount) => // Use the caller's elite count to scope this operation.
        optimizer.Optimize( // Exercise the configured search through its usual entry point.
            new LinearProblem(OptimizationSense.Minimize), // Construct the value consumed as input 1 to Optimize.
            new GeneticAlgorithmParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                PopulationSize = populationSize, // Fix the initial population size for this scenario.
                MaximumGenerations = 1, // Bound the number of generations used by this verification workload.
                CrossoverProbability = 1.0, // Set the constructed object's crossover probability before using it.
                MutationProbability = 0.0, // Set the constructed object's mutation probability before using it.
                EliteCount = eliteCount // Set the constructed object's elite count before using it.
            }, // Keep the completed fixture settings together as one input.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxIterationsStoppingCriterion(1), // Construct the value consumed as input 4 to Optimize.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

    private static OptimizationResult<int> RunSeeded( // Expose the result of run seeded through the OptimizationResult<int> contract.
        ulong seed) // Use the seed controlling the stochastic sequence supplied by the caller.
    { // Prepare the local state needed to produce the result of RunSeeded.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new GenerationalGeneticAlgorithmOptimizer<int>( // Construct the value used for optimizer before invoking its consumers.
                new RandomInitializer(), // Construct the value consumed as input 1 to GenerationalGeneticAlgorithmOptimizer<int>.
                new TournamentGeneticParentSelectionMethod<int>(3), // Construct the value consumed as input 2 to GenerationalGeneticAlgorithmOptimizer<int>.
                new AveragingCrossover(), // Construct the value consumed as input 3 to GenerationalGeneticAlgorithmOptimizer<int>.
                new RandomStepMutation()); // Construct the value consumed as input 4 to GenerationalGeneticAlgorithmOptimizer<int>.

        return optimizer.Optimize( // Return the result of the operation configured by the following arguments.
            new LinearProblem(OptimizationSense.Minimize), // Construct the value consumed as input 1 to Optimize.
            new GeneticAlgorithmParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                PopulationSize = 6, // Fix the initial population size for this scenario.
                MaximumGenerations = 3, // Bound the number of generations used by this verification workload.
                CrossoverProbability = 0.8, // Set the constructed object's crossover probability before using it.
                MutationProbability = 0.7, // Set the constructed object's mutation probability before using it.
                EliteCount = 1 // Set the constructed object's elite count before using it.
            }, // Keep the completed fixture settings together as one input.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxIterationsStoppingCriterion(3), // Construct the value consumed as input 4 to Optimize.
            new OptimizationOptions // Configure run-wide controls without changing the optimization method's parameters.
            { // Supply the configuration values before the constructed object is used.
                Seed = seed // Fix the random stream for repeatable execution of this fixture.
            }, // Keep the completed fixture settings together as one input.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.
    } // End RunSeeded after resolving its result or failure path.

    private static GenerationalGeneticAlgorithmOptimizer<int> CreateIntOptimizer( // Construct the int optimizer consumed by the caller.
        IGeneticPopulationInitializer<int>? initializer = null) => // Receive the initializer through the IGeneticPopulationInitializer<int>? contract.
        new( // Assemble the target-typed result using the ordered inputs below.
            initializer ?? // Use the fallback when the preferred value is absent.
            new CountingInitializer(0, 1, 2, 3), // Supply the fallback when the preferred value is unavailable.
            new FixedParentSelection(), // Construct the value consumed as input 2 to the enclosing constructor.
            new CountingCrossover(), // Construct the value consumed as input 3 to the enclosing constructor.
            new NoOpMutation()); // Construct the value consumed as input 4 to the enclosing constructor.

    private sealed class LinearProblem : // Keep the fixture inputs and operations supplied by LinearProblem together.
        IOptimizationProblem<int> // Provide the IOptimizationProblem<int> contract through this implementation.
    { // Keep scenario setup and checks for LinearProblem together.
        public LinearProblem( // Initialize a LinearProblem with the state supplied by its caller.
            OptimizationSense sense) => // Interpret objective comparisons using the caller's direction.
            Sense = sense; // Set the sense for later work on this path.

        public OptimizationSense Sense { get; } // Expose the sense through this member.

        public double Evaluate( // Compute the objective or decision for the state supplied by the caller.
            int solution) => // Use the solution representation supplied by the caller.
            solution; // Use the supplied integer value directly as the fixture objective.
    } // End the fixture scope for LinearProblem.

    private sealed class CountingInitializer : // Keep the fixture inputs and operations supplied by CountingInitializer together.
        IGeneticPopulationInitializer<int> // Provide the IGeneticPopulationInitializer<int> contract through this implementation.
    { // Keep scenario setup and checks for CountingInitializer together.
        private readonly int[] _values; // Retain the fixture's values for use across its operations.
        private int _index; // Retain the fixture's index for use across its operations.

        public CountingInitializer( // Initialize a CountingInitializer with the state supplied by its caller.
            params int[] values) // Use the coordinate values supplied by the caller.
        { // Establish the initial state of CountingInitializer.
            _values = values; // Update the coordinate values for the current search step.
        } // Complete CountingInitializer construction after its initialization steps.

        public int Create( // Construct the  consumed by the caller.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Assemble the fixture supplied by Create.
            int value = // Keep the value local to the operation that uses it below.
                _values[_index % _values.Length]; // Provide the initial value for the value.

            _index++; // Advance the index after processing the current value.

            return value; // Pass the resulting value back to the caller.
        } // Keep fixture construction outside the assertions so the test can focus on the outcome.
    } // End the fixture scope for CountingInitializer.

    private sealed class RandomInitializer : // Keep the fixture inputs and operations supplied by RandomInitializer together.
        IGeneticPopulationInitializer<int> // Provide the IGeneticPopulationInitializer<int> contract through this implementation.
    { // Keep scenario setup and checks for RandomInitializer together.
        public int Create( // Construct the  consumed by the caller.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) => // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            random.NextInt32(-100, 101); // Draw an integer from the current random source.
    } // End the fixture scope for RandomInitializer.

    private sealed class FixedParentSelection : // Keep the fixture inputs and operations supplied by FixedParentSelection together.
        IGeneticParentSelectionMethod<int> // Provide the IGeneticParentSelectionMethod<int> contract through this implementation.
    { // Keep scenario setup and checks for FixedParentSelection together.
        private int _next; // Retain the fixture's next for use across its operations.

        public int Calls { get; private set; } // Expose the calls through this member.

        public int SelectParent( // Expose the result of select parent through the int contract.
            IReadOnlyList<GeneticPopulationMember<int>> population, // Use the parent population supplied by the caller.
            OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Keep the selection criteria and candidate bookkeeping local to this decision.
            int selected = // Keep the selected local to the operation that uses it below.
                _next % Math.Min(2, population.Count); // Provide the initial value for the selected.

            _next++; // Advance the next after processing the current value.
            Calls++; // Advance the calls after processing the current value.

            return selected; // Pass the resulting selected back to the caller.
        } // Return the selected item or outcome before the caller applies the next update.
    } // End the fixture scope for FixedParentSelection.

    private sealed class CountingCrossover : // Keep the fixture inputs and operations supplied by CountingCrossover together.
        IGeneticCrossoverMethod<int> // Provide the IGeneticCrossoverMethod<int> contract through this implementation.
    { // Keep scenario setup and checks for CountingCrossover together.
        public int Calls { get; private set; } // Expose the calls through this member.

        public GeneticOffspringPair<int> Crossover( // Expose the result of crossover through the GeneticOffspringPair<int> contract.
            int firstParent, // Receive the first parent through the int contract.
            int secondParent, // Receive the second parent through the int contract.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Prepare the local state needed to produce the result of Crossover.
            Calls++; // Advance the calls after processing the current value.

            return new GeneticOffspringPair<int>( // Package this path's result using GeneticOffspringPair<int>.
                firstParent, // Supply firstParent as input 1 to GeneticOffspringPair<int>.
                secondParent); // Supply secondParent as input 2 to GeneticOffspringPair<int>.
        } // End Crossover after resolving its result or failure path.
    } // End the fixture scope for CountingCrossover.

    private sealed class AveragingCrossover : // Keep the fixture inputs and operations supplied by AveragingCrossover together.
        IGeneticCrossoverMethod<int> // Provide the IGeneticCrossoverMethod<int> contract through this implementation.
    { // Keep scenario setup and checks for AveragingCrossover together.
        public GeneticOffspringPair<int> Crossover( // Expose the result of crossover through the GeneticOffspringPair<int> contract.
            int firstParent, // Receive the first parent through the int contract.
            int secondParent, // Receive the second parent through the int contract.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Prepare the local state needed to produce the result of Crossover.
            int midpoint = // Keep the midpoint local to the operation that uses it below.
                (firstParent + secondParent) / 2; // Provide the initial value for the midpoint.

            return new GeneticOffspringPair<int>( // Package this path's result using GeneticOffspringPair<int>.
                midpoint, // Supply midpoint as input 1 to GeneticOffspringPair<int>.
                firstParent + secondParent - midpoint); // Pass the difference of these values to GeneticOffspringPair<int>.
        } // End Crossover after resolving its result or failure path.
    } // End the fixture scope for AveragingCrossover.

    private sealed class ThrowingCrossover : // Keep the fixture inputs and operations supplied by ThrowingCrossover together.
        IGeneticCrossoverMethod<int> // Provide the IGeneticCrossoverMethod<int> contract through this implementation.
    { // Keep scenario setup and checks for ThrowingCrossover together.
        public GeneticOffspringPair<int> Crossover( // Expose the result of crossover through the GeneticOffspringPair<int> contract.
            int firstParent, // Receive the first parent through the int contract.
            int secondParent, // Receive the second parent through the int contract.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) => // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Crossover must not be invoked."); // Supply this fixed value at argument 1 of InvalidOperationException.
    } // End the fixture scope for ThrowingCrossover.

    private sealed class NoOpMutation : // Keep the fixture inputs and operations supplied by NoOpMutation together.
        IGeneticMutationMethod<int> // Provide the IGeneticMutationMethod<int> contract through this implementation.
    { // Keep scenario setup and checks for NoOpMutation together.
        public int Mutate( // Apply the fixture mutation and return the resulting integer value.
            int solution, // Use the solution representation supplied by the caller.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) => // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            solution; // Produce the result of Mutate from this expression.
    } // End the fixture scope for NoOpMutation.

    private sealed class CountingMutation : // Keep the fixture inputs and operations supplied by CountingMutation together.
        IGeneticMutationMethod<int> // Provide the IGeneticMutationMethod<int> contract through this implementation.
    { // Keep scenario setup and checks for CountingMutation together.
        private readonly Func<int,int> _mutation; // Retain the fixture's mutation for use across its operations.

        public CountingMutation( // Initialize a CountingMutation with the state supplied by its caller.
            Func<int,int> mutation) => // Receive the mutation through the Func<int,int> contract.
            _mutation = mutation; // Set the mutation for later work on this path.

        public int Calls { get; private set; } // Expose the calls through this member.

        public int Mutate( // Apply the fixture mutation and return the resulting integer value.
            int solution, // Use the solution representation supplied by the caller.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Prepare the local state needed to produce the result of Mutate.
            Calls++; // Advance the calls after processing the current value.

            return _mutation(solution); // Return the result produced by _mutation directly to the caller.
        } // End Mutate after resolving its result or failure path.
    } // End the fixture scope for CountingMutation.

    private sealed class RandomStepMutation : // Keep the fixture inputs and operations supplied by RandomStepMutation together.
        IGeneticMutationMethod<int> // Provide the IGeneticMutationMethod<int> contract through this implementation.
    { // Keep scenario setup and checks for RandomStepMutation together.
        public int Mutate( // Apply the fixture mutation and return the resulting integer value.
            int solution, // Use the solution representation supplied by the caller.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) => // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            solution + // Include the solution representation as an additive contribution.
            random.NextInt32(-2, 3); // Draw an integer from the current random source.
    } // End the fixture scope for RandomStepMutation.

    private sealed class ThrowingMutation : // Keep the fixture inputs and operations supplied by ThrowingMutation together.
        IGeneticMutationMethod<int> // Provide the IGeneticMutationMethod<int> contract through this implementation.
    { // Keep scenario setup and checks for ThrowingMutation together.
        public int Mutate( // Apply the fixture mutation and return the resulting integer value.
            int solution, // Use the solution representation supplied by the caller.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) => // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Mutation must not be invoked."); // Supply this fixed value at argument 1 of InvalidOperationException.
    } // End the fixture scope for ThrowingMutation.

    private sealed class ReusingArrayInitializer : // Keep the fixture inputs and operations supplied by ReusingArrayInitializer together.
        IGeneticPopulationInitializer<int[]> // Provide the IGeneticPopulationInitializer<int[]> contract through this implementation.
    { // Keep scenario setup and checks for ReusingArrayInitializer together.
        private readonly int[] _shared = new int[1]; // Retain the fixture's shared for use across its operations.
        private int _next = 1; // Retain the fixture's next for use across its operations.

        public int[] Create( // Construct the  consumed by the caller.
            IOptimizationProblem<int[]> problem, // Use the problem definition supplied by the caller.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Assemble the fixture supplied by Create.
            _shared[0] = _next; // Store this step's value in the selected entry of _shared.
            _next++; // Advance the next after processing the current value.

            return _shared; // Pass the resulting shared back to the caller.
        } // Keep fixture construction outside the assertions so the test can focus on the outcome.
    } // End the fixture scope for ReusingArrayInitializer.

    private sealed class FixedArrayParentSelection : // Keep the fixture inputs and operations supplied by FixedArrayParentSelection together.
        IGeneticParentSelectionMethod<int[]> // Provide the IGeneticParentSelectionMethod<int[]> contract through this implementation.
    { // Keep scenario setup and checks for FixedArrayParentSelection together.
        private int _next; // Retain the fixture's next for use across its operations.

        public int SelectParent( // Expose the result of select parent through the int contract.
            IReadOnlyList<GeneticPopulationMember<int[]>> population, // Use the parent population supplied by the caller.
            OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Keep the selection criteria and candidate bookkeeping local to this decision.
            int index = // Keep the index local to the operation that uses it below.
                _next % 2; // Provide the initial value for the index.

            _next++; // Advance the next after processing the current value.

            return index; // Pass the resulting index back to the caller.
        } // Return the selected item or outcome before the caller applies the next update.
    } // End the fixture scope for FixedArrayParentSelection.

    private sealed class RecordingArrayCrossover : // Keep the fixture inputs and operations supplied by RecordingArrayCrossover together.
        IGeneticCrossoverMethod<int[]> // Provide the IGeneticCrossoverMethod<int[]> contract through this implementation.
    { // Keep scenario setup and checks for RecordingArrayCrossover together.
        public int[]? FirstObservedParents { get; private set; } // Expose the first observed parents through this member.

        public GeneticOffspringPair<int[]> Crossover( // Expose the result of crossover through the GeneticOffspringPair<int[]> contract.
            int[] firstParent, // Receive the first parent through the int[] contract.
            int[] secondParent, // Receive the second parent through the int[] contract.
            IOptimizationProblem<int[]> problem, // Use the problem definition supplied by the caller.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Prepare the local state needed to produce the result of Crossover.
            FirstObservedParents ??= // Store the value for the first observed parents update.
            [ // Provide the following sequence in the order expected by its consumer.
                firstParent[0], // Include this entry in the order expected by the collection's consumer.
                secondParent[0] // Include this entry in the order expected by the collection's consumer.
            ]; // Complete the sequence of values supplied as this input.

            return new GeneticOffspringPair<int[]>( // Package this path's result using GeneticOffspringPair<int[]>.
                firstParent, // Supply firstParent as input 1 to GeneticOffspringPair<int[]>.
                secondParent); // Supply secondParent as input 2 to GeneticOffspringPair<int[]>.
        } // End Crossover after resolving its result or failure path.
    } // End the fixture scope for RecordingArrayCrossover.

    private sealed class NoOpArrayMutation : // Keep the fixture inputs and operations supplied by NoOpArrayMutation together.
        IGeneticMutationMethod<int[]> // Provide the IGeneticMutationMethod<int[]> contract through this implementation.
    { // Keep scenario setup and checks for NoOpArrayMutation together.
        public int[] Mutate( // Expose the result of mutate through the int[] contract.
            int[] solution, // Use the solution representation supplied by the caller.
            IOptimizationProblem<int[]> problem, // Use the problem definition supplied by the caller.
            IRandomSource random) => // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            solution; // Produce the result of Mutate from this expression.
    } // End the fixture scope for NoOpArrayMutation.

    private sealed class ArrayLinearProblem : // Keep the fixture inputs and operations supplied by ArrayLinearProblem together.
        IOptimizationProblem<int[]> // Provide the IOptimizationProblem<int[]> contract through this implementation.
    { // Keep scenario setup and checks for ArrayLinearProblem together.
        public OptimizationSense Sense => // Expose the sense through this member.
            OptimizationSense.Minimize; // Resolve the value returned as the sense.

        public double Evaluate( // Compute the objective or decision for the state supplied by the caller.
            int[] solution) => // Use the solution representation supplied by the caller.
            solution[0]; // Produce the result of Evaluate from this expression.
    } // End the fixture scope for ArrayLinearProblem.

    private sealed class SequenceRandomSource : // Keep the fixture inputs and operations supplied by SequenceRandomSource together.
        IRandomSource // Provide the IRandomSource contract through this implementation.
    { // Keep scenario setup and checks for SequenceRandomSource together.
        private readonly int[] _values; // Retain the fixture's values for use across its operations.
        private int _index; // Retain the fixture's index for use across its operations.

        public SequenceRandomSource( // Initialize a SequenceRandomSource with the state supplied by its caller.
            params int[] values) // Use the coordinate values supplied by the caller.
        { // Establish the initial state of SequenceRandomSource.
            _values = values; // Update the coordinate values for the current search step.
        } // Complete SequenceRandomSource construction after its initialization steps.

        public ulong Seed => 0UL; // Expose the seed through this member.

        public ulong NextUInt64() => // Expose the result of next uint64 through the ulong contract.
            (ulong)NextInt32(int.MaxValue); // Produce the result of NextUInt64 from this expression.

        public double NextDouble() => // Expose the result of next double through the double contract.
            0.0; // Produce the result of NextDouble from this expression.

        public int NextInt32( // Implement the integer draw contract used by the controlled random fixture.
            int exclusiveMax) // Receive the exclusive max through the int contract.
        { // Prepare the local state needed to produce the result of NextInt32.
            if (exclusiveMax <= 0) // Reject the invalid input or state before the remaining operation can use it.
                throw new ArgumentOutOfRangeException(nameof(exclusiveMax)); // Stop this path and report the exception instead of returning a partial result.

            int raw = // Keep the raw local to the operation that uses it below.
                _values[_index % _values.Length]; // Provide the initial value for the raw.

            _index++; // Advance the index after processing the current value.

            return Math.Abs(raw % exclusiveMax); // Return the result produced by Abs directly to the caller.
        } // End NextInt32 after resolving its result or failure path.

        public int NextInt32( // Implement the integer draw contract used by the controlled random fixture.
            int inclusiveMin, // Receive the inclusive min through the int contract.
            int exclusiveMax) // Receive the exclusive max through the int contract.
        { // Prepare the local state needed to produce the result of NextInt32.
            if (exclusiveMax <= inclusiveMin) // Reject the invalid input or state before the remaining operation can use it.
                throw new ArgumentOutOfRangeException(nameof(exclusiveMax)); // Stop this path and report the exception instead of returning a partial result.

            return inclusiveMin + // Return the computed value without retaining local intermediate state.
                NextInt32(exclusiveMax - inclusiveMin); // Draw an integer from the current random source.
        } // End NextInt32 after resolving its result or failure path.

        public void Fill( // Perform fill using the supplied inputs.
            Span<byte> buffer) => // Use the search workspace supplied by the caller.
            buffer.Clear(); // Discard the previous contents before this storage is reused.
    } // End the fixture scope for SequenceRandomSource.
} // End the fixture scope for GeneticAlgorithmTests.
