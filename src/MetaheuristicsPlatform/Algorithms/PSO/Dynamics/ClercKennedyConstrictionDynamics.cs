namespace MetaheuristicsPlatform.Algorithms.PSO.Dynamics;

/// <summary>
/// Clerc-Kennedy constriction dynamics.
/// </summary>
public sealed class ClercKennedyConstrictionDynamics :
    IPsoVelocityDynamics
{
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="phi">Sum of the acceleration coefficients used in the constriction calculation.</param>
    /// <param name="kappa">Scaling coefficient in the constriction calculation.</param>
    public ClercKennedyConstrictionDynamics(
        double phi = 4.10,
        double kappa = 1.0)
    { // Establish the initial state of ClercKennedyConstrictionDynamics.
        Phi = phi;
        Kappa = kappa;
        Chi =
            PsoConstrictionFactor.Compute(
                phi,
                kappa);
    } // Complete ClercKennedyConstrictionDynamics construction after its initialization steps.

    /// <summary>The sum of the cognitive and social acceleration coefficients.</summary>
    public double Phi { get; }
    /// <summary>The scaling factor used in the constriction equation.</summary>
    public double Kappa { get; }
    /// <summary>The resulting multiplier for the constricted velocity update.</summary>
    public double Chi { get; }

    /// <summary>Gets the component identifier reported as <c>clerc-kennedy-constriction</c>.</summary>
    public string Id => "clerc-kennedy-constriction";

    /// <summary>Obtains the velocity-update coefficients for a search iteration.</summary>
    /// <param name="iteration">Search iteration at which this operation is invoked.</param>
    /// <returns>The coefficients to use for this iteration.</returns>
    public PsoVelocityCoefficients GetCoefficients(
        long iteration) =>
        new(
            Chi,
            Chi);
}