using MetaheuristicsPlatform.Algorithms.SA; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Neighborhoods; // Use the shared neighborhood definition and candidate enumeration contracts.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Stopping; // Use the common checkpoint and stopping contracts.
using MetaheuristicsPlatform.Trajectory.Moves; // Use the platform contracts for proposing, evaluating, and applying moves.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class SimulatedAnnealingScientificCoolingScheduleTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for SimulatedAnnealingScientificCoolingScheduleTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void LinearScheduleUsesFiniteAdditiveDecrement()
    { // Set up the input and exercise the contract under test.
        var schedule =
            new LinearCoolingSchedule(
                decrement: 2.5);

        SimulatedAnnealingCoolingContext context = // Compute the context carrying run state and services once for the operations that follow.
            CreateContext( // Compute the context carrying run state and services using the operation and inputs below.
                completedLevels: 1,
                currentTemperature: 10.0);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            7.5, // Supply the expected value from the fixture's contract.
            schedule.GetNextTemperature( // Read the observed result to compare against the expectation.
                in context), // Pass the context carrying run state and services to GetNextTemperature.
            precision: 12); // Use this decimal precision when comparing the expected floating-point values.

        context = // Update the context carrying run state and services for the current search step.
            CreateContext(
                completedLevels: 2,
                currentTemperature: 1.0);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.0, // Supply the expected value from the fixture's contract.
            schedule.GetNextTemperature( // Read the observed result to compare against the expectation.
                in context), // Pass the context carrying run state and services to GetNextTemperature.
            precision: 12); // Use this decimal precision when comparing the expected floating-point values.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void HajekScheduleUsesNormalizedLogarithmicLaw()
    { // Set up the input and exercise the contract under test.
        var schedule =
            new HajekLogarithmicCoolingSchedule();

        SimulatedAnnealingCoolingContext context = // Compute the context carrying run state and services once for the operations that follow.
            CreateContext( // Compute the context carrying run state and services using the operation and inputs below.
                completedLevels: 1,
                currentTemperature: 10.0);

        double expected =
            10.0 *
            Math.Log(2.0) /
            Math.Log(3.0);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            expected, // Supply the expected value from the fixture's contract.
            schedule.GetNextTemperature( // Read the observed result to compare against the expectation.
                in context), // Pass the context carrying run state and services to GetNextTemperature.
            precision: 12); // Use this decimal precision when comparing the expected floating-point values.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SzuHartleyScheduleIsInverseLinear()
    { // Set up the input and exercise the contract under test.
        var schedule =
            new SzuHartleyFastCauchyCoolingSchedule();

        SimulatedAnnealingCoolingContext context = // Compute the context carrying run state and services once for the operations that follow.
            CreateContext( // Compute the context carrying run state and services using the operation and inputs below.
                completedLevels: 1,
                currentTemperature: 10.0);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            5.0, // Supply the expected value from the fixture's contract.
            schedule.GetNextTemperature( // Read the observed result to compare against the expectation.
                in context), // Pass the context carrying run state and services to GetNextTemperature.
            precision: 12); // Use this decimal precision when comparing the expected floating-point values.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void IngberScheduleUsesDimensionDependentExponent()
    { // Set up the input and exercise the contract under test.
        var schedule =
            new IngberVeryFastCoolingSchedule(
                dimension: 2,
                c: 0.5);

        SimulatedAnnealingCoolingContext context = // Compute the context carrying run state and services once for the operations that follow.
            CreateContext( // Compute the context carrying run state and services using the operation and inputs below.
                completedLevels: 4,
                currentTemperature: 10.0);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            10.0 * // Supply the expected value from the fixture's contract.
            Math.Exp(-1.0),
            schedule.GetNextTemperature( // Read the observed result to compare against the expectation.
                in context), // Pass the context carrying run state and services to GetNextTemperature.
            precision: 12); // Use this decimal precision when comparing the expected floating-point values.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void TsallisQTwoRecoversFastCauchyCooling()
    { // Set up the input and exercise the contract under test.
        var generalized =
            new TsallisStarioloGeneralizedCoolingSchedule(
                visitingQ: 2.0);

        var fast =
            new SzuHartleyFastCauchyCoolingSchedule();

        SimulatedAnnealingCoolingContext context = // Compute the context carrying run state and services once for the operations that follow.
            CreateContext( // Compute the context carrying run state and services using the operation and inputs below.
                completedLevels: 5,
                currentTemperature: 3.0);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            fast.GetNextTemperature( // Supply the expected value from the fixture's contract.
                in context), // Pass the context carrying run state and services to GetNextTemperature.
            generalized.GetNextTemperature( // Read the observed result to compare against the expectation.
                in context), // Pass the context carrying run state and services to GetNextTemperature.
            precision: 12); // Use this decimal precision when comparing the expected floating-point values.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void TsallisQOneRecoversNormalizedLogarithmicCooling()
    { // Set up the input and exercise the contract under test.
        var generalized =
            new TsallisStarioloGeneralizedCoolingSchedule(
                visitingQ: 1.0);

        var logarithmic =
            new HajekLogarithmicCoolingSchedule();

        SimulatedAnnealingCoolingContext context = // Compute the context carrying run state and services once for the operations that follow.
            CreateContext( // Compute the context carrying run state and services using the operation and inputs below.
                completedLevels: 7,
                currentTemperature: 2.0);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            logarithmic.GetNextTemperature( // Supply the expected value from the fixture's contract.
                in context), // Pass the context carrying run state and services to GetNextTemperature.
            generalized.GetNextTemperature( // Read the observed result to compare against the expectation.
                in context), // Pass the context carrying run state and services to GetNextTemperature.
            precision: 12); // Use this decimal precision when comparing the expected floating-point values.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void AartsVanLaarhovenUsesLevelStandardDeviation()
    { // Set up the input and exercise the contract under test.
        var schedule =
            new AartsVanLaarhovenStatisticalCoolingSchedule(
                delta: 0.1);

        SimulatedAnnealingCoolingContext context = // Compute the context carrying run state and services once for the operations that follow.
            CreateStatisticalContext( // Compute the context carrying run state and services using the operation and inputs below.
                currentTemperature: 10.0,
                variance: 4.0);

        double expected =
            10.0 /
            (1.0 +
             10.0 *
             Math.Log(1.1) /
             6.0);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            expected, // Supply the expected value from the fixture's contract.
            schedule.GetNextTemperature( // Read the observed result to compare against the expectation.
                in context), // Pass the context carrying run state and services to GetNextTemperature.
            precision: 12); // Use this decimal precision when comparing the expected floating-point values.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void HuangUsesPublishedExponentialStatisticalDecrement()
    { // Set up the input and exercise the contract under test.
        var schedule =
            new HuangStatisticalCoolingSchedule(
                lambda: 0.6);

        SimulatedAnnealingCoolingContext context = // Compute the context carrying run state and services once for the operations that follow.
            CreateStatisticalContext( // Compute the context carrying run state and services using the operation and inputs below.
                currentTemperature: 10.0,
                variance: 4.0);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            10.0 * // Supply the expected value from the fixture's contract.
            Math.Exp(-3.0),
            schedule.GetNextTemperature( // Read the observed result to compare against the expectation.
                in context), // Pass the context carrying run state and services to GetNextTemperature.
            precision: 12); // Use this decimal precision when comparing the expected floating-point values.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void TrikiUsesVarianceDrivenDecrement()
    { // Set up the input and exercise the contract under test.
        var schedule =
            new TrikiAdaptiveCoolingSchedule(
                targetMeanObjectiveDecrease: 0.02);

        SimulatedAnnealingCoolingContext context = // Compute the context carrying run state and services once for the operations that follow.
            CreateStatisticalContext( // Compute the context carrying run state and services using the operation and inputs below.
                currentTemperature: 10.0,
                variance: 4.0);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            9.5, // Supply the expected value from the fixture's contract.
            schedule.GetNextTemperature( // Read the observed result to compare against the expectation.
                in context), // Pass the context carrying run state and services to GetNextTemperature.
            precision: 12); // Use this decimal precision when comparing the expected floating-point values.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void StatisticalSchedulesFreezeWhenVarianceIsZero()
    { // Set up the input and exercise the contract under test.
        SimulatedAnnealingCoolingContext context = // Compute the context carrying run state and services once for the operations that follow.
            CreateStatisticalContext( // Compute the context carrying run state and services using the operation and inputs below.
                currentTemperature: 10.0,
                variance: 0.0);

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.0, // Supply the expected value from the fixture's contract.
            new AartsVanLaarhovenStatisticalCoolingSchedule() // Read the observed result to compare against the expectation.
                .GetNextTemperature(
                    in context)); // Pass the context carrying run state and services to GetNextTemperature.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.0, // Supply the expected value from the fixture's contract.
            new HuangStatisticalCoolingSchedule() // Read the observed result to compare against the expectation.
                .GetNextTemperature(
                    in context)); // Pass the context carrying run state and services to GetNextTemperature.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.0, // Supply the expected value from the fixture's contract.
            new TrikiAdaptiveCoolingSchedule(0.01) // Read the observed result to compare against the expectation.
                .GetNextTemperature(
                    in context)); // Pass the context carrying run state and services to GetNextTemperature.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void RuntimeCatalogContainsAllTenBuiltInCoolingLaws()
    { // Set up the input and exercise the contract under test.
        IReadOnlyList<
            SimulatedAnnealingCoolingScheduleDescriptor> catalog =
            SimulatedAnnealingCoolingScheduleCatalog.All;

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            10, // Supply the expected value from the fixture's contract.
            catalog.Count); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            10, // Supply the expected value from the fixture's contract.
            catalog.Select( // Read the observed result to compare against the expectation.
                    entry => entry.Id)
                .Distinct(
                    StringComparer.Ordinal)
                .Count());

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            10, // Supply the expected value from the fixture's contract.
            catalog.Select( // Read the observed result to compare against the expectation.
                    entry => entry.Kind)
                .Distinct()
                .Count());
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void NewBuiltInSchedulesExposeCanonicalCatalogIds()
    { // Set up the input and exercise the contract under test.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            SimulatedAnnealingCoolingScheduleIds.Linear, // Supply the expected value from the fixture's contract.
            new LinearCoolingSchedule(0.1).Id); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            SimulatedAnnealingCoolingScheduleIds.Hajek1988, // Supply the expected value from the fixture's contract.
            new HajekLogarithmicCoolingSchedule().Id); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            SimulatedAnnealingCoolingScheduleIds.SzuHartley1987, // Supply the expected value from the fixture's contract.
            new SzuHartleyFastCauchyCoolingSchedule().Id); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            SimulatedAnnealingCoolingScheduleIds.Ingber1989, // Supply the expected value from the fixture's contract.
            new IngberVeryFastCoolingSchedule(1, 1.0).Id); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            SimulatedAnnealingCoolingScheduleIds.TsallisStariolo1996, // Supply the expected value from the fixture's contract.
            new TsallisStarioloGeneralizedCoolingSchedule(2.0).Id); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            SimulatedAnnealingCoolingScheduleIds.AartsVanLaarhoven1985, // Supply the expected value from the fixture's contract.
            new AartsVanLaarhovenStatisticalCoolingSchedule().Id); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            SimulatedAnnealingCoolingScheduleIds.HuangEtAl1986, // Supply the expected value from the fixture's contract.
            new HuangStatisticalCoolingSchedule().Id); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            SimulatedAnnealingCoolingScheduleIds.TrikiEtAl2005, // Supply the expected value from the fixture's contract.
            new TrikiAdaptiveCoolingSchedule(0.01).Id); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void HistoricalScheduleInstanceIdsRemainBackwardCompatible()
    { // Set up the input and exercise the contract under test.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "geometric", // Supply the expected value from the fixture's contract.
            new GeometricCoolingSchedule().Id); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "lundy-mees-1986", // Supply the expected value from the fixture's contract.
            new LundyMeesCoolingSchedule(0.01).Id); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ExistingCoolingEnumNumericValuesRemainStable()
    { // Set up the input and exercise the contract under test.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0, // Supply the expected value from the fixture's contract.
            (int)SimulatedAnnealingCoolingScheduleKind.Geometric); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            1, // Supply the expected value from the fixture's contract.
            (int)SimulatedAnnealingCoolingScheduleKind.LundyMees); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void StatisticalCustomScheduleReceivesCompletedLevelStatistics()
    { // Set up the input and exercise the contract under test.
        var schedule =
            new CapturingStatisticalSchedule();

        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new SimulatedAnnealingOptimizer<
                IntSolution,
                AddMove,
                int>(
                new DelegateSimulatedAnnealingInitialSolutionGenerator<IntSolution>(
                    static (_, _) =>
                        new IntSolution(4)),
                new TowardZeroNeighborhood(),
                new AddMoveOperator(),
                new QuadraticDeltaEvaluator());

        _ =
            optimizer.Optimize( // Exercise the configured search through its usual entry point.
                new QuadraticProblem(),
                new SimulatedAnnealingParameters
                { // Supply the configuration values before the constructed object is used.
                    InitialTemperature = 10.0,
                    MinimumTemperature = 1e-9,
                    TransitionsPerTemperatureLevel = 2,
                    StopAtMinimumTemperature = false,
                    CustomCoolingSchedule = schedule
                }, // Keep the completed fixture settings together as one input.
                new ImmutableSolutionCloner<IntSolution>(),
                new MaxIterationsStoppingCriterion(2),
                new OptimizationOptions // Configure run-wide controls without changing the optimization method's parameters.
                { // Supply the configuration values before the constructed object is used.
                    Seed = 20260815UL // Fix the random stream for repeatable execution of this fixture.
                }, // Keep the completed fixture settings together as one input.
                cancellationToken: // Pass the cancellation source explicitly so the run can be interrupted.
                    TestContext.Current.CancellationToken); // Allow the fixture to respond to cancellation from the test runner.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            1, // Supply the expected value from the fixture's contract.
            schedule.CallCount); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            2, // Supply the expected value from the fixture's contract.
            schedule.LastContext.LevelAttemptedTransitions); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            2, // Supply the expected value from the fixture's contract.
            schedule.LastContext.LevelAcceptedTransitions); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            2, // Supply the expected value from the fixture's contract.
            schedule.LastContext.LevelObjectiveSamples); // Read the observed result to compare against the expectation.

        Assert.True( // Require the predicate below to hold for the resulting state.
            double.IsFinite(
                schedule.LastContext.LevelObjectiveVariance));
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void StatisticalBuiltInRequiresAtLeastTwoTransitionsPerLevel()
    { // Set up the input and exercise the contract under test.
        var parameters = // Collect the settings used to define this fixture's search behavior.
            new SimulatedAnnealingParameters
            { // Supply the configuration values before the constructed object is used.
                InitialTemperature = 10.0,
                MinimumTemperature = 1e-9,
                TransitionsPerTemperatureLevel = 1,
                CoolingSchedule =
                    SimulatedAnnealingCoolingScheduleKind.AartsVanLaarhovenStatistical
            }; // Keep the completed fixture settings together as one input.

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            parameters.Validate); // Use the configured validate for this operation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void RuntimeCatalogResolvesStableIdAndKind()
    { // Set up the input and exercise the contract under test.
        SimulatedAnnealingCoolingScheduleDescriptor byId =
            SimulatedAnnealingCoolingScheduleCatalog.Get(
                SimulatedAnnealingCoolingScheduleIds.Hajek1988);

        SimulatedAnnealingCoolingScheduleDescriptor byKind =
            SimulatedAnnealingCoolingScheduleCatalog.Get(
                SimulatedAnnealingCoolingScheduleKind.HajekLogarithmic);

        Assert.Same(
            byId,
            byKind);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void InvalidScientificParametersAreRejected()
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => // Defer the invalid call until the assertion can observe its exception.
                new LinearCoolingSchedule(
                    decrement: 0.0));

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => // Defer the invalid call until the assertion can observe its exception.
                new IngberVeryFastCoolingSchedule(
                    dimension: 0,
                    c: 1.0));

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => // Defer the invalid call until the assertion can observe its exception.
                new TsallisStarioloGeneralizedCoolingSchedule(
                    visitingQ: 3.0));

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => // Defer the invalid call until the assertion can observe its exception.
                new HuangStatisticalCoolingSchedule(
                    lambda: 0.0));
    } // End the scenario after all assertions have been evaluated.

    private readonly record struct IntSolution(
        int Value);

    private readonly record struct AddMove(
        int Delta);

    private sealed class QuadraticProblem :
        IOptimizationProblem<IntSolution>
    { // Keep scenario setup and checks for QuadraticProblem together.
        public OptimizationSense Sense =>
            OptimizationSense.Minimize;

        public double Evaluate(
            IntSolution solution) =>
            (double)solution.Value *
            solution.Value;
    } // End the fixture scope for QuadraticProblem.

    private sealed class TowardZeroNeighborhood :
        IStochasticNeighborhood<
            IntSolution,
            AddMove>
    { // Keep scenario setup and checks for TowardZeroNeighborhood together.
        public bool TrySampleMove(
            in IntSolution solution,
            IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            out AddMove move)
        { // Attempt the operation while keeping an explicit outcome for the caller.
            ArgumentNullException.ThrowIfNull(
                random); // Pass the caller's random stream to ThrowIfNull.

            move =
                solution.Value > 0
                    ? new AddMove(-1)
                    : new AddMove(+1);

            return true; // Report that the attempted operation succeeded.
        } // Return the outcome after resolving the method's success and failure paths.
    } // End the fixture scope for TowardZeroNeighborhood.

    private sealed class AddMoveOperator :
        IReversibleMoveOperator<
            IntSolution,
            AddMove,
            int>
    { // Keep scenario setup and checks for AddMoveOperator together.
        public int CaptureUndo(
            in IntSolution solution,
            in AddMove move) =>
            solution.Value;

        public void Apply(
            ref IntSolution solution,
            in AddMove move)
        { // Apply the proposed operation to the supplied candidate or state.
            solution = // Update the solution representation for the current search step.
                new IntSolution(
                    solution.Value +
                    move.Delta);
        } // End the update before the surrounding search consumes the resulting state.

        public void Undo(
            ref IntSolution solution,
            in AddMove move,
            in int undo)
        { // Limit intermediate state for Undo to the current operation.
            solution = // Update the solution representation for the current search step.
                new IntSolution(
                    undo);
        } // Return control to the caller after Undo completes.
    } // End the fixture scope for AddMoveOperator.

    private sealed class QuadraticDeltaEvaluator :
        IMoveObjectiveDeltaEvaluator<
            IntSolution,
            AddMove>
    { // Keep scenario setup and checks for QuadraticDeltaEvaluator together.
        public bool TryEvaluateCandidateObjective(
            in IntSolution solution,
            double currentObjective, // Receive the objective already associated with the incumbent solution.
            in AddMove move,
            out double candidateObjective)
        { // Attempt the operation while keeping an explicit outcome for the caller.
            int value =
                solution.Value +
                move.Delta;

            candidateObjective = // Update the proposed candidate objective for the current search step.
                (double)value *
                value;

            return true; // Report that the attempted operation succeeded.
        } // Return the outcome after resolving the method's success and failure paths.
    } // End the fixture scope for QuadraticDeltaEvaluator.

    private sealed class CapturingStatisticalSchedule :
        ISimulatedAnnealingStatisticalCoolingSchedule
    { // Keep scenario setup and checks for CapturingStatisticalSchedule together.
        public string Id =>
            "test.statistical.capture";

        public int CallCount { get; private set; }

        public SimulatedAnnealingCoolingContext LastContext { get; private set; }

        public double GetNextTemperature(
            in SimulatedAnnealingCoolingContext context)
        { // Resolve the requested value from the available inputs and state.
            CallCount++; // Advance the call count before processing the next candidate.
            LastContext = context;

            return
                context.CurrentTemperature *
                0.5;
        } // End the lookup after resolving the requested value or its failure path.
    } // End the fixture scope for CapturingStatisticalSchedule.

    private static SimulatedAnnealingCoolingContext
        CreateContext(
            long completedLevels,
            double currentTemperature) =>
        new(
            CompletedTemperatureLevels:
                completedLevels,
            AttemptedTransitions:
                100,
            AcceptedTransitions:
                50,
            InitialTemperature:
                10.0,
            CurrentTemperature:
                currentTemperature);

    private static SimulatedAnnealingCoolingContext
        CreateStatisticalContext(
            double currentTemperature,
            double variance) =>
        new SimulatedAnnealingCoolingContext(
            CompletedTemperatureLevels:
                1,
            AttemptedTransitions:
                100,
            AcceptedTransitions:
                50,
            InitialTemperature:
                10.0,
            CurrentTemperature:
                currentTemperature)
        { // Supply the configuration values before the constructed object is used.
            LevelAttemptedTransitions =
                100,
            LevelAcceptedTransitions =
                50,
            LevelObjectiveSamples =
                100,
            LevelObjectiveMean =
                42.0,
            LevelObjectiveVariance =
                variance
        }; // Keep the completed fixture settings together as one input.
} // End the fixture scope for SimulatedAnnealingScientificCoolingScheduleTests.
