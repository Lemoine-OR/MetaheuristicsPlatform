namespace MetaheuristicsPlatform.Algorithms.PSO.Dynamics; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Dynamics namespace.

/// <summary>
/// Constant inertia-weight dynamics.
/// </summary>
public sealed class ConstantInertiaDynamics : // Keep the state and operations for ConstantInertiaDynamics together.
    IPsoVelocityDynamics // Provide the IPsoVelocityDynamics contract through this implementation.
{ // Keep the implementation and owned state for ConstantInertiaDynamics within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="inertiaWeight">Multiplier applied to the previous velocity.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public ConstantInertiaDynamics(double inertiaWeight) // Initializes the component with the supplied settings.
    { // Establish the initial state of ConstantInertiaDynamics.
        if (!double.IsFinite(inertiaWeight) || // Reject the invalid input or state before the remaining operation can use it.
            inertiaWeight < 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(inertiaWeight)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        InertiaWeight = inertiaWeight; // Set the inertia weight for later work on this path.
    } // Complete ConstantInertiaDynamics construction after its initialization steps.

    /// <summary>The fixed multiplier on the previous velocity.</summary>
    public double InertiaWeight { get; } // The fixed multiplier on the previous velocity.

    /// <summary>Gets the component identifier reported as <c>constant-inertia</c>.</summary>
    public string Id => "constant-inertia"; // Expose the id through this member.

    /// <summary>Obtains the velocity-update coefficients for a search iteration.</summary>
    /// <param name="iteration">Search iteration at which this operation is invoked.</param>
    /// <returns>The coefficients to use for this iteration.</returns>
    public PsoVelocityCoefficients GetCoefficients( // Obtains the velocity-update coefficients for a search iteration.
        long iteration) => // Search iteration at which this operation is invoked.
        new( // Assemble the target-typed result using the ordered inputs below.
            InertiaWeight, // Supply InertiaWeight as input 1 to the enclosing constructor.
            1.0); // Use this fixed value in constructor argument 2.
} // End the scope of the members that make up ConstantInertiaDynamics.