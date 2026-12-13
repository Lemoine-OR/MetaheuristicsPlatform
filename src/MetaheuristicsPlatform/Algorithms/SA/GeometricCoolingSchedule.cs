namespace MetaheuristicsPlatform.Algorithms.SA; // Group the policy with the other annealing schedules.

/// <summary>
/// Geometric cooling: T_next = alpha * T.
/// </summary>
public sealed class GeometricCoolingSchedule : // Expose a fixed geometric policy for run configuration.
    ISimulatedAnnealingCoolingSchedule // Use the common callback at temperature-level boundaries.
{ // Keep the validated ratio with the recurrence that consumes it.
    /// <summary>Creates a geometric schedule with a fixed temperature ratio.</summary>
    /// <param name="alpha">Fraction retained from the current temperature after each level.</param>
    /// <exception cref="ArgumentOutOfRangeException">The ratio is nonfinite or outside the open interval (0, 1).</exception>
    public GeometricCoolingSchedule( // Establish proportional cooling during configuration.
        double alpha = 0.95) // Use a retained fraction of 0.95 when the caller leaves the ratio unspecified.
    { // Validate before initializing the immutable property.
        if (!double.IsFinite(alpha) || // Prevent a nonfinite ratio from propagating into the next level.
            alpha <= 0.0 || // Require a positive fraction to preserve positive temperatures in exact arithmetic.
            alpha >= 1.0) // Require a fraction below one for cooling.
        { // The input is outside the domain of geometric cooling.
            throw new ArgumentOutOfRangeException( // Report a configuration error before any level runs.
                nameof(alpha), // Associate the diagnostic with the user-supplied fraction.
                "Geometric alpha must lie strictly between zero and one."); // Give callers the open interval required by the update.
        } // The validated ratio lies strictly between zero and one.

        Alpha = alpha; // Store the ratio for reuse at every level.
    } // The configured schedule is read-only after construction.

    /// <summary>Gets the catalog identifier used to record the schedule.</summary>
    public string Id => // Expose a stable identity independent of the fraction.
        "geometric"; // Use the catalog key for geometric cooling.

    /// <summary>Gets the fraction of temperature retained between consecutive levels.</summary>
    public double Alpha { get; } // Expose the retained fraction for reproducibility records.

    /// <summary>Applies a single geometric cooling update in constant time.</summary>
    /// <param name="context">Supplies the effective temperature of the completed level.</param>
    /// <returns>The current temperature multiplied by the configured ratio, before applying the optimizer's floor.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The current temperature is nonfinite or nonpositive.</exception>
    /// <remarks>Without rounding or a temperature floor, repeated updates give T_k = T_0 alpha^k.</remarks>
    public double GetNextTemperature( // Compute one proposal at a completed-level boundary.
        in SimulatedAnnealingCoolingContext context) // Read the effective temperature through the shared snapshot.
    { // This update needs only the current level temperature and the stored ratio.
        ValidateTemperature( // Reject malformed temperatures before applying the recurrence.
            context.CurrentTemperature); // Use the actual completed-level temperature, including any previous floor.

        return // Return the raw proposal so the optimizer can apply its floor.
            Alpha * // Multiply by the same ratio at every level.
            context.CurrentTemperature; // The recurrence uses the previous temperature as state.
    } // No schedule state changes during an update.

    // A positive finite input preserves the intended domain of the effective temperature.
    private static void ValidateTemperature( // Give the update an explicit numeric precondition check.
        double temperature) // Pass the effective temperature from the caller snapshot.
    { // Guard the domain before multiplying.
        if (!double.IsFinite(temperature) || // Exclude values that would propagate as nonfinite proposals.
            temperature <= 0.0) // Exclude nonpositive effective temperatures.
        { // The exceptional path is confined to invalid inputs.
            throw new ArgumentOutOfRangeException( // Report that the supplied temperature violates the contract.
                nameof(temperature)); // Name the rejected quantity in the exception.
        } // A caller that passes this guard has a finite positive temperature.
    } // Successful validation leaves both caller and schedule state intact.
} // No per-level history is stored.
