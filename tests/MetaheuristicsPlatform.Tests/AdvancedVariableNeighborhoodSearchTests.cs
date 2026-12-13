using MetaheuristicsPlatform.Algorithms.Neighborhood; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class AdvancedVariableNeighborhoodSearchTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for AdvancedVariableNeighborhoodSearchTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void RvnsFindsImprovementWithoutLocalSearch() // Verify the scenario for rvns finds improvement without local search.
    { // Set up the input and exercise the contract under test.
        var first = new CountingPerturbation(static (ref int _) => { }); // Keep the first local to the operation that uses it below.
        var second = new CountingPerturbation(static (ref int x) => x = 10); // Keep the second local to the operation that uses it below.

        var optimizer = new ReducedVariableNeighborhoodSearchOptimizer<int>( // Keep the optimizer local to the operation that uses it below.
            Initial(0), // Use the value computed by Initial as an input to ReducedVariableNeighborhoodSearchOptimizer<int>.
            new ISolutionPerturbation<int>[] { first, second }); // Supply the ordered entries as one input to the enclosing operation.

        OptimizationResult<int> result = optimizer.Optimize( // Retain the integer optimization result for the assertions that follow.
            new QuadraticProblem(10), // Construct the value consumed as input 1 to Optimize.
            new ReducedVariableNeighborhoodSearchParameters { MaximumCycles = 1 }, // Construct the value consumed as input 2 to Optimize.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(10, result.BestSolution); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0.0, result.BestFitness, 12); // Compare the observed result with the fixture's expectation.
        Assert.Equal("MaximumReducedVnsCycles", result.StopDecision.Criterion); // Compare the observed result with the fixture's expectation.
        Assert.Equal(2, first.Calls); // Compare the observed result with the fixture's expectation.
        Assert.Equal(2, second.Calls); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void GvnsUsesVariableNeighborhoodDescentAsImprovementPhase() // Verify the scenario for gvns uses variable neighborhood descent as improvement phase.
    { // Set up the input and exercise the contract under test.
        var optimizer = new GeneralVariableNeighborhoodSearchOptimizer<int>( // Keep the optimizer local to the operation that uses it below.
            Initial(0), // Use the value computed by Initial as an input to GeneralVariableNeighborhoodSearchOptimizer<int>.
            new ISolutionPerturbation<int>[] // Provide the integer perturbations that the fixture makes available to the search.
            { // List the values in the order expected by the receiving operation.
                Perturb(static (ref int x) => x = 5) // Set entry 0 in the ordered data supplied by this initializer.
            }, // Complete the ordered fixture data before the next operation.
            new ILocalSearchProcedure<int>[] // Supply the ordered entries as one input to the enclosing operation.
            { // List the values in the order expected by the receiving operation.
                new ConditionalLocalSearch(5, 8), // Set entry 0 in the ordered data supplied by this initializer.
                new ConditionalLocalSearch(8, 10) // Set entry 1 in the ordered data supplied by this initializer.
            }); // Complete the initialized argument before invoking the surrounding operation.

        OptimizationResult<int> result = optimizer.Optimize( // Retain the integer optimization result for the assertions that follow.
            new QuadraticProblem(10), // Construct the value consumed as input 1 to Optimize.
            new GeneralVariableNeighborhoodSearchParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                MaximumCycles = 1, // Set the constructed object's maximum cycles before using it.
                MaximumNeighborhoodRestarts = 20 // Set the constructed object's maximum neighborhood restarts before using it.
            }, // Keep the completed fixture settings together as one input.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(10, result.BestSolution); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0.0, result.BestFitness, 12); // Compare the observed result with the fixture's expectation.
        Assert.Equal("MaximumGeneralVnsCycles", result.StopDecision.Criterion); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SvnsAcceptsWorseDistantCandidateAndEscapesValley() // Verify the scenario for svns accepts worse distant candidate and escapes valley.
    { // Set up the input and exercise the contract under test.
        var optimizer = new SkewedVariableNeighborhoodSearchOptimizer<int>( // Keep the optimizer local to the operation that uses it below.
            Initial(0), // Use the value computed by Initial as an input to SkewedVariableNeighborhoodSearchOptimizer<int>.
            new ISolutionPerturbation<int>[] // Provide the integer perturbations that the fixture makes available to the search.
            { // List the values in the order expected by the receiving operation.
                Perturb( // Set entry 0 in the ordered data supplied by this initializer.
                    static (ref int x) => // Supply a callback that the enclosing operation invokes with its current input.
                    { // List the expected fixture values in the order they are consumed.
                        if (x < 2) // Enter this case when the value reaches the lower side of the comparison boundary.
                        { // List the expected fixture values in the order they are consumed.
                            x++; // Advance the x after processing the current value.
                        } // Complete the ordered fixture data before the next operation.
                    }) // Complete the ordered fixture data before the next operation.
            }, // Complete the ordered fixture data before the next operation.
            new IdentityLocalSearch(), // Construct the value consumed as input 3 to SkewedVariableNeighborhoodSearchOptimizer<int>.
            new AbsoluteDistance()); // Construct the value consumed as input 4 to SkewedVariableNeighborhoodSearchOptimizer<int>.

        OptimizationResult<int> result = optimizer.Optimize( // Retain the integer optimization result for the assertions that follow.
            new ThreePointValleyProblem(), // Construct the value consumed as input 1 to Optimize.
            new SkewedVariableNeighborhoodSearchParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                MaximumCycles = 1, // Set the constructed object's maximum cycles before using it.
                Alpha = 2.0 // Set the constructed object's alpha before using it.
            }, // Keep the completed fixture settings together as one input.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(2, result.BestSolution); // Compare the observed result with the fixture's expectation.
        Assert.Equal(-10.0, result.BestFitness, 12); // Compare the observed result with the fixture's expectation.
        Assert.Equal("MaximumSkewedVnsCycles", result.StopDecision.Criterion); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SvnsWithZeroAlphaRejectsStrictlyWorseRecentering() // Verify the scenario for svns with zero alpha rejects strictly worse recentering.
    { // Set up the input and exercise the contract under test.
        var optimizer = new SkewedVariableNeighborhoodSearchOptimizer<int>( // Keep the optimizer local to the operation that uses it below.
            Initial(0), // Use the value computed by Initial as an input to SkewedVariableNeighborhoodSearchOptimizer<int>.
            new ISolutionPerturbation<int>[] // Provide the integer perturbations that the fixture makes available to the search.
            { // List the values in the order expected by the receiving operation.
                Perturb(static (ref int x) => x = 1) // Set entry 0 in the ordered data supplied by this initializer.
            }, // Complete the ordered fixture data before the next operation.
            new IdentityLocalSearch(), // Construct the value consumed as input 3 to SkewedVariableNeighborhoodSearchOptimizer<int>.
            new AbsoluteDistance()); // Construct the value consumed as input 4 to SkewedVariableNeighborhoodSearchOptimizer<int>.

        OptimizationResult<int> result = optimizer.Optimize( // Retain the integer optimization result for the assertions that follow.
            new ThreePointValleyProblem(), // Construct the value consumed as input 1 to Optimize.
            new SkewedVariableNeighborhoodSearchParameters // Construct the value consumed as input 2 to Optimize.
            { // Supply the configuration values before the constructed object is used.
                MaximumCycles = 1, // Set the constructed object's maximum cycles before using it.
                Alpha = 0.0 // Set the constructed object's alpha before using it.
            }, // Keep the completed fixture settings together as one input.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(0, result.BestSolution); // Compare the observed result with the fixture's expectation.
        Assert.Equal(0.0, result.BestFitness, 12); // Compare the observed result with the fixture's expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SvnsRejectsInvalidDomainDistance() // Verify the scenario for svns rejects invalid domain distance.
    { // Set up the input and exercise the contract under test.
        var optimizer = new SkewedVariableNeighborhoodSearchOptimizer<int>( // Keep the optimizer local to the operation that uses it below.
            Initial(0), // Use the value computed by Initial as an input to SkewedVariableNeighborhoodSearchOptimizer<int>.
            new ISolutionPerturbation<int>[] // Provide the integer perturbations that the fixture makes available to the search.
            { // List the values in the order expected by the receiving operation.
                Perturb(static (ref int x) => x = 1) // Set entry 0 in the ordered data supplied by this initializer.
            }, // Complete the ordered fixture data before the next operation.
            new IdentityLocalSearch(), // Construct the value consumed as input 3 to SkewedVariableNeighborhoodSearchOptimizer<int>.
            new InvalidDistance()); // Construct the value consumed as input 4 to SkewedVariableNeighborhoodSearchOptimizer<int>.

        Assert.Throws<InvalidOperationException>(() => // Check how the operation rejects this invalid input or state.
            optimizer.Optimize( // Exercise the configured search through its usual entry point.
                new ThreePointValleyProblem(), // Construct the value consumed as input 1 to Optimize.
                new SkewedVariableNeighborhoodSearchParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    MaximumCycles = 1, // Set the constructed object's maximum cycles before using it.
                    Alpha = 1.0 // Set the constructed object's alpha before using it.
                }, // Keep the completed fixture settings together as one input.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
                cancellationToken: TestContext.Current.CancellationToken)); // Pass the caller's cancellation signal to Optimize.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void AdvancedVnsParametersRejectInvalidValues() // Verify the scenario for advanced vns parameters reject invalid values.
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new ReducedVariableNeighborhoodSearchParameters // Check the preconditions enforced by Validate before continuing.
            { // Supply the configuration values before the constructed object is used.
                MaximumCycles = 0 // Set the constructed object's maximum cycles before using it.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GeneralVariableNeighborhoodSearchParameters // Check the preconditions enforced by Validate before continuing.
            { // Supply the configuration values before the constructed object is used.
                MaximumCycles = 0 // Set the constructed object's maximum cycles before using it.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GeneralVariableNeighborhoodSearchParameters // Check the preconditions enforced by Validate before continuing.
            { // Supply the configuration values before the constructed object is used.
                MaximumNeighborhoodRestarts = 0 // Set the constructed object's maximum neighborhood restarts before using it.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new SkewedVariableNeighborhoodSearchParameters // Check the preconditions enforced by Validate before continuing.
            { // Supply the configuration values before the constructed object is used.
                Alpha = -0.1 // Set the constructed object's alpha before using it.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void AdvancedVnsRequiresItsCompositionComponents() // Verify the scenario for advanced vns requires its composition components.
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentException>(() => // Check how the operation rejects this invalid input or state.
            new ReducedVariableNeighborhoodSearchOptimizer<int>( // Construct the ReducedVariableNeighborhoodSearchOptimizer<int> value consumed at this point.
                Initial(0), // Use the value computed by Initial as an input to ReducedVariableNeighborhoodSearchOptimizer<int>.
                Array.Empty<ISolutionPerturbation<int>>())); // Use the value computed by Empty as an input to ReducedVariableNeighborhoodSearchOptimizer<int>.

        Assert.Throws<ArgumentException>(() => // Check how the operation rejects this invalid input or state.
            new GeneralVariableNeighborhoodSearchOptimizer<int>( // Construct the GeneralVariableNeighborhoodSearchOptimizer<int> value consumed at this point.
                Initial(0), // Use the value computed by Initial as an input to GeneralVariableNeighborhoodSearchOptimizer<int>.
                new ISolutionPerturbation<int>[] // Provide the integer perturbations that the fixture makes available to the search.
                { // List the values in the order expected by the receiving operation.
                    Perturb(static (ref int _) => { }) // Set entry 0 in the ordered data supplied by this initializer.
                }, // Complete the ordered fixture data before the next operation.
                Array.Empty<ILocalSearchProcedure<int>>())); // Use the value computed by Empty as an input to GeneralVariableNeighborhoodSearchOptimizer<int>.

        Assert.Throws<ArgumentNullException>(() => // Check how the operation rejects this invalid input or state.
            new SkewedVariableNeighborhoodSearchOptimizer<int>( // Construct the SkewedVariableNeighborhoodSearchOptimizer<int> value consumed at this point.
                Initial(0), // Use the value computed by Initial as an input to SkewedVariableNeighborhoodSearchOptimizer<int>.
                new ISolutionPerturbation<int>[] // Provide the integer perturbations that the fixture makes available to the search.
                { // List the values in the order expected by the receiving operation.
                    Perturb(static (ref int _) => { }) // Set entry 0 in the ordered data supplied by this initializer.
                }, // Complete the ordered fixture data before the next operation.
                new IdentityLocalSearch(), // Construct the value consumed as input 3 to SkewedVariableNeighborhoodSearchOptimizer<int>.
                null!)); // Use the value after applying the operation specified for this argument.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void CatalogContainsAdvancedVariableNeighborhoodStableIds() // Verify the scenario for catalog contains advanced variable neighborhood stable ids.
    { // Set up the input and exercise the contract under test.
        foreach (string id in new[] // Process each id from the supplied sequence.
                 { // List the values in the order expected by the receiving operation.
                     "reduced-variable-neighborhood-search", // Set the deterministic fixture value at position 0.
                     "general-variable-neighborhood-search", // Set the deterministic fixture value at position 1.
                     "skewed-variable-neighborhood-search-hansen-mladenovic-2001" // Set the deterministic fixture value at position 2.
                 }) // Complete the ordered fixture data before the next operation.
        { // Handle the current id from the input sequence.
            MetaheuristicCatalogEntry entry = MetaheuristicCatalog.GetRequired(id); // Keep the entry local to the operation that uses it below.
            Assert.Equal(id, entry.Id); // Compare the observed result with the fixture's expectation.
            Assert.True(entry.RequiresComposition); // Require the predicate for this scenario to hold.
        } // Finish the current id before advancing the sequence.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void PublicAlgorithmIdsExposeAdvancedVariableNeighborhoodMethods() // Verify the scenario for public algorithm ids expose advanced variable neighborhood methods.
    { // Set up the input and exercise the contract under test.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "reduced-variable-neighborhood-search", // Supply the expected value from the fixture's contract.
            MetaheuristicAlgorithmIds.ReducedVariableNeighborhoodSearch); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "general-variable-neighborhood-search", // Supply the expected value from the fixture's contract.
            MetaheuristicAlgorithmIds.GeneralVariableNeighborhoodSearch); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "skewed-variable-neighborhood-search-hansen-mladenovic-2001", // Supply the expected value from the fixture's contract.
            MetaheuristicAlgorithmIds.SkewedVariableNeighborhoodSearch); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void AdvancedVnsDescriptorsCarryCanonicalReferences() // Verify the scenario for advanced vns descriptors carry canonical references.
    { // Set up the input and exercise the contract under test.
        var rvns = new ReducedVariableNeighborhoodSearchOptimizer<int>( // Keep the rvns local to the operation that uses it below.
            Initial(0), // Use the value computed by Initial as an input to ReducedVariableNeighborhoodSearchOptimizer<int>.
            new ISolutionPerturbation<int>[] // Provide the integer perturbations that the fixture makes available to the search.
            { // List the values in the order expected by the receiving operation.
                Perturb(static (ref int _) => { }) // Set entry 0 in the ordered data supplied by this initializer.
            }); // Complete the initialized argument before invoking the surrounding operation.

        var svns = new SkewedVariableNeighborhoodSearchOptimizer<int>( // Keep the svns local to the operation that uses it below.
            Initial(0), // Use the value computed by Initial as an input to SkewedVariableNeighborhoodSearchOptimizer<int>.
            new ISolutionPerturbation<int>[] // Provide the integer perturbations that the fixture makes available to the search.
            { // List the values in the order expected by the receiving operation.
                Perturb(static (ref int _) => { }) // Set entry 0 in the ordered data supplied by this initializer.
            }, // Complete the ordered fixture data before the next operation.
            new IdentityLocalSearch(), // Construct the value consumed as input 3 to SkewedVariableNeighborhoodSearchOptimizer<int>.
            new AbsoluteDistance()); // Construct the value consumed as input 4 to SkewedVariableNeighborhoodSearchOptimizer<int>.

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            rvns.Descriptor.References, // Supply the value or collection used by this containment assertion.
            reference => reference.Doi == "10.1007/s13675-016-0075-x"); // Provide the callback that supplies this argument's behavior when invoked.

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            svns.Descriptor.References, // Supply the value or collection used by this containment assertion.
            reference => reference.Doi == "10.1016/S0377-2217(00)00100-4"); // Provide the callback that supplies this argument's behavior when invoked.
    } // End the scenario after all assertions have been evaluated.

    private static INeighborhoodSearchInitialSolutionGenerator<int> Initial(int value) => // Expose the result of initial through the INeighborhoodSearchInitialSolutionGenerator<int> contract.
        new DelegateNeighborhoodSearchInitialSolutionGenerator<int>((_, _) => value); // Produce the result of Initial from this expression.

    private delegate void RefIntAction(ref int value); // Define the caller-supplied operation represented by RefIntAction.

    private static ISolutionPerturbation<int> Perturb(RefIntAction action) => // Expose the result of perturb through the ISolutionPerturbation<int> contract.
        new DelegateSolutionPerturbation<int>( // Produce the result of Perturb from this expression.
            (ref int solution, // Provide the callback that supplies this argument's behavior when invoked.
             IOptimizationProblem<int> _, // Receive the inputs provided by the operation that invokes this callback.
             MetaheuristicsPlatform.Random.IRandomSource __) => // Provide the callback evaluated by the enclosing operation.
                action(ref solution)); // Expose the result of perturb through the ISolutionPerturbation<int> contract.

    private sealed class CountingPerturbation : ISolutionPerturbation<int> // Provide the ISolutionPerturbation<int> contract through CountingPerturbation.
    { // Keep scenario setup and checks for CountingPerturbation together.
        private readonly RefIntAction _action; // Retain the fixture's action for use across its operations.

        public CountingPerturbation(RefIntAction action) => _action = action; // Initialize the state owned by this CountingPerturbation instance.

        public int Calls { get; private set; } // Expose the calls through this member.

        public void Perturb( // Perform perturb using the supplied inputs.
            ref int solution, // Permit the fixture operation to update the integer solution in place.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            MetaheuristicsPlatform.Random.IRandomSource random) // Use the caller's random stream supplied by the caller.
        { // Limit intermediate state for Perturb to the current operation.
            Calls++; // Advance the calls after processing the current value.
            _action(ref solution); // Perform the action operation before continuing with this path.
        } // Return control to the caller after Perturb completes.
    } // End the fixture scope for CountingPerturbation.

    private sealed class ConditionalLocalSearch : ILocalSearchProcedure<int> // Provide the ILocalSearchProcedure<int> contract through ConditionalLocalSearch.
    { // Keep scenario setup and checks for ConditionalLocalSearch together.
        private readonly int _from; // Retain the fixture's from for use across its operations.
        private readonly int _to; // Keep the to as state owned by this type.

        public ConditionalLocalSearch(int from, int to) // Initialize a ConditionalLocalSearch with the state supplied by its caller.
        { // Establish the initial state of ConditionalLocalSearch.
            _from = from; // Set the from for later work on this path.
            _to = to; // Set the to for later work on this path.
        } // Complete ConditionalLocalSearch construction after its initialization steps.

        public LocalSearchProcedureResult Improve( // Run the local improvement and report its result through the shared procedure contract.
            ref int solution, // Permit the fixture operation to update the integer solution in place.
            double currentFitness, // Receive the recorded score of the current candidate before proposing an update.
            OptimizationContext<int> context, // Use the context carrying run state and services supplied by the caller.
            ISolutionCloner<int> solutionCloner, // Use the solution snapshot policy supplied by the caller.
            CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
        { // Prepare the local state needed to produce the result of Improve.
            if (solution != _from) // Handle the case where the compared values differ.
            { // Resolve this case immediately instead of running the rest of the operation.
                return new LocalSearchProcedureResult( // Return the local-search outcome and its accounting through the common result contract.
                    currentFitness, // Pass the current fitness to LocalSearchProcedureResult.
                    0, // Supply this fixed value at argument 2 of LocalSearchProcedureResult.
                    localOptimum: true, // Supply the fixture's local-optimum flag to the returned procedure result.
                    StoppingDecision.Continue("LocalOptimum")); // Use the value computed by Continue as an input to LocalSearchProcedureResult.
            } // Continue into the remaining work only when this early-return condition does not hold.

            double candidateFitness = context.Evaluate(_to); // Compute the proposed fitness once for the operations that follow.

            if (!context.Problem.Sense.IsBetter(candidateFitness, currentFitness)) // Handle the case rejected by the predicate.
            { // Enter the replacement path only for a better objective under the configured sense.
                return new LocalSearchProcedureResult( // Return the local-search outcome and its accounting through the common result contract.
                    currentFitness, // Pass the current fitness to LocalSearchProcedureResult.
                    0, // Supply this fixed value at argument 2 of LocalSearchProcedureResult.
                    localOptimum: true, // Supply the fixture's local-optimum flag to the returned procedure result.
                    StoppingDecision.Continue("LocalOptimum")); // Use the value computed by Continue as an input to LocalSearchProcedureResult.
            } // Keep the improvement update within the successful comparison branch.

            solution = _to; // Update the solution representation for the current search step.

            return new LocalSearchProcedureResult( // Return the local-search outcome and its accounting through the common result contract.
                candidateFitness, // Pass the proposed fitness to LocalSearchProcedureResult.
                1, // Supply this fixed value at argument 2 of LocalSearchProcedureResult.
                localOptimum: true, // Supply the fixture's local-optimum flag to the returned procedure result.
                StoppingDecision.Continue("LocalOptimum")); // Use the value computed by Continue as an input to LocalSearchProcedureResult.
        } // End Improve after resolving its result or failure path.
    } // End the fixture scope for ConditionalLocalSearch.

    private sealed class IdentityLocalSearch : ILocalSearchProcedure<int> // Provide the ILocalSearchProcedure<int> contract through IdentityLocalSearch.
    { // Keep scenario setup and checks for IdentityLocalSearch together.
        public LocalSearchProcedureResult Improve( // Run the local improvement and report its result through the shared procedure contract.
            ref int solution, // Permit the fixture operation to update the integer solution in place.
            double currentFitness, // Receive the recorded score of the current candidate before proposing an update.
            OptimizationContext<int> context, // Use the context carrying run state and services supplied by the caller.
            ISolutionCloner<int> solutionCloner, // Use the solution snapshot policy supplied by the caller.
            CancellationToken cancellationToken) => // Receive the cancellation signal owned by the caller.
            new( // Assemble the target-typed result using the ordered inputs below.
                currentFitness, // Initialize the constructed value using the current fitness.
                acceptedMoves: 0, // Set the accepted moves input explicitly for the target-typed constructor.
                localOptimum: true, // Supply the fixture's local-optimum flag to the returned procedure result.
                StoppingDecision.Continue("LocalOptimum")); // Use the value computed by Continue as argument 4.
    } // End the fixture scope for IdentityLocalSearch.

    private sealed class AbsoluteDistance : ISolutionDistance<int> // Provide the ISolutionDistance<int> contract through AbsoluteDistance.
    { // Keep scenario setup and checks for AbsoluteDistance together.
        public double Distance(in int first, in int second) => // Expose the result of distance through the double contract.
            Math.Abs(first - second); // Use the magnitude so the sign does not affect this quantity.
    } // End the fixture scope for AbsoluteDistance.

    private sealed class InvalidDistance : ISolutionDistance<int> // Provide the ISolutionDistance<int> contract through InvalidDistance.
    { // Keep scenario setup and checks for InvalidDistance together.
        public double Distance(in int first, in int second) => -1.0; // Expose the result of distance through the double contract.
    } // End the fixture scope for InvalidDistance.

    private sealed class QuadraticProblem : IOptimizationProblem<int> // Provide the IOptimizationProblem<int> contract through QuadraticProblem.
    { // Keep scenario setup and checks for QuadraticProblem together.
        private readonly int _target; // Retain the fixture's target for use across its operations.

        public QuadraticProblem(int target) => _target = target; // Initialize the state owned by this QuadraticProblem instance.

        public OptimizationSense Sense => OptimizationSense.Minimize; // Define the fixture objective so smaller values are preferred.

        public double Evaluate(int solution) => // Score the fixture's integer representation through its objective contract.
            (solution - _target) * (double)(solution - _target); // Produce the result of Evaluate from this expression.
    } // End the fixture scope for QuadraticProblem.

    private sealed class ThreePointValleyProblem : IOptimizationProblem<int> // Provide the IOptimizationProblem<int> contract through ThreePointValleyProblem.
    { // Keep scenario setup and checks for ThreePointValleyProblem together.
        public OptimizationSense Sense => OptimizationSense.Minimize; // Define the fixture objective so smaller values are preferred.

        public double Evaluate(int solution) => // Score the fixture's integer representation through its objective contract.
            solution switch // Produce the result of Evaluate from this expression.
            { // Choose an outcome according to the incoming mode or category.
                0 => 0.0, // Supply the result associated with this explicit selector value.
                1 => 1.0, // Supply the result associated with this explicit selector value.
                2 => -10.0, // Supply the result associated with this explicit selector value.
                _ => 1000.0 // Use this fallback for modes that have no more specific branch.
            }; // Expose the result of evaluate through the double contract.
    } // End the fixture scope for ThreePointValleyProblem.
} // End the fixture scope for AdvancedVariableNeighborhoodSearchTests.
