using MetaheuristicsPlatform.Algorithms.Neighborhood; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class AdvancedVariableNeighborhoodSearchTests
{ // Keep scenario setup and checks for AdvancedVariableNeighborhoodSearchTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void RvnsFindsImprovementWithoutLocalSearch()
    { // Set up the input and exercise the contract under test.
        var first = new CountingPerturbation(static (ref int _) => { });
        var second = new CountingPerturbation(static (ref int x) => x = 10);

        var optimizer = new ReducedVariableNeighborhoodSearchOptimizer<int>(
            Initial(0),
            new ISolutionPerturbation<int>[] { first, second });

        OptimizationResult<int> result = optimizer.Optimize(
            new QuadraticProblem(10),
            new ReducedVariableNeighborhoodSearchParameters { MaximumCycles = 1 },
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100),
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
            },
            new ILocalSearchProcedure<int>[]
            { // List the values in the order expected by the receiving operation.
                new ConditionalLocalSearch(5, 8),
                new ConditionalLocalSearch(8, 10)
            });

        OptimizationResult<int> result = optimizer.Optimize(
            new QuadraticProblem(10),
            new GeneralVariableNeighborhoodSearchParameters
            { // Supply the configuration values before the constructed object is used.
                MaximumCycles = 1,
                MaximumNeighborhoodRestarts = 20
            },
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100),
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
                    {
                        if (x < 2)
                        {
                            x++;
                        }
                    })
            },
            new IdentityLocalSearch(),
            new AbsoluteDistance());

        OptimizationResult<int> result = optimizer.Optimize(
            new ThreePointValleyProblem(),
            new SkewedVariableNeighborhoodSearchParameters
            { // Supply the configuration values before the constructed object is used.
                MaximumCycles = 1,
                Alpha = 2.0
            },
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100),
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
            },
            new IdentityLocalSearch(),
            new AbsoluteDistance());

        OptimizationResult<int> result = optimizer.Optimize(
            new ThreePointValleyProblem(),
            new SkewedVariableNeighborhoodSearchParameters
            { // Supply the configuration values before the constructed object is used.
                MaximumCycles = 1,
                Alpha = 0.0
            },
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100),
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
            },
            new IdentityLocalSearch(),
            new InvalidDistance());

        Assert.Throws<InvalidOperationException>(() =>
            optimizer.Optimize(
                new ThreePointValleyProblem(),
                new SkewedVariableNeighborhoodSearchParameters
                { // Supply the configuration values before the constructed object is used.
                    MaximumCycles = 1,
                    Alpha = 1.0
                },
                new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
                new MaxEvaluationsStoppingCriterion(100),
                cancellationToken: TestContext.Current.CancellationToken));
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void AdvancedVnsParametersRejectInvalidValues()
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new ReducedVariableNeighborhoodSearchParameters
            { // Supply the configuration values before the constructed object is used.
                MaximumCycles = 0
            }.Validate());

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GeneralVariableNeighborhoodSearchParameters
            { // Supply the configuration values before the constructed object is used.
                MaximumCycles = 0
            }.Validate());

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GeneralVariableNeighborhoodSearchParameters
            { // Supply the configuration values before the constructed object is used.
                MaximumNeighborhoodRestarts = 0
            }.Validate());

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new SkewedVariableNeighborhoodSearchParameters
            { // Supply the configuration values before the constructed object is used.
                Alpha = -0.1
            }.Validate());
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
                },
                Array.Empty<ILocalSearchProcedure<int>>()));

        Assert.Throws<ArgumentNullException>(() =>
            new SkewedVariableNeighborhoodSearchOptimizer<int>(
                Initial(0),
                new ISolutionPerturbation<int>[]
                { // List the values in the order expected by the receiving operation.
                    Perturb(static (ref int _) => { })
                },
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
                 })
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
            },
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
            ref int solution,
            IOptimizationProblem<int> problem, // Pass the shared objective contract for the integer fixture.
            MetaheuristicsPlatform.Random.IRandomSource random)
        {
            Calls++;
            _action(ref solution);
        }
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
            ref int solution,
            double currentFitness,
            OptimizationContext<int> context,
            ISolutionCloner<int> solutionCloner,
            CancellationToken cancellationToken) // Receive the cancellation signal owned by the caller.
        {
            if (solution != _from)
            {
                return new LocalSearchProcedureResult(
                    currentFitness,
                    0,
                    localOptimum: true,
                    StoppingDecision.Continue("LocalOptimum"));
            }

            double candidateFitness = context.Evaluate(_to);

            if (!context.Problem.Sense.IsBetter(candidateFitness, currentFitness))
            {
                return new LocalSearchProcedureResult(
                    currentFitness,
                    0,
                    localOptimum: true,
                    StoppingDecision.Continue("LocalOptimum"));
            }

            solution = _to;

            return new LocalSearchProcedureResult(
                candidateFitness,
                1,
                localOptimum: true,
                StoppingDecision.Continue("LocalOptimum"));
        }
    } // End the fixture scope for ConditionalLocalSearch.

    private sealed class IdentityLocalSearch : ILocalSearchProcedure<int>
    { // Keep scenario setup and checks for IdentityLocalSearch together.
        public LocalSearchProcedureResult Improve(
            ref int solution,
            double currentFitness,
            OptimizationContext<int> context,
            ISolutionCloner<int> solutionCloner,
            CancellationToken cancellationToken) => // Receive the cancellation signal owned by the caller.
            new(
                currentFitness,
                acceptedMoves: 0,
                localOptimum: true,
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
            {
                0 => 0.0,
                1 => 1.0,
                2 => -10.0,
                _ => 1000.0
            };
    } // End the fixture scope for ThreePointValleyProblem.
} // End the fixture scope for AdvancedVariableNeighborhoodSearchTests.
