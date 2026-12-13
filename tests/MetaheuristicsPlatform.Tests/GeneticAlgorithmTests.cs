using MetaheuristicsPlatform.Algorithms.GeneticAlgorithm; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Classification; // Use the metadata vocabulary shared by the algorithm catalog.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class GeneticAlgorithmTests
{ // Keep scenario setup and checks for GeneticAlgorithmTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void DescriptorUsesStableIdAndEvolutionaryClassification()
    { // Set up the input and exercise the contract under test.
        GenerationalGeneticAlgorithmOptimizer<int> optimizer =
            CreateIntOptimizer();

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            MetaheuristicAlgorithmIds.GeneticAlgorithm, // Supply the expected value from the fixture's contract.
            optimizer.Descriptor.Id); // Read the stable identifier advertised by the implementation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            MetaheuristicSolutionModel.Population, // Supply the expected value from the fixture's contract.
            optimizer.Descriptor.SolutionModel); // Read the observed result to compare against the expectation.

        Assert.True( // Require the predicate below to hold for the resulting state.
            optimizer.Descriptor.Families.HasFlag(
                MetaheuristicFamily.Evolutionary));

        Assert.True( // Require the predicate below to hold for the resulting state.
            optimizer.Descriptor.Mechanisms.HasFlag(
                MetaheuristicMechanism.EvolutionaryOperators));

        Assert.True(optimizer.Descriptor.IsStochastic);
        Assert.Equal(3, optimizer.Descriptor.References.Count);
        Assert.Contains( // Require the collection or text to contain the expected evidence.
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference =>
                reference.Doi ==
                "10.1007/978-3-662-05094-1_3");
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DefaultParametersAreValid()
    { // Set up the input and exercise the contract under test.
        new GeneticAlgorithmParameters().Validate();
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ParametersRejectInvalidValues()
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GeneticAlgorithmParameters
            { // Supply the configuration values before the constructed object is used.
                PopulationSize = 1
            }.Validate());

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GeneticAlgorithmParameters
            { // Supply the configuration values before the constructed object is used.
                MaximumGenerations = 0
            }.Validate());

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GeneticAlgorithmParameters
            { // Supply the configuration values before the constructed object is used.
                CrossoverProbability = double.NaN
            }.Validate());

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GeneticAlgorithmParameters
            { // Supply the configuration values before the constructed object is used.
                MutationProbability = 1.01
            }.Validate());

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GeneticAlgorithmParameters
            { // Supply the configuration values before the constructed object is used.
                PopulationSize = 4,
                EliteCount = 4
            }.Validate());
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void TournamentSelectionHonorsMinimization()
    { // Set up the input and exercise the contract under test.
        var selector =
            new TournamentGeneticParentSelectionMethod<int>(
                tournamentSize: 2);

        var population =
            new[]
            { // List the values in the order expected by the receiving operation.
                new GeneticPopulationMember<int>(0, 10.0),
                new GeneticPopulationMember<int>(1, 5.0)
            };

        int selected =
            selector.SelectParent(
                population,
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                new SequenceRandomSource(0, 1));

        Assert.Equal(1, selected);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void TournamentSelectionHonorsMaximization()
    { // Set up the input and exercise the contract under test.
        var selector =
            new TournamentGeneticParentSelectionMethod<int>(
                tournamentSize: 2);

        var population =
            new[]
            { // List the values in the order expected by the receiving operation.
                new GeneticPopulationMember<int>(0, 10.0),
                new GeneticPopulationMember<int>(1, 5.0)
            };

        int selected =
            selector.SelectParent(
                population,
                OptimizationSense.Maximize, // Treat higher objective values as preferable.
                new SequenceRandomSource(0, 1));

        Assert.Equal(0, selected);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void InitializationStopsAtEvaluationBudgetAndReturnsBest()
    { // Set up the input and exercise the contract under test.
        var initializer =
            new CountingInitializer(
                5, 3, 8, 1, 7);

        GenerationalGeneticAlgorithmOptimizer<int> optimizer =
            CreateIntOptimizer(initializer);

        OptimizationResult<int> result =
            optimizer.Optimize(
                new LinearProblem(OptimizationSense.Minimize),
                new GeneticAlgorithmParameters
                { // Supply the configuration values before the constructed object is used.
                    PopulationSize = 5,
                    MaximumGenerations = 10
                },
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxEvaluationsStoppingCriterion(3),
                cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(3L, result.Statistics.Evaluations);
        Assert.Equal(0L, result.Statistics.Iterations);
        Assert.Equal(3.0, result.BestFitness);
        Assert.Equal(3, result.BestSolution);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void OneGenerationWithoutElitismEvaluatesFullOffspringPopulation()
    { // Set up the input and exercise the contract under test.
        GenerationalGeneticAlgorithmOptimizer<int> optimizer =
            CreateIntOptimizer(
                new CountingInitializer(0, 1, 2, 3));

        OptimizationResult<int> result =
            RunOneGeneration(
                optimizer,
                populationSize: 4,
                eliteCount: 0);

        Assert.Equal(8L, result.Statistics.Evaluations);
        Assert.Equal(1L, result.Statistics.Iterations);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ElitismCopiesMembersWithoutReevaluation()
    { // Set up the input and exercise the contract under test.
        GenerationalGeneticAlgorithmOptimizer<int> optimizer =
            CreateIntOptimizer(
                new CountingInitializer(0, 1, 2, 3));

        OptimizationResult<int> result =
            RunOneGeneration(
                optimizer,
                populationSize: 4,
                eliteCount: 1);

        Assert.Equal(7L, result.Statistics.Evaluations);
        Assert.Equal(1L, result.Statistics.Iterations);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void OddPopulationSizeIsFilledExactly()
    { // Set up the input and exercise the contract under test.
        GenerationalGeneticAlgorithmOptimizer<int> optimizer =
            CreateIntOptimizer(
                new CountingInitializer(0, 1, 2, 3, 4));

        OptimizationResult<int> result =
            RunOneGeneration(
                optimizer,
                populationSize: 5,
                eliteCount: 0);

        Assert.Equal(10L, result.Statistics.Evaluations);
        Assert.Equal(1L, result.Statistics.Iterations);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ZeroCrossoverProbabilitySkipsCrossover()
    { // Set up the input and exercise the contract under test.
        var optimizer =
            new GenerationalGeneticAlgorithmOptimizer<int>(
                new CountingInitializer(0, 1, 2, 3),
                new FixedParentSelection(),
                new ThrowingCrossover(),
                new NoOpMutation());

        OptimizationResult<int> result =
            optimizer.Optimize(
                new LinearProblem(OptimizationSense.Minimize),
                new GeneticAlgorithmParameters
                { // Supply the configuration values before the constructed object is used.
                    PopulationSize = 4,
                    MaximumGenerations = 1,
                    CrossoverProbability = 0.0,
                    MutationProbability = 0.0
                },
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxIterationsStoppingCriterion(1),
                cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(8L, result.Statistics.Evaluations);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ZeroMutationProbabilitySkipsMutation()
    { // Set up the input and exercise the contract under test.
        var optimizer =
            new GenerationalGeneticAlgorithmOptimizer<int>(
                new CountingInitializer(0, 1, 2, 3),
                new FixedParentSelection(),
                new CountingCrossover(),
                new ThrowingMutation());

        OptimizationResult<int> result =
            optimizer.Optimize(
                new LinearProblem(OptimizationSense.Minimize),
                new GeneticAlgorithmParameters
                { // Supply the configuration values before the constructed object is used.
                    PopulationSize = 4,
                    MaximumGenerations = 1,
                    CrossoverProbability = 1.0,
                    MutationProbability = 0.0
                },
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxIterationsStoppingCriterion(1),
                cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(8L, result.Statistics.Evaluations);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void UnitProbabilitiesInvokeExpectedVariationCounts()
    { // Set up the input and exercise the contract under test.
        var crossover =
            new CountingCrossover();

        var mutation =
            new CountingMutation(
                static value => value - 1);

        var selection =
            new FixedParentSelection();

        var optimizer =
            new GenerationalGeneticAlgorithmOptimizer<int>(
                new CountingInitializer(0, 1, 2, 3),
                selection,
                crossover,
                mutation);

        OptimizationResult<int> result =
            optimizer.Optimize(
                new LinearProblem(OptimizationSense.Minimize),
                new GeneticAlgorithmParameters
                { // Supply the configuration values before the constructed object is used.
                    PopulationSize = 4,
                    MaximumGenerations = 1,
                    CrossoverProbability = 1.0,
                    MutationProbability = 1.0
                },
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxIterationsStoppingCriterion(1),
                cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(4, selection.Calls);
        Assert.Equal(2, crossover.Calls);
        Assert.Equal(4, mutation.Calls);
        Assert.Equal(8L, result.Statistics.Evaluations);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SameSeedProducesSameResult() // Exercise reproducibility when both runs use the same seed.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<int> first =
            RunSeeded(seed: 123456789UL);

        OptimizationResult<int> second =
            RunSeeded(seed: 123456789UL);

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
    public void PopulationOwnsInitializerSnapshots()
    { // Set up the input and exercise the contract under test.
        var initializer =
            new ReusingArrayInitializer();

        var selection =
            new FixedArrayParentSelection();

        var crossover =
            new RecordingArrayCrossover();

        var optimizer =
            new GenerationalGeneticAlgorithmOptimizer<int[]>(
                initializer,
                selection,
                crossover,
                new NoOpArrayMutation());

        _ = optimizer.Optimize(
            new ArrayLinearProblem(),
            new GeneticAlgorithmParameters
            { // Supply the configuration values before the constructed object is used.
                PopulationSize = 4,
                MaximumGenerations = 1,
                CrossoverProbability = 1.0,
                MutationProbability = 0.0
            },
            new ArraySolutionCloner<int>(),
            new MaxIterationsStoppingCriterion(1),
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        int[] observedParents =
            Assert.IsType<int[]>( // Verify that the returned instance has the expected concrete implementation type.
                crossover.FirstObservedParents);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            new[] { 1, 2 }, // Supply the expected value from the fixture's contract.
            observedParents); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void StableIdSupportsTypedFactoryRegistration()
    { // Set up the input and exercise the contract under test.
        GenerationalGeneticAlgorithmOptimizer<int> optimizer =
            CreateIntOptimizer();

        MetaheuristicFactory.Register(
            MetaheuristicAlgorithmIds.GeneticAlgorithm,
            () => optimizer,
            replace: true);

        GenerationalGeneticAlgorithmOptimizer<int> created =
            MetaheuristicFactory.Create< // Resolve the registered optimizer through the production catalog to verify its wiring.
                GenerationalGeneticAlgorithmOptimizer<int>>(
                MetaheuristicAlgorithmIds.GeneticAlgorithm);

        Assert.Same(optimizer, created);
    } // End the scenario after all assertions have been evaluated.

    private static OptimizationResult<int> RunOneGeneration(
        GenerationalGeneticAlgorithmOptimizer<int> optimizer,
        int populationSize,
        int eliteCount) =>
        optimizer.Optimize(
            new LinearProblem(OptimizationSense.Minimize),
            new GeneticAlgorithmParameters
            { // Supply the configuration values before the constructed object is used.
                PopulationSize = populationSize,
                MaximumGenerations = 1,
                CrossoverProbability = 1.0,
                MutationProbability = 0.0,
                EliteCount = eliteCount
            },
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxIterationsStoppingCriterion(1),
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

    private static OptimizationResult<int> RunSeeded(
        ulong seed)
    {
        var optimizer =
            new GenerationalGeneticAlgorithmOptimizer<int>(
                new RandomInitializer(),
                new TournamentGeneticParentSelectionMethod<int>(3),
                new AveragingCrossover(),
                new RandomStepMutation());

        return optimizer.Optimize(
            new LinearProblem(OptimizationSense.Minimize),
            new GeneticAlgorithmParameters
            { // Supply the configuration values before the constructed object is used.
                PopulationSize = 6,
                MaximumGenerations = 3,
                CrossoverProbability = 0.8,
                MutationProbability = 0.7,
                EliteCount = 1
            },
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxIterationsStoppingCriterion(3),
            new OptimizationOptions // Configure run-wide controls without changing the optimization method's parameters.
            { // Supply the configuration values before the constructed object is used.
                Seed = seed // Fix the random stream for repeatable execution of this fixture.
            },
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.
    }

    private static GenerationalGeneticAlgorithmOptimizer<int> CreateIntOptimizer(
        IGeneticPopulationInitializer<int>? initializer = null) =>
        new(
            initializer ??
            new CountingInitializer(0, 1, 2, 3),
            new FixedParentSelection(),
            new CountingCrossover(),
            new NoOpMutation());

    private sealed class LinearProblem :
        IOptimizationProblem<int>
    { // Keep scenario setup and checks for LinearProblem together.
        public LinearProblem(
            OptimizationSense sense) => // Interpret objective comparisons using the caller's direction.
            Sense = sense;

        public OptimizationSense Sense { get; }

        public double Evaluate(
            int solution) =>
            solution;
    } // End the fixture scope for LinearProblem.

    private sealed class CountingInitializer :
        IGeneticPopulationInitializer<int>
    { // Keep scenario setup and checks for CountingInitializer together.
        private readonly int[] _values;
        private int _index;

        public CountingInitializer(
            params int[] values)
        { // Establish the initial state of CountingInitializer.
            _values = values;
        } // Complete CountingInitializer construction after its initialization steps.

        public int Create(
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Assemble the fixture supplied by Create.
            int value =
                _values[_index % _values.Length];

            _index++;

            return value;
        } // Keep fixture construction outside the assertions so the test can focus on the outcome.
    } // End the fixture scope for CountingInitializer.

    private sealed class RandomInitializer :
        IGeneticPopulationInitializer<int>
    { // Keep scenario setup and checks for RandomInitializer together.
        public int Create(
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) => // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            random.NextInt32(-100, 101);
    } // End the fixture scope for RandomInitializer.

    private sealed class FixedParentSelection :
        IGeneticParentSelectionMethod<int>
    { // Keep scenario setup and checks for FixedParentSelection together.
        private int _next;

        public int Calls { get; private set; }

        public int SelectParent(
            IReadOnlyList<GeneticPopulationMember<int>> population,
            OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        {
            int selected =
                _next % Math.Min(2, population.Count);

            _next++;
            Calls++;

            return selected;
        }
    } // End the fixture scope for FixedParentSelection.

    private sealed class CountingCrossover :
        IGeneticCrossoverMethod<int>
    { // Keep scenario setup and checks for CountingCrossover together.
        public int Calls { get; private set; }

        public GeneticOffspringPair<int> Crossover(
            int firstParent,
            int secondParent,
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        {
            Calls++;

            return new GeneticOffspringPair<int>(
                firstParent,
                secondParent);
        }
    } // End the fixture scope for CountingCrossover.

    private sealed class AveragingCrossover :
        IGeneticCrossoverMethod<int>
    { // Keep scenario setup and checks for AveragingCrossover together.
        public GeneticOffspringPair<int> Crossover(
            int firstParent,
            int secondParent,
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        {
            int midpoint =
                (firstParent + secondParent) / 2;

            return new GeneticOffspringPair<int>(
                midpoint,
                firstParent + secondParent - midpoint);
        }
    } // End the fixture scope for AveragingCrossover.

    private sealed class ThrowingCrossover :
        IGeneticCrossoverMethod<int>
    { // Keep scenario setup and checks for ThrowingCrossover together.
        public GeneticOffspringPair<int> Crossover(
            int firstParent,
            int secondParent,
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) => // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Crossover must not be invoked.");
    } // End the fixture scope for ThrowingCrossover.

    private sealed class NoOpMutation :
        IGeneticMutationMethod<int>
    { // Keep scenario setup and checks for NoOpMutation together.
        public int Mutate(
            int solution,
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) => // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            solution;
    } // End the fixture scope for NoOpMutation.

    private sealed class CountingMutation :
        IGeneticMutationMethod<int>
    { // Keep scenario setup and checks for CountingMutation together.
        private readonly Func<int,int> _mutation;

        public CountingMutation(
            Func<int,int> mutation) =>
            _mutation = mutation;

        public int Calls { get; private set; }

        public int Mutate(
            int solution,
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        {
            Calls++;

            return _mutation(solution);
        }
    } // End the fixture scope for CountingMutation.

    private sealed class RandomStepMutation :
        IGeneticMutationMethod<int>
    { // Keep scenario setup and checks for RandomStepMutation together.
        public int Mutate(
            int solution,
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) => // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            solution +
            random.NextInt32(-2, 3);
    } // End the fixture scope for RandomStepMutation.

    private sealed class ThrowingMutation :
        IGeneticMutationMethod<int>
    { // Keep scenario setup and checks for ThrowingMutation together.
        public int Mutate(
            int solution,
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) => // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Mutation must not be invoked.");
    } // End the fixture scope for ThrowingMutation.

    private sealed class ReusingArrayInitializer :
        IGeneticPopulationInitializer<int[]>
    { // Keep scenario setup and checks for ReusingArrayInitializer together.
        private readonly int[] _shared = new int[1];
        private int _next = 1;

        public int[] Create(
            IOptimizationProblem<int[]> problem,
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Assemble the fixture supplied by Create.
            _shared[0] = _next;
            _next++;

            return _shared;
        } // Keep fixture construction outside the assertions so the test can focus on the outcome.
    } // End the fixture scope for ReusingArrayInitializer.

    private sealed class FixedArrayParentSelection :
        IGeneticParentSelectionMethod<int[]>
    { // Keep scenario setup and checks for FixedArrayParentSelection together.
        private int _next;

        public int SelectParent(
            IReadOnlyList<GeneticPopulationMember<int[]>> population,
            OptimizationSense sense, // Interpret objective comparisons using the caller's direction.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        {
            int index =
                _next % 2;

            _next++;

            return index;
        }
    } // End the fixture scope for FixedArrayParentSelection.

    private sealed class RecordingArrayCrossover :
        IGeneticCrossoverMethod<int[]>
    { // Keep scenario setup and checks for RecordingArrayCrossover together.
        public int[]? FirstObservedParents { get; private set; }

        public GeneticOffspringPair<int[]> Crossover(
            int[] firstParent,
            int[] secondParent,
            IOptimizationProblem<int[]> problem,
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        {
            FirstObservedParents ??=
            [
                firstParent[0],
                secondParent[0]
            ];

            return new GeneticOffspringPair<int[]>(
                firstParent,
                secondParent);
        }
    } // End the fixture scope for RecordingArrayCrossover.

    private sealed class NoOpArrayMutation :
        IGeneticMutationMethod<int[]>
    { // Keep scenario setup and checks for NoOpArrayMutation together.
        public int[] Mutate(
            int[] solution,
            IOptimizationProblem<int[]> problem,
            IRandomSource random) => // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            solution;
    } // End the fixture scope for NoOpArrayMutation.

    private sealed class ArrayLinearProblem :
        IOptimizationProblem<int[]>
    { // Keep scenario setup and checks for ArrayLinearProblem together.
        public OptimizationSense Sense =>
            OptimizationSense.Minimize;

        public double Evaluate(
            int[] solution) =>
            solution[0];
    } // End the fixture scope for ArrayLinearProblem.

    private sealed class SequenceRandomSource :
        IRandomSource
    { // Keep scenario setup and checks for SequenceRandomSource together.
        private readonly int[] _values;
        private int _index;

        public SequenceRandomSource(
            params int[] values)
        { // Establish the initial state of SequenceRandomSource.
            _values = values;
        } // Complete SequenceRandomSource construction after its initialization steps.

        public ulong Seed => 0UL;

        public ulong NextUInt64() =>
            (ulong)NextInt32(int.MaxValue);

        public double NextDouble() =>
            0.0;

        public int NextInt32(
            int exclusiveMax)
        {
            if (exclusiveMax <= 0)
                throw new ArgumentOutOfRangeException(nameof(exclusiveMax));

            int raw =
                _values[_index % _values.Length];

            _index++;

            return Math.Abs(raw % exclusiveMax);
        }

        public int NextInt32(
            int inclusiveMin,
            int exclusiveMax)
        {
            if (exclusiveMax <= inclusiveMin)
                throw new ArgumentOutOfRangeException(nameof(exclusiveMax));

            return inclusiveMin +
                NextInt32(exclusiveMax - inclusiveMin);
        }

        public void Fill(
            Span<byte> buffer) =>
            buffer.Clear();
    } // End the fixture scope for SequenceRandomSource.
} // End the fixture scope for GeneticAlgorithmTests.
