using MetaheuristicsPlatform.Algorithms.ScatterSearch; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class ScatterSearchTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for ScatterSearchTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void StableIdIsCanonicalAndCatalogReady()
    { // Set up the input and exercise the contract under test.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            CreateOptimizer(
                new QueueDiversification(0, 1, 5, 10),
                static subset =>
                    new[] { Average(subset) });

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "scatter-search-marti-laguna-glover-2006", // Supply the expected value from the fixture's contract.
            optimizer.Descriptor.Id); // Read the stable identifier advertised by the implementation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "10.1016/j.ejor.2004.08.004", // Supply the expected value from the fixture's contract.
            ScatterSearchReferences.MartiLagunaGlover2006.Doi); // Read the observed result to compare against the expectation.

        MetaheuristicCatalogEntry metadata =
            MetaheuristicCatalog.GetRequired(
                optimizer.Descriptor.Id); // Read the stable identifier advertised by the implementation.

        Assert.True(metadata.RequiresComposition);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void InitialReferenceSetBlendsQualityAndMaxMinDiversity()
    { // Set up the input and exercise the contract under test.
        var updater =
            new ClassicalScatterSearchReferenceSetUpdateMethod<int>();

        var population = // Allocate storage for the parent population before filling its entries.
            new[] // Construct the value that holds the parent population.
            { // List the values in the order expected by the receiving operation.
                Point(0), // Compute the parent population using the operation and inputs below.
                Point(1), // Compute the parent population using the operation and inputs below.
                Point(2), // Compute the parent population using the operation and inputs below.
                Point(10), // Compute the parent population using the operation and inputs below.
                Point(11) // Compute the parent population using the operation and inputs below.
            }; // Complete the ordered fixture data before the next operation.

        var referenceSet =
            new List<ScatterSearchReferencePoint<int>>();

        updater.Initialize(
            referenceSet,
            population, // Use the parent population when building the requested state or component.
            referenceSetSize: 3,
            qualityReferenceSetSize: 2,
            new AbsoluteDistance(),
            OptimizationSense.Minimize, // Treat lower objective values as preferable.
            new ImmutableSolutionCloner<int>());

        Assert.Equal(3, referenceSet.Count);
        Assert.Contains(referenceSet, point => point.Solution == 0);
        Assert.Contains(referenceSet, point => point.Solution == 1);
        Assert.Contains(referenceSet, point => point.Solution == 11);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void PairwiseSubsetGenerationUsesAtLeastOneNewReferencePoint()
    { // Set up the input and exercise the contract under test.
        var generator =
            new PairwiseNewScatterSearchSubsetGenerationMethod<int>();

        var referenceSet =
            new[] // Build the sequence from the typed elements supplied below.
            { // List the values in the order expected by the receiving operation.
                new ScatterSearchReferencePoint<int>(0, 0, false),
                new ScatterSearchReferencePoint<int>(1, 1, false),
                new ScatterSearchReferencePoint<int>(2, 2, true)
            }; // Complete the ordered fixture data before the next operation.

        IReadOnlyList<ScatterSearchSubset<int>> subsets =
            generator.Generate(referenceSet);

        Assert.Equal(2, subsets.Count);
        Assert.All( // Apply the property being tested to every returned element.
            subsets,
            subset =>
                Assert.Contains( // Require the collection or text to contain the expected evidence.
                    subset.Members, // Supply the value or collection used by this containment assertion.
                    member => member.Solution == 2));
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void StrictlyBetterDistinctCandidateReplacesWorstReferencePoint()
    { // Set up the input and exercise the contract under test.
        var updater =
            new ClassicalScatterSearchReferenceSetUpdateMethod<int>();

        var referenceSet =
            new List<ScatterSearchReferencePoint<int>>
            { // Supply the configuration values before the constructed object is used.
                Point(1),
                Point(5),
                Point(9)
            };

        bool accepted =
            updater.TryUpdate(
                referenceSet,
                Point(3),
                new AbsoluteDistance(),
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                new ImmutableSolutionCloner<int>());

        Assert.True(accepted);
        Assert.DoesNotContain(referenceSet, point => point.Solution == 9);
        Assert.Contains(referenceSet, point => point.Solution == 3);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DuplicateCandidateIsRejectedEvenWhenObjectiveMatches()
    { // Set up the input and exercise the contract under test.
        var updater =
            new ClassicalScatterSearchReferenceSetUpdateMethod<int>();

        var referenceSet =
            new List<ScatterSearchReferencePoint<int>>
            { // Supply the configuration values before the constructed object is used.
                Point(1),
                Point(5),
                Point(9)
            };

        bool accepted =
            updater.TryUpdate(
                referenceSet,
                Point(1),
                new AbsoluteDistance(),
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                new ImmutableSolutionCloner<int>());

        Assert.False(accepted);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ReferenceSetUpdateMirrorsMaximization()
    { // Set up the input and exercise the contract under test.
        var updater =
            new ClassicalScatterSearchReferenceSetUpdateMethod<int>();

        var referenceSet =
            new List<ScatterSearchReferencePoint<int>>
            { // Supply the configuration values before the constructed object is used.
                Point(1),
                Point(5),
                Point(9)
            };

        bool accepted =
            updater.TryUpdate(
                referenceSet,
                Point(7),
                new AbsoluteDistance(),
                OptimizationSense.Maximize, // Treat higher objective values as preferable.
                new ImmutableSolutionCloner<int>());

        Assert.True(accepted);
        Assert.DoesNotContain(referenceSet, point => point.Solution == 1);
        Assert.Contains(referenceSet, point => point.Solution == 7);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void OptimizerRunsDiversifyCombineImproveUpdateLifecycle()
    { // Set up the input and exercise the contract under test.
        var trace =
            new List<string>();

        var diversification =
            new TraceDiversification(
                trace,
                0, 2, 8, 10);

        var improvement =
            new TraceImprovement(trace);

        var combination =
            new DelegateScatterSearchSolutionCombinationMethod<int>(
                (subset, problem, random) =>
                { // Keep the callback's work scoped to the current invocation.
                    trace.Add("combine");
                    return new[] { Average(subset) };
                });

        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new ScatterSearchOptimizer<int>(
                diversification,
                improvement,
                new ClassicalScatterSearchReferenceSetUpdateMethod<int>(),
                new PairwiseNewScatterSearchSubsetGenerationMethod<int>(),
                combination,
                new AbsoluteDistance());

        OptimizationResult<int> result = // Retain the integer optimization result for the assertions that follow.
            optimizer.Optimize( // Exercise the configured search through its usual entry point.
                new MinProblem(),
                new ScatterSearchParameters
                { // Supply the configuration values before the constructed object is used.
                    DiversificationPopulationSize = 4,
                    ReferenceSetSize = 3,
                    QualityReferenceSetSize = 2,
                    MaximumIterations = 3 // Bound the number of search updates this fixture can run.
                }, // Keep the completed fixture settings together as one input.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
                cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Contains("diversify", trace);
        Assert.Contains("improve", trace);
        Assert.Contains("combine", trace);
        Assert.True(result.Statistics.Evaluations >= 4);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void StableReferenceSetTerminatesWithoutBurningMaximumIterations()
    { // Set up the input and exercise the contract under test.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            CreateOptimizer(
                new QueueDiversification(0, 2, 8, 10),
                static subset =>
                    new[] { 100 + Average(subset) });

        OptimizationResult<int> result = // Retain the integer optimization result for the assertions that follow.
            optimizer.Optimize( // Exercise the configured search through its usual entry point.
                new MinProblem(),
                new ScatterSearchParameters
                { // Supply the configuration values before the constructed object is used.
                    DiversificationPopulationSize = 4,
                    ReferenceSetSize = 3,
                    QualityReferenceSetSize = 2,
                    MaximumIterations = 50 // Bound the number of search updates this fixture can run.
                }, // Keep the completed fixture settings together as one input.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
                cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "ReferenceSetStable", // Supply the expected value from the fixture's contract.
            result.StopDecision.Criterion); // Read the observed result to compare against the expectation.

        Assert.True(result.Statistics.Iterations < 50);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void CombinationAliasingCannotMutateReferenceSetThroughImprovement()
    { // Set up the input and exercise the contract under test.
        var shared =
            new MutableBox(10);

        var diversification =
            new BoxDiversification(
                new MutableBox(0),
                new MutableBox(5),
                shared);

        var combination =
            new DelegateScatterSearchSolutionCombinationMethod<MutableBox>(
                (subset, problem, random) =>
                    new[] { subset.Members[0].Solution });

        int improvementCallCount = 0; // Track the improvement call count separately from the candidate data.

        var improvement =
            new DelegateScatterSearchImprovementMethod<MutableBox>(
                (ref MutableBox candidate,
                 IOptimizationProblem<MutableBox> problem,
                 IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
                 CancellationToken cancellationToken) => // Receive the cancellation signal owned by the caller.
                { // Keep the callback's work scoped to the current invocation.
                    cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.
                    improvementCallCount++; // Advance the improvement call count before processing the next candidate.

                    // The first three calls improve the diversified population.
                    // Mutate only a later, combined candidate so this test isolates
                    // the combination-aliasing invariant.
                    if (improvementCallCount > 3)
                        candidate.Value = 1000;
                });

        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new ScatterSearchOptimizer<MutableBox>(
                diversification,
                improvement,
                new ClassicalScatterSearchReferenceSetUpdateMethod<MutableBox>(),
                new PairwiseNewScatterSearchSubsetGenerationMethod<MutableBox>(),
                combination,
                new BoxDistance());

        _ = optimizer.Optimize(
            new BoxMinProblem(),
            new ScatterSearchParameters
            { // Supply the configuration values before the constructed object is used.
                DiversificationPopulationSize = 3,
                ReferenceSetSize = 2,
                QualityReferenceSetSize = 1,
                MaximumIterations = 1 // Bound the number of search updates this fixture can run.
            }, // Keep the completed fixture settings together as one input.
            new BoxCloner(),
            new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        // The original object handed to diversification must never become a RefSet alias.
        Assert.Equal(10, shared.Value);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void InvalidParametersAreRejected()
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new ScatterSearchParameters
            { // Supply the configuration values before the constructed object is used.
                DiversificationPopulationSize = 1,
                ReferenceSetSize = 2,
                QualityReferenceSetSize = 1
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new ScatterSearchParameters
            { // Supply the configuration values before the constructed object is used.
                DiversificationPopulationSize = 10,
                ReferenceSetSize = 4,
                QualityReferenceSetSize = 4
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new ScatterSearchParameters
            { // Supply the configuration values before the constructed object is used.
                DiversificationPopulationSize = 10,
                ReferenceSetSize = 4,
                QualityReferenceSetSize = 2,
                MaximumIterations = 0 // Bound the number of search updates this fixture can run.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void NonFiniteDistanceIsRejected()
    { // Set up the input and exercise the contract under test.
        var updater =
            new ClassicalScatterSearchReferenceSetUpdateMethod<int>();

        var population = // Allocate storage for the parent population before filling its entries.
            new[] // Construct the value that holds the parent population.
            { // List the values in the order expected by the receiving operation.
                Point(0), // Compute the parent population using the operation and inputs below.
                Point(1), // Compute the parent population using the operation and inputs below.
                Point(2) // Compute the parent population using the operation and inputs below.
            }; // Complete the ordered fixture data before the next operation.

        Assert.Throws<InvalidOperationException>(() =>
            updater.Initialize(
                new List<ScatterSearchReferencePoint<int>>(),
                population, // Use the parent population when building the requested state or component.
                2,
                1,
                new NonFiniteDistance(),
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                new ImmutableSolutionCloner<int>()));
    } // End the scenario after all assertions have been evaluated.

    private static ScatterSearchOptimizer<int> CreateOptimizer(
        IScatterSearchDiversificationGenerationMethod<int> diversification,
        Func<ScatterSearchSubset<int>,IEnumerable<int>> combination) =>
        new(
            diversification,
            new DelegateScatterSearchSolutionCombinationMethod<int>(
                (subset, problem, random) =>
                    combination(subset)),
            new AbsoluteDistance());

    private static ScatterSearchReferencePoint<int> Point(
        int value) =>
        new(
            value,
            value,
            true);

    private static int Average(
        ScatterSearchSubset<int> subset) =>
        (int)Math.Round(
            subset.Members.Average(
                static point => point.Solution),
            MidpointRounding.AwayFromZero);

    private sealed class MinProblem :
        IOptimizationProblem<int>
    { // Keep scenario setup and checks for MinProblem together.
        public OptimizationSense Sense =>
            OptimizationSense.Minimize;

        public double Evaluate(
            int solution) =>
            solution;
    } // End the fixture scope for MinProblem.

    private sealed class QueueDiversification :
        IScatterSearchDiversificationGenerationMethod<int>
    { // Keep scenario setup and checks for QueueDiversification together.
        private readonly Queue<int> _values;

        public QueueDiversification(
            params int[] values) =>
            _values = // Update the coordinate values for the current search step.
                new Queue<int>(values);

        public int Generate(
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) => // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            _values.Dequeue();
    } // End the fixture scope for QueueDiversification.

    private sealed class TraceDiversification :
        IScatterSearchDiversificationGenerationMethod<int>
    { // Keep scenario setup and checks for TraceDiversification together.
        private readonly List<string> _trace;
        private readonly Queue<int> _values;

        public TraceDiversification(
            List<string> trace,
            params int[] values)
        { // Establish the initial state of TraceDiversification.
            _trace = trace;
            _values = // Update the coordinate values for the current search step.
                new Queue<int>(values);
        } // Complete TraceDiversification construction after its initialization steps.

        public int Generate(
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Prepare the local state needed to produce the result of Generate.
            _trace.Add("diversify");
            return _values.Dequeue();
        } // End Generate after resolving its result or failure path.
    } // End the fixture scope for TraceDiversification.

    private sealed class TraceImprovement :
        IScatterSearchImprovementMethod<int>
    { // Keep scenario setup and checks for TraceImprovement together.
        private readonly List<string> _trace;

        public TraceImprovement(
            List<string> trace) =>
            _trace = trace;

        public void Improve(
            ref int solution, // Permit the fixture operation to update the integer solution in place.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
        { // Limit intermediate state for Improve to the current operation.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.
            _trace.Add("improve");
        } // Return control to the caller after Improve completes.
    } // End the fixture scope for TraceImprovement.

    private sealed class AbsoluteDistance :
        IScatterSearchDistance<int>
    { // Keep scenario setup and checks for AbsoluteDistance together.
        public double Distance(
            in int left,
            in int right) =>
            Math.Abs(left - right);
    } // End the fixture scope for AbsoluteDistance.

    private sealed class NonFiniteDistance :
        IScatterSearchDistance<int>
    { // Keep scenario setup and checks for NonFiniteDistance together.
        public double Distance(
            in int left,
            in int right) =>
            double.NaN;
    } // End the fixture scope for NonFiniteDistance.

    private sealed class MutableBox
    { // Keep scenario setup and checks for MutableBox together.
        public MutableBox(int value) =>
            Value = value;

        public int Value { get; set; }
    } // End the fixture scope for MutableBox.

    private sealed class BoxMinProblem :
        IOptimizationProblem<MutableBox>
    { // Keep scenario setup and checks for BoxMinProblem together.
        public OptimizationSense Sense =>
            OptimizationSense.Minimize;

        public double Evaluate(
            MutableBox solution) =>
            solution.Value;
    } // End the fixture scope for BoxMinProblem.

    private sealed class BoxCloner :
        ISolutionCloner<MutableBox>
    { // Keep scenario setup and checks for BoxCloner together.
        public MutableBox Clone(
            MutableBox solution) =>
            new(solution.Value);
    } // End the fixture scope for BoxCloner.

    private sealed class BoxDiversification :
        IScatterSearchDiversificationGenerationMethod<MutableBox>
    { // Keep scenario setup and checks for BoxDiversification together.
        private readonly Queue<MutableBox> _values;

        public BoxDiversification(
            params MutableBox[] values) =>
            _values = // Update the coordinate values for the current search step.
                new Queue<MutableBox>(values);

        public MutableBox Generate(
            IOptimizationProblem<MutableBox> problem,
            IRandomSource random) => // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            _values.Dequeue();
    } // End the fixture scope for BoxDiversification.

    private sealed class BoxDistance :
        IScatterSearchDistance<MutableBox>
    { // Keep scenario setup and checks for BoxDistance together.
        public double Distance(
            in MutableBox left,
            in MutableBox right) =>
            Math.Abs(left.Value - right.Value);
    } // End the fixture scope for BoxDistance.
} // End the fixture scope for ScatterSearchTests.
