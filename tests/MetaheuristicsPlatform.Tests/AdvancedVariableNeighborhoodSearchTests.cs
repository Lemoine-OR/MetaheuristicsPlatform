using MetaheuristicsPlatform.Algorithms.Neighborhood; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class AdvancedVariableNeighborhoodSearchTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for AdvancedVariableNeighborhoodSearchTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void RvnsFindsImprovementWithoutLocalSearch()
    { // Set up the input and exercise the contract under test.
        var first = new CountingPerturbation(static (ref int _) => { });
        var second = new CountingPerturbation(static (ref int x) => x = 10);

        var optimizer = new ReducedVariableNeighborhoodSearchOptimizer<int>(
            Initial(0),
            new ISolutionPerturbation<int>[] { first, second });

        OptimizationResult<int> result = optimizer.Optimize( // Retain the integer optimization result for the assertions that follow.
            new QuadraticProblem(10),
            new ReducedVariableNeighborhoodSearchParameters { MaximumCycles = 1 },
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(10, result.BestSolution);
        Assert.Equal(0.0, result.BestFitness, 12);
        Assert.Equal("MaximumReducedVnsCycles", result.StopDecision.Criterion);
        Assert.Equal(2, first.Calls);
        Assert.Equal(2, second.Calls);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void GvnsUsesVariableNeighborhoodDescentAsImprovementPhase()
    { // Set up the input and exercise the contract under test.
        var optimizer = new GeneralVariableNeighborhoodSearchOptimizer<int>(
            Initial(0),
            new ISolutionPerturbation<int>[]
            { // List the values in the order expected by the receiving operation.
                Perturb(static (ref int x) => x = 5)
            }, // Complete the ordered fixture data before the next operation.
            new ILocalSearchProcedure<int>[]
            { // List the values in the order expected by the receiving operation.
                new ConditionalLocalSearch(5, 8),
                new ConditionalLocalSearch(8, 10)
            });

        OptimizationResult<int> result = optimizer.Optimize( // Retain the integer optimization result for the assertions that follow.
            new QuadraticProblem(10),
            new GeneralVariableNeighborhoodSearchParameters
            { // Supply the configuration values before the constructed object is used.
                MaximumCycles = 1, // Set the constructed object's maximum cycles before using it.
                MaximumNeighborhoodRestarts = 20 // Set the constructed object's maximum neighborhood restarts before using it.
            }, // Keep the completed fixture settings together as one input.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(10, result.BestSolution);
        Assert.Equal(0.0, result.BestFitness, 12);
        Assert.Equal("MaximumGeneralVnsCycles", result.StopDecision.Criterion);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SvnsAcceptsWorseDistantCandidateAndEscapesValley()
    { // Set up the input and exercise the contract under test.
        var optimizer = new SkewedVariableNeighborhoodSearchOptimizer<int>(
            Initial(0),
            new ISolutionPerturbation<int>[]
            { // List the values in the order expected by the receiving operation.
                Perturb(
                    static (ref int x) =>
                    { // List the expected fixture values in the order they are consumed.
                        if (x < 2)
                        { // List the expected fixture values in the order they are consumed.
                            x++;
                        } // Complete the ordered fixture data before the next operation.
                    }) // Complete the ordered fixture data before the next operation.
            }, // Complete the ordered fixture data before the next operation.
            new IdentityLocalSearch(),
            new AbsoluteDistance());

        OptimizationResult<int> result = optimizer.Optimize( // Retain the integer optimization result for the assertions that follow.
            new ThreePointValleyProblem(),
            new SkewedVariableNeighborhoodSearchParameters
            { // Supply the configuration values before the constructed object is used.
                MaximumCycles = 1, // Set the constructed object's maximum cycles before using it.
                Alpha = 2.0 // Set the constructed object's alpha before using it.
            }, // Keep the completed fixture settings together as one input.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(2, result.BestSolution);
        Assert.Equal(-10.0, result.BestFitness, 12);
        Assert.Equal("MaximumSkewedVnsCycles", result.StopDecision.Criterion);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SvnsWithZeroAlphaRejectsStrictlyWorseRecentering()
    { // Set up the input and exercise the contract under test.
        var optimizer = new SkewedVariableNeighborhoodSearchOptimizer<int>(
            Initial(0),
            new ISolutionPerturbation<int>[]
            { // List the values in the order expected by the receiving operation.
                Perturb(static (ref int x) => x = 1)
            }, // Complete the ordered fixture data before the next operation.
            new IdentityLocalSearch(),
            new AbsoluteDistance());

        OptimizationResult<int> result = optimizer.Optimize( // Retain the integer optimization result for the assertions that follow.
            new ThreePointValleyProblem(),
            new SkewedVariableNeighborhoodSearchParameters
            { // Supply the configuration values before the constructed object is used.
                MaximumCycles = 1, // Set the constructed object's maximum cycles before using it.
                Alpha = 0.0 // Set the constructed object's alpha before using it.
            }, // Keep the completed fixture settings together as one input.
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(0, result.BestSolution);
        Assert.Equal(0.0, result.BestFitness, 12);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SvnsRejectsInvalidDomainDistance()
    { // Set up the input and exercise the contract under test.
        var optimizer = new SkewedVariableNeighborhoodSearchOptimizer<int>(
            Initial(0),
            new ISolutionPerturbation<int>[]
            { // List the values in the order expected by the receiving operation.
                Perturb(static (ref int x) => x = 1)
            }, // Complete the ordered fixture data before the next operation.
            new IdentityLocalSearch(),
            new InvalidDistance());

        Assert.Throws<InvalidOperationException>(() =>
            optimizer.Optimize( // Exercise the configured search through its usual entry point.
                new ThreePointValleyProblem(),
                new SkewedVariableNeighborhoodSearchParameters
                { // Supply the configuration values before the constructed object is used.
                    MaximumCycles = 1, // Set the constructed object's maximum cycles before using it.
                    Alpha = 1.0 // Set the constructed object's alpha before using it.
                }, // Keep the completed fixture settings together as one input.
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxEvaluationsStoppingCriterion(100), // Cap the fixture's objective evaluations at one hundred.
                cancellationToken: TestContext.Current.CancellationToken)); // Pass the caller's cancellation signal to Optimize.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void AdvancedVnsParametersRejectInvalidValues()
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new ReducedVariableNeighborhoodSearchParameters
            { // Supply the configuration values before the constructed object is used.
                MaximumCycles = 0 // Set the constructed object's maximum cycles before using it.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GeneralVariableNeighborhoodSearchParameters
            { // Supply the configuration values before the constructed object is used.
                MaximumCycles = 0 // Set the constructed object's maximum cycles before using it.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GeneralVariableNeighborhoodSearchParameters
            { // Supply the configuration values before the constructed object is used.
                MaximumNeighborhoodRestarts = 0 // Set the constructed object's maximum neighborhood restarts before using it.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new SkewedVariableNeighborhoodSearchParameters
            { // Supply the configuration values before the constructed object is used.
                Alpha = -0.1 // Set the constructed object's alpha before using it.
            }.Validate()); // Apply validation within the assertion so rejection is checked by exception type.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void AdvancedVnsRequiresItsCompositionComponents()
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentException>(() =>
            new ReducedVariableNeighborhoodSearchOptimizer<int>(
                Initial(0),
                Array.Empty<ISolutionPerturbation<int>>()));

        Assert.Throws<ArgumentException>(() =>
            new GeneralVariableNeighborhoodSearchOptimizer<int>(
                Initial(0),
                new ISolutionPerturbation<int>[]
                { // List the values in the order expected by the receiving operation.
                    Perturb(static (ref int _) => { })
                }, // Complete the ordered fixture data before the next operation.
                Array.Empty<ILocalSearchProcedure<int>>()));

        Assert.Throws<ArgumentNullException>(() =>
            new SkewedVariableNeighborhoodSearchOptimizer<int>(
                Initial(0),
                new ISolutionPerturbation<int>[]
                { // List the values in the order expected by the receiving operation.
                    Perturb(static (ref int _) => { })
                }, // Complete the ordered fixture data before the next operation.
                new IdentityLocalSearch(),
                null!));
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void CatalogContainsAdvancedVariableNeighborhoodStableIds()
    { // Set up the input and exercise the contract under test.
        foreach (string id in new[]
                 { // List the values in the order expected by the receiving operation.
                     "reduced-variable-neighborhood-search",
                     "general-variable-neighborhood-search",
                     "skewed-variable-neighborhood-search-hansen-mladenovic-2001"
                 }) // Complete the ordered fixture data before the next operation.
        { // Handle the current id from the input sequence.
            MetaheuristicCatalogEntry entry = MetaheuristicCatalog.GetRequired(id);
            Assert.Equal(id, entry.Id);
            Assert.True(entry.RequiresComposition);
        } // Finish the current id before advancing the sequence.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void PublicAlgorithmIdsExposeAdvancedVariableNeighborhoodMethods()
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
    public void AdvancedVnsDescriptorsCarryCanonicalReferences()
    { // Set up the input and exercise the contract under test.
        var rvns = new ReducedVariableNeighborhoodSearchOptimizer<int>(
            Initial(0),
            new ISolutionPerturbation<int>[]
            { // List the values in the order expected by the receiving operation.
                Perturb(static (ref int _) => { })
            });

        var svns = new SkewedVariableNeighborhoodSearchOptimizer<int>(
            Initial(0),
            new ISolutionPerturbation<int>[]
            { // List the values in the order expected by the receiving operation.
                Perturb(static (ref int _) => { })
            }, // Complete the ordered fixture data before the next operation.
            new IdentityLocalSearch(),
            new AbsoluteDistance());

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            rvns.Descriptor.References, // Supply the value or collection used by this containment assertion.
            reference => reference.Doi == "10.1007/s13675-016-0075-x");

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            svns.Descriptor.References, // Supply the value or collection used by this containment assertion.
            reference => reference.Doi == "10.1016/S0377-2217(00)00100-4");
    } // End the scenario after all assertions have been evaluated.

    private static INeighborhoodSearchInitialSolutionGenerator<int> Initial(int value) =>
        new DelegateNeighborhoodSearchInitialSolutionGenerator<int>((_, _) => value);

    private delegate void RefIntAction(ref int value);

    private static ISolutionPerturbation<int> Perturb(RefIntAction action) =>
        new DelegateSolutionPerturbation<int>(
            (ref int solution,
             IOptimizationProblem<int> _,
             MetaheuristicsPlatform.Random.IRandomSource __) =>
                action(ref solution));

    private sealed class CountingPerturbation : ISolutionPerturbation<int>
    { // Keep scenario setup and checks for CountingPerturbation together.
        private readonly RefIntAction _action;

        public CountingPerturbation(RefIntAction action) => _action = action;

        public int Calls { get; private set; }

        public void Perturb(
            ref int solution, // Permit the fixture operation to update the integer solution in place.
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            MetaheuristicsPlatform.Random.IRandomSource random) // Use the caller's random stream supplied by the caller.
        { // Limit intermediate state for Perturb to the current operation.
            Calls++;
            _action(ref solution);
        } // Return control to the caller after Perturb completes.
    } // End the fixture scope for CountingPerturbation.

    private sealed class ConditionalLocalSearch : ILocalSearchProcedure<int>
    { // Keep scenario setup and checks for ConditionalLocalSearch together.
        private readonly int _from;
        private readonly int _to;

        public ConditionalLocalSearch(int from, int to)
        { // Establish the initial state of ConditionalLocalSearch.
            _from = from;
            _to = to;
        } // Complete ConditionalLocalSearch construction after its initialization steps.

        public LocalSearchProcedureResult Improve(
            ref int solution, // Permit the fixture operation to update the integer solution in place.
            double currentFitness, // Receive the recorded score of the current candidate before proposing an update.
            OptimizationContext<int> context, // Use the context carrying run state and services supplied by the caller.
            ISolutionCloner<int> solutionCloner, // Use the solution snapshot policy supplied by the caller.
            CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
        { // Prepare the local state needed to produce the result of Improve.
            if (solution != _from)
            {
                return new LocalSearchProcedureResult( // Return the local-search outcome and its accounting through the common result contract.
                    currentFitness, // Pass the current fitness to LocalSearchProcedureResult.
                    0,
                    localOptimum: true, // Supply the fixture's local-optimum flag to the returned procedure result.
                    StoppingDecision.Continue("LocalOptimum"));
            }

            double candidateFitness = context.Evaluate(_to); // Compute the proposed fitness once for the operations that follow.

            if (!context.Problem.Sense.IsBetter(candidateFitness, currentFitness))
            { // Enter the replacement path only for a better objective under the configured sense.
                return new LocalSearchProcedureResult( // Return the local-search outcome and its accounting through the common result contract.
                    currentFitness, // Pass the current fitness to LocalSearchProcedureResult.
                    0,
                    localOptimum: true, // Supply the fixture's local-optimum flag to the returned procedure result.
                    StoppingDecision.Continue("LocalOptimum"));
            } // Keep the improvement update within the successful comparison branch.

            solution = _to; // Update the solution representation for the current search step.

            return new LocalSearchProcedureResult( // Return the local-search outcome and its accounting through the common result contract.
                candidateFitness, // Pass the proposed fitness to LocalSearchProcedureResult.
                1,
                localOptimum: true, // Supply the fixture's local-optimum flag to the returned procedure result.
                StoppingDecision.Continue("LocalOptimum"));
        } // End Improve after resolving its result or failure path.
    } // End the fixture scope for ConditionalLocalSearch.

    private sealed class IdentityLocalSearch : ILocalSearchProcedure<int>
    { // Keep scenario setup and checks for IdentityLocalSearch together.
        public LocalSearchProcedureResult Improve(
            ref int solution, // Permit the fixture operation to update the integer solution in place.
            double currentFitness, // Receive the recorded score of the current candidate before proposing an update.
            OptimizationContext<int> context, // Use the context carrying run state and services supplied by the caller.
            ISolutionCloner<int> solutionCloner, // Use the solution snapshot policy supplied by the caller.
            CancellationToken cancellationToken) => // Receive the cancellation signal owned by the caller.
            new( // Assemble the target-typed result using the ordered inputs below.
                currentFitness, // Initialize the constructed value using the current fitness.
                acceptedMoves: 0, // Set the accepted moves input explicitly for the target-typed constructor.
                localOptimum: true, // Supply the fixture's local-optimum flag to the returned procedure result.
                StoppingDecision.Continue("LocalOptimum"));
    } // End the fixture scope for IdentityLocalSearch.

    private sealed class AbsoluteDistance : ISolutionDistance<int>
    { // Keep scenario setup and checks for AbsoluteDistance together.
        public double Distance(in int first, in int second) =>
            Math.Abs(first - second);
    } // End the fixture scope for AbsoluteDistance.

    private sealed class InvalidDistance : ISolutionDistance<int>
    { // Keep scenario setup and checks for InvalidDistance together.
        public double Distance(in int first, in int second) => -1.0;
    } // End the fixture scope for InvalidDistance.

    private sealed class QuadraticProblem : IOptimizationProblem<int>
    { // Keep scenario setup and checks for QuadraticProblem together.
        private readonly int _target;

        public QuadraticProblem(int target) => _target = target;

        public OptimizationSense Sense => OptimizationSense.Minimize; // Define the fixture objective so smaller values are preferred.

        public double Evaluate(int solution) =>
            (solution - _target) * (double)(solution - _target);
    } // End the fixture scope for QuadraticProblem.

    private sealed class ThreePointValleyProblem : IOptimizationProblem<int>
    { // Keep scenario setup and checks for ThreePointValleyProblem together.
        public OptimizationSense Sense => OptimizationSense.Minimize; // Define the fixture objective so smaller values are preferred.

        public double Evaluate(int solution) =>
            solution switch
            { // Choose an outcome according to the incoming mode or category.
                0 => 0.0,
                1 => 1.0,
                2 => -10.0,
                _ => 1000.0 // Use this fallback for modes that have no more specific branch.
            };
    } // End the fixture scope for ThreePointValleyProblem.
} // End the fixture scope for AdvancedVariableNeighborhoodSearchTests.
