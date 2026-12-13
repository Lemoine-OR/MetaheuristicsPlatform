using MetaheuristicsPlatform.Algorithms.ScatterSearch; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class AdvancedScatterSearchTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for AdvancedScatterSearchTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void AdvancedComponentIdsAreStable() // Verify the scenario for advanced component ids are stable.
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
    public void TwoTierUpdateImprovesQualityTier() // Verify the scenario for two tier update improves quality tier.
    { // Set up the input and exercise the contract under test.
        var updater = // Keep the updater local to the operation that uses it below.
            new TwoTierScatterSearchReferenceSetUpdateMethod<int>( // Construct the value used for updater before invoking its consumers.
                qualityTierSize: 2); // Set the quality tier size input explicitly for TwoTierScatterSearchReferenceSetUpdateMethod<int>.

        var referenceSet = // Keep the reference set local to the operation that uses it below.
            BuildReferenceSet( // Compute reference set from the inputs supplied in the following call.
                updater, // Supply updater as input 1 to BuildReferenceSet.
                0, 10, 100, 200); // Use this fixed numeric input at argument 2 of BuildReferenceSet.

        bool accepted = // Keep the accepted local to the operation that uses it below.
            updater.TryUpdate( // Compute accepted from the inputs supplied in the following call.
                referenceSet, // Supply referenceSet as input 1 to TryUpdate.
                Point(5), // Use the value computed by Point as an input to TryUpdate.
                new AbsoluteDistance(), // Construct the value consumed as input 3 to TryUpdate.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                new ImmutableSolutionCloner<int>()); // Construct the value consumed as input 5 to TryUpdate.

        Assert.True(accepted); // Require the predicate for this scenario to hold.
        Assert.Contains(referenceSet.Take(2), point => point.Solution == 0); // Require the expected evidence within the returned sequence or text.
        Assert.Contains(referenceSet.Take(2), point => point.Solution == 5); // Require the expected evidence within the returned sequence or text.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void TwoTierUpdateCanImproveDiversityTierWithoutImprovingQuality() // Verify the scenario for two tier update can improve diversity tier without improving quality.
    { // Set up the input and exercise the contract under test.
        var updater = // Keep the updater local to the operation that uses it below.
            new TwoTierScatterSearchReferenceSetUpdateMethod<int>( // Construct the value used for updater before invoking its consumers.
                qualityTierSize: 2); // Set the quality tier size input explicitly for TwoTierScatterSearchReferenceSetUpdateMethod<int>.

        var referenceSet = // Keep the reference set local to the operation that uses it below.
            BuildReferenceSet( // Compute reference set from the inputs supplied in the following call.
                updater, // Supply updater as input 1 to BuildReferenceSet.
                0, 10, 100, 200); // Use this fixed numeric input at argument 2 of BuildReferenceSet.

        bool accepted = // Keep the accepted local to the operation that uses it below.
            updater.TryUpdate( // Compute accepted from the inputs supplied in the following call.
                referenceSet, // Supply referenceSet as input 1 to TryUpdate.
                Point(500), // Use the value computed by Point as an input to TryUpdate.
                new AbsoluteDistance(), // Construct the value consumed as input 3 to TryUpdate.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                new ImmutableSolutionCloner<int>()); // Construct the value consumed as input 5 to TryUpdate.

        Assert.True(accepted); // Require the predicate for this scenario to hold.
        Assert.Contains( // Require the collection or text to contain the expected evidence.
            referenceSet.Skip(2), // Supply the value or collection used by this containment assertion.
            point => point.Solution == 500); // Provide the callback that supplies this argument's behavior when invoked.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void MinimumDiversityThresholdFiltersQualityTier() // Verify the scenario for minimum diversity threshold filters quality tier.
    { // Set up the input and exercise the contract under test.
        var updater = // Keep the updater local to the operation that uses it below.
            new TwoTierScatterSearchReferenceSetUpdateMethod<int>( // Construct the value used for updater before invoking its consumers.
                qualityTierSize: 2, // Set the quality tier size input explicitly for TwoTierScatterSearchReferenceSetUpdateMethod<int>.
                minimumQualityDistance: 5.0); // Set the minimum quality distance input explicitly for TwoTierScatterSearchReferenceSetUpdateMethod<int>.

        var referenceSet = // Keep the reference set local to the operation that uses it below.
            new List<ScatterSearchReferencePoint<int>>(); // Construct the value used for reference set before invoking its consumers.

        updater.Initialize( // Prepare state through Initialize before consuming it.
            referenceSet, // Supply referenceSet as input 1 to Initialize.
            new[] // Build the sequence from the typed elements supplied below.
            { // List the values in the order expected by the receiving operation.
                Point(0), // Set entry 0 in the ordered data supplied by this initializer.
                Point(1), // Set entry 1 in the ordered data supplied by this initializer.
                Point(10), // Set entry 2 in the ordered data supplied by this initializer.
                Point(20) // Set entry 3 in the ordered data supplied by this initializer.
            }, // Complete the ordered fixture data before the next operation.
            referenceSetSize: 3, // Set the reference set size input explicitly for Initialize.
            qualityReferenceSetSize: 2, // Set the quality reference set size input explicitly for Initialize.
            new AbsoluteDistance(), // Construct the value consumed as input 5 to Initialize.
            OptimizationSense.Minimize, // Treat lower objective values as preferable.
            new ImmutableSolutionCloner<int>()); // Construct the value consumed as input 7 to Initialize.

        Assert.Equal(0, referenceSet[0].Solution); // Compare the observed result with the fixture's expectation.
        Assert.Equal(10, referenceSet[1].Solution); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void GloverSubsetFamiliesGenerateRepresentativeTypesOneToFour() // Verify the scenario for glover subset families generate representative types one to four.
    { // Set up the input and exercise the contract under test.
        var generator = // Keep the generator local to the operation that uses it below.
            new GloverScatterSearchSubsetGenerationMethod<int>( // Construct the value used for generator before invoking its consumers.
                OptimizationSense.Minimize); // Read the minimize value for GloverScatterSearchSubsetGenerationMethod<int>.

        var referenceSet = // Keep the reference set local to the operation that uses it below.
            Enumerable // Use the result of ToArray as the reference set for subsequent work.
                .Range(0, 6) // Read or invoke the range member on the value produced above.
                .Select(Point) // Project each input entry to the form consumed by the next stage.
                .ToArray(); // Materialize the sequence so later use reads a stable array of its current elements.

        IReadOnlyList<ScatterSearchSubset<int>> subsets = // Keep the subsets local to the operation that uses it below.
            generator.Generate(referenceSet); // Use the result of Generate as the subsets for subsequent work.

        Assert.Equal(33, subsets.Count); // Compare the observed result with the fixture's expectation.
        Assert.Contains(subsets, subset => subset.Members.Count == 2); // Require the expected evidence within the returned sequence or text.
        Assert.Contains(subsets, subset => subset.Members.Count == 3); // Require the expected evidence within the returned sequence or text.
        Assert.Contains(subsets, subset => subset.Members.Count == 4); // Require the expected evidence within the returned sequence or text.
        Assert.Contains(subsets, subset => subset.Members.Count == 5); // Require the expected evidence within the returned sequence or text.
        Assert.Contains(subsets, subset => subset.Members.Count == 6); // Require the expected evidence within the returned sequence or text.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void MaxMinRebuildPreservesQualityTierAndRefreshesDiversityTier() // Verify the scenario for max min rebuild preserves quality tier and refreshes diversity tier.
    { // Set up the input and exercise the contract under test.
        var rebuilder = // Keep the rebuilder local to the operation that uses it below.
            new MaxMinScatterSearchReferenceSetRebuildingMethod<int>(); // Construct the value used for rebuilder before invoking its consumers.

        var referenceSet = // Keep the reference set local to the operation that uses it below.
            new List<ScatterSearchReferencePoint<int>> // Construct the value used for reference set before invoking its consumers.
            { // Supply the configuration values before the constructed object is used.
                Point(0), // Set entry 0 in the ordered data supplied by this initializer.
                Point(1), // Set entry 1 in the ordered data supplied by this initializer.
                Point(10), // Set entry 2 in the ordered data supplied by this initializer.
                Point(20) // Set entry 3 in the ordered data supplied by this initializer.
            }; // Complete the initialized value before exposing it to subsequent work.

        bool rebuilt = // Keep the rebuilt local to the operation that uses it below.
            rebuilder.TryRebuild( // Compute rebuilt from the inputs supplied in the following call.
                referenceSet, // Supply referenceSet as input 1 to TryRebuild.
                new[] // Build the sequence from the typed elements supplied below.
                { // List the values in the order expected by the receiving operation.
                    Point(50), // Set entry 0 in the ordered data supplied by this initializer.
                    Point(100), // Set entry 1 in the ordered data supplied by this initializer.
                    Point(200) // Set entry 2 in the ordered data supplied by this initializer.
                }, // Complete the ordered fixture data before the next operation.
                qualityReferenceSetSize: 2, // Set the quality reference set size input explicitly for TryRebuild.
                new AbsoluteDistance(), // Construct the value consumed as input 4 to TryRebuild.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                new ImmutableSolutionCloner<int>()); // Construct the value consumed as input 6 to TryRebuild.

        Assert.True(rebuilt); // Require the predicate for this scenario to hold.
        Assert.Equal(0, referenceSet[0].Solution); // Compare the observed result with the fixture's expectation.
        Assert.Equal(1, referenceSet[1].Solution); // Compare the observed result with the fixture's expectation.
        Assert.Contains(referenceSet.Skip(2), point => point.Solution == 200); // Require the expected evidence within the returned sequence or text.
        Assert.All(referenceSet.Skip(2), point => Assert.True(point.IsNew)); // Require every entry to satisfy the supplied condition.
        Assert.All(referenceSet.Take(2), point => Assert.False(point.IsNew)); // Require every entry to satisfy the supplied condition.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DynamicRefreshCombinesNewReferenceSolutionBeforeStaleScheduleContinues() // Verify the scenario for dynamic refresh combines new reference solution before stale schedule continues.
    { // Set up the input and exercise the contract under test.
        var combinationCalls = // Keep the combination calls local to the operation that uses it below.
            new List<int[]>(); // Construct the value used for combination calls before invoking its consumers.

        int combinationCall = 0; // Keep the combination call local to the operation that uses it below.

        var combination = // Keep the combination local to the operation that uses it below.
            new DelegateScatterSearchSolutionCombinationMethod<int>( // Construct the value used for combination before invoking its consumers.
                (subset, problem, random) => // Supply a callback that the enclosing operation invokes with its current input.
                { // Keep the callback's work scoped to the current invocation.
                    combinationCalls.Add( // Retain the supplied entry in the destination collection.
                        subset.Members // Use the value computed by ToArray as an input to Add.
                            .Select(static point => point.Solution) // Project each input entry to the form consumed by the next stage.
                            .ToArray()); // Materialize the sequence for subsequent use as an array.

                    combinationCall++; // Advance the combination call after processing the current value.

                    return combinationCall == 1 // Choose the caller-visible result according to the condition below.
                        ? new[] { -1 } // Use this value when the preceding condition holds.
                        : new[] { 1000 }; // Use this alternative when the preceding condition fails.
                }); // Finish supplying the callback before returning from the enclosing call.

        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new ScatterSearchOptimizer<int>( // Construct the value used for optimizer before invoking its consumers.
                new QueueDiversification(0, 10, 20, 30), // Construct the value consumed as input 1 to ScatterSearchOptimizer<int>.
                improvement: null, // Set the improvement input explicitly for ScatterSearchOptimizer<int>.
                new ClassicalScatterSearchReferenceSetUpdateMethod<int>(), // Construct the value consumed as input 3 to ScatterSearchOptimizer<int>.
                new PairwiseNewScatterSearchSubsetGenerationMethod<int>(), // Construct the value consumed as input 4 to ScatterSearchOptimizer<int>.
                combination, // Supply combination as input 5 to ScatterSearchOptimizer<int>.
                new AbsoluteDistance(), // Construct the value consumed as input 6 to ScatterSearchOptimizer<int>.
                referenceSetRebuilding: null); // Set the reference set rebuilding input explicitly for ScatterSearchOptimizer<int>.

        _ = optimizer.Optimize( // Replace the  with the value returned by Optimize.
            new MinProblem(), // Construct the value consumed as input 1 to Optimize.
            new ScatterSearchParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                DiversificationPopulationSize = 4, // Set the constructed object's diversification population size before using it.
                ReferenceSetSize = 3, // Set the constructed object's reference set size before using it.
                QualityReferenceSetSize = 2, // Set the constructed object's quality reference set size before using it.
                MaximumIterations = 5, // Bound the number of search updates this fixture can run.
                ReferenceSetRefreshMode = // Set the constructed object's reference set refresh mode before using it.
                    ScatterSearchReferenceSetRefreshMode.DynamicImmediate // Use this value for the reference set refresh mode update.
            }, // Keep the completed fixture settings together as one input.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.True(combinationCalls.Count >= 2); // Require the predicate for this scenario to hold.
        Assert.Contains(-1, combinationCalls[1]); // Require the expected evidence within the returned sequence or text.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DiversityReplacementExcludesTheMemberBeingReplaced() // Verify the scenario for diversity replacement excludes the member being replaced.
    { // Set up the input and exercise the contract under test.
        var updater = // Keep the updater local to the operation that uses it below.
            new TwoTierScatterSearchReferenceSetUpdateMethod<int>( // Construct the value used for updater before invoking its consumers.
                qualityTierSize: 2); // Set the quality tier size input explicitly for TwoTierScatterSearchReferenceSetUpdateMethod<int>.

        var referenceSet = // Keep the reference set local to the operation that uses it below.
            BuildReferenceSet( // Compute reference set from the inputs supplied in the following call.
                updater, // Supply updater as input 1 to BuildReferenceSet.
                0, 10, 100, 200); // Use this fixed numeric input at argument 2 of BuildReferenceSet.

        bool accepted = // Keep the accepted local to the operation that uses it below.
            updater.TryUpdate( // Compute accepted from the inputs supplied in the following call.
                referenceSet, // Supply referenceSet as input 1 to TryUpdate.
                Point(105), // Use the value computed by Point as an input to TryUpdate.
                new AbsoluteDistance(), // Construct the value consumed as input 3 to TryUpdate.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                new ImmutableSolutionCloner<int>()); // Construct the value consumed as input 5 to TryUpdate.

        Assert.True(accepted); // Require the predicate for this scenario to hold.
        Assert.DoesNotContain( // Check that the excluded evidence is absent from the returned sequence or text.
            referenceSet.Skip(2), // Use the value computed by Skip as an input to DoesNotContain.
            point => point.Solution == 100); // Provide the callback that supplies this argument's behavior when invoked.
        Assert.Contains( // Require the collection or text to contain the expected evidence.
            referenceSet.Skip(2), // Supply the value or collection used by this containment assertion.
            point => point.Solution == 105); // Provide the callback that supplies this argument's behavior when invoked.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void RebuildPreservesBestQualityMembersRegardlessOfStorageOrder() // Verify the scenario for rebuild preserves best quality members regardless of storage order.
    { // Set up the input and exercise the contract under test.
        var rebuilder = // Keep the rebuilder local to the operation that uses it below.
            new MaxMinScatterSearchReferenceSetRebuildingMethod<int>(); // Construct the value used for rebuilder before invoking its consumers.

        var referenceSet = // Keep the reference set local to the operation that uses it below.
            new List<ScatterSearchReferencePoint<int>> // Construct the value used for reference set before invoking its consumers.
            { // Supply the configuration values before the constructed object is used.
                Point(50), // Set entry 0 in the ordered data supplied by this initializer.
                Point(0), // Set entry 1 in the ordered data supplied by this initializer.
                Point(100), // Set entry 2 in the ordered data supplied by this initializer.
                Point(10) // Set entry 3 in the ordered data supplied by this initializer.
            }; // Complete the initialized value before exposing it to subsequent work.

        bool rebuilt = // Keep the rebuilt local to the operation that uses it below.
            rebuilder.TryRebuild( // Compute rebuilt from the inputs supplied in the following call.
                referenceSet, // Supply referenceSet as input 1 to TryRebuild.
                new[] // Build the sequence from the typed elements supplied below.
                { // List the values in the order expected by the receiving operation.
                    Point(200), // Set entry 0 in the ordered data supplied by this initializer.
                    Point(300), // Set entry 1 in the ordered data supplied by this initializer.
                    Point(400) // Set entry 2 in the ordered data supplied by this initializer.
                }, // Complete the ordered fixture data before the next operation.
                qualityReferenceSetSize: 2, // Set the quality reference set size input explicitly for TryRebuild.
                new AbsoluteDistance(), // Construct the value consumed as input 4 to TryRebuild.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                new ImmutableSolutionCloner<int>()); // Construct the value consumed as input 6 to TryRebuild.

        Assert.True(rebuilt); // Require the predicate for this scenario to hold.
        Assert.Equal(0, referenceSet[0].Solution); // Compare the observed result with the fixture's expectation.
        Assert.Equal(10, referenceSet[1].Solution); // Compare the observed result with the fixture's expectation.
        Assert.All( // Apply the property being tested to every returned element.
            referenceSet.Take(2), // Use the value computed by Take as an input to All.
            point => Assert.False(point.IsNew)); // Provide the callback that supplies this argument's behavior when invoked.
    } // End the scenario after all assertions have been evaluated.
    private static List<ScatterSearchReferencePoint<int>> BuildReferenceSet( // Expose the result of build reference set through the List<ScatterSearchReferencePoint<int>> contract.
        IScatterSearchReferenceSetUpdateMethod<int> updater, // Receive the updater through the IScatterSearchReferenceSetUpdateMethod<int> contract.
        params int[] values) // Use the coordinate values supplied by the caller.
    { // Prepare the local state needed to produce the result of BuildReferenceSet.
        var referenceSet = // Keep the reference set local to the operation that uses it below.
            new List<ScatterSearchReferencePoint<int>>(); // Construct the value used for reference set before invoking its consumers.

        updater.Initialize( // Prepare state through Initialize before consuming it.
            referenceSet, // Supply referenceSet as input 1 to Initialize.
            values.Select(Point).ToArray(), // Use the value computed by ToArray as an input to Initialize.
            referenceSetSize: values.Length, // Set the reference set size input explicitly for Initialize.
            qualityReferenceSetSize: 2, // Set the quality reference set size input explicitly for Initialize.
            new AbsoluteDistance(), // Construct the value consumed as input 5 to Initialize.
            OptimizationSense.Minimize, // Treat lower objective values as preferable.
            new ImmutableSolutionCloner<int>()); // Construct the value consumed as input 7 to Initialize.

        return referenceSet; // Pass the resulting reference set back to the caller.
    } // End BuildReferenceSet after resolving its result or failure path.

    private static ScatterSearchReferencePoint<int> Point( // Expose the result of point through the ScatterSearchReferencePoint<int> contract.
        int value) => // Receive the value through the int contract.
        new( // Assemble the target-typed result using the ordered inputs below.
            value, // Supply value as input 1 to the enclosing constructor.
            value, // Supply value as input 2 to the enclosing constructor.
            isNew: true); // Set the is new input explicitly for the target-typed constructor.

    private sealed class AbsoluteDistance : // Keep the fixture inputs and operations supplied by AbsoluteDistance together.
        IScatterSearchDistance<int> // Provide the IScatterSearchDistance<int> contract through this implementation.
    { // Keep scenario setup and checks for AbsoluteDistance together.
        public double Distance( // Expose the result of distance through the double contract.
            in int left, // Receive the left through the int contract.
            in int right) => // Receive the right through the int contract.
            Math.Abs(left - right); // Use the magnitude so the sign does not affect this quantity.
    } // End the fixture scope for AbsoluteDistance.

    private sealed class MinProblem : // Keep the fixture inputs and operations supplied by MinProblem together.
        IOptimizationProblem<int> // Provide the IOptimizationProblem<int> contract through this implementation.
    { // Keep scenario setup and checks for MinProblem together.
        public OptimizationSense Sense => // Expose the sense through this member.
            OptimizationSense.Minimize; // Resolve the value returned as the sense.

        public double Evaluate( // Compute the objective or decision for the state supplied by the caller.
            int solution) => // Use the solution representation supplied by the caller.
            solution; // Use the supplied integer value directly as the fixture objective.
    } // End the fixture scope for MinProblem.

    private sealed class QueueDiversification : // Keep the fixture inputs and operations supplied by QueueDiversification together.
        IScatterSearchDiversificationGenerationMethod<int> // Provide the IScatterSearchDiversificationGenerationMethod<int> contract through this implementation.
    { // Keep scenario setup and checks for QueueDiversification together.
        private readonly Queue<int> _values; // Retain the fixture's values for use across its operations.

        public QueueDiversification( // Initialize a QueueDiversification with the state supplied by its caller.
            params int[] values) => // Use the coordinate values supplied by the caller.
            _values = // Update the coordinate values for the current search step.
                new Queue<int>(values); // Use this value for the values update.

        public int Generate( // Expose the result of generate through the int contract.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) => // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            _values.Dequeue(); // Produce the result of Generate from this expression.
    } // End the fixture scope for QueueDiversification.
} // End the fixture scope for AdvancedScatterSearchTests.
