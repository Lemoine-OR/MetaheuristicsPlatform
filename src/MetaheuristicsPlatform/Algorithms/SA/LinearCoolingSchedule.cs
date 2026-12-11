namespace MetaheuristicsPlatform.Algorithms.SA; // Keep the policy discoverable with the other simulated-annealing schedules.

/// <summary>
/// Finite-horizon linear temperature decrement.
/// </summary>
/// <remarks>
/// T_(k+1) = max(0, T_k - beta), beta &gt; 0.
/// Linear schedules are classical finite-length practical schedules; they do
/// not carry the asymptotic global-convergence guarantee of sufficiently slow
/// logarithmic cooling.
/// </remarks>
public sealed class LinearCoolingSchedule : // Expose this fixed-drop policy to callers configuring an annealing run.
    ISimulatedAnnealingCoolingSchedule // Allow the optimizer to call it through the common cooling contract.
{ // The policy stores only the single decrement used by every update.
    /// <summary>Creates a schedule with a fixed absolute temperature drop per completed level.</summary>
    /// <param name="decrement">Finite positive drop, in the same units as the objective.</param>
    /// <exception cref="ArgumentOutOfRangeException">The decrement is nonfinite or nonpositive.</exception>
    public LinearCoolingSchedule( // Validate the schedule once when the caller configures it.
        double decrement) // Use objective units so the same drop applies at every level.
    { // Establish the invariant before storing the configuration.
        if (!double.IsFinite(decrement) || // Exclude NaN and infinity before the value can enter an update.
            decrement <= 0.0) // A zero drop would hold temperature constant and a negative drop would heat.
        { // Reject parameters that cannot define finite cooling.
            throw new ArgumentOutOfRangeException( // Attribute the failure to invalid schedule construction.
                nameof(decrement)); // Identify the scalar that callers can correct.
        } // Past this guard the drop is finite and strictly positive.

        Decrement = decrement; // Persist the validated drop for reuse at all levels.
    } // Every constructed instance now carries a valid fixed decrement.

    /// <summary>Gets the absolute temperature drop applied after each level.</summary>
    public double Decrement { get; } // Expose the drop for run records and diagnostics.

    /// <summary>Gets the stable catalog identifier for linear cooling.</summary>
    public string Id => // Use the shared identifier for catalog lookup.
        SimulatedAnnealingCoolingScheduleIds.Linear; // Keep run metadata consistent with the registered linear schedule.

    /// <summary>Subtracts the configured decrement and clips the proposed temperature at zero.</summary>
    /// <param name="context">Supplies the effective temperature at the end of the completed level.</param>
    /// <returns>A proposed temperature. The optimizer applies its configured floor separately.</returns>
    /// <remarks>For finite nonnegative input, the update takes constant time and requires no history.</remarks>
    public double GetNextTemperature( // Evaluate the update independently for each completed temperature level.
        in SimulatedAnnealingCoolingContext context) => // Borrow the existing run snapshot to read its temperature.
        Math.Max( // Clip after subtraction so the result respects the schedule's lower bound.
            0.0, // Zero is the schedule-level floor. The optimizer may impose a positive floor.
            context.CurrentTemperature - // Start with the actual temperature used by the completed level.
            Decrement); // Subtract the same amount at every level.
} // All remaining schedule state belongs to the calling optimizer.
