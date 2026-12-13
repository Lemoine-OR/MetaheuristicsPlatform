using MetaheuristicsPlatform.Algorithms.GeneticAlgorithm; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.Memetic; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.Neighborhood; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class MemeticAlgorithmTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for MemeticAlgorithmTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void DescriptorUsesStableHybridId() // Verify the scenario for descriptor uses stable hybrid id.
    { // Set up the input and exercise the contract under test.
        MemeticAlgorithmOptimizer<int> optimizer = // Keep the optimizer local to the operation that uses it below.
            CreateOptimizer( // Compute optimizer from the inputs supplied in the following call.
                new SingleStepImprover()); // Construct the value consumed as input 1 to CreateOptimizer.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            MetaheuristicAlgorithmIds.MemeticAlgorithm, // Supply the expected value from the fixture's contract.
            optimizer.Descriptor.Id); // Read the stable identifier advertised by the implementation.

        Assert.True( // Require the predicate below to hold for the resulting state.
            optimizer.Descriptor.Families.HasFlag( // Use the value computed by HasFlag as an input to True.
                MetaheuristicFamily.Evolutionary)); // Use MetaheuristicFamily's evolutionary as an input to HasFlag.

        Assert.True( // Require the predicate below to hold for the resulting state.
            optimizer.Descriptor.Families.HasFlag( // Use the value computed by HasFlag as an input to True.
                MetaheuristicFamily.LocalSearch)); // Use MetaheuristicFamily's local search as an input to HasFlag.

        Assert.True( // Require the predicate below to hold for the resulting state.
            optimizer.Descriptor.Families.HasFlag( // Use the value computed by HasFlag as an input to True.
                MetaheuristicFamily.Hybrid)); // Use MetaheuristicFamily's hybrid as an input to HasFlag.

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference => // Match scientific reference evidence using the predicate that follows.
                reference.Doi == // Compare the recorded DOI against the publication identifier expected by this test.
                "10.1109/TEVC.2005.850260"); // Compare the preceding value against this reference.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DefaultParametersAreValid() // Verify the scenario for default parameters are valid.
    { // Set up the input and exercise the contract under test.
        new MemeticAlgorithmParameters().Validate(); // Check the preconditions enforced by Validate before continuing.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void PolicyConstructorsRejectInvalidParameters() // Verify the scenario for policy constructors reject invalid parameters.
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => new PeriodicMemeticLocalSearchPolicy(0)); // Defer the invalid call until the assertion can observe its exception.

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => new ProbabilisticMemeticLocalSearchPolicy(-0.1)); // Defer the invalid call until the assertion can observe its exception.

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => new TopFractionMemeticLocalSearchPolicy(0.0)); // Defer the invalid call until the assertion can observe its exception.

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => new StagnationAdaptiveMemeticLocalSearchPolicy( // Defer the invalid call until the assertion can observe its exception.
                minimumProbability: 0.8, // Set the minimum probability input explicitly for StagnationAdaptiveMemeticLocalSearchPolicy.
                maximumProbability: 0.2)); // Set the maximum probability input explicitly for StagnationAdaptiveMemeticLocalSearchPolicy.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DisabledLocalSearchMatchesGaEvaluationAccounting() // Verify the scenario for disabled local search matches ga evaluation accounting.
    { // Set up the input and exercise the contract under test.
        var localSearch = // Keep the local search local to the operation that uses it below.
            new SingleStepImprover(); // Construct the value used for local search before invoking its consumers.

        MemeticAlgorithmOptimizer<int> optimizer = // Keep the optimizer local to the operation that uses it below.
            CreateOptimizer( // Compute optimizer from the inputs supplied in the following call.
                localSearch, // Carry the computed local search into CreateOptimizer.
                new ProbabilisticMemeticLocalSearchPolicy(0.0)); // Construct the value consumed as input 2 to CreateOptimizer.

        OptimizationResult<int> result = // Retain the integer optimization result for the assertions that follow.
            Run( // Compute result from the inputs supplied in the following call.
                optimizer, // Supply optimizer as input 1 to Run.
                generations: 1, // Set the generations input explicitly for Run.
                populationSize: 4); // Set the population size input explicitly for Run.

        Assert.Equal(0, localSearch.Calls); // Compare the observed result with the fixture's expectation.
        Assert.Equal(8L, result.Statistics.Evaluations); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void EveryOffspringRunsLocalSearchOnAllGeneratedChildren() // Verify the scenario for every offspring runs local search on all generated children.
    { // Set up the input and exercise the contract under test.
        var localSearch = // Keep the local search local to the operation that uses it below.
            new SingleStepImprover(); // Construct the value used for local search before invoking its consumers.

        MemeticAlgorithmOptimizer<int> optimizer = // Keep the optimizer local to the operation that uses it below.
            CreateOptimizer( // Compute optimizer from the inputs supplied in the following call.
                localSearch, // Carry the computed local search into CreateOptimizer.
                new EveryOffspringMemeticLocalSearchPolicy()); // Construct the value consumed as input 2 to CreateOptimizer.

        OptimizationResult<int> result = // Retain the integer optimization result for the assertions that follow.
            Run( // Compute result from the inputs supplied in the following call.
                optimizer, // Supply optimizer as input 1 to Run.
                generations: 1, // Set the generations input explicitly for Run.
                populationSize: 4); // Set the population size input explicitly for Run.

        Assert.Equal(4, localSearch.Calls); // Compare the observed result with the fixture's expectation.
        Assert.Equal(12L, result.Statistics.Evaluations); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void PeriodicPolicyRunsOnlyOnMatchingGeneration() // Verify the scenario for periodic policy runs only on matching generation.
    { // Set up the input and exercise the contract under test.
        var localSearch = // Keep the local search local to the operation that uses it below.
            new SingleStepImprover(); // Construct the value used for local search before invoking its consumers.

        MemeticAlgorithmOptimizer<int> optimizer = // Keep the optimizer local to the operation that uses it below.
            CreateOptimizer( // Compute optimizer from the inputs supplied in the following call.
                localSearch, // Carry the computed local search into CreateOptimizer.
                new PeriodicMemeticLocalSearchPolicy(2)); // Construct the value consumed as input 2 to CreateOptimizer.

        _ = Run( // Replace the  with the value returned by Run.
            optimizer, // Supply optimizer as input 1 to Run.
            generations: 2, // Set the generations input explicitly for Run.
            populationSize: 4); // Set the population size input explicitly for Run.

        Assert.Equal(4, localSearch.Calls); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void TopFractionPolicyImprovesOnlyBestHalfOfOffspring() // Verify the scenario for top fraction policy improves only best half of offspring.
    { // Set up the input and exercise the contract under test.
        var localSearch = // Keep the local search local to the operation that uses it below.
            new SingleStepImprover(); // Construct the value used for local search before invoking its consumers.

        MemeticAlgorithmOptimizer<int> optimizer = // Keep the optimizer local to the operation that uses it below.
            CreateOptimizer( // Compute optimizer from the inputs supplied in the following call.
                localSearch, // Carry the computed local search into CreateOptimizer.
                new TopFractionMemeticLocalSearchPolicy(0.5)); // Construct the value consumed as input 2 to CreateOptimizer.

        _ = Run( // Replace the  with the value returned by Run.
            optimizer, // Supply optimizer as input 1 to Run.
            generations: 1, // Set the generations input explicitly for Run.
            populationSize: 4); // Set the population size input explicitly for Run.

        Assert.Equal(2, localSearch.Calls); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void LocalSearchEvaluationsConsumeGlobalBudget() // Verify the scenario for local search evaluations consume global budget.
    { // Set up the input and exercise the contract under test.
        var localSearch = // Keep the local search local to the operation that uses it below.
            new SingleStepImprover(); // Construct the value used for local search before invoking its consumers.

        MemeticAlgorithmOptimizer<int> optimizer = // Keep the optimizer local to the operation that uses it below.
            CreateOptimizer( // Compute optimizer from the inputs supplied in the following call.
                localSearch); // Carry the computed local search into CreateOptimizer.

        OptimizationResult<int> result = // Retain the integer optimization result for the assertions that follow.
            optimizer.Optimize( // Exercise the configured search through its usual entry point.
                new LinearProblem(), // Construct the value consumed as input 1 to Optimize.
                Parameters( // Use the value computed by Parameters as an input to Optimize.
                    populationSize: 2, // Set the population size input explicitly for Parameters.
                    generations: 10), // Set the generations input explicitly for Parameters.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxEvaluationsStoppingCriterion(5), // Construct the value consumed as input 4 to Optimize.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(5L, result.Statistics.Evaluations); // Compare the observed result with the fixture's expectation.
        Assert.Equal(1, localSearch.Calls); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void LamarckianLearningPassesImprovedGenotypeToNextGeneration() // Verify the scenario for lamarckian learning passes improved genotype to next generation.
    { // Set up the input and exercise the contract under test.
        var crossover = // Keep the crossover local to the operation that uses it below.
            new RecordingCrossover(); // Construct the value used for crossover before invoking its consumers.

        MemeticAlgorithmOptimizer<int> optimizer = // Keep the optimizer local to the operation that uses it below.
            CreateOptimizer( // Compute optimizer from the inputs supplied in the following call.
                new SingleStepImprover(step: 5), // Construct the value consumed as input 1 to CreateOptimizer.
                crossover: crossover, // Set the crossover input explicitly for CreateOptimizer.
                learningPolicy: // Set the learning policy input explicitly for CreateOptimizer.
                    new LamarckianMemeticLearningPolicy()); // Finish establishing the local optimizer before using it below.

        _ = Run( // Replace the  with the value returned by Run.
            optimizer, // Supply optimizer as input 1 to Run.
            generations: 2, // Set the generations input explicitly for Run.
            populationSize: 2); // Set the population size input explicitly for Run.

        Assert.True(crossover.FirstParents.Count >= 2); // Require the predicate for this scenario to hold.
        Assert.Equal(10, crossover.FirstParents[0]); // Compare the observed result with the fixture's expectation.
        Assert.Equal(5, crossover.FirstParents[1]); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void BaldwinianLearningKeepsGenotypeWhileSelectionUsesLearnedFitness() // Verify the scenario for baldwinian learning keeps genotype while selection uses learned fitness.
    { // Set up the input and exercise the contract under test.
        var crossover = // Keep the crossover local to the operation that uses it below.
            new RecordingCrossover(); // Construct the value used for crossover before invoking its consumers.

        MemeticAlgorithmOptimizer<int> optimizer = // Keep the optimizer local to the operation that uses it below.
            CreateOptimizer( // Compute optimizer from the inputs supplied in the following call.
                new SingleStepImprover(step: 5), // Construct the value consumed as input 1 to CreateOptimizer.
                crossover: crossover, // Set the crossover input explicitly for CreateOptimizer.
                learningPolicy: // Set the learning policy input explicitly for CreateOptimizer.
                    new BaldwinianMemeticLearningPolicy()); // Finish establishing the local optimizer before using it below.

        _ = Run( // Replace the  with the value returned by Run.
            optimizer, // Supply optimizer as input 1 to Run.
            generations: 2, // Set the generations input explicitly for Run.
            populationSize: 2); // Set the population size input explicitly for Run.

        Assert.True(crossover.FirstParents.Count >= 2); // Require the predicate for this scenario to hold.
        Assert.Equal(10, crossover.FirstParents[0]); // Compare the observed result with the fixture's expectation.
        Assert.Equal(10, crossover.FirstParents[1]); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void WorseningLocalSearchIsRejected() // Verify the scenario for worsening local search is rejected.
    { // Set up the input and exercise the contract under test.
        MemeticAlgorithmOptimizer<int> optimizer = // Keep the optimizer local to the operation that uses it below.
            CreateOptimizer( // Compute optimizer from the inputs supplied in the following call.
                new WorseningLocalSearch()); // Construct the value consumed as input 1 to CreateOptimizer.

        Assert.Throws<InvalidOperationException>(() => // Check how the operation rejects this invalid input or state.
            Run( // Execute the configured operation with the inputs provided here.
                optimizer, // Supply optimizer as input 1 to Run.
                generations: 1, // Set the generations input explicitly for Run.
                populationSize: 2)); // Set the population size input explicitly for Run.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SameSeedProducesSameMemeticResult() // Verify the scenario for same seed produces same memetic result.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<int> first = // Keep the first local to the operation that uses it below.
            RunSeeded(123456789UL); // Use the result of RunSeeded as the first for subsequent work.

        OptimizationResult<int> second = // Keep the second local to the operation that uses it below.
            RunSeeded(123456789UL); // Use the result of RunSeeded as the second for subsequent work.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            first.BestFitness, // Supply the expected value from the fixture's contract.
            second.BestFitness); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            first.BestSolution, // Supply the expected value from the fixture's contract.
            second.BestSolution); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            first.Statistics.Evaluations, // Supply the expected value from the fixture's contract.
            second.Statistics.Evaluations); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void StableIdSupportsTypedFactoryRegistration() // Verify the scenario for stable id supports typed factory registration.
    { // Set up the input and exercise the contract under test.
        MemeticAlgorithmOptimizer<int> optimizer = // Keep the optimizer local to the operation that uses it below.
            CreateOptimizer( // Compute optimizer from the inputs supplied in the following call.
                new SingleStepImprover()); // Construct the value consumed as input 1 to CreateOptimizer.

        MetaheuristicFactory.Register( // Perform the register operation before continuing with this path.
            MetaheuristicAlgorithmIds.MemeticAlgorithm, // Use MetaheuristicAlgorithmIds's memetic algorithm as an input to Register.
            () => optimizer, // Provide the callback that supplies this argument's behavior when invoked.
            replace: true); // Set the replace input explicitly for Register.

        MemeticAlgorithmOptimizer<int> created = // Keep the created local to the operation that uses it below.
            MetaheuristicFactory.Create< // Resolve the registered optimizer through the production catalog to verify its wiring.
                MemeticAlgorithmOptimizer<int>>( // Bind Create's generic slot 1 to MemeticAlgorithmOptimizer<int>.
                MetaheuristicAlgorithmIds.MemeticAlgorithm); // Use MetaheuristicAlgorithmIds's memetic algorithm as an input to Create.

        Assert.Same(optimizer, created); // Verify that the operation preserves reference identity.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void BaldwinianLearningDoesNotMutateInheritedArrayGenotype() // Verify the scenario for baldwinian learning does not mutate inherited array genotype.
    { // Set up the input and exercise the contract under test.
        var crossover = // Keep the crossover local to the operation that uses it below.
            new RecordingArrayCrossover(); // Construct the value used for crossover before invoking its consumers.

        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new MemeticAlgorithmOptimizer<int[]>( // Construct the value used for optimizer before invoking its consumers.
                new ArrayInitializer(), // Construct the value consumed as input 1 to MemeticAlgorithmOptimizer<int[]>.
                new FixedArrayParentSelection(), // Construct the value consumed as input 2 to MemeticAlgorithmOptimizer<int[]>.
                crossover, // Supply crossover as input 3 to MemeticAlgorithmOptimizer<int[]>.
                new NoOpArrayMutation(), // Construct the value consumed as input 4 to MemeticAlgorithmOptimizer<int[]>.
                new ArrayImprover(), // Construct the value consumed as input 5 to MemeticAlgorithmOptimizer<int[]>.
                new EveryOffspringMemeticLocalSearchPolicy(), // Construct the value consumed as input 6 to MemeticAlgorithmOptimizer<int[]>.
                new BaldwinianMemeticLearningPolicy()); // Construct the value consumed as input 7 to MemeticAlgorithmOptimizer<int[]>.

        _ = optimizer.Optimize( // Replace the  with the value returned by Optimize.
            new ArrayProblem(), // Construct the value consumed as input 1 to Optimize.
            new MemeticAlgorithmParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                GeneticAlgorithm = // Set the constructed object's genetic algorithm before using it.
                    new GeneticAlgorithmParameters // Use this value for the genetic algorithm update.
                    { // Supply the configuration values before the constructed object is used.
                        PopulationSize = 2, // Fix the initial population size for this scenario.
                        MaximumGenerations = 2, // Bound the number of generations used by this verification workload.
                        CrossoverProbability = 1.0, // Set the constructed object's crossover probability before using it.
                        MutationProbability = 0.0 // Set the constructed object's mutation probability before using it.
                    } // Finish setting the selected fields before passing the constructed object onward.
            }, // Keep the completed fixture settings together as one input.
            new ArraySolutionCloner<int>(), // Construct the value consumed as input 3 to Optimize.
            new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
            cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.True(crossover.FirstParents.Count >= 2); // Require the predicate for this scenario to hold.
        Assert.Equal(10, crossover.FirstParents[1][0]); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    private static MemeticAlgorithmOptimizer<int> CreateOptimizer( // Construct the optimizer consumed by the caller.
        ILocalSearchProcedure<int> localSearch, // Receive the local search through the ILocalSearchProcedure<int> contract.
        IMemeticLocalSearchPolicy? localSearchPolicy = null, // Receive the local search policy through the IMemeticLocalSearchPolicy? contract.
        IGeneticCrossoverMethod<int>? crossover = null, // Receive the crossover through the IGeneticCrossoverMethod<int>? contract.
        IMemeticLearningPolicy? learningPolicy = null) => // Receive the learning policy through the IMemeticLearningPolicy? contract.
        new( // Assemble the target-typed result using the ordered inputs below.
            new FixedInitializer(), // Construct the value consumed as input 1 to the enclosing constructor.
            new FirstParentSelection(), // Construct the value consumed as input 2 to the enclosing constructor.
            crossover ?? new RecordingCrossover(), // Complete the nested call or constructor before passing its value to the enclosing operation.
            new NoOpMutation(), // Construct the value consumed as input 4 to the enclosing constructor.
            localSearch, // Supply localSearch as input 5 to the enclosing constructor.
            localSearchPolicy, // Supply localSearchPolicy as input 6 to the enclosing constructor.
            learningPolicy); // Supply learningPolicy as input 7 to the enclosing constructor.

    private static MemeticAlgorithmParameters Parameters( // Expose the result of parameters through the MemeticAlgorithmParameters contract.
        int populationSize, // Use the number of active candidates rather than the allocated population capacity.
        int generations) => // Receive the generations through the int contract.
        new() // Construct the target-typed value before applying the settings below.
        { // Supply the configuration values before the constructed object is used.
            GeneticAlgorithm = // Set the constructed object's genetic algorithm before using it.
                new GeneticAlgorithmParameters // Use this value for the genetic algorithm update.
                { // Supply the configuration values before the constructed object is used.
                    PopulationSize = populationSize, // Fix the initial population size for this scenario.
                    MaximumGenerations = generations, // Bound the number of generations used by this verification workload.
                    CrossoverProbability = 1.0, // Set the constructed object's crossover probability before using it.
                    MutationProbability = 0.0, // Set the constructed object's mutation probability before using it.
                    EliteCount = 0 // Set the constructed object's elite count before using it.
                } // Finish setting the selected fields before passing the constructed object onward.
        }; // Keep the completed fixture settings together as one input.

    private static OptimizationResult<int> Run( // Run the scenario with the fixture inputs and report its observed result.
        MemeticAlgorithmOptimizer<int> optimizer, // Receive the optimizer through the MemeticAlgorithmOptimizer<int> contract.
        int generations, // Receive the generations through the int contract.
        int populationSize) => // Use the number of active candidates rather than the allocated population capacity.
        optimizer.Optimize( // Exercise the configured search through its usual entry point.
            new LinearProblem(), // Construct the value consumed as input 1 to Optimize.
            Parameters( // Use the value computed by Parameters as an input to Optimize.
                populationSize, // Pass the active population size to Parameters.
                generations), // Supply generations as input 2 to Parameters.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(1000), // Construct the value consumed as input 4 to Optimize.
            cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

    private static OptimizationResult<int> RunSeeded( // Expose the result of run seeded through the OptimizationResult<int> contract.
        ulong seed) // Use the seed controlling the stochastic sequence supplied by the caller.
    { // Prepare the local state needed to produce the result of RunSeeded.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new MemeticAlgorithmOptimizer<int>( // Construct the value used for optimizer before invoking its consumers.
                new RandomInitializer(), // Construct the value consumed as input 1 to MemeticAlgorithmOptimizer<int>.
                new TournamentGeneticParentSelectionMethod<int>(2), // Construct the value consumed as input 2 to MemeticAlgorithmOptimizer<int>.
                new RecordingCrossover(), // Construct the value consumed as input 3 to MemeticAlgorithmOptimizer<int>.
                new RandomStepMutation(), // Construct the value consumed as input 4 to MemeticAlgorithmOptimizer<int>.
                new SingleStepImprover(), // Construct the value consumed as input 5 to MemeticAlgorithmOptimizer<int>.
                new StagnationAdaptiveMemeticLocalSearchPolicy( // Construct the value consumed as input 6 to MemeticAlgorithmOptimizer<int>.
                    minimumProbability: 0.25, // Set the minimum probability input explicitly for StagnationAdaptiveMemeticLocalSearchPolicy.
                    maximumProbability: 1.0, // Set the maximum probability input explicitly for StagnationAdaptiveMemeticLocalSearchPolicy.
                    stagnationWindow: 2), // Set the stagnation window input explicitly for StagnationAdaptiveMemeticLocalSearchPolicy.
                new LamarckianMemeticLearningPolicy()); // Construct the value consumed as input 7 to MemeticAlgorithmOptimizer<int>.

        return optimizer.Optimize( // Return the result of the operation configured by the following arguments.
            new LinearProblem(), // Construct the value consumed as input 1 to Optimize.
            Parameters( // Use the value computed by Parameters as an input to Optimize.
                populationSize: 6, // Set the population size input explicitly for Parameters.
                generations: 3), // Set the generations input explicitly for Parameters.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(1000), // Construct the value consumed as input 4 to Optimize.
            new OptimizationOptions // Configure run-wide controls without changing the optimization method's parameters.
            { // Supply the configuration values before the constructed object is used.
                Seed = seed // Fix the random stream for repeatable execution of this fixture.
            }, // Keep the completed fixture settings together as one input.
            cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.
    } // End RunSeeded after resolving its result or failure path.

    private sealed class LinearProblem : // Keep the fixture inputs and operations supplied by LinearProblem together.
        IOptimizationProblem<int> // Provide the IOptimizationProblem<int> contract through this implementation.
    { // Keep scenario setup and checks for LinearProblem together.
        public OptimizationSense Sense => // Expose the sense through this member.
            OptimizationSense.Minimize; // Resolve the value returned as the sense.

        public double Evaluate( // Compute the objective or decision for the state supplied by the caller.
            int solution) => // Use the solution representation supplied by the caller.
            solution; // Use the supplied integer value directly as the fixture objective.
    } // End the fixture scope for LinearProblem.

    private sealed class FixedInitializer : // Keep the fixture inputs and operations supplied by FixedInitializer together.
        IGeneticPopulationInitializer<int> // Provide the IGeneticPopulationInitializer<int> contract through this implementation.
    { // Keep scenario setup and checks for FixedInitializer together.
        private int _index; // Retain the fixture's index for use across its operations.

        public int Create( // Construct the  consumed by the caller.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Assemble the fixture supplied by Create.
            int result = // Keep the result local to the operation that uses it below.
                _index == 0 // Resolve result using the condition that selects the appropriate value.
                    ? 10 // Use this value when the preceding condition holds.
                    : 20 + _index; // Use this alternative when the preceding condition fails.

            _index++; // Advance the index after processing the current value.

            return result; // Pass the resulting result back to the caller.
        } // Keep fixture construction outside the assertions so the test can focus on the outcome.
    } // End the fixture scope for FixedInitializer.

    private sealed class RandomInitializer : // Keep the fixture inputs and operations supplied by RandomInitializer together.
        IGeneticPopulationInitializer<int> // Provide the IGeneticPopulationInitializer<int> contract through this implementation.
    { // Keep scenario setup and checks for RandomInitializer together.
        public int Create( // Construct the  consumed by the caller.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) => // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            random.NextInt32(10, 101); // Draw an integer from the current random source.
    } // End the fixture scope for RandomInitializer.

    private sealed class FirstParentSelection : // Keep the fixture inputs and operations supplied by FirstParentSelection together.
        IGeneticParentSelectionMethod<int> // Provide the IGeneticParentSelectionMethod<int> contract through this implementation.
    { // Keep scenario setup and checks for FirstParentSelection together.
        public int SelectParent( // Expose the result of select parent through the int contract.
            IReadOnlyList<GeneticPopulationMember<int>> population, // Use the parent population supplied by the caller.
            OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
            IRandomSource random) => // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            0; // Produce the result of SelectParent from this expression.
    } // End the fixture scope for FirstParentSelection.

    private sealed class RecordingCrossover : // Keep the fixture inputs and operations supplied by RecordingCrossover together.
        IGeneticCrossoverMethod<int> // Provide the IGeneticCrossoverMethod<int> contract through this implementation.
    { // Keep scenario setup and checks for RecordingCrossover together.
        public List<int> FirstParents { get; } = new(); // Expose the first parents through this member.

        public GeneticOffspringPair<int> Crossover( // Expose the result of crossover through the GeneticOffspringPair<int> contract.
            int firstParent, // Receive the first parent through the int contract.
            int secondParent, // Receive the second parent through the int contract.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Prepare the local state needed to produce the result of Crossover.
            FirstParents.Add(firstParent); // Retain the supplied entry in the destination collection.

            return new( // Package the values below in the result type declared by this method.
                firstParent, // Supply firstParent as input 1 to the enclosing constructor.
                firstParent); // Supply firstParent as input 2 to the enclosing constructor.
        } // End Crossover after resolving its result or failure path.
    } // End the fixture scope for RecordingCrossover.

    private sealed class NoOpMutation : // Keep the fixture inputs and operations supplied by NoOpMutation together.
        IGeneticMutationMethod<int> // Provide the IGeneticMutationMethod<int> contract through this implementation.
    { // Keep scenario setup and checks for NoOpMutation together.
        public int Mutate( // Apply the fixture mutation and return the resulting integer value.
            int solution, // Use the solution representation supplied by the caller.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) => // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            solution; // Produce the result of Mutate from this expression.
    } // End the fixture scope for NoOpMutation.

    private sealed class RandomStepMutation : // Keep the fixture inputs and operations supplied by RandomStepMutation together.
        IGeneticMutationMethod<int> // Provide the IGeneticMutationMethod<int> contract through this implementation.
    { // Keep scenario setup and checks for RandomStepMutation together.
        public int Mutate( // Apply the fixture mutation and return the resulting integer value.
            int solution, // Use the solution representation supplied by the caller.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) => // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            solution - // Use the solution representation as the starting value of the difference.
            random.NextInt32(0, 3); // Draw an integer from the current random source.
    } // End the fixture scope for RandomStepMutation.

    private sealed class SingleStepImprover : // Keep the fixture inputs and operations supplied by SingleStepImprover together.
        ILocalSearchProcedure<int> // Provide the ILocalSearchProcedure<int> contract through this implementation.
    { // Keep scenario setup and checks for SingleStepImprover together.
        private readonly int _step; // Retain the fixture's step for use across its operations.

        public SingleStepImprover( // Initialize a SingleStepImprover with the state supplied by its caller.
            int step = 1) // Use the size of the proposed update supplied by the caller.
        { // Establish the initial state of SingleStepImprover.
            _step = step; // Update the size of the proposed update for the current search step.
        } // Complete SingleStepImprover construction after its initialization steps.

        public int Calls { get; private set; } // Expose the calls through this member.

        public LocalSearchProcedureResult Improve( // Run the local improvement and report its result through the shared procedure contract.
            ref int solution, // Permit the fixture operation to update the integer solution in place.
            double currentFitness, // Receive the recorded score of the current candidate before proposing an update.
            OptimizationContext<int> context, // Use the context carrying run state and services supplied by the caller.
            ISolutionCloner<int> solutionCloner, // Use the solution snapshot policy supplied by the caller.
            CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
        { // Prepare the local state needed to produce the result of Improve.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.

            Calls++; // Advance the calls after processing the current value.
            solution -= _step; // Deduct this contribution from the solution representation.

            double objective = // Keep the candidate's scalar objective for the comparison or update below.
                context.Evaluate(solution); // Compute the objective value using the operation and inputs below.

            StoppingDecision stop = // Retain the stopping outcome for the current checkpoint.
                context.EvaluateStopping(); // Compute the checkpoint decision using the operation and inputs below.

            return new LocalSearchProcedureResult( // Return the local-search outcome and its accounting through the common result contract.
                objective, // Pass the objective value to LocalSearchProcedureResult.
                acceptedMoves: 1, // Set the accepted moves input explicitly for LocalSearchProcedureResult.
                localOptimum: true, // Supply the fixture's local-optimum flag to the returned procedure result.
                stop); // Pass the checkpoint decision to LocalSearchProcedureResult.
        } // End Improve after resolving its result or failure path.
    } // End the fixture scope for SingleStepImprover.

    private sealed class WorseningLocalSearch : // Keep the fixture inputs and operations supplied by WorseningLocalSearch together.
        ILocalSearchProcedure<int> // Provide the ILocalSearchProcedure<int> contract through this implementation.
    { // Keep scenario setup and checks for WorseningLocalSearch together.
        public LocalSearchProcedureResult Improve( // Run the local improvement and report its result through the shared procedure contract.
            ref int solution, // Permit the fixture operation to update the integer solution in place.
            double currentFitness, // Receive the recorded score of the current candidate before proposing an update.
            OptimizationContext<int> context, // Use the context carrying run state and services supplied by the caller.
            ISolutionCloner<int> solutionCloner, // Use the solution snapshot policy supplied by the caller.
            CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
        { // Prepare the local state needed to produce the result of Improve.
            solution += 1; // Accumulate this contribution in the solution representation.

            double objective = // Keep the candidate's scalar objective for the comparison or update below.
                context.Evaluate(solution); // Compute the objective value using the operation and inputs below.

            return new LocalSearchProcedureResult( // Return the local-search outcome and its accounting through the common result contract.
                objective, // Pass the objective value to LocalSearchProcedureResult.
                acceptedMoves: 1, // Set the accepted moves input explicitly for LocalSearchProcedureResult.
                localOptimum: true, // Supply the fixture's local-optimum flag to the returned procedure result.
                StoppingDecision.Continue("Worsened")); // Use the value computed by Continue as an input to LocalSearchProcedureResult.
        } // End Improve after resolving its result or failure path.
    } // End the fixture scope for WorseningLocalSearch.

    private sealed class ArrayProblem : // Keep the fixture inputs and operations supplied by ArrayProblem together.
        IOptimizationProblem<int[]> // Provide the IOptimizationProblem<int[]> contract through this implementation.
    { // Keep scenario setup and checks for ArrayProblem together.
        public OptimizationSense Sense => // Expose the sense through this member.
            OptimizationSense.Minimize; // Resolve the value returned as the sense.

        public double Evaluate( // Compute the objective or decision for the state supplied by the caller.
            int[] solution) => // Use the solution representation supplied by the caller.
            solution[0]; // Produce the result of Evaluate from this expression.
    } // End the fixture scope for ArrayProblem.

    private sealed class ArrayInitializer : // Keep the fixture inputs and operations supplied by ArrayInitializer together.
        IGeneticPopulationInitializer<int[]> // Provide the IGeneticPopulationInitializer<int[]> contract through this implementation.
    { // Keep scenario setup and checks for ArrayInitializer together.
        private int _next = 10; // Retain the fixture's next for use across its operations.

        public int[] Create( // Construct the  consumed by the caller.
            IOptimizationProblem<int[]> problem, // Use the problem definition supplied by the caller.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Assemble the fixture supplied by Create.
            int[] result = // Keep the result local to the operation that uses it below.
                new[] { _next }; // Reserve the ordered storage for result before its entries are used.

            _next += 10; // Accumulate this contribution in the next.
            return result; // Pass the resulting result back to the caller.
        } // Keep fixture construction outside the assertions so the test can focus on the outcome.
    } // End the fixture scope for ArrayInitializer.

    private sealed class FixedArrayParentSelection : // Keep the fixture inputs and operations supplied by FixedArrayParentSelection together.
        IGeneticParentSelectionMethod<int[]> // Provide the IGeneticParentSelectionMethod<int[]> contract through this implementation.
    { // Keep scenario setup and checks for FixedArrayParentSelection together.
        public int SelectParent( // Expose the result of select parent through the int contract.
            IReadOnlyList<GeneticPopulationMember<int[]>> population, // Use the parent population supplied by the caller.
            OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
            IRandomSource random) => // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            0; // Produce the result of SelectParent from this expression.
    } // End the fixture scope for FixedArrayParentSelection.

    private sealed class RecordingArrayCrossover : // Keep the fixture inputs and operations supplied by RecordingArrayCrossover together.
        IGeneticCrossoverMethod<int[]> // Provide the IGeneticCrossoverMethod<int[]> contract through this implementation.
    { // Keep scenario setup and checks for RecordingArrayCrossover together.
        public List<int[]> FirstParents { get; } = new(); // Expose the first parents through this member.

        public GeneticOffspringPair<int[]> Crossover( // Expose the result of crossover through the GeneticOffspringPair<int[]> contract.
            int[] firstParent, // Receive the first parent through the int[] contract.
            int[] secondParent, // Receive the second parent through the int[] contract.
            IOptimizationProblem<int[]> problem, // Use the problem definition supplied by the caller.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Prepare the local state needed to produce the result of Crossover.
            FirstParents.Add( // Retain the supplied entry in the destination collection.
                (int[])firstParent.Clone()); // Pass the value using the int[] representation expected at this point.

            return new( // Package the values below in the result type declared by this method.
                (int[])firstParent.Clone(), // Pass the value using the int[] representation expected at this point.
                (int[])firstParent.Clone()); // Pass the value using the int[] representation expected at this point.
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

    private sealed class ArrayImprover : // Keep the fixture inputs and operations supplied by ArrayImprover together.
        ILocalSearchProcedure<int[]> // Provide the ILocalSearchProcedure<int[]> contract through this implementation.
    { // Keep scenario setup and checks for ArrayImprover together.
        public LocalSearchProcedureResult Improve( // Run the local improvement and report its result through the shared procedure contract.
            ref int[] solution, // Allow this operation to update the solution representation in the caller.
            double currentFitness, // Receive the recorded score of the current candidate before proposing an update.
            OptimizationContext<int[]> context, // Use the context carrying run state and services supplied by the caller.
            ISolutionCloner<int[]> solutionCloner, // Use the solution snapshot policy supplied by the caller.
            CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
        { // Prepare the local state needed to produce the result of Improve.
            solution[0] -= 5; // Deduct this contribution from the indexed entry from the solution representation.

            double objective = // Keep the candidate's scalar objective for the comparison or update below.
                context.Evaluate(solution); // Compute the objective value using the operation and inputs below.

            return new LocalSearchProcedureResult( // Return the local-search outcome and its accounting through the common result contract.
                objective, // Pass the objective value to LocalSearchProcedureResult.
                acceptedMoves: 1, // Set the accepted moves input explicitly for LocalSearchProcedureResult.
                localOptimum: true, // Supply the fixture's local-optimum flag to the returned procedure result.
                context.EvaluateStopping()); // Use the value computed by EvaluateStopping as an input to LocalSearchProcedureResult.
        } // End Improve after resolving its result or failure path.
    } // End the fixture scope for ArrayImprover.
} // End the fixture scope for MemeticAlgorithmTests.
