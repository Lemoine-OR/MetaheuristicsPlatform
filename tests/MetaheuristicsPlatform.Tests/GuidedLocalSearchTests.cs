using MetaheuristicsPlatform.Algorithms.Neighborhood; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Catalog; // Use the common identifiers and factory metadata.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Neighborhoods;
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using MetaheuristicsPlatform.Trajectory.Moves;

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class GuidedLocalSearchTests
{ // Keep scenario setup and checks for GuidedLocalSearchTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void GlsPenalizationEscapesOriginalLocalOptimum()
    { // Set up the input and exercise the contract under test.
        var optimizer = CreateOptimizer(
            new SingleFeatureModel(),
            penaltyDeltaEvaluator: null,
            objectiveDeltaEvaluator: null);

        OptimizationResult<int> result = optimizer.Optimize(
            new PiecewiseMinProblem(),
            new GuidedLocalSearchParameters
            { // Supply the configuration values before the constructed object is used.
                PenaltyWeight = 2.0,
                MaximumPenaltyUpdates = 1,
                SelectionPolicy = LocalSearchSelectionPolicy.BestImprovement
            },
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100),
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(2, result.BestSolution);
        Assert.Equal(0.0, result.BestFitness, 12);
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "MaximumGuidedPenaltyUpdates", // Supply the expected value from the fixture's contract.
            result.StopDecision.Criterion); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void GlsPenalizesAllMaximumUtilityTies()
    { // Set up the input and exercise the contract under test.
        var optimizer = CreateOptimizer(
            new TiedFeatureModel(),
            penaltyDeltaEvaluator: null,
            objectiveDeltaEvaluator: null);

        OptimizationResult<int> result = optimizer.Optimize(
            new PiecewiseMinProblem(),
            new GuidedLocalSearchParameters
            { // Supply the configuration values before the constructed object is used.
                PenaltyWeight = 1.0,
                MaximumPenaltyUpdates = 1
            },
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100),
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        // At x=0, two active features have equal maximal utility.
        // Penalizing both raises h(0) from 5 to 7, enabling x=1 (h=6)
        // and subsequently the global optimum x=2.
        Assert.Equal(2, result.BestSolution);
        Assert.Equal(0.0, result.BestFitness, 12);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void GlsGeneralizesPenaltyDirectionToMaximization()
    { // Set up the input and exercise the contract under test.
        var optimizer = CreateOptimizer(
            new SingleFeatureModel(),
            penaltyDeltaEvaluator: null,
            objectiveDeltaEvaluator: null);

        OptimizationResult<int> result = optimizer.Optimize(
            new PiecewiseMaxProblem(),
            new GuidedLocalSearchParameters
            { // Supply the configuration values before the constructed object is used.
                PenaltyWeight = 2.0,
                MaximumPenaltyUpdates = 1
            },
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100),
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(2, result.BestSolution);
        Assert.Equal(10.0, result.BestFitness, 12);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ExactObjectiveAndPenaltyDeltasAvoidFullCandidateEvaluation()
    { // Set up the input and exercise the contract under test.
        var problem = new CountingPiecewiseMinProblem();
        var optimizer = CreateOptimizer(
            new SingleFeatureModel(),
            new SingleFeaturePenaltyDeltaEvaluator(),
            new PiecewiseObjectiveDeltaEvaluator());

        OptimizationResult<int> result = optimizer.Optimize(
            problem, // Supply the objective, search space, and optimization sense for this run.
            new GuidedLocalSearchParameters
            { // Supply the configuration values before the constructed object is used.
                PenaltyWeight = 2.0,
                MaximumPenaltyUpdates = 1
            },
            new ImmutableSolutionCloner<int>(), // Use value semantics for the integer fixture without copying mutable state.
            new MaxEvaluationsStoppingCriterion(100),
            cancellationToken: TestContext.Current.CancellationToken); // Allow the test runner to cancel the optimization.

        Assert.Equal(2, result.BestSolution);
        Assert.Equal(1, problem.FullEvaluations);
        Assert.True(result.Statistics.Evaluations > problem.FullEvaluations);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void GlsParametersRejectInvalidValues()
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GuidedLocalSearchParameters
            { // Supply the configuration values before the constructed object is used.
                PenaltyWeight = 0.0
            }.Validate());

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GuidedLocalSearchParameters
            { // Supply the configuration values before the constructed object is used.
                MaximumPenaltyUpdates = 0
            }.Validate());

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GuidedLocalSearchParameters
            { // Supply the configuration values before the constructed object is used.
                MaximumAcceptedMovesPerPenaltyPhase = 0
            }.Validate());

        Assert.Throws<ArgumentOutOfRangeException>(() => // Require the API to reject the out-of-range configuration.
            new GuidedLocalSearchParameters
            { // Supply the configuration values before the constructed object is used.
                SelectionPolicy = (LocalSearchSelectionPolicy)999
            }.Validate());
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void CatalogContainsGuidedLocalSearchStableId()
    { // Set up the input and exercise the contract under test.
        MetaheuristicCatalogEntry entry =
            MetaheuristicCatalog.GetRequired(
                "guided-local-search-voudouris-tsang-1999");

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "guided-local-search-voudouris-tsang-1999", // Supply the expected value from the fixture's contract.
            entry.Id); // Read the observed result to compare against the expectation.
        Assert.True(entry.RequiresComposition);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void PublicAlgorithmIdsExposeGuidedLocalSearch()
    { // Set up the input and exercise the contract under test.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "guided-local-search-voudouris-tsang-1999", // Supply the expected value from the fixture's contract.
            MetaheuristicAlgorithmIds.GuidedLocalSearch); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void DescriptorCarriesCanonicalGuidedLocalSearchReferences()
    { // Set up the input and exercise the contract under test.
        var optimizer = CreateOptimizer(
            new SingleFeatureModel(),
            penaltyDeltaEvaluator: null,
            objectiveDeltaEvaluator: null);

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference =>
                reference.Doi == "10.1016/S0167-6377(96)00042-9");

        Assert.Contains( // Require the collection or text to contain the expected evidence.
            optimizer.Descriptor.References, // Search the implementation's declared scientific sources.
            reference =>
                reference.Doi == "10.1016/S0377-2217(98)00099-X");
    } // End the scenario after all assertions have been evaluated.

    private static GuidedLocalSearchOptimizer<
        int,
        int,
        int,
        StepEnumerator,
        int,
        SingleFeatureEnumerator> CreateOptimizer(
            IGuidedLocalSearchFeatureModel<
                int,
                int,
                SingleFeatureEnumerator> featureModel,
            IGuidedLocalSearchPenaltyDeltaEvaluator<
                int,
                int,
                int>? penaltyDeltaEvaluator,
            IMoveObjectiveDeltaEvaluator<int, int>? objectiveDeltaEvaluator) =>
        new(
            new DelegateNeighborhoodSearchInitialSolutionGenerator<int>(
                static (_, _) => 0),
            new StepNeighborhood(),
            new IntMoveOperator(),
            featureModel,
            objectiveDeltaEvaluator,
            penaltyDeltaEvaluator,
            new BoundsApplicability());

    private sealed class StepNeighborhood :
        IEnumeratedNeighborhood<int, int, StepEnumerator>
    { // Keep scenario setup and checks for StepNeighborhood together.
        public StepEnumerator GetEnumerator(in int solution) => new();
    } // End the fixture scope for StepNeighborhood.

    private struct StepEnumerator : INeighborhoodEnumerator<int>
    { // Keep scenario setup and checks for StepEnumerator together.
        private int _index;

        public bool MoveNext(out int move)
        {
            if (_index == 0)
            {
                _index++;
                move = -1;
                return true;
            }

            if (_index == 1)
            {
                _index++;
                move = 1;
                return true;
            }

            move = default;
            return false;
        }
    } // End the fixture scope for StepEnumerator.

    private sealed class BoundsApplicability :
        IMoveApplicability<int, int>
    { // Keep scenario setup and checks for BoundsApplicability together.
        public bool IsApplicable(
            in int solution,
            in int move)
        {
            int candidate = solution + move;
            return candidate >= 0 && candidate <= 2;
        }
    } // End the fixture scope for BoundsApplicability.

    private sealed class IntMoveOperator :
        IReversibleMoveOperator<int, int, int>
    { // Keep scenario setup and checks for IntMoveOperator together.
        public int CaptureUndo(
            in int solution,
            in int move) =>
            solution;

        public void Apply(
            ref int solution,
            in int move) =>
            solution += move;

        public void Undo(
            ref int solution,
            in int move,
            in int undo) =>
            solution = undo;
    } // End the fixture scope for IntMoveOperator.

    private sealed class SingleFeatureModel :
        IGuidedLocalSearchFeatureModel<
            int,
            int,
            SingleFeatureEnumerator>
    { // Keep scenario setup and checks for SingleFeatureModel together.
        public SingleFeatureEnumerator GetEnumerator(
            in int solution) =>
            new(FeatureFor(solution));

        public double GetFeatureCost(
            in int solution,
            in int feature) =>
            feature == 0 ? 10.0 : 1.0;
    } // End the fixture scope for SingleFeatureModel.

    private sealed class TiedFeatureModel :
        IGuidedLocalSearchFeatureModel<
            int,
            int,
            SingleFeatureEnumerator>
    { // Keep scenario setup and checks for TiedFeatureModel together.
        public SingleFeatureEnumerator GetEnumerator(
            in int solution) =>
            solution == 0
                ? new SingleFeatureEnumerator(0, 1)
                : new SingleFeatureEnumerator(2);

        public double GetFeatureCost(
            in int solution,
            in int feature) =>
            feature is 0 or 1 ? 10.0 : 1.0;
    } // End the fixture scope for TiedFeatureModel.

    private struct SingleFeatureEnumerator :
        IGuidedLocalSearchFeatureEnumerator<int>
    { // Keep scenario setup and checks for SingleFeatureEnumerator together.
        private readonly int _first;
        private readonly int _second;
        private readonly int _count;
        private int _index;

        public SingleFeatureEnumerator(int first)
        { // Establish the initial state of SingleFeatureEnumerator.
            _first = first;
            _second = default;
            _count = 1;
            _index = 0;
        } // Complete SingleFeatureEnumerator construction after its initialization steps.

        public SingleFeatureEnumerator(
            int first,
            int second)
        { // Establish the initial state of SingleFeatureEnumerator.
            _first = first;
            _second = second;
            _count = 2;
            _index = 0;
        } // Complete SingleFeatureEnumerator construction after its initialization steps.

        public bool MoveNext(out int feature)
        {
            if (_index >= _count)
            {
                feature = default;
                return false;
            }

            feature = _index == 0 ? _first : _second;
            _index++;
            return true;
        }
    } // End the fixture scope for SingleFeatureEnumerator.

    private sealed class PiecewiseObjectiveDeltaEvaluator :
        IMoveObjectiveDeltaEvaluator<int, int>
    { // Keep scenario setup and checks for PiecewiseObjectiveDeltaEvaluator together.
        public bool TryEvaluateCandidateObjective(
            in int solution,
            double currentObjective,
            in int move,
            out double candidateObjective)
        {
            candidateObjective =
                PiecewiseMinProblem.Value(solution + move);
            return true;
        }
    } // End the fixture scope for PiecewiseObjectiveDeltaEvaluator.

    private sealed class SingleFeaturePenaltyDeltaEvaluator :
        IGuidedLocalSearchPenaltyDeltaEvaluator<
            int,
            int,
            int>
    { // Keep scenario setup and checks for SingleFeaturePenaltyDeltaEvaluator together.
        public bool TryEvaluateCandidatePenaltySum(
            in int solution,
            long currentPenaltySum,
            in int move,
            IReadOnlyDictionary<int, int> penalties,
            out long candidatePenaltySum)
        {
            int candidate = solution + move;
            int feature = FeatureFor(candidate);
            penalties.TryGetValue(feature, out int penalty);
            candidatePenaltySum = penalty;
            return true;
        }
    } // End the fixture scope for SingleFeaturePenaltyDeltaEvaluator.

    private sealed class PiecewiseMinProblem :
        IOptimizationProblem<int>
    { // Keep scenario setup and checks for PiecewiseMinProblem together.
        public OptimizationSense Sense =>
            OptimizationSense.Minimize;

        public double Evaluate(int solution) =>
            Value(solution);

        public static double Value(int solution) =>
            solution switch
            {
                0 => 5.0,
                1 => 6.0,
                2 => 0.0,
                _ => 1000.0
            };
    } // End the fixture scope for PiecewiseMinProblem.

    private sealed class CountingPiecewiseMinProblem :
        IOptimizationProblem<int>
    { // Keep scenario setup and checks for CountingPiecewiseMinProblem together.
        public int FullEvaluations { get; private set; }

        public OptimizationSense Sense =>
            OptimizationSense.Minimize;

        public double Evaluate(int solution)
        {
            FullEvaluations++;
            return PiecewiseMinProblem.Value(solution);
        }
    } // End the fixture scope for CountingPiecewiseMinProblem.

    private sealed class PiecewiseMaxProblem :
        IOptimizationProblem<int>
    { // Keep scenario setup and checks for PiecewiseMaxProblem together.
        public OptimizationSense Sense =>
            OptimizationSense.Maximize;

        public double Evaluate(int solution) =>
            solution switch
            {
                0 => 5.0,
                1 => 4.0,
                2 => 10.0,
                _ => -1000.0
            };
    } // End the fixture scope for PiecewiseMaxProblem.

    private static int FeatureFor(int solution) =>
        solution == 0 ? 0 : 1;
} // End the fixture scope for GuidedLocalSearchTests.
