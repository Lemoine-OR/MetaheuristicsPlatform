namespace MetaheuristicsPlatform.Algorithms.PSO.Dynamics;

/// <summary>
/// Clerc-Kennedy constriction dynamics.
/// </summary>
public sealed class ClercKennedyConstrictionDynamics :
    IPsoVelocityDynamics
{ // Keep the implementation and owned state for ClercKennedyConstrictionDynamics within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="phi">Sum of the acceleration coefficients used in the constriction calculation.</param>
    /// <param name="kappa">Scaling coefficient in the constriction calculation.</param>
    public ClercKennedyConstrictionDynamics( // Initializes the component with the supplied settings.
        double phi = 4.10, // Sum of the acceleration coefficients used in the constriction calculation.
        double kappa = 1.0) // Scaling coefficient in the constriction calculation.
    { // Establish the initial state of ClercKennedyConstrictionDynamics.
        Phi = phi;
        Kappa = kappa;
        Chi = // Replace the chi with the value returned by Compute.
            PsoConstrictionFactor.Compute(
                phi,
                kappa);
    } // Complete ClercKennedyConstrictionDynamics construction after its initialization steps.

    /// <summary>The sum of the cognitive and social acceleration coefficients.</summary>
    public double Phi { get; } // The sum of the cognitive and social acceleration coefficients.
    /// <summary>The scaling factor used in the constriction equation.</summary>
    public double Kappa { get; } // The scaling factor used in the constriction equation.
    /// <summary>The resulting multiplier for the constricted velocity update.</summary>
    public double Chi { get; } // The resulting multiplier for the constricted velocity update.

    /// <summary>Gets the component identifier reported as <c>clerc-kennedy-constriction</c>.</summary>
    public string Id => "clerc-kennedy-constriction";

    /// <summary>Obtains the velocity-update coefficients for a search iteration.</summary>
    /// <param name="iteration">Search iteration at which this operation is invoked.</param>
    /// <returns>The coefficients to use for this iteration.</returns>
    public PsoVelocityCoefficients GetCoefficients( // Obtains the velocity-update coefficients for a search iteration.
        long iteration) => // Search iteration at which this operation is invoked.
        new( // Assemble the target-typed result using the ordered inputs below.
            Chi,
            Chi);
} // End the scope of the members that make up ClercKennedyConstrictionDynamics.