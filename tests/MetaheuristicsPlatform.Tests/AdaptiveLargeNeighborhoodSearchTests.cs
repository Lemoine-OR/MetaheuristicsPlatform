using MetaheuristicsPlatform.Algorithms.AdaptiveLargeNeighborhoodSearch; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.LargeNeighborhoodSearch; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.Neighborhood; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class AdaptiveLargeNeighborhoodSearchTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for AdaptiveLargeNeighborhoodSearchTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void RouletteSelectionUsesPublishedWeightProportions() // Verify the scenario for roulette selection uses published weight proportions.
    { // Set up the input and exercise the contract under test.
        var random = // Keep the random local to the operation that uses it below.
            new CountingRandomSource( // Construct the value used for the caller's random stream before invoking its consumers.
                nextDouble: 0.30); // Set the next double input explicitly for CountingRandomSource.

        int index = // Keep the index local to the operation that uses it below.
            AdaptiveLargeNeighborhoodAdaptation.SelectIndex( // Compute index from the inputs supplied in the following call.
                new[] { 1.0, 3.0 }, // Supply the ordered entries as one input to the enclosing operation.
                random); // Continue sampling from the stream supplied by the caller.

        Assert.Equal(1, index); // Compare the observed result with the fixture's expectation.
        Assert.Equal(1, random.NextDoubleCalls); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SegmentWeightUpdateMatchesRopkePisingerFormula() // Verify the scenario for segment weight update matches ropke pisinger formula.
    { // Set up the input and exercise the contract under test.
        double updated = // Keep the updated local to the operation that uses it below.
            AdaptiveLargeNeighborhoodAdaptation.UpdateWeight( // Compute updated from the inputs supplied in the following call.
                currentWeight: 2.0, // Set the current weight input explicitly for UpdateWeight.
                accumulatedScore: 12.0, // Set the accumulated score input explicitly for UpdateWeight.
                usageCount: 3, // Set the usage count input explicitly for UpdateWeight.
                reactionFactor: 0.25); // Set the reaction factor input explicitly for UpdateWeight.

        Assert.Equal(2.5, updated, 12); // Compare the observed result with the fixture's expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            2.0, // Supply the expected value from the fixture's contract.
            AdaptiveLargeNeighborhoodAdaptation.UpdateWeight( // Read the observed result to compare against the expectation.
                currentWeight: 2.0, // Set the current weight input explicitly for UpdateWeight.
                accumulatedScore: 0.0, // Set the accumulated score input explicitly for UpdateWeight.
                usageCount: 0, // Set the usage count input explicitly for UpdateWeight.
                reactionFactor: 1.0), // Set the reaction factor input explicitly for UpdateWeight.
            12); // Use this fixed numeric input at argument 3 of Equal.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void NovelOutcomeRewardTiersAreCanonical() // Verify the scenario for novel outcome reward tiers are canonical.
    { // Set up the input and exercise the contract under test.
        var parameters = // Collect the settings used to define this fixture's search behavior.
            new AdaptiveLargeNeighborhoodSearchParameters(); // Construct the value used for the method-specific settings before invoking its consumers.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            33.0, // Supply the expected value from the fixture's contract.
            AdaptiveLargeNeighborhoodAdaptation.DetermineReward( // Read the observed result to compare against the expectation.
                true, true, true, true, parameters)); // Pass the explicit flag for argument 1 of DetermineReward.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            9.0, // Supply the expected value from the fixture's contract.
            AdaptiveLargeNeighborhoodAdaptation.DetermineReward( // Read the observed result to compare against the expectation.
                true, false, true, true, parameters)); // Pass the explicit flag for argument 1 of DetermineReward.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            13.0, // Supply the expected value from the fixture's contract.
            AdaptiveLargeNeighborhoodAdaptation.DetermineReward( // Read the observed result to compare against the expectation.
                true, false, false, true, parameters)); // Pass the explicit flag for argument 1 of DetermineReward.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.0, // Supply the expected value from the fixture's contract.
            AdaptiveLargeNeighborhoodAdaptation.DetermineReward( // Read the observed result to compare against the expectation.
                false, true, true, true, parameters)); // Pass the explicit flag for argument 1 of DetermineReward.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void GeometricMetropolisAcceptanceIsSenseSymmetric() // Verify the scenario for geometric metropolis acceptance is sense symmetric.
    { // Set up the input and exercise the contract under test.
        var acceptance = // Keep the acceptance local to the operation that uses it below.
            new GeometricSimulatedAnnealingLargeNeighborhoodAcceptancePolicy( // Construct the value used for acceptance before invoking its consumers.
                initialTemperature: 1.0, // Set the initial temperature input explicitly for GeometricSimulatedAnnealingLargeNeighborhoodAcceptancePolicy.
                coolingRate: 1.0); // Set the cooling rate input explicitly for GeometricSimulatedAnnealingLargeNeighborhoodAcceptancePolicy.

        var random = // Keep the random local to the operation that uses it below.
            new CountingRandomSource( // Construct the value used for the caller's random stream before invoking its consumers.
                nextDouble: 0.999999); // Set the next double input explicitly for CountingRandomSource.

        var improvingMin = // Keep the improving min local to the operation that uses it below.
            new LargeNeighborhoodAcceptanceContext( // Construct the value used for improving min before invoking its consumers.
                OptimizationSense.Minimize, // Treat lower objective values as preferable.
                1, // Supply this fixed value at argument 2 of LargeNeighborhoodAcceptanceContext.
                10.0, // Supply this fixed value at argument 3 of LargeNeighborhoodAcceptanceContext.
                9.0, // Supply this fixed value at argument 4 of LargeNeighborhoodAcceptanceContext.
                9.0); // Supply this fixed value at argument 5 of LargeNeighborhoodAcceptanceContext.

        var worseningMax = // Keep the worsening max local to the operation that uses it below.
            new LargeNeighborhoodAcceptanceContext( // Construct the value used for worsening max before invoking its consumers.
                OptimizationSense.Maximize, // Treat higher objective values as preferable.
                1, // Supply this fixed value at argument 2 of LargeNeighborhoodAcceptanceContext.
                10.0, // Supply this fixed value at argument 3 of LargeNeighborhoodAcceptanceContext.
                0.0, // Supply this fixed value at argument 4 of LargeNeighborhoodAcceptanceContext.
                10.0); // Supply this fixed value at argument 5 of LargeNeighborhoodAcceptanceContext.

        Assert.True( // Require the predicate below to hold for the resulting state.
            acceptance.ShouldAccept( // Use the value computed by ShouldAccept as an input to True.
                in improvingMin, // Pass improvingMin by read-only reference to ShouldAccept.
                random)); // Pass the caller's random stream to ShouldAccept.

        Assert.False( // Require the scenario's rejection or negative predicate to hold.
            acceptance.ShouldAccept( // Use the value computed by ShouldAccept as an input to False.
                in worseningMax, // Pass worseningMax by read-only reference to ShouldAccept.
                random)); // Pass the caller's random stream to ShouldAccept.

        Assert.Equal(1, random.NextDoubleCalls); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void OneIterationUsesExactlyOneDestroyAndOneRepair() // Verify the scenario for one iteration uses exactly one destroy and one repair.
    { // Set up the input and exercise the contract under test.
        var destroy = // Keep the destroy local to the operation that uses it below.
            new CountingDestroy(); // Construct the value used for destroy before invoking its consumers.

        var repair = // Keep the repair local to the operation that uses it below.
            new ImprovingRepair(); // Construct the value used for repair before invoking its consumers.

        var optimizer = // Prepare the concrete optimizer used by this fixture.
            CreateOptimizer( // Compute optimizer from the inputs supplied in the following call.
                destroy, // Carry the computed destroy into CreateOptimizer.
                repair); // Carry the computed repair into CreateOptimizer.

        OptimizationResult<int> result = // Retain the integer optimization result for the assertions that follow.
            optimizer.Optimize( // Exercise the configured search through its usual entry point.
                new MinProblem(), // Construct the value consumed as input 1 to Optimize.
                new AdaptiveLargeNeighborhoodSearchParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    DestructionSize = 2, // Set the constructed object's destruction size before using it.
                    MaximumIterations = 1, // Bound the number of search updates this fixture can run.
                    SegmentLength = 1, // Set the constructed object's segment length before using it.
                    InitialTemperature = 1.0, // Set the constructed object's initial temperature before using it.
                    CoolingRate = 1.0 // Set the constructed object's cooling rate before using it.
                }, // Keep the completed fixture settings together as one input.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
                new OptimizationOptions { Seed = 123UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(1, destroy.Calls); // Compare the observed result with the fixture's expectation.
        Assert.Equal(1, repair.Calls); // Compare the observed result with the fixture's expectation.
        Assert.Equal(2, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
        Assert.Equal(1, result.Statistics.Iterations); // Check how many iterations the run actually completed.
        Assert.Equal(9, result.BestSolution); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void EvaluationBudgetStopsBeforeIncompleteAdaptiveCycleIsCounted() // Verify the scenario for evaluation budget stops before incomplete adaptive cycle is counted.
    { // Set up the input and exercise the contract under test.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            CreateOptimizer( // Compute optimizer from the inputs supplied in the following call.
                new CountingDestroy(), // Construct the value consumed as input 1 to CreateOptimizer.
                new ImprovingRepair()); // Construct the value consumed as input 2 to CreateOptimizer.

        OptimizationResult<int> result = // Retain the integer optimization result for the assertions that follow.
            optimizer.Optimize( // Exercise the configured search through its usual entry point.
                new MinProblem(), // Construct the value consumed as input 1 to Optimize.
                new AdaptiveLargeNeighborhoodSearchParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    MaximumIterations = 10 // Bound the number of search updates this fixture can run.
                }, // Keep the completed fixture settings together as one input.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxEvaluationsStoppingCriterion(2), // Construct the value consumed as input 4 to Optimize.
                new OptimizationOptions { Seed = 456UL }, // Control the input random stream so repeated runs can be compared.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal(2, result.Statistics.Evaluations); // Check the exact objective-call budget consumed by this scenario.
        Assert.Equal(0, result.Statistics.Iterations); // Check how many iterations the run actually completed.
        Assert.Equal("MaxEvaluations", result.StopDecision.Criterion); // Compare the observed result with the fixture's expectation.
        Assert.Equal(9, result.BestSolution); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SameSeedProducesSameAdaptiveTrajectory() // Verify the scenario for same seed produces same adaptive trajectory.
    { // Set up the input and exercise the contract under test.
        OptimizationResult<int> first = // Keep the first local to the operation that uses it below.
            RunSeeded(); // Use the result of RunSeeded as the first for subsequent work.

        OptimizationResult<int> second = // Keep the second local to the operation that uses it below.
            RunSeeded(); // Use the result of RunSeeded as the second for subsequent work.

        Assert.Equal(first.BestFitness, second.BestFitness); // Check that both runs reach the same best objective value.
        Assert.Equal(first.BestSolution, second.BestSolution); // Check that both runs retain the same best solution.
        Assert.Equal(first.Statistics.Evaluations, second.Statistics.Evaluations); // Check that both runs spend the same objective-call budget.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DuplicateOperatorIdsAreRejected() // Verify the scenario for duplicate operator ids are rejected.
    { // Set up the input and exercise the contract under test.
        var destroy = // Keep the destroy local to the operation that uses it below.
            new CountingDestroy(); // Construct the value used for destroy before invoking its consumers.

        var repair = // Keep the repair local to the operation that uses it below.
            new ImprovingRepair(); // Construct the value used for repair before invoking its consumers.

        Assert.Throws<ArgumentException>( // Check how the operation rejects this invalid input or state.
            () => // Defer the invalid call until the assertion can observe its exception.
                new AdaptiveLargeNeighborhoodSearchOptimizer<int,int>( // Construct the AdaptiveLargeNeighborhoodSearchOptimizer<int,int> value consumed at this point.
                    new ConstantInitial(10), // Construct the value consumed as input 1 to AdaptiveLargeNeighborhoodSearchOptimizer<int,int>.
                    new[] // Build the sequence from the typed elements supplied below.
                    { // List the values in the order expected by the receiving operation.
                        new AdaptiveLargeNeighborhoodDestroyOperator<int,int>( // Set entry 0 in the ordered data supplied by this initializer.
                            "same", // Supply this fixed value at argument 1 of AdaptiveLargeNeighborhoodDestroyOperator<int,int>.
                            destroy), // Supply destroy as input 2 to AdaptiveLargeNeighborhoodDestroyOperator<int,int>.
                        new AdaptiveLargeNeighborhoodDestroyOperator<int,int>( // Set entry 1 in the ordered data supplied by this initializer.
                            "same", // Supply this fixed value at argument 1 of AdaptiveLargeNeighborhoodDestroyOperator<int,int>.
                            destroy) // Supply destroy as input 2 to AdaptiveLargeNeighborhoodDestroyOperator<int,int>.
                    }, // Complete the ordered fixture data before the next operation.
                    new[] // Build the sequence from the typed elements supplied below.
                    { // List the values in the order expected by the receiving operation.
                        new AdaptiveLargeNeighborhoodRepairOperator<int,int>( // Set entry 0 in the ordered data supplied by this initializer.
                            "repair", // Supply this fixed value at argument 1 of AdaptiveLargeNeighborhoodRepairOperator<int,int>.
                            repair) // Supply repair as input 2 to AdaptiveLargeNeighborhoodRepairOperator<int,int>.
                    }, // Complete the ordered fixture data before the next operation.
                    EqualityComparer<int>.Default)); // Read the default value for AdaptiveLargeNeighborhoodSearchOptimizer<int,int>.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void StableIdCatalogAndTypedFactoryRegistrationAreAvailable() // Verify the scenario for stable id catalog and typed factory registration are available.
    { // Set up the input and exercise the contract under test.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "adaptive-large-neighborhood-search-ropke-pisinger-2006", // Supply the expected value from the fixture's contract.
            MetaheuristicAlgorithmIds.AdaptiveLargeNeighborhoodSearch); // Read the observed result to compare against the expectation.

        MetaheuristicCatalogEntry entry = // Keep the entry local to the operation that uses it below.
            MetaheuristicCatalog.GetRequired( // Compute entry from the inputs supplied in the following call.
                MetaheuristicAlgorithmIds.AdaptiveLargeNeighborhoodSearch); // Use MetaheuristicAlgorithmIds's adaptive large neighborhood search as an input to GetRequired.

        Assert.True(entry.RequiresComposition); // Require the predicate for this scenario to hold.
        Assert.Equal("10.1287/trsc.1050.0135", entry.Doi); // Compare the observed result with the fixture's expectation.

        var configured = // Keep the configured local to the operation that uses it below.
            CreateOptimizer( // Compute configured from the inputs supplied in the following call.
                new CountingDestroy(), // Construct the value consumed as input 1 to CreateOptimizer.
                new ImprovingRepair()); // Construct the value consumed as input 2 to CreateOptimizer.

        MetaheuristicFactory.Register( // Perform the register operation before continuing with this path.
            MetaheuristicAlgorithmIds.AdaptiveLargeNeighborhoodSearch, // Use MetaheuristicAlgorithmIds's adaptive large neighborhood search as an input to Register.
            () => configured, // Provide the callback that supplies this argument's behavior when invoked.
            replace: true); // Set the replace input explicitly for Register.

        AdaptiveLargeNeighborhoodSearchOptimizer<int,int> created = // Keep the created local to the operation that uses it below.
            MetaheuristicFactory.Create<AdaptiveLargeNeighborhoodSearchOptimizer<int,int>>( // Resolve the registered optimizer through the production catalog to verify its wiring.
                MetaheuristicAlgorithmIds.AdaptiveLargeNeighborhoodSearch); // Use MetaheuristicAlgorithmIds's adaptive large neighborhood search as an input to Create.

        Assert.Same(configured, created); // Verify that the operation preserves reference identity.
    } // End the scenario after all assertions have been evaluated.

    private static AdaptiveLargeNeighborhoodSearchOptimizer<int,int> // Construct the optimizer consumed by the caller.
        CreateOptimizer( // Expose the result of create optimizer through the AdaptiveLargeNeighborhoodSearchOptimizer<int,int> contract.
            CountingDestroy destroy, // Receive the destroy through the CountingDestroy contract.
            ImprovingRepair repair) => // Receive the repair through the ImprovingRepair contract.
        new( // Assemble the target-typed result using the ordered inputs below.
            new ConstantInitial(10), // Construct the value consumed as input 1 to the enclosing constructor.
            new[] // Build the sequence from the typed elements supplied below.
            { // List the values in the order expected by the receiving operation.
                new AdaptiveLargeNeighborhoodDestroyOperator<int,int>( // Set entry 0 in the ordered data supplied by this initializer.
                    "destroy", // Supply this fixed value at argument 1 of AdaptiveLargeNeighborhoodDestroyOperator<int,int>.
                    destroy) // Supply destroy as input 2 to AdaptiveLargeNeighborhoodDestroyOperator<int,int>.
            }, // Complete the ordered fixture data before the next operation.
            new[] // Build the sequence from the typed elements supplied below.
            { // List the values in the order expected by the receiving operation.
                new AdaptiveLargeNeighborhoodRepairOperator<int,int>( // Set entry 0 in the ordered data supplied by this initializer.
                    "repair", // Supply this fixed value at argument 1 of AdaptiveLargeNeighborhoodRepairOperator<int,int>.
                    repair) // Supply repair as input 2 to AdaptiveLargeNeighborhoodRepairOperator<int,int>.
            }, // Complete the ordered fixture data before the next operation.
            EqualityComparer<int>.Default); // Read the default value for the enclosing constructor.

    private static OptimizationResult<int> RunSeeded() // Expose the result of run seeded through the OptimizationResult<int> contract.
    { // Prepare the local state needed to produce the result of RunSeeded.
        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new AdaptiveLargeNeighborhoodSearchOptimizer<int,int>( // Construct the value used for optimizer before invoking its consumers.
                new ConstantInitial(20), // Construct the value consumed as input 1 to AdaptiveLargeNeighborhoodSearchOptimizer<int,int>.
                new[] // Build the sequence from the typed elements supplied below.
                { // List the values in the order expected by the receiving operation.
                    new AdaptiveLargeNeighborhoodDestroyOperator<int,int>( // Set entry 0 in the ordered data supplied by this initializer.
                        "d1", // Supply this fixed value at argument 1 of AdaptiveLargeNeighborhoodDestroyOperator<int,int>.
                        new RandomDestroy(0)), // Construct the value consumed as input 2 to AdaptiveLargeNeighborhoodDestroyOperator<int,int>.
                    new AdaptiveLargeNeighborhoodDestroyOperator<int,int>( // Set entry 1 in the ordered data supplied by this initializer.
                        "d2", // Supply this fixed value at argument 1 of AdaptiveLargeNeighborhoodDestroyOperator<int,int>.
                        new RandomDestroy(1)) // Construct the value consumed as input 2 to AdaptiveLargeNeighborhoodDestroyOperator<int,int>.
                }, // Complete the ordered fixture data before the next operation.
                new[] // Build the sequence from the typed elements supplied below.
                { // List the values in the order expected by the receiving operation.
                    new AdaptiveLargeNeighborhoodRepairOperator<int,int>( // Set entry 0 in the ordered data supplied by this initializer.
                        "r1", // Supply this fixed value at argument 1 of AdaptiveLargeNeighborhoodRepairOperator<int,int>.
                        new RandomRepair(0)), // Construct the value consumed as input 2 to AdaptiveLargeNeighborhoodRepairOperator<int,int>.
                    new AdaptiveLargeNeighborhoodRepairOperator<int,int>( // Set entry 1 in the ordered data supplied by this initializer.
                        "r2", // Supply this fixed value at argument 1 of AdaptiveLargeNeighborhoodRepairOperator<int,int>.
                        new RandomRepair(1)) // Construct the value consumed as input 2 to AdaptiveLargeNeighborhoodRepairOperator<int,int>.
                }, // Complete the ordered fixture data before the next operation.
                EqualityComparer<int>.Default); // Read the default value for AdaptiveLargeNeighborhoodSearchOptimizer<int,int>.

        return optimizer.Optimize( // Return the result of the operation configured by the following arguments.
            new MinProblem(), // Construct the value consumed as input 1 to Optimize.
            new AdaptiveLargeNeighborhoodSearchParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                DestructionSize = 2, // Set the constructed object's destruction size before using it.
                MaximumIterations = 12, // Bound the number of search updates this fixture can run.
                SegmentLength = 4, // Set the constructed object's segment length before using it.
                InitialTemperature = 2.0, // Set the constructed object's initial temperature before using it.
                CoolingRate = 0.99 // Set the constructed object's cooling rate before using it.
            }, // Keep the completed fixture settings together as one input.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
            new OptimizationOptions { Seed = 20260822UL }, // Control the input random stream so repeated runs can be compared.
            cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.
    } // End RunSeeded after resolving its result or failure path.

    private sealed class MinProblem : IOptimizationProblem<int> // Provide the IOptimizationProblem<int> contract through MinProblem.
    { // Keep scenario setup and checks for MinProblem together.
        public OptimizationSense Sense => // Expose the sense through this member.
            OptimizationSense.Minimize; // Resolve the value returned as the sense.

        public double Evaluate(int solution) => // Score the fixture's integer representation through its objective contract.
            solution; // Use the supplied integer value directly as the fixture objective.
    } // End the fixture scope for MinProblem.

    private sealed class ConstantInitial : // Keep the fixture inputs and operations supplied by ConstantInitial together.
        INeighborhoodSearchInitialSolutionGenerator<int> // Provide the INeighborhoodSearchInitialSolutionGenerator<int> contract through this implementation.
    { // Keep scenario setup and checks for ConstantInitial together.
        private readonly int _value; // Retain the fixture's value for use across its operations.

        public ConstantInitial(int value) // Initialize a ConstantInitial with the state supplied by its caller.
        { // Establish the initial state of ConstantInitial.
            _value = value; // Set the value for later work on this path.
        } // Complete ConstantInitial construction after its initialization steps.

        public int Create( // Construct the  consumed by the caller.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) => // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            _value; // Produce the result of Create from this expression.
    } // End the fixture scope for ConstantInitial.

    private sealed class CountingDestroy : // Keep the fixture inputs and operations supplied by CountingDestroy together.
        ILargeNeighborhoodDestroyOperator<int,int> // Provide the ILargeNeighborhoodDestroyOperator<int,int> contract through this implementation.
    { // Keep scenario setup and checks for CountingDestroy together.
        public int Calls { get; private set; } // Expose the calls through this member.

        public int Destroy( // Apply the fixture's destruction operation and return the information removed.
            ref int partialSolution, // Permit the fixture to mutate the partial integer candidate during construction.
            int destructionSize, // Use the caller's destruction size to scope this operation.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Prepare the local state needed to produce the result of Destroy.
            Calls++; // Advance the calls after processing the current value.
            partialSolution -= destructionSize; // Remove this contribution from the partial solution.
            return destructionSize; // Pass the resulting destruction size back to the caller.
        } // End Destroy after resolving its result or failure path.
    } // End the fixture scope for CountingDestroy.

    private sealed class ImprovingRepair : // Keep the fixture inputs and operations supplied by ImprovingRepair together.
        ILargeNeighborhoodRepairOperator<int,int> // Provide the ILargeNeighborhoodRepairOperator<int,int> contract through this implementation.
    { // Keep scenario setup and checks for ImprovingRepair together.
        public int Calls { get; private set; } // Expose the calls through this member.

        public void Repair( // Apply the fixture repair that enforces the representation's required state.
            ref int partialSolution, // Permit the fixture to mutate the partial integer candidate during construction.
            in int removedComponents, // Receive the removed components through the int contract.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Apply the proposed operation to the supplied candidate or state.
            Calls++; // Advance the calls after processing the current value.
            partialSolution += removedComponents - 1; // Accumulate this contribution in the partial solution.
        } // End the update before the surrounding search consumes the resulting state.
    } // End the fixture scope for ImprovingRepair.

    private sealed class RandomDestroy : // Keep the fixture inputs and operations supplied by RandomDestroy together.
        ILargeNeighborhoodDestroyOperator<int,int> // Provide the ILargeNeighborhoodDestroyOperator<int,int> contract through this implementation.
    { // Keep scenario setup and checks for RandomDestroy together.
        private readonly int _bias; // Retain the fixture's bias for use across its operations.

        public RandomDestroy(int bias) // Initialize a RandomDestroy with the state supplied by its caller.
        { // Establish the initial state of RandomDestroy.
            _bias = bias; // Set the bias for later work on this path.
        } // Complete RandomDestroy construction after its initialization steps.

        public int Destroy( // Apply the fixture's destruction operation and return the information removed.
            ref int partialSolution, // Permit the fixture to mutate the partial integer candidate during construction.
            int destructionSize, // Use the caller's destruction size to scope this operation.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Prepare the local state needed to produce the result of Destroy.
            int removed = // Keep the removed local to the operation that uses it below.
                destructionSize + // Include the destruction size in the accumulated sum.
                _bias + // Include the bias in the accumulated sum.
                random.NextInt32(0, 2); // Draw an integer from the current random source.

            partialSolution -= removed; // Remove this contribution from the partial solution.
            return removed; // Pass the resulting removed back to the caller.
        } // End Destroy after resolving its result or failure path.
    } // End the fixture scope for RandomDestroy.

    private sealed class RandomRepair : // Keep the fixture inputs and operations supplied by RandomRepair together.
        ILargeNeighborhoodRepairOperator<int,int> // Provide the ILargeNeighborhoodRepairOperator<int,int> contract through this implementation.
    { // Keep scenario setup and checks for RandomRepair together.
        private readonly int _bias; // Retain the fixture's bias for use across its operations.

        public RandomRepair(int bias) // Initialize a RandomRepair with the state supplied by its caller.
        { // Establish the initial state of RandomRepair.
            _bias = bias; // Set the bias for later work on this path.
        } // Complete RandomRepair construction after its initialization steps.

        public void Repair( // Apply the fixture repair that enforces the representation's required state.
            ref int partialSolution, // Permit the fixture to mutate the partial integer candidate during construction.
            in int removedComponents, // Receive the removed components through the int contract.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            IRandomSource random) // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        { // Apply the proposed operation to the supplied candidate or state.
            partialSolution += // Accumulate this contribution in the partial solution.
                removedComponents - // Use the removed components as the starting value of the difference.
                _bias - // Subtract the bias from the first term.
                random.NextInt32(0, 2); // Draw an integer from the current random source.
        } // End the update before the surrounding search consumes the resulting state.
    } // End the fixture scope for RandomRepair.

    private sealed class CountingRandomSource : IRandomSource // Provide the IRandomSource contract through CountingRandomSource.
    { // Keep scenario setup and checks for CountingRandomSource together.
        private readonly double _nextDouble; // Retain the fixture's next double for use across its operations.

        public CountingRandomSource(double nextDouble) // Initialize a CountingRandomSource with the state supplied by its caller.
        { // Establish the initial state of CountingRandomSource.
            if (!double.IsFinite(nextDouble) || // Reject the invalid input or state before the remaining operation can use it.
                nextDouble < 0.0 || // Allow this condition as an alternative to the preceding predicate.
                nextDouble >= 1.0) // Allow this final alternative to satisfy the branch condition.
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new ArgumentOutOfRangeException(nameof(nextDouble)); // Stop this path and report the exception instead of returning a partial result.
            } // Keep the validation failure inside the guard condition.

            _nextDouble = nextDouble; // Set the next double for later work on this path.
        } // Complete CountingRandomSource construction after its initialization steps.

        public ulong Seed => 0UL; // Expose the seed through this member.
        public int NextDoubleCalls { get; private set; } // Expose the next double calls through this member.
        public ulong NextUInt64() => 0UL; // Return a fixed unsigned draw to make this fixture deterministic.

        public double NextDouble() // Supply controlled floating-point draws for the scenario.
        { // Prepare the local state needed to produce the result of NextDouble.
            NextDoubleCalls++; // Advance the next double calls after processing the current value.
            return _nextDouble; // Pass the resulting next double back to the caller.
        } // End NextDouble after resolving its result or failure path.

        public int NextInt32(int exclusiveMax) // Expose the result of next int32 through the int contract.
        { // Prepare the local state needed to produce the result of NextInt32.
            if (exclusiveMax <= 0) // Reject the invalid input or state before the remaining operation can use it.
                throw new ArgumentOutOfRangeException(nameof(exclusiveMax)); // Stop this path and report the exception instead of returning a partial result.

            return 0; // Use this fixed outcome to exercise the caller's handling of the fixture.
        } // End NextInt32 after resolving its result or failure path.

        public int NextInt32( // Implement the integer draw contract used by the controlled random fixture.
            int inclusiveMin, // Receive the inclusive min through the int contract.
            int exclusiveMax) // Receive the exclusive max through the int contract.
        { // Prepare the local state needed to produce the result of NextInt32.
            if (inclusiveMin >= exclusiveMax) // Reject the invalid input or state before the remaining operation can use it.
                throw new ArgumentOutOfRangeException(nameof(exclusiveMax)); // Stop this path and report the exception instead of returning a partial result.

            return inclusiveMin; // Pass the resulting inclusive min back to the caller.
        } // End NextInt32 after resolving its result or failure path.

        public void Fill(Span<byte> buffer) // Perform fill using the supplied inputs.
        { // Limit intermediate state for Fill to the current operation.
            buffer.Clear(); // Discard the previous contents before this storage is reused.
        } // Return control to the caller after Fill completes.
    } // End the fixture scope for CountingRandomSource.
} // End the fixture scope for AdaptiveLargeNeighborhoodSearchTests.
