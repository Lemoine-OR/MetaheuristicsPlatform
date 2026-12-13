using MetaheuristicsPlatform.Algorithms.ScatterSearch; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class AdvancedScatterSearchTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for AdvancedScatterSearchTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void AdvancedComponentIdsAreStable()
    { // Set up the input and exercise the contract under test.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "ss.refset.update.dynamic-refresh", // Supply the expected value from the fixture's contract.
            ScatterSearchComponentIds.DynamicRefSetRefresh); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "ss.refset.update.two-tier", // Supply the expected value from the fixture's contract.
            ScatterSearchComponentIds.TwoTierRefSetUpdate); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "ss.refset.rebuild.max-min", // Supply the expected value from the fixture's contract.
            ScatterSearchComponentIds.MaxMinRefSetRebuild); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "ss.diversity.minimum-distance", // Supply the expected value from the fixture's contract.
            ScatterSearchComponentIds.MinimumDiversity); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "ss.subsets.glover-types-1-4", // Supply the expected value from the fixture's contract.
            ScatterSearchComponentIds.GloverSubsetTypesOneToFour); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void TwoTierUpdateImprovesQualityTier()
    { // Set up the input and exercise the contract under test.
        var updater =
            new TwoTierScatterSearchReferenceSetUpdateMethod<int>(
                qualityTierSize: 2);

        var referenceSet =
            BuildReferenceSet(
                updater,
                0, 10, 100, 200);

        bool accepted =
            updater.TryUpdate(
                referenceSet,
                Point(5),
                new AbsoluteDistance(),
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                new ImmutableSolutionCloner<int>());

        Assert.True(accepted);
        Assert.Contains(referenceSet.Take(2), point => point.Solution == 0);
        Assert.Contains(referenceSet.Take(2), point => point.Solution == 5);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void TwoTierUpdateCanImproveDiversityTierWithoutImprovingQuality()
    { // Set up the input and exercise the contract under test.
        var updater =
            new TwoTierScatterSearchReferenceSetUpdateMethod<int>(
                qualityTierSize: 2);

        var referenceSet =
            BuildReferenceSet(
                updater,
                0, 10, 100, 200);

        bool accepted =
            updater.TryUpdate(
                referenceSet,
                Point(500),
                new AbsoluteDistance(),
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                new ImmutableSolutionCloner<int>());

        Assert.True(accepted);
        Assert.Contains( // Require the collection or text to contain the expected evidence.
            referenceSet.Skip(2), // Supply the value or collection used by this containment assertion.
            point => point.Solution == 500);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void MinimumDiversityThresholdFiltersQualityTier()
    { // Set up the input and exercise the contract under test.
        var updater =
            new TwoTierScatterSearchReferenceSetUpdateMethod<int>(
                qualityTierSize: 2,
                minimumQualityDistance: 5.0);

        var referenceSet =
            new List<ScatterSearchReferencePoint<int>>();

        updater.Initialize(
            referenceSet,
            new[] // Build the sequence from the typed elements supplied below.
            { // List the values in the order expected by the receiving operation.
                Point(0),
                Point(1),
                Point(10),
                Point(20)
            }, // Complete the ordered fixture data before the next operation.
            referenceSetSize: 3,
            qualityReferenceSetSize: 2,
            new AbsoluteDistance(),
            OptimizationSense.Minimize, // Treat lower objective values as preferable.
            new ImmutableSolutionCloner<int>());

        Assert.Equal(0, referenceSet[0].Solution);
        Assert.Equal(10, referenceSet[1].Solution);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void GloverSubsetFamiliesGenerateRepresentativeTypesOneToFour()
    { // Set up the input and exercise the contract under test.
        var generator =
            new GloverScatterSearchSubsetGenerationMethod<int>(
                OptimizationSense.Minimize);

        var referenceSet =
            Enumerable
                .Range(0, 6)
                .Select(Point)
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        IReadOnlyList<ScatterSearchSubset<int>> subsets =
            generator.Generate(referenceSet);

        Assert.Equal(33, subsets.Count);
        Assert.Contains(subsets, subset => subset.Members.Count == 2);
        Assert.Contains(subsets, subset => subset.Members.Count == 3);
        Assert.Contains(subsets, subset => subset.Members.Count == 4);
        Assert.Contains(subsets, subset => subset.Members.Count == 5);
        Assert.Contains(subsets, subset => subset.Members.Count == 6);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void MaxMinRebuildPreservesQualityTierAndRefreshesDiversityTier()
    { // Set up the input and exercise the contract under test.
        var rebuilder =
            new MaxMinScatterSearchReferenceSetRebuildingMethod<int>();

        var referenceSet =
            new List<ScatterSearchReferencePoint<int>>
            { // Supply the configuration values before the constructed object is used.
                Point(0),
                Point(1),
                Point(10),
                Point(20)
            };

        bool rebuilt =
            rebuilder.TryRebuild(
                referenceSet,
                new[] // Build the sequence from the typed elements supplied below.
                { // List the values in the order expected by the receiving operation.
                    Point(50),
                    Point(100),
                    Point(200)
                }, // Complete the ordered fixture data before the next operation.
                qualityReferenceSetSize: 2,
                new AbsoluteDistance(),
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                new ImmutableSolutionCloner<int>());

        Assert.True(rebuilt);
        Assert.Equal(0, referenceSet[0].Solution);
        Assert.Equal(1, referenceSet[1].Solution);
        Assert.Contains(referenceSet.Skip(2), point => point.Solution == 200);
        Assert.All(referenceSet.Skip(2), point => Assert.True(point.IsNew));
        Assert.All(referenceSet.Take(2), point => Assert.False(point.IsNew));
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DynamicRefreshCombinesNewReferenceSolutionBeforeStaleScheduleContinues()
    { // Set up the input and exercise the contract under test.
        var combinationCalls =
            new List<int[]>();

        int combinationCall = 0;

        var combination =
            new DelegateScatterSearchSolutionCombinationMethod<int>(
                (subset, problem, random) =>
                { // Keep the callback's work scoped to the current invocation.
                    combinationCalls.Add(
                        subset.Members
                            .Select(static point => point.Solution)
                            .ToArray());

                    combinationCall++;

                    return combinationCall == 1
                        ? new[] { -1 }
                        : new[] { 1000 };
                });

        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new ScatterSearchOptimizer<int>(
                new QueueDiversification(0, 10, 20, 30),
                improvement: null,
                new ClassicalScatterSearchReferenceSetUpdateMethod<int>(),
                new PairwiseNewScatterSearchSubsetGenerationMethod<int>(),
                combination,
                new AbsoluteDistance(),
                referenceSetRebuilding: null);

        _ = optimizer.Optimize(
            new MinProblem(),
            new ScatterSearchParameters
            { // Supply the configuration values before the constructed object is used.
                DiversificationPopulationSize = 4,
                ReferenceSetSize = 3,
                QualityReferenceSetSize = 2,
                MaximumIterations = 5, // Bound the number of search updates this fixture can run.
                ReferenceSetRefreshMode =
                    ScatterSearchReferenceSetRefreshMode.DynamicImmediate
            }, // Keep the completed fixture settings together as one input.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.True(combinationCalls.Count >= 2);
        Assert.Contains(-1, combinationCalls[1]);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DiversityReplacementExcludesTheMemberBeingReplaced()
    { // Set up the input and exercise the contract under test.
        var updater =
            new TwoTierScatterSearchReferenceSetUpdateMethod<int>(
                qualityTierSize: 2);

        var referenceSet =
            BuildReferenceSet(
                updater,
                0, 10, 100, 200);

        bool accepted =
            updater.TryUpdate(
                referenceSet,
                Point(105),
                new AbsoluteDistance(),
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                new ImmutableSolutionCloner<int>());

        Assert.True(accepted);
        Assert.DoesNotContain(
            referenceSet.Skip(2),
            point => point.Solution == 100);
        Assert.Contains( // Require the collection or text to contain the expected evidence.
            referenceSet.Skip(2), // Supply the value or collection used by this containment assertion.
            point => point.Solution == 105);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void RebuildPreservesBestQualityMembersRegardlessOfStorageOrder()
    { // Set up the input and exercise the contract under test.
        var rebuilder =
            new MaxMinScatterSearchReferenceSetRebuildingMethod<int>();

        var referenceSet =
            new List<ScatterSearchReferencePoint<int>>
            { // Supply the configuration values before the constructed object is used.
                Point(50),
                Point(0),
                Point(100),
                Point(10)
            };

        bool rebuilt =
            rebuilder.TryRebuild(
                referenceSet,
                new[] // Build the sequence from the typed elements supplied below.
                { // List the values in the order expected by the receiving operation.
                    Point(200),
                    Point(300),
                    Point(400)
                }, // Complete the ordered fixture data before the next operation.
                qualityReferenceSetSize: 2,
                new AbsoluteDistance(),
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                new ImmutableSolutionCloner<int>());

        Assert.True(rebuilt);
        Assert.Equal(0, referenceSet[0].Solution);
        Assert.Equal(10, referenceSet[1].Solution);
        Assert.All( // Apply the property being tested to every returned element.
            referenceSet.Take(2),
            point => Assert.False(point.IsNew));
    } // End the scenario after all assertions have been evaluated.
    private static List<ScatterSearchReferencePoint<int>> BuildReferenceSet(
        IScatterSearchReferenceSetUpdateMethod<int> updater,
        params int[] values)
    { // Prepare the local state needed to produce the result of BuildReferenceSet.
        var referenceSet =
            new List<ScatterSearchReferencePoint<int>>();

        updater.Initialize(
            referenceSet,
            values.Select(Point).ToArray(),
            referenceSetSize: values.Length,
            qualityReferenceSetSize: 2,
            new AbsoluteDistance(),
            OptimizationSense.Minimize, // Treat lower objective values as preferable.
            new ImmutableSolutionCloner<int>());

        return referenceSet;
    } // End BuildReferenceSet after resolving its result or failure path.

    private static ScatterSearchReferencePoint<int> Point(
        int value) =>
        new(
            value,
            value,
            isNew: true);

    private sealed class AbsoluteDistance :
        IScatterSearchDistance<int>
    { // Keep scenario setup and checks for AbsoluteDistance together.
        public double Distance(
            in int left,
            in int right) =>
            Math.Abs(left - right);
    } // End the fixture scope for AbsoluteDistance.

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
} // End the fixture scope for AdvancedScatterSearchTests.
