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
            new TwoTierScatterSearchReferenceSetUpdateMethod<int>( // Construct the value used for updater before invoking its consumers.
                qualityTierSize: 2); // Set the quality tier size input explicitly for TwoTierScatterSearchReferenceSetUpdateMethod<int>.

        var referenceSet =
            BuildReferenceSet( // Compute reference set from the inputs supplied in the following call.
                updater,
                0, 10, 100, 200); // Use this fixed numeric input at argument 2 of BuildReferenceSet.

        bool accepted =
            updater.TryUpdate( // Compute accepted from the inputs supplied in the following call.
                referenceSet,
                Point(5), // Use the value computed by Point as an input to TryUpdate.
                new AbsoluteDistance(),
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                new ImmutableSolutionCloner<int>());

        Assert.True(accepted); // Require the predicate for this scenario to hold.
        Assert.Contains(referenceSet.Take(2), point => point.Solution == 0); // Require the expected evidence within the returned sequence or text.
        Assert.Contains(referenceSet.Take(2), point => point.Solution == 5); // Require the expected evidence within the returned sequence or text.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void TwoTierUpdateCanImproveDiversityTierWithoutImprovingQuality()
    { // Set up the input and exercise the contract under test.
        var updater =
            new TwoTierScatterSearchReferenceSetUpdateMethod<int>( // Construct the value used for updater before invoking its consumers.
                qualityTierSize: 2); // Set the quality tier size input explicitly for TwoTierScatterSearchReferenceSetUpdateMethod<int>.

        var referenceSet =
            BuildReferenceSet( // Compute reference set from the inputs supplied in the following call.
                updater,
                0, 10, 100, 200); // Use this fixed numeric input at argument 2 of BuildReferenceSet.

        bool accepted =
            updater.TryUpdate( // Compute accepted from the inputs supplied in the following call.
                referenceSet,
                Point(500), // Use the value computed by Point as an input to TryUpdate.
                new AbsoluteDistance(),
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                new ImmutableSolutionCloner<int>());

        Assert.True(accepted); // Require the predicate for this scenario to hold.
        Assert.Contains( // Require the collection or text to contain the expected evidence.
            referenceSet.Skip(2), // Supply the value or collection used by this containment assertion.
            point => point.Solution == 500);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void MinimumDiversityThresholdFiltersQualityTier()
    { // Set up the input and exercise the contract under test.
        var updater =
            new TwoTierScatterSearchReferenceSetUpdateMethod<int>( // Construct the value used for updater before invoking its consumers.
                qualityTierSize: 2, // Set the quality tier size input explicitly for TwoTierScatterSearchReferenceSetUpdateMethod<int>.
                minimumQualityDistance: 5.0); // Set the minimum quality distance input explicitly for TwoTierScatterSearchReferenceSetUpdateMethod<int>.

        var referenceSet =
            new List<ScatterSearchReferencePoint<int>>(); // Construct the value used for reference set before invoking its consumers.

        updater.Initialize(
            referenceSet,
            new[] // Build the sequence from the typed elements supplied below.
            { // List the values in the order expected by the receiving operation.
                Point(0),
                Point(1),
                Point(10),
                Point(20)
            }, // Complete the ordered fixture data before the next operation.
            referenceSetSize: 3, // Set the reference set size input explicitly for Initialize.
            qualityReferenceSetSize: 2, // Set the quality reference set size input explicitly for Initialize.
            new AbsoluteDistance(),
            OptimizationSense.Minimize, // Treat lower objective values as preferable.
            new ImmutableSolutionCloner<int>());

        Assert.Equal(0, referenceSet[0].Solution); // Compare the observed result with the fixture's expectation.
        Assert.Equal(10, referenceSet[1].Solution); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void GloverSubsetFamiliesGenerateRepresentativeTypesOneToFour()
    { // Set up the input and exercise the contract under test.
        var generator =
            new GloverScatterSearchSubsetGenerationMethod<int>( // Construct the value used for generator before invoking its consumers.
                OptimizationSense.Minimize);

        var referenceSet =
            Enumerable
                .Range(0, 6)
                .Select(Point)
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        IReadOnlyList<ScatterSearchSubset<int>> subsets =
            generator.Generate(referenceSet);

        Assert.Equal(33, subsets.Count); // Compare the observed result with the fixture's expectation.
        Assert.Contains(subsets, subset => subset.Members.Count == 2); // Require the expected evidence within the returned sequence or text.
        Assert.Contains(subsets, subset => subset.Members.Count == 3); // Require the expected evidence within the returned sequence or text.
        Assert.Contains(subsets, subset => subset.Members.Count == 4); // Require the expected evidence within the returned sequence or text.
        Assert.Contains(subsets, subset => subset.Members.Count == 5); // Require the expected evidence within the returned sequence or text.
        Assert.Contains(subsets, subset => subset.Members.Count == 6); // Require the expected evidence within the returned sequence or text.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void MaxMinRebuildPreservesQualityTierAndRefreshesDiversityTier()
    { // Set up the input and exercise the contract under test.
        var rebuilder =
            new MaxMinScatterSearchReferenceSetRebuildingMethod<int>(); // Construct the value used for rebuilder before invoking its consumers.

        var referenceSet =
            new List<ScatterSearchReferencePoint<int>> // Construct the value used for reference set before invoking its consumers.
            { // Supply the configuration values before the constructed object is used.
                Point(0),
                Point(1),
                Point(10),
                Point(20)
            }; // Complete the initialized value before exposing it to subsequent work.

        bool rebuilt =
            rebuilder.TryRebuild( // Compute rebuilt from the inputs supplied in the following call.
                referenceSet,
                new[] // Build the sequence from the typed elements supplied below.
                { // List the values in the order expected by the receiving operation.
                    Point(50),
                    Point(100),
                    Point(200)
                }, // Complete the ordered fixture data before the next operation.
                qualityReferenceSetSize: 2, // Set the quality reference set size input explicitly for TryRebuild.
                new AbsoluteDistance(),
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                new ImmutableSolutionCloner<int>());

        Assert.True(rebuilt); // Require the predicate for this scenario to hold.
        Assert.Equal(0, referenceSet[0].Solution); // Compare the observed result with the fixture's expectation.
        Assert.Equal(1, referenceSet[1].Solution); // Compare the observed result with the fixture's expectation.
        Assert.Contains(referenceSet.Skip(2), point => point.Solution == 200); // Require the expected evidence within the returned sequence or text.
        Assert.All(referenceSet.Skip(2), point => Assert.True(point.IsNew));
        Assert.All(referenceSet.Take(2), point => Assert.False(point.IsNew));
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DynamicRefreshCombinesNewReferenceSolutionBeforeStaleScheduleContinues()
    { // Set up the input and exercise the contract under test.
        var combinationCalls =
            new List<int[]>(); // Construct the value used for combination calls before invoking its consumers.

        int combinationCall = 0;

        var combination =
            new DelegateScatterSearchSolutionCombinationMethod<int>( // Construct the value used for combination before invoking its consumers.
                (subset, problem, random) => // Supply a callback that the enclosing operation invokes with its current input.
                { // Keep the callback's work scoped to the current invocation.
                    combinationCalls.Add(
                        subset.Members // Use the value computed by ToArray as an input to Add.
                            .Select(static point => point.Solution)
                            .ToArray());

                    combinationCall++;

                    return combinationCall == 1 // Choose the caller-visible result according to the condition below.
                        ? new[] { -1 } // Use this value when the preceding condition holds.
                        : new[] { 1000 }; // Use this alternative when the preceding condition fails.
                }); // Finish supplying the callback before returning from the enclosing call.

        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new ScatterSearchOptimizer<int>( // Construct the value used for optimizer before invoking its consumers.
                new QueueDiversification(0, 10, 20, 30),
                improvement: null, // Set the improvement input explicitly for ScatterSearchOptimizer<int>.
                new ClassicalScatterSearchReferenceSetUpdateMethod<int>(),
                new PairwiseNewScatterSearchSubsetGenerationMethod<int>(),
                combination,
                new AbsoluteDistance(),
                referenceSetRebuilding: null); // Set the reference set rebuilding input explicitly for ScatterSearchOptimizer<int>.

        _ = optimizer.Optimize( // Replace the  with the value returned by Optimize.
            new MinProblem(),
            new ScatterSearchParameters
            { // Supply the configuration values before the constructed object is used.
                DiversificationPopulationSize = 4, // Set the constructed object's diversification population size before using it.
                ReferenceSetSize = 3, // Set the constructed object's reference set size before using it.
                QualityReferenceSetSize = 2, // Set the constructed object's quality reference set size before using it.
                MaximumIterations = 5, // Bound the number of search updates this fixture can run.
                ReferenceSetRefreshMode = // Set the constructed object's reference set refresh mode before using it.
                    ScatterSearchReferenceSetRefreshMode.DynamicImmediate
            }, // Keep the completed fixture settings together as one input.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.True(combinationCalls.Count >= 2); // Require the predicate for this scenario to hold.
        Assert.Contains(-1, combinationCalls[1]); // Require the expected evidence within the returned sequence or text.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DiversityReplacementExcludesTheMemberBeingReplaced()
    { // Set up the input and exercise the contract under test.
        var updater =
            new TwoTierScatterSearchReferenceSetUpdateMethod<int>( // Construct the value used for updater before invoking its consumers.
                qualityTierSize: 2); // Set the quality tier size input explicitly for TwoTierScatterSearchReferenceSetUpdateMethod<int>.

        var referenceSet =
            BuildReferenceSet( // Compute reference set from the inputs supplied in the following call.
                updater,
                0, 10, 100, 200); // Use this fixed numeric input at argument 2 of BuildReferenceSet.

        bool accepted =
            updater.TryUpdate( // Compute accepted from the inputs supplied in the following call.
                referenceSet,
                Point(105), // Use the value computed by Point as an input to TryUpdate.
                new AbsoluteDistance(),
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                new ImmutableSolutionCloner<int>());

        Assert.True(accepted); // Require the predicate for this scenario to hold.
        Assert.DoesNotContain( // Check that the excluded evidence is absent from the returned sequence or text.
            referenceSet.Skip(2), // Use the value computed by Skip as an input to DoesNotContain.
            point => point.Solution == 100);
        Assert.Contains( // Require the collection or text to contain the expected evidence.
            referenceSet.Skip(2), // Supply the value or collection used by this containment assertion.
            point => point.Solution == 105);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void RebuildPreservesBestQualityMembersRegardlessOfStorageOrder()
    { // Set up the input and exercise the contract under test.
        var rebuilder =
            new MaxMinScatterSearchReferenceSetRebuildingMethod<int>(); // Construct the value used for rebuilder before invoking its consumers.

        var referenceSet =
            new List<ScatterSearchReferencePoint<int>> // Construct the value used for reference set before invoking its consumers.
            { // Supply the configuration values before the constructed object is used.
                Point(50),
                Point(0),
                Point(100),
                Point(10)
            }; // Complete the initialized value before exposing it to subsequent work.

        bool rebuilt =
            rebuilder.TryRebuild( // Compute rebuilt from the inputs supplied in the following call.
                referenceSet,
                new[] // Build the sequence from the typed elements supplied below.
                { // List the values in the order expected by the receiving operation.
                    Point(200),
                    Point(300),
                    Point(400)
                }, // Complete the ordered fixture data before the next operation.
                qualityReferenceSetSize: 2, // Set the quality reference set size input explicitly for TryRebuild.
                new AbsoluteDistance(),
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                new ImmutableSolutionCloner<int>());

        Assert.True(rebuilt); // Require the predicate for this scenario to hold.
        Assert.Equal(0, referenceSet[0].Solution); // Compare the observed result with the fixture's expectation.
        Assert.Equal(10, referenceSet[1].Solution); // Compare the observed result with the fixture's expectation.
        Assert.All( // Apply the property being tested to every returned element.
            referenceSet.Take(2), // Use the value computed by Take as an input to All.
            point => Assert.False(point.IsNew));
    } // End the scenario after all assertions have been evaluated.
    private static List<ScatterSearchReferencePoint<int>> BuildReferenceSet(
        IScatterSearchReferenceSetUpdateMethod<int> updater, // Receive the updater through the IScatterSearchReferenceSetUpdateMethod<int> contract.
        params int[] values) // Use the coordinate values supplied by the caller.
    { // Prepare the local state needed to produce the result of BuildReferenceSet.
        var referenceSet =
            new List<ScatterSearchReferencePoint<int>>(); // Construct the value used for reference set before invoking its consumers.

        updater.Initialize(
            referenceSet,
            values.Select(Point).ToArray(), // Use the value computed by ToArray as an input to Initialize.
            referenceSetSize: values.Length, // Set the reference set size input explicitly for Initialize.
            qualityReferenceSetSize: 2, // Set the quality reference set size input explicitly for Initialize.
            new AbsoluteDistance(),
            OptimizationSense.Minimize, // Treat lower objective values as preferable.
            new ImmutableSolutionCloner<int>());

        return referenceSet; // Pass the resulting reference set back to the caller.
    } // End BuildReferenceSet after resolving its result or failure path.

    private static ScatterSearchReferencePoint<int> Point(
        int value) => // Receive the value through the int contract.
        new( // Assemble the target-typed result using the ordered inputs below.
            value,
            value,
            isNew: true); // Set the is new input explicitly for the target-typed constructor.

    private sealed class AbsoluteDistance :
        IScatterSearchDistance<int>
    { // Keep scenario setup and checks for AbsoluteDistance together.
        public double Distance(
            in int left, // Receive the left through the int contract.
            in int right) => // Receive the right through the int contract.
            Math.Abs(left - right); // Use the magnitude so the sign does not affect this quantity.
    } // End the fixture scope for AbsoluteDistance.

    private sealed class MinProblem :
        IOptimizationProblem<int>
    { // Keep scenario setup and checks for MinProblem together.
        public OptimizationSense Sense =>
            OptimizationSense.Minimize;

        public double Evaluate(
            int solution) => // Use the solution representation supplied by the caller.
            solution;
    } // End the fixture scope for MinProblem.

    private sealed class QueueDiversification :
        IScatterSearchDiversificationGenerationMethod<int>
    { // Keep scenario setup and checks for QueueDiversification together.
        private readonly Queue<int> _values;

        public QueueDiversification(
            params int[] values) => // Use the coordinate values supplied by the caller.
            _values = // Update the coordinate values for the current search step.
                new Queue<int>(values);

        public int Generate(
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) => // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            _values.Dequeue();
    } // End the fixture scope for QueueDiversification.
} // End the fixture scope for AdvancedScatterSearchTests.
