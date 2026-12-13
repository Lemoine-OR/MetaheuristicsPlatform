using MetaheuristicsPlatform.Algorithms.ScatterSearch; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class ScatterSearchTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for ScatterSearchTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void StableIdIsCanonicalAndCatalogReady() // Verify the scenario for stable id is canonical and catalog ready.
    { // Set up the input and exercise the contract under test.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            CreateOptimizer( // Compute optimizer from the inputs supplied in the following call.
                new QueueDiversification(0, 1, 5, 10), // Construct the value consumed as input 1 to CreateOptimizer.
                static subset => // Supply a callback that the enclosing operation invokes with its current input.
                    new[] { Average(subset) }); // Finish establishing the local optimizer before using it below.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "scatter-search-marti-laguna-glover-2006", // Supply the expected value from the fixture's contract.
            optimizer.Descriptor.Id); // Read the stable identifier advertised by the implementation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "10.1016/j.ejor.2004.08.004", // Supply the expected value from the fixture's contract.
            ScatterSearchReferences.MartiLagunaGlover2006.Doi); // Read the observed result to compare against the expectation.

        MetaheuristicCatalogEntry metadata = // Keep the metadata local to the operation that uses it below.
            MetaheuristicCatalog.GetRequired( // Compute metadata from the inputs supplied in the following call.
                optimizer.Descriptor.Id); // Read the stable identifier advertised by the implementation.

        Assert.True(metadata.RequiresComposition); // Require the predicate for this scenario to hold.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void InitialReferenceSetBlendsQualityAndMaxMinDiversity() // Verify the scenario for initial reference set blends quality and max min diversity.
    { // Set up the input and exercise the contract under test.
        var updater = // Keep the updater local to the operation that uses it below.
            new ClassicalScatterSearchReferenceSetUpdateMethod<int>(); // Construct the value used for updater before invoking its consumers.

        var population = // Allocate storage for the parent population before filling its entries.
            new[] // Construct the value that holds the parent population.
            { // List the values in the order expected by the receiving operation.
                Point(0), // Compute the parent population using the operation and inputs below.
                Point(1), // Compute the parent population using the operation and inputs below.
                Point(2), // Compute the parent population using the operation and inputs below.
                Point(10), // Compute the parent population using the operation and inputs below.
                Point(11) // Compute the parent population using the operation and inputs below.
            }; // Complete the ordered fixture data before the next operation.

        var referenceSet = // Keep the reference set local to the operation that uses it below.
            new List<ScatterSearchReferencePoint<int>>(); // Construct the value used for reference set before invoking its consumers.

        updater.Initialize( // Prepare state through Initialize before consuming it.
            referenceSet, // Supply referenceSet as input 1 to Initialize.
            population, // Use the parent population when building the requested state or component.
            referenceSetSize: 3, // Set the reference set size input explicitly for Initialize.
            qualityReferenceSetSize: 2, // Set the quality reference set size input explicitly for Initialize.
            new AbsoluteDistance(), // Construct the value consumed as input 5 to Initialize.
            OptimizationSense.Minimize, // Treat lower objective values as preferable.
            new ImmutableSolutionCloner<int>()); // Construct the value consumed as input 7 to Initialize.

        Assert.Equal(3, referenceSet.Count); // Compare the observed result with the fixture's expectation.
        Assert.Contains(referenceSet, point => point.Solution == 0); // Require the expected evidence within the returned sequence or text.
        Assert.Contains(referenceSet, point => point.Solution == 1); // Require the expected evidence within the returned sequence or text.
        Assert.Contains(referenceSet, point => point.Solution == 11); // Require the expected evidence within the returned sequence or text.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void PairwiseSubsetGenerationUsesAtLeastOneNewReferencePoint() // Verify the scenario for pairwise subset generation uses at least one new reference point.
    { // Set up the input and exercise the contract under test.
        var generator = // Keep the generator local to the operation that uses it below.
            new PairwiseNewScatterSearchSubsetGenerationMethod<int>(); // Construct the value used for generator before invoking its consumers.

        var referenceSet = // Keep the reference set local to the operation that uses it below.
            new[] // Build the sequence from the typed elements supplied below.
            { // List the values in the order expected by the receiving operation.
                new ScatterSearchReferencePoint<int>(0, 0, false), // Set entry 0 in the ordered data supplied by this initializer.
                new ScatterSearchReferencePoint<int>(1, 1, false), // Set entry 1 in the ordered data supplied by this initializer.
                new ScatterSearchReferencePoint<int>(2, 2, true) // Set entry 2 in the ordered data supplied by this initializer.
            }; // Complete the ordered fixture data before the next operation.

        IReadOnlyList<ScatterSearchSubset<int>> subsets = // Keep the subsets local to the operation that uses it below.
            generator.Generate(referenceSet); // Use the result of Generate as the subsets for subsequent work.

        Assert.Equal(2, subsets.Count); // Compare the observed result with the fixture's expectation.
        Assert.All( // Apply the property being tested to every returned element.
            subsets, // Supply subsets as input 1 to All.
            subset => // Supply a callback that the enclosing operation invokes with its current input.
                Assert.Contains( // Require the collection or text to contain the expected evidence.
                    subset.Members, // Supply the value or collection used by this containment assertion.
                    member => member.Solution == 2)); // Provide the callback that supplies this argument's behavior when invoked.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void StrictlyBetterDistinctCandidateReplacesWorstReferencePoint() // Verify the scenario for strictly better distinct candidate replaces worst reference point.
    { // Set up the input and exercise the contract under test.
        var updater = // Keep the updater local to the operation that uses it below.
            new ClassicalScatterSearchReferenceSetUpdateMethod<int>(); // Construct the value used for updater before invoking its consumers.

        var referenceSet = // Keep the reference set local to the operation that uses it below.
            new List<ScatterSearchReferencePoint<int>> // Construct the value used for reference set before invoking its consumers.
            { // Supply the configuration values before the constructed object is used.
                Point(1), // Set entry 0 in the ordered data supplied by this initializer.
                Point(5), // Set entry 1 in the ordered data supplied by this initializer.
                Point(9) // Set entry 2 in the ordered data supplied by this initializer.
            }; // Complete the initialized value before exposing it to subsequent work.

        bool accepted = // Keep the accepted local to the operation that uses it below.
            updater.TryUpdate( // Compute accepted from the inputs supplied in the following call.
                referenceSet, // Supply referenceSet as input 1 to TryUpdate.
                Point(3), // Use the value computed by Point as an input to TryUpdate.
                new AbsoluteDistance(), // Construct the value consumed as input 3 to TryUpdate.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                new ImmutableSolutionCloner<int>()); // Construct the value consumed as input 5 to TryUpdate.

        Assert.True(accepted); // Require the predicate for this scenario to hold.
        Assert.DoesNotContain(referenceSet, point => point.Solution == 9); // Check that the excluded evidence is absent from the returned sequence or text.
        Assert.Contains(referenceSet, point => point.Solution == 3); // Require the expected evidence within the returned sequence or text.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DuplicateCandidateIsRejectedEvenWhenObjectiveMatches() // Verify the scenario for duplicate candidate is rejected even when objective matches.
    { // Set up the input and exercise the contract under test.
        var updater = // Keep the updater local to the operation that uses it below.
            new ClassicalScatterSearchReferenceSetUpdateMethod<int>(); // Construct the value used for updater before invoking its consumers.

        var referenceSet = // Keep the reference set local to the operation that uses it below.
            new List<ScatterSearchReferencePoint<int>> // Construct the value used for reference set before invoking its consumers.
            { // Supply the configuration values before the constructed object is used.
                Point(1), // Set entry 0 in the ordered data supplied by this initializer.
                Point(5), // Set entry 1 in the ordered data supplied by this initializer.
                Point(9) // Set entry 2 in the ordered data supplied by this initializer.
            }; // Complete the initialized value before exposing it to subsequent work.

        bool accepted = // Keep the accepted local to the operation that uses it below.
            updater.TryUpdate( // Compute accepted from the inputs supplied in the following call.
                referenceSet, // Supply referenceSet as input 1 to TryUpdate.
                Point(1), // Use the value computed by Point as an input to TryUpdate.
                new AbsoluteDistance(), // Construct the value consumed as input 3 to TryUpdate.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                new ImmutableSolutionCloner<int>()); // Construct the value consumed as input 5 to TryUpdate.

        Assert.False(accepted); // Require the predicate for this rejection case to be false.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ReferenceSetUpdateMirrorsMaximization() // Verify the scenario for reference set update mirrors maximization.
    { // Set up the input and exercise the contract under test.
        var updater = // Keep the updater local to the operation that uses it below.
            new ClassicalScatterSearchReferenceSetUpdateMethod<int>(); // Construct the value used for updater before invoking its consumers.

        var referenceSet = // Keep the reference set local to the operation that uses it below.
            new List<ScatterSearchReferencePoint<int>> // Construct the value used for reference set before invoking its consumers.
            { // Supply the configuration values before the constructed object is used.
                Point(1), // Set entry 0 in the ordered data supplied by this initializer.
                Point(5), // Set entry 1 in the ordered data supplied by this initializer.
                Point(9) // Set entry 2 in the ordered data supplied by this initializer.
            }; // Complete the initialized value before exposing it to subsequent work.

        bool accepted = // Keep the accepted local to the operation that uses it below.
            updater.TryUpdate( // Compute accepted from the inputs supplied in the following call.
                referenceSet, // Supply referenceSet as input 1 to TryUpdate.
                Point(7), // Use the value computed by Point as an input to TryUpdate.
                new AbsoluteDistance(), // Construct the value consumed as input 3 to TryUpdate.
                OptimizationSense.Maximize, // Treat higher objective values as preferable.
                new ImmutableSolutionCloner<int>()); // Construct the value consumed as input 5 to TryUpdate.

        Assert.True(accepted); // Require the predicate for this scenario to hold.
        Assert.DoesNotContain(referenceSet, point => point.Solution == 1); // Check that the excluded evidence is absent from the returned sequence or text.
        Assert.Contains(referenceSet, point => point.Solution == 7); // Require the expected evidence within the returned sequence or text.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void OptimizerRunsDiversifyCombineImproveUpdateLifecycle() // Verify the scenario for optimizer runs diversify combine improve update lifecycle.
    { // Set up the input and exercise the contract under test.
        var trace = // Keep the trace local to the operation that uses it below.
            new List<string>(); // Construct the value used for trace before invoking its consumers.

        var diversification = // Keep the diversification local to the operation that uses it below.
            new TraceDiversification( // Construct the value used for diversification before invoking its consumers.
                trace, // Supply trace as input 1 to TraceDiversification.
                0, 2, 8, 10); // Supply this fixed value at argument 2 of TraceDiversification.

        var improvement = // Keep the improvement local to the operation that uses it below.
            new TraceImprovement(trace); // Construct the value used for improvement before invoking its consumers.

        var combination = // Keep the combination local to the operation that uses it below.
            new DelegateScatterSearchSolutionCombinationMethod<int>( // Construct the value used for combination before invoking its consumers.
                (subset, problem, random) => // Supply a callback that the enclosing operation invokes with its current input.
                { // Keep the callback's work scoped to the current invocation.
                    trace.Add("combine"); // Retain the supplied entry in the destination collection.
                    return new[] { Average(subset) }; // Return the result of this expression to the caller.
                }); // Finish supplying the callback before returning from the enclosing call.

        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new ScatterSearchOptimizer<int>( // Construct the value used for optimizer before invoking its consumers.
                diversification, // Supply diversification as input 1 to ScatterSearchOptimizer<int>.
                improvement, // Supply improvement as input 2 to ScatterSearchOptimizer<int>.
                new ClassicalScatterSearchReferenceSetUpdateMethod<int>(), // Construct the value consumed as input 3 to ScatterSearchOptimizer<int>.
                new PairwiseNewScatterSearchSubsetGenerationMethod<int>(), // Construct the value consumed as input 4 to ScatterSearchOptimizer<int>.
                combination, // Supply combination as input 5 to ScatterSearchOptimizer<int>.
                new AbsoluteDistance()); // Construct the value consumed as input 6 to ScatterSearchOptimizer<int>.

        OptimizationResult<int> result = // Retain the integer optimization result for the assertions that follow.
            optimizer.Optimize( // Exercise the configured search through its usual entry point.
                new MinProblem(), // Construct the value consumed as input 1 to Optimize.
                new ScatterSearchParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    DiversificationPopulationSize = 4, // Set the constructed object's diversification population size before using it.
                    ReferenceSetSize = 3, // Set the constructed object's reference set size before using it.
                    QualityReferenceSetSize = 2, // Set the constructed object's quality reference set size before using it.
                    MaximumIterations = 3 // Bound the number of search updates this fixture can run.
                }, // Keep the completed fixture settings together as one input.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
                cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Contains("diversify", trace); // Require the expected evidence within the returned sequence or text.
        Assert.Contains("improve", trace); // Require the expected evidence within the returned sequence or text.
        Assert.Contains("combine", trace); // Require the expected evidence within the returned sequence or text.
        Assert.True(result.Statistics.Evaluations >= 4); // Require the predicate for this scenario to hold.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void StableReferenceSetTerminatesWithoutBurningMaximumIterations() // Verify the scenario for stable reference set terminates without burning maximum iterations.
    { // Set up the input and exercise the contract under test.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            CreateOptimizer( // Compute optimizer from the inputs supplied in the following call.
                new QueueDiversification(0, 2, 8, 10), // Construct the value consumed as input 1 to CreateOptimizer.
                static subset => // Supply a callback that the enclosing operation invokes with its current input.
                    new[] { 100 + Average(subset) }); // Finish establishing the local optimizer before using it below.

        OptimizationResult<int> result = // Retain the integer optimization result for the assertions that follow.
            optimizer.Optimize( // Exercise the configured search through its usual entry point.
                new MinProblem(), // Construct the value consumed as input 1 to Optimize.
                new ScatterSearchParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    DiversificationPopulationSize = 4, // Set the constructed object's diversification population size before using it.
                    ReferenceSetSize = 3, // Set the constructed object's reference set size before using it.
                    QualityReferenceSetSize = 2, // Set the constructed object's quality reference set size before using it.
                    MaximumIterations = 50 // Bound the number of search updates this fixture can run.
                }, // Keep the completed fixture settings together as one input.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
                cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "ReferenceSetStable", // Supply the expected value from the fixture's contract.
            result.StopDecision.Criterion); // Read the observed result to compare against the expectation.

        Assert.True(result.Statistics.Iterations < 50); // Require the predicate for this scenario to hold.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void CombinationAliasingCannotMutateReferenceSetThroughImprovement() // Verify the scenario for combination aliasing cannot mutate reference set through improvement.
    { // Set up the input and exercise the contract under test.
        var shared = // Keep the shared local to the operation that uses it below.
            new MutableBox(10); // Construct the value used for shared before invoking its consumers.

        var diversification = // Keep the diversification local to the operation that uses it below.
            new BoxDiversification( // Construct the value used for diversification before invoking its consumers.
                new MutableBox(0), // Construct the value consumed as input 1 to BoxDiversification.
                new MutableBox(5), // Construct the value consumed as input 2 to BoxDiversification.
                shared); // Supply shared as input 3 to BoxDiversification.

        var combination = // Keep the combination local to the operation that uses it below.
            new DelegateScatterSearchSolutionCombinationMethod<MutableBox>( // Construct the value used for combination before invoking its consumers.
                (subset, problem, random) => // Supply a callback that the enclosing operation invokes with its current input.
                    new[] { subset.Members[0].Solution }); // Finish establishing the local combination before using it below.

        int improvementCallCount = 0; // Track the improvement call count separately from the candidate data.

        var improvement = // Keep the improvement local to the operation that uses it below.
            new DelegateScatterSearchImprovementMethod<MutableBox>( // Construct the value used for improvement before invoking its consumers.
                (ref MutableBox candidate, // Provide the callback that supplies this argument's behavior when invoked.
                 IOptimizationProblem<MutableBox> problem, // Use the problem definition supplied by the caller.
                 IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
                 CancellationToken cancellationToken) => // Receive the cancellation signal owned by the caller.
                { // Keep the callback's work scoped to the current invocation.
                    cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.
                    improvementCallCount++; // Advance the improvement call count before processing the next candidate.

                    // The first three calls improve the diversified population.
                    // Mutate only a later, combined candidate so this test isolates
                    // the combination-aliasing invariant.
                    if (improvementCallCount > 3) // Enter this case when the value reaches the upper side of the comparison boundary.
                        candidate.Value = 1000; // Update the value on the existing instance.
                }); // Finish supplying the callback before returning from the enclosing call.

        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new ScatterSearchOptimizer<MutableBox>( // Construct the value used for optimizer before invoking its consumers.
                diversification, // Supply diversification as input 1 to ScatterSearchOptimizer<MutableBox>.
                improvement, // Supply improvement as input 2 to ScatterSearchOptimizer<MutableBox>.
                new ClassicalScatterSearchReferenceSetUpdateMethod<MutableBox>(), // Construct the value consumed as input 3 to ScatterSearchOptimizer<MutableBox>.
                new PairwiseNewScatterSearchSubsetGenerationMethod<MutableBox>(), // Construct the value consumed as input 4 to ScatterSearchOptimizer<MutableBox>.
                combination, // Supply combination as input 5 to ScatterSearchOptimizer<MutableBox>.
                new BoxDistance()); // Construct the value consumed as input 6 to ScatterSearchOptimizer<MutableBox>.

        _ = optimizer.Optimize( // Replace the  with the value returned by Optimize.
            new BoxMinProblem(), // Construct the value consumed as input 1 to Optimize.
            new ScatterSearchParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                DiversificationPopulationSize = 3, // Set the constructed object's diversification population size before using it.
                ReferenceSetSize = 2, // Set the constructed object's reference set size before using it.
                QualityReferenceSetSize = 1, // Set the constructed object's quality reference set size before using it.
                MaximumIterations = 1 // Bound the number of search updates this fixture can run.
            }, // Keep the completed fixture settings together as one input.
            new BoxCloner(), // Construct the value consumed as input 3 to Optimize.
            new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        // The original object handed to diversification must never become a RefSet alias.
        Assert.Equal(10, shared.Value); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void InvalidParametersAreRejected() // Verify the scenario for invalid parameters are rejected.
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new ScatterSearchParameters // Check the preconditions enforced by Validate before continuing.
            { // Supply the configuration values before the constructed object is used.
                DiversificationPopulationSize = 1, // Set the constructed object's diversification population size before using it.
                ReferenceSetSize = 2, // Set the constructed object's reference set size before using it.
                QualityReferenceSetSize = 1 // Set the constructed object's quality reference set size before using it.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new ScatterSearchParameters // Check the preconditions enforced by Validate before continuing.
            { // Supply the configuration values before the constructed object is used.
                DiversificationPopulationSize = 10, // Set the constructed object's diversification population size before using it.
                ReferenceSetSize = 4, // Set the constructed object's reference set size before using it.
                QualityReferenceSetSize = 4 // Set the constructed object's quality reference set size before using it.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new ScatterSearchParameters // Check the preconditions enforced by Validate before continuing.
            { // Supply the configuration values before the constructed object is used.
                DiversificationPopulationSize = 10, // Set the constructed object's diversification population size before using it.
                ReferenceSetSize = 4, // Set the constructed object's reference set size before using it.
                QualityReferenceSetSize = 2, // Set the constructed object's quality reference set size before using it.
                MaximumIterations = 0 // Bound the number of search updates this fixture can run.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void NonFiniteDistanceIsRejected() // Verify the scenario for non finite distance is rejected.
    { // Set up the input and exercise the contract under test.
        var updater = // Keep the updater local to the operation that uses it below.
            new ClassicalScatterSearchReferenceSetUpdateMethod<int>(); // Construct the value used for updater before invoking its consumers.

        var population = // Allocate storage for the parent population before filling its entries.
            new[] // Construct the value that holds the parent population.
            { // List the values in the order expected by the receiving operation.
                Point(0), // Compute the parent population using the operation and inputs below.
                Point(1), // Compute the parent population using the operation and inputs below.
                Point(2) // Compute the parent population using the operation and inputs below.
            }; // Complete the ordered fixture data before the next operation.

        Assert.Throws<InvalidOperationException>(() => // Check how the operation rejects this invalid input or state.
            updater.Initialize( // Supply the final input to Initialize before using its outcome.
                new List<ScatterSearchReferencePoint<int>>(), // Construct the value consumed as input 1 to Initialize.
                population, // Use the parent population when building the requested state or component.
                2, // Use this fixed numeric input at argument 3 of Initialize.
                1, // Use this fixed numeric input at argument 4 of Initialize.
                new NonFiniteDistance(), // Construct the value consumed as input 5 to Initialize.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                new ImmutableSolutionCloner<int>())); // Construct the value consumed as input 7 to Initialize.
    } // End the scenario after all assertions have been evaluated.

    private static ScatterSearchOptimizer<int> CreateOptimizer( // Construct the optimizer consumed by the caller.
        IScatterSearchDiversificationGenerationMethod<int> diversification, // Receive the diversification through the IScatterSearchDiversificationGenerationMethod<int> contract.
        Func<ScatterSearchSubset<int>,IEnumerable<int>> combination) => // Receive the combination through the Func<ScatterSearchSubset<int>,IEnumerable<int>> contract.
        new( // Assemble the target-typed result using the ordered inputs below.
            diversification, // Supply diversification as input 1 to the enclosing constructor.
            new DelegateScatterSearchSolutionCombinationMethod<int>( // Construct the value consumed as input 2 to the enclosing constructor.
                (subset, problem, random) => // Supply a callback that the enclosing operation invokes with its current input.
                    combination(subset)), // Complete the nested call or constructor before passing its value to the enclosing operation.
            new AbsoluteDistance()); // Construct the value consumed as input 3 to the enclosing constructor.

    private static ScatterSearchReferencePoint<int> Point( // Expose the result of point through the ScatterSearchReferencePoint<int> contract.
        int value) => // Receive the value through the int contract.
        new( // Assemble the target-typed result using the ordered inputs below.
            value, // Supply value as input 1 to the enclosing constructor.
            value, // Supply value as input 2 to the enclosing constructor.
            true); // Use this fixed value in constructor argument 3.

    private static int Average( // Expose the result of average through the int contract.
        ScatterSearchSubset<int> subset) => // Receive the subset through the ScatterSearchSubset<int> contract.
        (int)Math.Round( // Produce the result of Average from this expression.
            subset.Members.Average( // Use the value computed by Average as an input to Round.
                static point => point.Solution), // Provide the callback that supplies this argument's behavior when invoked.
            MidpointRounding.AwayFromZero); // Use MidpointRounding's away from zero as an input to Round.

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

    private sealed class TraceDiversification : // Keep the fixture inputs and operations supplied by TraceDiversification together.
        IScatterSearchDiversificationGenerationMethod<int> // Provide the IScatterSearchDiversificationGenerationMethod<int> contract through this implementation.
    { // Keep scenario setup and checks for TraceDiversification together.
        private readonly List<string> _trace; // Retain the shared trace used to check the order of fixture operations.
        private readonly Queue<int> _values; // Retain the fixture's values for use across its operations.

        public TraceDiversification( // Initialize a TraceDiversification with the state supplied by its caller.
            List<string> trace, // Receive the trace through the List<string> contract.
            params int[] values) // Use the coordinate values supplied by the caller.
        { // Establish the initial state of TraceDiversification.
            _trace = trace; // Set the trace for later work on this path.
            _values = // Update the coordinate values for the current search step.
                new Queue<int>(values); // Use this value for the values update.
        } // Complete TraceDiversification construction after its initialization steps.

        public int Generate( // Expose the result of generate through the int contract.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Prepare the local state needed to produce the result of Generate.
            _trace.Add("diversify"); // Retain the supplied entry in the destination collection.
            return _values.Dequeue(); // Return the result produced by Dequeue directly to the caller.
        } // End Generate after resolving its result or failure path.
    } // End the fixture scope for TraceDiversification.

    private sealed class TraceImprovement : // Keep the fixture inputs and operations supplied by TraceImprovement together.
        IScatterSearchImprovementMethod<int> // Provide the IScatterSearchImprovementMethod<int> contract through this implementation.
    { // Keep scenario setup and checks for TraceImprovement together.
        private readonly List<string> _trace; // Retain the shared trace used to check the order of fixture operations.

        public TraceImprovement( // Initialize a TraceImprovement with the state supplied by its caller.
            List<string> trace) => // Receive the trace through the List<string> contract.
            _trace = trace; // Set the trace for later work on this path.

        public void Improve( // Perform improve using the supplied inputs.
            ref int solution, // Permit the fixture operation to update the integer solution in place.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
        { // Limit intermediate state for Improve to the current operation.
            cancellationToken.ThrowIfCancellationRequested(); // Observe cancellation before doing more work at this checkpoint.
            _trace.Add("improve"); // Retain the supplied entry in the destination collection.
        } // Return control to the caller after Improve completes.
    } // End the fixture scope for TraceImprovement.

    private sealed class AbsoluteDistance : // Keep the fixture inputs and operations supplied by AbsoluteDistance together.
        IScatterSearchDistance<int> // Provide the IScatterSearchDistance<int> contract through this implementation.
    { // Keep scenario setup and checks for AbsoluteDistance together.
        public double Distance( // Expose the result of distance through the double contract.
            in int left, // Receive the left through the int contract.
            in int right) => // Receive the right through the int contract.
            Math.Abs(left - right); // Use the magnitude so the sign does not affect this quantity.
    } // End the fixture scope for AbsoluteDistance.

    private sealed class NonFiniteDistance : // Keep the fixture inputs and operations supplied by NonFiniteDistance together.
        IScatterSearchDistance<int> // Provide the IScatterSearchDistance<int> contract through this implementation.
    { // Keep scenario setup and checks for NonFiniteDistance together.
        public double Distance( // Expose the result of distance through the double contract.
            in int left, // Receive the left through the int contract.
            in int right) => // Receive the right through the int contract.
            double.NaN; // Produce the result of Distance from this expression.
    } // End the fixture scope for NonFiniteDistance.

    private sealed class MutableBox // Keep the fixture inputs and operations supplied by MutableBox together.
    { // Keep scenario setup and checks for MutableBox together.
        public MutableBox(int value) => // Store the supplied state as part of constructing MutableBox.
            Value = value; // Set the value for later work on this path.

        public int Value { get; set; } // Expose the value through this member.
    } // End the fixture scope for MutableBox.

    private sealed class BoxMinProblem : // Keep the fixture inputs and operations supplied by BoxMinProblem together.
        IOptimizationProblem<MutableBox> // Provide the IOptimizationProblem<MutableBox> contract through this implementation.
    { // Keep scenario setup and checks for BoxMinProblem together.
        public OptimizationSense Sense => // Expose the sense through this member.
            OptimizationSense.Minimize; // Resolve the value returned as the sense.

        public double Evaluate( // Compute the objective or decision for the state supplied by the caller.
            MutableBox solution) => // Use the solution representation supplied by the caller.
            solution.Value; // Produce the result of Evaluate from this expression.
    } // End the fixture scope for BoxMinProblem.

    private sealed class BoxCloner : // Keep the fixture inputs and operations supplied by BoxCloner together.
        ISolutionCloner<MutableBox> // Provide the ISolutionCloner<MutableBox> contract through this implementation.
    { // Keep scenario setup and checks for BoxCloner together.
        public MutableBox Clone( // Expose the result of clone through the MutableBox contract.
            MutableBox solution) => // Use the solution representation supplied by the caller.
            new(solution.Value); // Produce the result of Clone from this expression.
    } // End the fixture scope for BoxCloner.

    private sealed class BoxDiversification : // Keep the fixture inputs and operations supplied by BoxDiversification together.
        IScatterSearchDiversificationGenerationMethod<MutableBox> // Provide the IScatterSearchDiversificationGenerationMethod<MutableBox> contract through this implementation.
    { // Keep scenario setup and checks for BoxDiversification together.
        private readonly Queue<MutableBox> _values; // Retain the fixture's values for use across its operations.

        public BoxDiversification( // Initialize a BoxDiversification with the state supplied by its caller.
            params MutableBox[] values) => // Use the coordinate values supplied by the caller.
            _values = // Update the coordinate values for the current search step.
                new Queue<MutableBox>(values); // Use this value for the values update.

        public MutableBox Generate( // Expose the result of generate through the MutableBox contract.
            IOptimizationProblem<MutableBox> problem, // Use the problem definition supplied by the caller.
            IRandomSource random) => // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            _values.Dequeue(); // Produce the result of Generate from this expression.
    } // End the fixture scope for BoxDiversification.

    private sealed class BoxDistance : // Keep the fixture inputs and operations supplied by BoxDistance together.
        IScatterSearchDistance<MutableBox> // Provide the IScatterSearchDistance<MutableBox> contract through this implementation.
    { // Keep scenario setup and checks for BoxDistance together.
        public double Distance( // Expose the result of distance through the double contract.
            in MutableBox left, // Receive the left through the MutableBox contract.
            in MutableBox right) => // Receive the right through the MutableBox contract.
            Math.Abs(left.Value - right.Value); // Use the magnitude so the sign does not affect this quantity.
    } // End the fixture scope for BoxDistance.
} // End the fixture scope for ScatterSearchTests.
