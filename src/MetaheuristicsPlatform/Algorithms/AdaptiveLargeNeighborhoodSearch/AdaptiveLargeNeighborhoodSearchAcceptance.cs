using MetaheuristicsPlatform.Algorithms.LargeNeighborhoodSearch; // Bring the MetaheuristicsPlatform.Algorithms.LargeNeighborhoodSearch contracts into scope for this file.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Trajectory; // Bring the MetaheuristicsPlatform.Trajectory contracts into scope for this file.

namespace MetaheuristicsPlatform.Algorithms.AdaptiveLargeNeighborhoodSearch; // Keep the following types in the MetaheuristicsPlatform.Algorithms.AdaptiveLargeNeighborhoodSearch namespace.

/// <summary>Applies temperature-dependent acceptance to large-neighborhood proposals with geometric cooling.</summary>
public sealed class GeometricSimulatedAnnealingLargeNeighborhoodAcceptancePolicy : // Keep the state and operations for GeometricSimulatedAnnealingLargeNeighborhoodAcceptancePolicy together.
    ILargeNeighborhoodAcceptancePolicy // Provide the ILargeNeighborhoodAcceptancePolicy contract through this implementation.
{ // Keep the implementation and owned state for GeometricSimulatedAnnealingLargeNeighborhoodAcceptancePolicy within this type.
    /// <summary>Creates the policy with the supplied configuration.</summary>
    /// <param name="initialTemperature">Temperature used when the acceptance policy starts.</param>
    /// <param name="coolingRate">Factor used when the policy reduces temperature.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public GeometricSimulatedAnnealingLargeNeighborhoodAcceptancePolicy( // Creates the policy with the supplied configuration.
        double initialTemperature, // Temperature used when the acceptance policy starts.
        double coolingRate) // Factor used when the policy reduces temperature.
    { // Establish the initial state of GeometricSimulatedAnnealingLargeNeighborhoodAcceptancePolicy.
        if (!double.IsFinite(initialTemperature) || initialTemperature <= 0.0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(initialTemperature)); // Stop this path and report the exception instead of returning a partial result.
        if (!double.IsFinite(coolingRate) || coolingRate <= 0.0 || coolingRate > 1.0) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentOutOfRangeException(nameof(coolingRate)); // Stop this path and report the exception instead of returning a partial result.

        InitialTemperature = initialTemperature; // Set the initial temperature for later work on this path.
        CoolingRate = coolingRate; // Set the cooling rate for later work on this path.
    } // Complete GeometricSimulatedAnnealingLargeNeighborhoodAcceptancePolicy construction after its initialization steps.

    /// <summary>The temperature before applying geometric decay.</summary>
    public double InitialTemperature { get; } // The temperature before applying geometric decay.
    /// <summary>The multiplier applied for each cooling step.</summary>
    public double CoolingRate { get; } // The multiplier applied for each cooling step.

    /// <summary>Applies geometric cooling to the initial temperature.</summary>
    /// <param name="iteration">Search iteration at which this operation is invoked.</param>
    /// <returns>The temperature for the specified iteration.</returns>
    public double GetTemperature(int iteration) // Applies geometric cooling to the initial temperature.
    { // Resolve the requested value from the available inputs and state.
        if (iteration <= 0) // Handle the case where the current iteration index has no positive value.
            throw new ArgumentOutOfRangeException(nameof(iteration)); // Stop this path and report the exception instead of returning a partial result.

        return InitialTemperature * Math.Pow(CoolingRate, iteration - 1); // Return the computed value without retaining local intermediate state.
    } // End the lookup after resolving the requested value or its failure path.

    /// <summary>Decides whether to retain the proposed transition.</summary>
    /// <param name="context">Search state used by this operation.</param>
    /// <param name="random">Run-owned random source available to the operation.</param>
    /// <returns>True when the policy accepts the transition.</returns>
    public bool ShouldAccept( // Decides whether to retain the proposed transition.
        in LargeNeighborhoodAcceptanceContext context, // Search state used by this operation.
        IRandomSource random) // Run-owned random source available to the operation.
    { // Prepare the local state needed to produce the result of ShouldAccept.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        double degradation = // Keep the degradation local to the operation that uses it below.
            TrajectoryObjectiveComparison.ComputeDegradation( // Compute degradation from the inputs supplied in the following call.
                context.Sense, // Pass the configured optimization direction to ComputeDegradation.
                context.CurrentObjective, // Use context's current objective as an input to ComputeDegradation.
                context.CandidateObjective); // Use context's candidate objective as an input to ComputeDegradation.

        if (degradation <= 0.0) // Enter this case when the value reaches the lower side of the comparison boundary.
            return true; // Report the affirmative outcome for this path.

        double temperature = GetTemperature(context.Iteration); // Compute the current temperature once for the operations that follow.

        if (!double.IsFinite(temperature) || temperature <= 0.0) // Take this branch when any of the stated alternatives holds.
            return false; // Report the negative outcome for this path.

        return random.NextDouble() < Math.Exp(-degradation / temperature); // Use the comparison outcome as the method's result.
    } // End ShouldAccept after resolving its result or failure path.
} // End the scope of the members that make up GeometricSimulatedAnnealingLargeNeighborhoodAcceptancePolicy.
