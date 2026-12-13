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
    public void LinearScheduleUsesFiniteAdditiveDecrement() // Verify the scenario for linear schedule uses finite additive decrement.
    { // Set up the input and exercise the contract under test.
        var schedule = // Keep the schedule local to the operation that uses it below.
            new LinearCoolingSchedule( // Construct the value used for schedule before invoking its consumers.
                decrement: 2.5); // Set the decrement input explicitly for LinearCoolingSchedule.

        SimulatedAnnealingCoolingContext context = // Compute the context carrying run state and services once for the operations that follow.
            CreateContext( // Compute the context carrying run state and services using the operation and inputs below.
                completedLevels: 1, // Set the completed levels input explicitly for CreateContext.
                currentTemperature: 10.0); // Set the current temperature input explicitly for CreateContext.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            7.5, // Supply the expected value from the fixture's contract.
            schedule.GetNextTemperature( // Read the observed result to compare against the expectation.
                in context), // Pass the context carrying run state and services to GetNextTemperature.
            precision: 12); // Use this decimal precision when comparing the expected floating-point values.

        context = // Update the context carrying run state and services for the current search step.
            CreateContext( // Use the result of CreateContext to refresh the context.
                completedLevels: 2, // Set the completed levels input explicitly for CreateContext.
                currentTemperature: 1.0); // Set the current temperature input explicitly for CreateContext.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.0, // Supply the expected value from the fixture's contract.
            schedule.GetNextTemperature( // Read the observed result to compare against the expectation.
                in context), // Pass the context carrying run state and services to GetNextTemperature.
            precision: 12); // Use this decimal precision when comparing the expected floating-point values.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void HajekScheduleUsesNormalizedLogarithmicLaw() // Verify the scenario for hajek schedule uses normalized logarithmic law.
    { // Set up the input and exercise the contract under test.
        var schedule = // Keep the schedule local to the operation that uses it below.
            new HajekLogarithmicCoolingSchedule(); // Construct the value used for schedule before invoking its consumers.

        SimulatedAnnealingCoolingContext context = // Compute the context carrying run state and services once for the operations that follow.
            CreateContext( // Compute the context carrying run state and services using the operation and inputs below.
                completedLevels: 1, // Set the completed levels input explicitly for CreateContext.
                currentTemperature: 10.0); // Set the current temperature input explicitly for CreateContext.

        double expected = // Keep the expected local to the operation that uses it below.
            10.0 * // Use this value as a factor in the product.
            Math.Log(2.0) / // Use this value as a factor in the product.
            Math.Log(3.0); // Use this denominator to scale the numerator.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            expected, // Supply the expected value from the fixture's contract.
            schedule.GetNextTemperature( // Read the observed result to compare against the expectation.
                in context), // Pass the context carrying run state and services to GetNextTemperature.
            precision: 12); // Use this decimal precision when comparing the expected floating-point values.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void SzuHartleyScheduleIsInverseLinear() // Verify the scenario for szu hartley schedule is inverse linear.
    { // Set up the input and exercise the contract under test.
        var schedule = // Keep the schedule local to the operation that uses it below.
            new SzuHartleyFastCauchyCoolingSchedule(); // Construct the value used for schedule before invoking its consumers.

        SimulatedAnnealingCoolingContext context = // Compute the context carrying run state and services once for the operations that follow.
            CreateContext( // Compute the context carrying run state and services using the operation and inputs below.
                completedLevels: 1, // Set the completed levels input explicitly for CreateContext.
                currentTemperature: 10.0); // Set the current temperature input explicitly for CreateContext.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            5.0, // Supply the expected value from the fixture's contract.
            schedule.GetNextTemperature( // Read the observed result to compare against the expectation.
                in context), // Pass the context carrying run state and services to GetNextTemperature.
            precision: 12); // Use this decimal precision when comparing the expected floating-point values.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void IngberScheduleUsesDimensionDependentExponent() // Verify the scenario for ingber schedule uses dimension dependent exponent.
    { // Set up the input and exercise the contract under test.
        var schedule = // Keep the schedule local to the operation that uses it below.
            new IngberVeryFastCoolingSchedule( // Construct the value used for schedule before invoking its consumers.
                dimension: 2, // Set the dimension input explicitly for IngberVeryFastCoolingSchedule.
                c: 0.5); // Set the c input explicitly for IngberVeryFastCoolingSchedule.

        SimulatedAnnealingCoolingContext context = // Compute the context carrying run state and services once for the operations that follow.
            CreateContext( // Compute the context carrying run state and services using the operation and inputs below.
                completedLevels: 4, // Set the completed levels input explicitly for CreateContext.
                currentTemperature: 10.0); // Set the current temperature input explicitly for CreateContext.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            10.0 * // Supply the expected value from the fixture's contract.
            Math.Exp(-1.0), // Use this value as a factor in the product.
            schedule.GetNextTemperature( // Read the observed result to compare against the expectation.
                in context), // Pass the context carrying run state and services to GetNextTemperature.
            precision: 12); // Use this decimal precision when comparing the expected floating-point values.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void TsallisQTwoRecoversFastCauchyCooling() // Verify the scenario for tsallis qtwo recovers fast cauchy cooling.
    { // Set up the input and exercise the contract under test.
        var generalized = // Keep the generalized local to the operation that uses it below.
            new TsallisStarioloGeneralizedCoolingSchedule( // Construct the value used for generalized before invoking its consumers.
                visitingQ: 2.0); // Set the visiting q input explicitly for TsallisStarioloGeneralizedCoolingSchedule.

        var fast = // Keep the fast local to the operation that uses it below.
            new SzuHartleyFastCauchyCoolingSchedule(); // Construct the value used for fast before invoking its consumers.

        SimulatedAnnealingCoolingContext context = // Compute the context carrying run state and services once for the operations that follow.
            CreateContext( // Compute the context carrying run state and services using the operation and inputs below.
                completedLevels: 5, // Set the completed levels input explicitly for CreateContext.
                currentTemperature: 3.0); // Set the current temperature input explicitly for CreateContext.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            fast.GetNextTemperature( // Supply the expected value from the fixture's contract.
                in context), // Pass the context carrying run state and services to GetNextTemperature.
            generalized.GetNextTemperature( // Read the observed result to compare against the expectation.
                in context), // Pass the context carrying run state and services to GetNextTemperature.
            precision: 12); // Use this decimal precision when comparing the expected floating-point values.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void TsallisQOneRecoversNormalizedLogarithmicCooling() // Verify the scenario for tsallis qone recovers normalized logarithmic cooling.
    { // Set up the input and exercise the contract under test.
        var generalized = // Keep the generalized local to the operation that uses it below.
            new TsallisStarioloGeneralizedCoolingSchedule( // Construct the value used for generalized before invoking its consumers.
                visitingQ: 1.0); // Set the visiting q input explicitly for TsallisStarioloGeneralizedCoolingSchedule.

        var logarithmic = // Keep the logarithmic local to the operation that uses it below.
            new HajekLogarithmicCoolingSchedule(); // Construct the value used for logarithmic before invoking its consumers.

        SimulatedAnnealingCoolingContext context = // Compute the context carrying run state and services once for the operations that follow.
            CreateContext( // Compute the context carrying run state and services using the operation and inputs below.
                completedLevels: 7, // Set the completed levels input explicitly for CreateContext.
                currentTemperature: 2.0); // Set the current temperature input explicitly for CreateContext.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            logarithmic.GetNextTemperature( // Supply the expected value from the fixture's contract.
                in context), // Pass the context carrying run state and services to GetNextTemperature.
            generalized.GetNextTemperature( // Read the observed result to compare against the expectation.
                in context), // Pass the context carrying run state and services to GetNextTemperature.
            precision: 12); // Use this decimal precision when comparing the expected floating-point values.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void AartsVanLaarhovenUsesLevelStandardDeviation() // Verify the scenario for aarts van laarhoven uses level standard deviation.
    { // Set up the input and exercise the contract under test.
        var schedule = // Keep the schedule local to the operation that uses it below.
            new AartsVanLaarhovenStatisticalCoolingSchedule( // Construct the value used for schedule before invoking its consumers.
                delta: 0.1); // Set the delta input explicitly for AartsVanLaarhovenStatisticalCoolingSchedule.

        SimulatedAnnealingCoolingContext context = // Compute the context carrying run state and services once for the operations that follow.
            CreateStatisticalContext( // Compute the context carrying run state and services using the operation and inputs below.
                currentTemperature: 10.0, // Set the current temperature input explicitly for CreateStatisticalContext.
                variance: 4.0); // Set the variance input explicitly for CreateStatisticalContext.

        double expected = // Keep the expected local to the operation that uses it below.
            10.0 / // Use this value as the numerator.
            (1.0 + // Use this denominator to scale the numerator.
             10.0 * // Use this value as a factor in the product.
             Math.Log(1.1) / // Use this value as a factor in the product.
             6.0); // Use this denominator to scale the numerator.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            expected, // Supply the expected value from the fixture's contract.
            schedule.GetNextTemperature( // Read the observed result to compare against the expectation.
                in context), // Pass the context carrying run state and services to GetNextTemperature.
            precision: 12); // Use this decimal precision when comparing the expected floating-point values.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void HuangUsesPublishedExponentialStatisticalDecrement() // Verify the scenario for huang uses published exponential statistical decrement.
    { // Set up the input and exercise the contract under test.
        var schedule = // Keep the schedule local to the operation that uses it below.
            new HuangStatisticalCoolingSchedule( // Construct the value used for schedule before invoking its consumers.
                lambda: 0.6); // Set the lambda input explicitly for HuangStatisticalCoolingSchedule.

        SimulatedAnnealingCoolingContext context = // Compute the context carrying run state and services once for the operations that follow.
            CreateStatisticalContext( // Compute the context carrying run state and services using the operation and inputs below.
                currentTemperature: 10.0, // Set the current temperature input explicitly for CreateStatisticalContext.
                variance: 4.0); // Set the variance input explicitly for CreateStatisticalContext.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            10.0 * // Supply the expected value from the fixture's contract.
            Math.Exp(-3.0), // Use this value as a factor in the product.
            schedule.GetNextTemperature( // Read the observed result to compare against the expectation.
                in context), // Pass the context carrying run state and services to GetNextTemperature.
            precision: 12); // Use this decimal precision when comparing the expected floating-point values.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void TrikiUsesVarianceDrivenDecrement() // Verify the scenario for triki uses variance driven decrement.
    { // Set up the input and exercise the contract under test.
        var schedule = // Keep the schedule local to the operation that uses it below.
            new TrikiAdaptiveCoolingSchedule( // Construct the value used for schedule before invoking its consumers.
                targetMeanObjectiveDecrease: 0.02); // Set the target mean objective decrease input explicitly for TrikiAdaptiveCoolingSchedule.

        SimulatedAnnealingCoolingContext context = // Compute the context carrying run state and services once for the operations that follow.
            CreateStatisticalContext( // Compute the context carrying run state and services using the operation and inputs below.
                currentTemperature: 10.0, // Set the current temperature input explicitly for CreateStatisticalContext.
                variance: 4.0); // Set the variance input explicitly for CreateStatisticalContext.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            9.5, // Supply the expected value from the fixture's contract.
            schedule.GetNextTemperature( // Read the observed result to compare against the expectation.
                in context), // Pass the context carrying run state and services to GetNextTemperature.
            precision: 12); // Use this decimal precision when comparing the expected floating-point values.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void StatisticalSchedulesFreezeWhenVarianceIsZero() // Verify the scenario for statistical schedules freeze when variance is zero.
    { // Set up the input and exercise the contract under test.
        SimulatedAnnealingCoolingContext context = // Compute the context carrying run state and services once for the operations that follow.
            CreateStatisticalContext( // Compute the context carrying run state and services using the operation and inputs below.
                currentTemperature: 10.0, // Set the current temperature input explicitly for CreateStatisticalContext.
                variance: 0.0); // Set the variance input explicitly for CreateStatisticalContext.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.0, // Supply the expected value from the fixture's contract.
            new AartsVanLaarhovenStatisticalCoolingSchedule() // Read the observed result to compare against the expectation.
                .GetNextTemperature( // Read or invoke the get next temperature member on the value produced above.
                    in context)); // Pass the context carrying run state and services to GetNextTemperature.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.0, // Supply the expected value from the fixture's contract.
            new HuangStatisticalCoolingSchedule() // Read the observed result to compare against the expectation.
                .GetNextTemperature( // Read or invoke the get next temperature member on the value produced above.
                    in context)); // Pass the context carrying run state and services to GetNextTemperature.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0.0, // Supply the expected value from the fixture's contract.
            new TrikiAdaptiveCoolingSchedule(0.01) // Read the observed result to compare against the expectation.
                .GetNextTemperature( // Read or invoke the get next temperature member on the value produced above.
                    in context)); // Pass the context carrying run state and services to GetNextTemperature.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void RuntimeCatalogContainsAllTenBuiltInCoolingLaws() // Verify the scenario for runtime catalog contains all ten built in cooling laws.
    { // Set up the input and exercise the contract under test.
        IReadOnlyList< // Keep the catalog local to the operation that uses it below.
            SimulatedAnnealingCoolingScheduleDescriptor> catalog = // Bind IReadOnlyList's generic slot 1 to SimulatedAnnealingCoolingScheduleDescriptor.
            SimulatedAnnealingCoolingScheduleCatalog.All; // Read the current all into the local catalog.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            10, // Supply the expected value from the fixture's contract.
            catalog.Count); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            10, // Supply the expected value from the fixture's contract.
            catalog.Select( // Read the observed result to compare against the expectation.
                    entry => entry.Id) // Provide the callback that supplies this argument's behavior when invoked.
                .Distinct( // Read or invoke the distinct member on the value produced above.
                    StringComparer.Ordinal) // Use StringComparer's ordinal as an input to Distinct.
                .Count()); // Read or invoke the count member on the value produced above.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            10, // Supply the expected value from the fixture's contract.
            catalog.Select( // Read the observed result to compare against the expectation.
                    entry => entry.Kind) // Provide the callback that supplies this argument's behavior when invoked.
                .Distinct() // Read or invoke the distinct member on the value produced above.
                .Count()); // Read or invoke the count member on the value produced above.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void NewBuiltInSchedulesExposeCanonicalCatalogIds() // Verify the scenario for new built in schedules expose canonical catalog ids.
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
    public void HistoricalScheduleInstanceIdsRemainBackwardCompatible() // Verify the scenario for historical schedule instance ids remain backward compatible.
    { // Set up the input and exercise the contract under test.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "geometric", // Supply the expected value from the fixture's contract.
            new GeometricCoolingSchedule().Id); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            "lundy-mees-1986", // Supply the expected value from the fixture's contract.
            new LundyMeesCoolingSchedule(0.01).Id); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void ExistingCoolingEnumNumericValuesRemainStable() // Verify the scenario for existing cooling enum numeric values remain stable.
    { // Set up the input and exercise the contract under test.
        Assert.Equal( // Compare the observed result with the value required by this scenario.
            0, // Supply the expected value from the fixture's contract.
            (int)SimulatedAnnealingCoolingScheduleKind.Geometric); // Read the observed result to compare against the expectation.

        Assert.Equal( // Compare the observed result with the value required by this scenario.
            1, // Supply the expected value from the fixture's contract.
            (int)SimulatedAnnealingCoolingScheduleKind.LundyMees); // Read the observed result to compare against the expectation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void StatisticalCustomScheduleReceivesCompletedLevelStatistics() // Verify the scenario for statistical custom schedule receives completed level statistics.
    { // Set up the input and exercise the contract under test.
        var schedule = // Keep the schedule local to the operation that uses it below.
            new CapturingStatisticalSchedule(); // Construct the value used for schedule before invoking its consumers.

        var optimizer = // Prepare the concrete optimizer used by this fixture.
            new SimulatedAnnealingOptimizer< // Construct the value used for optimizer before invoking its consumers.
                IntSolution, // Bind SimulatedAnnealingOptimizer's generic slot 1 to IntSolution.
                AddMove, // Bind SimulatedAnnealingOptimizer's generic slot 2 to AddMove.
                int>( // Bind SimulatedAnnealingOptimizer's generic slot 3 to int.
                new DelegateSimulatedAnnealingInitialSolutionGenerator<IntSolution>( // Construct the value consumed as argument 1.
                    static (_, _) => // Supply a callback that the enclosing operation invokes with its current input.
                        new IntSolution(4)), // Start the fixture from the fixed integer solution with value four.
                new TowardZeroNeighborhood(), // Construct the value consumed as argument 2.
                new AddMoveOperator(), // Construct the value consumed as argument 3.
                new QuadraticDeltaEvaluator()); // Construct the value consumed as argument 4.

        _ = // Replace the  with the value returned by Optimize.
            optimizer.Optimize( // Exercise the configured search through its usual entry point.
                new QuadraticProblem(), // Construct the value consumed as input 1 to Optimize.
                new SimulatedAnnealingParameters // Construct the value consumed as input 2 to Optimize.
                { // Supply the configuration values before the constructed object is used.
                    InitialTemperature = 10.0, // Set the constructed object's initial temperature before using it.
                    MinimumTemperature = 1e-9, // Set the constructed object's minimum temperature before using it.
                    TransitionsPerTemperatureLevel = 2, // Set the constructed object's transitions per temperature level before using it.
                    StopAtMinimumTemperature = false, // Set the constructed object's stop at minimum temperature before using it.
                    CustomCoolingSchedule = schedule // Set the constructed object's custom cooling schedule before using it.
                }, // Keep the completed fixture settings together as one input.
                new ImmutableSolutionCloner<IntSolution>(), // Construct the value consumed as input 3 to Optimize.
                new MaxIterationsStoppingCriterion(2), // Construct the value consumed as input 4 to Optimize.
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
            double.IsFinite( // Use the value computed by IsFinite as an input to True.
                schedule.LastContext.LevelObjectiveVariance)); // Read the level objective variance value for IsFinite.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void StatisticalBuiltInRequiresAtLeastTwoTransitionsPerLevel() // Verify the scenario for statistical built in requires at least two transitions per level.
    { // Set up the input and exercise the contract under test.
        var parameters = // Collect the settings used to define this fixture's search behavior.
            new SimulatedAnnealingParameters // Construct the value used for the method-specific settings before invoking its consumers.
            { // Supply the configuration values before the constructed object is used.
                InitialTemperature = 10.0, // Set the constructed object's initial temperature before using it.
                MinimumTemperature = 1e-9, // Set the constructed object's minimum temperature before using it.
                TransitionsPerTemperatureLevel = 1, // Set the constructed object's transitions per temperature level before using it.
                CoolingSchedule = // Set the constructed object's cooling schedule before using it.
                    SimulatedAnnealingCoolingScheduleKind.AartsVanLaarhovenStatistical // Use this value for the cooling schedule update.
            }; // Keep the completed fixture settings together as one input.

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            parameters.Validate); // Use the configured validate for this operation.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void RuntimeCatalogResolvesStableIdAndKind() // Verify the scenario for runtime catalog resolves stable id and kind.
    { // Set up the input and exercise the contract under test.
        SimulatedAnnealingCoolingScheduleDescriptor byId = // Keep the by id local to the operation that uses it below.
            SimulatedAnnealingCoolingScheduleCatalog.Get( // Compute by id from the inputs supplied in the following call.
                SimulatedAnnealingCoolingScheduleIds.Hajek1988); // Use SimulatedAnnealingCoolingScheduleIds's hajek1988 as an input to Get.

        SimulatedAnnealingCoolingScheduleDescriptor byKind = // Keep the by kind local to the operation that uses it below.
            SimulatedAnnealingCoolingScheduleCatalog.Get( // Compute by kind from the inputs supplied in the following call.
                SimulatedAnnealingCoolingScheduleKind.HajekLogarithmic); // Use SimulatedAnnealingCoolingScheduleKind's hajek logarithmic as an input to Get.

        Assert.Same( // Verify that the operation preserves reference identity.
            byId, // Supply byId as input 1 to Same.
            byKind); // Supply byKind as input 2 to Same.
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void InvalidScientificParametersAreRejected() // Verify the scenario for invalid scientific parameters are rejected.
    { // Set up the input and exercise the contract under test.
        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => // Defer the invalid call until the assertion can observe its exception.
                new LinearCoolingSchedule( // Construct the LinearCoolingSchedule value consumed at this point.
                    decrement: 0.0)); // Set the decrement input explicitly for LinearCoolingSchedule.

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => // Defer the invalid call until the assertion can observe its exception.
                new IngberVeryFastCoolingSchedule( // Construct the IngberVeryFastCoolingSchedule value consumed at this point.
                    dimension: 0, // Set the dimension input explicitly for IngberVeryFastCoolingSchedule.
                    c: 1.0)); // Set the c input explicitly for IngberVeryFastCoolingSchedule.

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => // Defer the invalid call until the assertion can observe its exception.
                new TsallisStarioloGeneralizedCoolingSchedule( // Construct the TsallisStarioloGeneralizedCoolingSchedule value consumed at this point.
                    visitingQ: 3.0)); // Set the visiting q input explicitly for TsallisStarioloGeneralizedCoolingSchedule.

        Assert.Throws<ArgumentOutOfRangeException>( // Require the API to reject the out-of-range configuration.
            () => // Defer the invalid call until the assertion can observe its exception.
                new HuangStatisticalCoolingSchedule( // Construct the HuangStatisticalCoolingSchedule value consumed at this point.
                    lambda: 0.0)); // Set the lambda input explicitly for HuangStatisticalCoolingSchedule.
    } // End the scenario after all assertions have been evaluated.

    private readonly record struct IntSolution( // Keep the supplied values together in the IntSolution record.
        int Value); // Receive the value through the int contract.

    private readonly record struct AddMove( // Keep the supplied values together in the AddMove record.
        int Delta); // Receive the delta through the int contract.

    private sealed class QuadraticProblem : // Keep the fixture inputs and operations supplied by QuadraticProblem together.
        IOptimizationProblem<IntSolution> // Provide the IOptimizationProblem<IntSolution> contract through this implementation.
    { // Keep scenario setup and checks for QuadraticProblem together.
        public OptimizationSense Sense => // Expose the sense through this member.
            OptimizationSense.Minimize; // Resolve the value returned as the sense.

        public double Evaluate( // Compute the objective or decision for the state supplied by the caller.
            IntSolution solution) => // Use the solution representation supplied by the caller.
            (double)solution.Value * // Use this value as a factor in the product.
            solution.Value; // Use this value as a factor in the product.
    } // End the fixture scope for QuadraticProblem.

    private sealed class TowardZeroNeighborhood : // Keep the fixture inputs and operations supplied by TowardZeroNeighborhood together.
        IStochasticNeighborhood< // Supply the type arguments used by IStochasticNeighborhood.
            IntSolution, // Bind IStochasticNeighborhood's generic slot 1 to IntSolution.
            AddMove> // Bind IStochasticNeighborhood's generic slot 2 to AddMove.
    { // Keep scenario setup and checks for TowardZeroNeighborhood together.
        public bool TrySampleMove( // Attempt sample move and expose the outcome to the caller.
            in IntSolution solution, // Use the solution representation supplied by the caller.
            IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
            out AddMove move) // Return the move through this output parameter.
        { // Attempt the operation while keeping an explicit outcome for the caller.
            ArgumentNullException.ThrowIfNull( // Apply the ThrowIfNull guard before using the current inputs.
                random); // Pass the caller's random stream to ThrowIfNull.

            move = // Set the move for later work on this path.
                solution.Value > 0 // Select the next move through the condition below.
                    ? new AddMove(-1) // Use this value when the preceding condition holds.
                    : new AddMove(+1); // Use this alternative when the preceding condition fails.

            return true; // Report that the attempted operation succeeded.
        } // Return the outcome after resolving the method's success and failure paths.
    } // End the fixture scope for TowardZeroNeighborhood.

    private sealed class AddMoveOperator : // Keep the fixture inputs and operations supplied by AddMoveOperator together.
        IReversibleMoveOperator< // Supply the type arguments used by IReversibleMoveOperator.
            IntSolution, // Bind IReversibleMoveOperator's generic slot 1 to IntSolution.
            AddMove, // Bind IReversibleMoveOperator's generic slot 2 to AddMove.
            int> // Bind IReversibleMoveOperator's generic slot 3 to int.
    { // Keep scenario setup and checks for AddMoveOperator together.
        public int CaptureUndo( // Capture the fixture's undo information before the proposed mutation can change the solution.
            in IntSolution solution, // Use the solution representation supplied by the caller.
            in AddMove move) => // Receive the move through the AddMove contract.
            solution.Value; // Produce the result of CaptureUndo from this expression.

        public void Apply( // Apply the selected operation to the supplied candidate or search state.
            ref IntSolution solution, // Allow this operation to update the solution representation in the caller.
            in AddMove move) // Receive the move through the AddMove contract.
        { // Apply the proposed operation to the supplied candidate or state.
            solution = // Update the solution representation for the current search step.
                new IntSolution( // Use this value for the solution update.
                    solution.Value + // Include this value in the accumulated sum.
                    move.Delta); // Include this value in the accumulated sum.
        } // End the update before the surrounding search consumes the resulting state.

        public void Undo( // Restore fixture state using the information captured before the update.
            ref IntSolution solution, // Allow this operation to update the solution representation in the caller.
            in AddMove move, // Receive the move through the AddMove contract.
            in int undo) // Receive the undo through the int contract.
        { // Limit intermediate state for Undo to the current operation.
            solution = // Update the solution representation for the current search step.
                new IntSolution( // Use this value for the solution update.
                    undo); // Supply undo as input 1 to IntSolution.
        } // Return control to the caller after Undo completes.
    } // End the fixture scope for AddMoveOperator.

    private sealed class QuadraticDeltaEvaluator : // Keep the fixture inputs and operations supplied by QuadraticDeltaEvaluator together.
        IMoveObjectiveDeltaEvaluator< // Supply the type arguments used by IMoveObjectiveDeltaEvaluator.
            IntSolution, // Bind IMoveObjectiveDeltaEvaluator's generic slot 1 to IntSolution.
            AddMove> // Bind IMoveObjectiveDeltaEvaluator's generic slot 2 to AddMove.
    { // Keep scenario setup and checks for QuadraticDeltaEvaluator together.
        public bool TryEvaluateCandidateObjective( // Attempt a candidate evaluation and use the success flag to indicate whether an objective is available.
            in IntSolution solution, // Use the solution representation supplied by the caller.
            double currentObjective, // Receive the objective already associated with the incumbent solution.
            in AddMove move, // Receive the move through the AddMove contract.
            out double candidateObjective) // Use the proposed candidate objective supplied by the caller.
        { // Attempt the operation while keeping an explicit outcome for the caller.
            int value = // Keep the value local to the operation that uses it below.
                solution.Value + // Include this value in the accumulated sum.
                move.Delta; // Include this value in the accumulated sum.

            candidateObjective = // Update the proposed candidate objective for the current search step.
                (double)value * // Use this value as a factor in the product.
                value; // Use the value as a factor in the product.

            return true; // Report that the attempted operation succeeded.
        } // Return the outcome after resolving the method's success and failure paths.
    } // End the fixture scope for QuadraticDeltaEvaluator.

    private sealed class CapturingStatisticalSchedule : // Keep the fixture inputs and operations supplied by CapturingStatisticalSchedule together.
        ISimulatedAnnealingStatisticalCoolingSchedule // Provide the ISimulatedAnnealingStatisticalCoolingSchedule contract through this implementation.
    { // Keep scenario setup and checks for CapturingStatisticalSchedule together.
        public string Id => // Expose the id through this member.
            "test.statistical.capture"; // Resolve the value returned as the id.

        public int CallCount { get; private set; } // Expose the call count through this member.

        public SimulatedAnnealingCoolingContext LastContext { get; private set; } // Expose the last context through this member.

        public double GetNextTemperature( // Expose the result of get next temperature through the double contract.
            in SimulatedAnnealingCoolingContext context) // Use the context carrying run state and services supplied by the caller.
        { // Resolve the requested value from the available inputs and state.
            CallCount++; // Advance the call count before processing the next candidate.
            LastContext = context; // Set the last context for later work on this path.

            return // Return the computed value without retaining local intermediate state.
                context.CurrentTemperature * // Use this value as a factor in the product.
                0.5; // Use this value as a factor in the product.
        } // End the lookup after resolving the requested value or its failure path.
    } // End the fixture scope for CapturingStatisticalSchedule.

    private static SimulatedAnnealingCoolingContext // Construct the context consumed by the caller.
        CreateContext( // Expose the result of create context through the SimulatedAnnealingCoolingContext contract.
            long completedLevels, // Receive the completed levels through the long contract.
            double currentTemperature) => // Receive the current temperature through the double contract.
        new( // Assemble the target-typed result using the ordered inputs below.
            CompletedTemperatureLevels: // Set the completed temperature levels input explicitly for the target-typed constructor.
                completedLevels, // Complete the nested call or constructor before passing its value to the enclosing operation.
            AttemptedTransitions: // Set the attempted transitions input explicitly for the target-typed constructor.
                100, // Complete the nested call or constructor before passing its value to the enclosing operation.
            AcceptedTransitions: // Set the accepted transitions input explicitly for the target-typed constructor.
                50, // Complete the nested call or constructor before passing its value to the enclosing operation.
            InitialTemperature: // Set the initial temperature input explicitly for the target-typed constructor.
                10.0, // Complete the nested call or constructor before passing its value to the enclosing operation.
            CurrentTemperature: // Set the current temperature input explicitly for the target-typed constructor.
                currentTemperature); // Expose the result of create context through the SimulatedAnnealingCoolingContext contract.

    private static SimulatedAnnealingCoolingContext // Construct the statistical context consumed by the caller.
        CreateStatisticalContext( // Expose the result of create statistical context through the SimulatedAnnealingCoolingContext contract.
            double currentTemperature, // Receive the current temperature through the double contract.
            double variance) => // Receive the variance through the double contract.
        new SimulatedAnnealingCoolingContext( // Produce the result of CreateStatisticalContext from this expression.
            CompletedTemperatureLevels: // Set the completed temperature levels input explicitly for SimulatedAnnealingCoolingContext.
                1, // Supply the SimulatedAnnealingCoolingContext instance constructed for this argument.
            AttemptedTransitions: // Set the attempted transitions input explicitly for SimulatedAnnealingCoolingContext.
                100, // Supply the SimulatedAnnealingCoolingContext instance constructed for this argument.
            AcceptedTransitions: // Set the accepted transitions input explicitly for SimulatedAnnealingCoolingContext.
                50, // Supply the SimulatedAnnealingCoolingContext instance constructed for this argument.
            InitialTemperature: // Set the initial temperature input explicitly for SimulatedAnnealingCoolingContext.
                10.0, // Supply the SimulatedAnnealingCoolingContext instance constructed for this argument.
            CurrentTemperature: // Set the current temperature input explicitly for SimulatedAnnealingCoolingContext.
                currentTemperature) // Finish passing the inputs required by this operation.
        { // Supply the configuration values before the constructed object is used.
            LevelAttemptedTransitions = // Set the constructed object's level attempted transitions before using it.
                100, // Use this value for the level attempted transitions update.
            LevelAcceptedTransitions = // Set the constructed object's level accepted transitions before using it.
                50, // Use this value for the level accepted transitions update.
            LevelObjectiveSamples = // Set the constructed object's level objective samples before using it.
                100, // Use this value for the level objective samples update.
            LevelObjectiveMean = // Set the constructed object's level objective mean before using it.
                42.0, // Use this value for the level objective mean update.
            LevelObjectiveVariance = // Set the constructed object's level objective variance before using it.
                variance // Use this value for the level objective variance update.
        }; // Keep the completed fixture settings together as one input.
} // End the fixture scope for SimulatedAnnealingScientificCoolingScheduleTests.
