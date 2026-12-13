using MetaheuristicsPlatform.Algorithms.LargeNeighborhoodSearch;
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.
using MetaheuristicsPlatform.Trajectory;

namespace MetaheuristicsPlatform.Algorithms.AdaptiveLargeNeighborhoodSearch;

/// <summary>Applies temperature-dependent acceptance to large-neighborhood proposals with geometric cooling.</summary>
public sealed class GeometricSimulatedAnnealingLargeNeighborhoodAcceptancePolicy :
    ILargeNeighborhoodAcceptancePolicy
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

        InitialTemperature = initialTemperature;
        CoolingRate = coolingRate;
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

        return InitialTemperature * Math.Pow(CoolingRate, iteration - 1);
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

        double degradation =
            TrajectoryObjectiveComparison.ComputeDegradation( // Compute degradation from the inputs supplied in the following call.
                context.Sense, // Pass the configured optimization direction to ComputeDegradation.
                context.CurrentObjective, // Use context's current objective as an input to ComputeDegradation.
                context.CandidateObjective); // Use context's candidate objective as an input to ComputeDegradation.

        if (degradation <= 0.0) // Enter this case when the value reaches the lower side of the comparison boundary.
            return true;

        double temperature = GetTemperature(context.Iteration); // Compute the current temperature once for the operations that follow.

        if (!double.IsFinite(temperature) || temperature <= 0.0)
            return false;

        return random.NextDouble() < Math.Exp(-degradation / temperature);
    } // End ShouldAccept after resolving its result or failure path.
} // End the scope of the members that make up GeometricSimulatedAnnealingLargeNeighborhoodAcceptancePolicy.
