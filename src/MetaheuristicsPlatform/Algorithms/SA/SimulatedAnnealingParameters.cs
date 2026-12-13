using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.SA; // Keep the following types in the MetaheuristicsPlatform.Algorithms.SA namespace.

/// <summary>Defines the settings passed to the Simulated Annealing implementation.</summary>
public sealed class SimulatedAnnealingParameters : // Keep the state and operations for SimulatedAnnealingParameters together.
    IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through this implementation.
{ // Keep the implementation and owned state for SimulatedAnnealingParameters within this type.
    /// <summary>Effective temperature supplied at the start of cooling.</summary>
    public double InitialTemperature { get; init; } = // Expose the initial temperature through this member.
        1.0; // Expose the initial temperature through the property's declared accessors.

    /// <summary>Configured lower bound on temperature.</summary>
    public double MinimumTemperature { get; init; } = // Expose the minimum temperature through this member.
        1e-9; // Expose the minimum temperature through the property's declared accessors.

    /// <summary>Gets the configured transitions per temperature level for the search.</summary>
    /// <remarks>The property initializer supplies <c>100</c>.</remarks>
    public int TransitionsPerTemperatureLevel { get; init; } = // Expose the transitions per temperature level through this member.
        100; // Expose the transitions per temperature level through the property's declared accessors.

    /// <summary>Gets the configured cooling schedule for the search.</summary>
    /// <remarks>The property initializer supplies <c>SimulatedAnnealingCoolingScheduleKind.Geometric</c>.</remarks>
    public SimulatedAnnealingCoolingScheduleKind CoolingSchedule { get; init; } = // Expose the cooling schedule through this member.
        SimulatedAnnealingCoolingScheduleKind.Geometric; // Expose the cooling schedule through the property's declared accessors.

    /// <summary>
    /// Optional user-supplied schedule. When non-null, this overrides
    /// <see cref="CoolingSchedule"/> and all built-in schedule parameters.
    /// </summary>
    public ISimulatedAnnealingCoolingSchedule? CustomCoolingSchedule { get; init; } // Expose the custom cooling schedule through this member.

    /// <summary>Gets the configured geometric alpha for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.95</c>.</remarks>
    public double GeometricAlpha { get; init; } = // Expose the geometric alpha through this member.
        0.95; // Expose the geometric alpha through the property's declared accessors.

    /// <summary>Gets the configured lundy mees beta for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.001</c>.</remarks>
    public double LundyMeesBeta { get; init; } = // Expose the lundy mees beta through this member.
        0.001; // Expose the lundy mees beta through the property's declared accessors.

    /// <summary>Gets the configured linear decrement for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.01</c>.</remarks>
    public double LinearDecrement { get; init; } = // Expose the linear decrement through this member.
        0.01; // Expose the linear decrement through the property's declared accessors.

    /// <summary>Gets the configured ingber dimension for the search.</summary>
    /// <remarks>The property initializer supplies <c>1</c>.</remarks>
    public int IngberDimension { get; init; } = // Expose the ingber dimension through this member.
        1; // Expose the ingber dimension through the property's declared accessors.

    /// <summary>Gets the configured ingber c for the search.</summary>
    /// <remarks>The property initializer supplies <c>1.0</c>.</remarks>
    public double IngberC { get; init; } = // Expose the ingber c through this member.
        1.0; // Expose the ingber c through the property's declared accessors.

    /// <summary>Gets the configured tsallis visiting q for the search.</summary>
    /// <remarks>The property initializer supplies <c>2.0</c>.</remarks>
    public double TsallisVisitingQ { get; init; } = // Expose the tsallis visiting q through this member.
        2.0; // Expose the tsallis visiting q through the property's declared accessors.

    /// <summary>Gets the configured aarts van laarhoven delta for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.1</c>.</remarks>
    public double AartsVanLaarhovenDelta { get; init; } = // Expose the aarts van laarhoven delta through this member.
        0.1; // Expose the aarts van laarhoven delta through the property's declared accessors.

    /// <summary>Gets the configured huang lambda for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.6</c>.</remarks>
    public double HuangLambda { get; init; } = // Expose the huang lambda through this member.
        0.6; // Expose the huang lambda through the property's declared accessors.

    /// <summary>Gets the configured triki target mean objective decrease for the search.</summary>
    /// <remarks>The property initializer supplies <c>0.001</c>.</remarks>
    public double TrikiTargetMeanObjectiveDecrease { get; init; } = // Expose the triki target mean objective decrease through this member.
        0.001; // Expose the triki target mean objective decrease through the property's declared accessors.

    /// <summary>Gets the configured stop at minimum temperature for the search.</summary>
    /// <remarks>The property initializer supplies <c>true</c>.</remarks>
    public bool StopAtMinimumTemperature { get; init; } = // Expose the stop at minimum temperature through this member.
        true; // Expose the stop at minimum temperature through the property's declared accessors.

    /// <summary>Limit on consecutive samples that produce no move.</summary>
    public int MaximumConsecutiveSamplingFailures { get; init; } = // Expose the maximum consecutive sampling failures through this member.
        64; // Expose the maximum consecutive sampling failures through the property's declared accessors.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (!double.IsFinite( // Reject the invalid input or state before the remaining operation can use it.
                InitialTemperature) || // Supply InitialTemperature as input 1 to IsFinite.
            InitialTemperature <= 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(InitialTemperature)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite( // Reject the invalid input or state before the remaining operation can use it.
                MinimumTemperature) || // Supply MinimumTemperature as input 1 to IsFinite.
            MinimumTemperature <= 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MinimumTemperature)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        if (MinimumTemperature >= // Reject the invalid input or state before the remaining operation can use it.
            InitialTemperature) // Use the initial temperature on the right side of the range comparison.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MinimumTemperature), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                "Minimum temperature must be smaller than initial temperature."); // Supply this fixed value at argument 2 of ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        if (TransitionsPerTemperatureLevel <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(TransitionsPerTemperatureLevel)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        if (MaximumConsecutiveSamplingFailures <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MaximumConsecutiveSamplingFailures)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        ISimulatedAnnealingCoolingSchedule schedule = // Keep the schedule local to the operation that uses it below.
            CreateCoolingSchedule(); // Use the result of CreateCoolingSchedule as the schedule for subsequent work.

        if (schedule is ISimulatedAnnealingStatisticalCoolingSchedule && // Reject the invalid input or state before the remaining operation can use it.
            TransitionsPerTemperatureLevel < 2) // Require this additional predicate before entering the guarded branch.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(TransitionsPerTemperatureLevel), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                "Statistical cooling schedules require at least two transitions per temperature level."); // Supply this fixed value at argument 2 of ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.

    internal ISimulatedAnnealingCoolingSchedule // Construct the cooling schedule consumed by the caller.
        CreateCoolingSchedule() // Expose the result of create cooling schedule through the ISimulatedAnnealingCoolingSchedule contract.
    { // Prepare the inputs and configuration assembled by CreateCoolingSchedule.
        if (CustomCoolingSchedule is not null) // Use the completed condition to select whether this branch may proceed.
        { // Use the optional input only after verifying that it was supplied.
            return // Pass the resulting custom cooling schedule back to the caller.
                CustomCoolingSchedule; // Compute the value returned to the caller at this exit point.
        } // Rejoin the common path after processing the available optional input.

        return // Return the result of this expression to the caller.
            CoolingSchedule switch // Compute the value returned to the caller at this exit point.
            { // Choose an outcome according to the incoming mode or category.
                SimulatedAnnealingCoolingScheduleKind.Geometric => // Resolve the result for this explicit selection case.
                    new GeometricCoolingSchedule( // Construct the GeometricCoolingSchedule value consumed at this point.
                        GeometricAlpha), // Supply GeometricAlpha as input 1 to GeometricCoolingSchedule.

                SimulatedAnnealingCoolingScheduleKind.LundyMees => // Resolve the result for this explicit selection case.
                    new LundyMeesCoolingSchedule( // Construct the LundyMeesCoolingSchedule value consumed at this point.
                        LundyMeesBeta), // Supply LundyMeesBeta as input 1 to LundyMeesCoolingSchedule.

                SimulatedAnnealingCoolingScheduleKind.Linear => // Resolve the result for this explicit selection case.
                    new LinearCoolingSchedule( // Construct the LinearCoolingSchedule value consumed at this point.
                        LinearDecrement), // Supply LinearDecrement as input 1 to LinearCoolingSchedule.

                SimulatedAnnealingCoolingScheduleKind.HajekLogarithmic => // Resolve the result for this explicit selection case.
                    new HajekLogarithmicCoolingSchedule(), // Select the case or result associated with the current selector value.

                SimulatedAnnealingCoolingScheduleKind.SzuHartleyFastCauchy => // Resolve the result for this explicit selection case.
                    new SzuHartleyFastCauchyCoolingSchedule(), // Select the case or result associated with the current selector value.

                SimulatedAnnealingCoolingScheduleKind.IngberVeryFast => // Resolve the result for this explicit selection case.
                    new IngberVeryFastCoolingSchedule( // Construct the IngberVeryFastCoolingSchedule value consumed at this point.
                        IngberDimension, // Supply IngberDimension as input 1 to IngberVeryFastCoolingSchedule.
                        IngberC), // Supply IngberC as input 2 to IngberVeryFastCoolingSchedule.

                SimulatedAnnealingCoolingScheduleKind.TsallisStarioloGeneralized => // Resolve the result for this explicit selection case.
                    new TsallisStarioloGeneralizedCoolingSchedule( // Construct the TsallisStarioloGeneralizedCoolingSchedule value consumed at this point.
                        TsallisVisitingQ), // Supply TsallisVisitingQ as input 1 to TsallisStarioloGeneralizedCoolingSchedule.

                SimulatedAnnealingCoolingScheduleKind.AartsVanLaarhovenStatistical => // Resolve the result for this explicit selection case.
                    new AartsVanLaarhovenStatisticalCoolingSchedule( // Construct the AartsVanLaarhovenStatisticalCoolingSchedule value consumed at this point.
                        AartsVanLaarhovenDelta), // Supply AartsVanLaarhovenDelta as input 1 to AartsVanLaarhovenStatisticalCoolingSchedule.

                SimulatedAnnealingCoolingScheduleKind.HuangStatistical => // Resolve the result for this explicit selection case.
                    new HuangStatisticalCoolingSchedule( // Construct the HuangStatisticalCoolingSchedule value consumed at this point.
                        HuangLambda), // Supply HuangLambda as input 1 to HuangStatisticalCoolingSchedule.

                SimulatedAnnealingCoolingScheduleKind.TrikiAdaptive => // Resolve the result for this explicit selection case.
                    new TrikiAdaptiveCoolingSchedule( // Construct the TrikiAdaptiveCoolingSchedule value consumed at this point.
                        TrikiTargetMeanObjectiveDecrease), // Supply TrikiTargetMeanObjectiveDecrease as input 1 to TrikiAdaptiveCoolingSchedule.

                _ => // Use this fallback for modes that have no more specific branch.
                    throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                        nameof(CoolingSchedule)) // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
            }; // Return the result of this expression to the caller.
    } // Finish construction before returning the requested component or value.
} // End the scope of the members that make up SimulatedAnnealingParameters.
