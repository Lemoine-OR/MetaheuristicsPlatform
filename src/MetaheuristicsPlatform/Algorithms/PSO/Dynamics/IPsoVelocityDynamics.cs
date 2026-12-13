namespace MetaheuristicsPlatform.Algorithms.PSO.Dynamics;

/// <summary>Defines iteration-dependent PSO velocity dynamics.</summary>
public interface IPsoVelocityDynamics // Defines iteration-dependent PSO velocity dynamics.
{
    /// <summary>Identifier exposed by the component for lookup and reporting.</summary>
    string Id { get; } // Identifier exposed by the component for lookup and reporting.

    /// <summary>Obtains the velocity-update coefficients for a search iteration.</summary>
    /// <param name="iteration">Search iteration at which this operation is invoked.</param>
    /// <returns>The coefficients to use for this iteration.</returns>
    PsoVelocityCoefficients GetCoefficients( // Obtains the velocity-update coefficients for a search iteration.
        long iteration); // Search iteration at which this operation is invoked.
}