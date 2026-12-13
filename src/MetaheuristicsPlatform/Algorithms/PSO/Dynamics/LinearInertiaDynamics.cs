namespace MetaheuristicsPlatform.Algorithms.PSO.Dynamics; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Dynamics namespace.

/// <summary>
/// Linearly interpolated inertia schedule over a configured iteration horizon.
/// </summary>
public sealed class LinearInertiaDynamics : // Keep the state and operations for LinearInertiaDynamics together.
    IPsoVelocityDynamics // Provide the IPsoVelocityDynamics contract through this implementation.
{ // Keep the implementation and owned state for LinearInertiaDynamics within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="initialWeight">Inertia weight used at the beginning of the transition.</param>
    /// <param name="finalWeight">Inertia weight used at the end of the transition.</param>
    /// <param name="transitionIterations">Number of iterations over which the inertia weight transitions.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public LinearInertiaDynamics( // Initializes the component with the supplied settings.
        double initialWeight, // Inertia weight used at the beginning of the transition.
        double finalWeight, // Inertia weight used at the end of the transition.
        long transitionIterations) // Number of iterations over which the inertia weight transitions.
    { // Establish the initial state of LinearInertiaDynamics.
        if (!double.IsFinite(initialWeight) || // Reject the invalid input or state before the remaining operation can use it.
            initialWeight < 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(initialWeight)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite(finalWeight) || // Reject the invalid input or state before the remaining operation can use it.
            finalWeight < 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(finalWeight)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        if (transitionIterations <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(transitionIterations)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        InitialWeight = initialWeight; // Set the initial weight for later work on this path.
        FinalWeight = finalWeight; // Set the final weight for later work on this path.
        TransitionIterations = // Set the transition iterations for later work on this path.
            transitionIterations; // Use this value for the transition iterations update.
    } // Complete LinearInertiaDynamics construction after its initialization steps.

    /// <summary>The inertia weight at the beginning of the linear schedule.</summary>
    public double InitialWeight { get; } // The inertia weight at the beginning of the linear schedule.
    /// <summary>The inertia weight at the end of the linear schedule.</summary>
    public double FinalWeight { get; } // The inertia weight at the end of the linear schedule.
    /// <summary>Number of iterations available for the parameter transition.</summary>
    public long TransitionIterations { get; } // Number of iterations available for the parameter transition.

    /// <summary>Gets the component identifier reported as <c>linear-inertia</c>.</summary>
    public string Id => "linear-inertia"; // Expose the id through this member.

    /// <summary>Obtains the velocity-update coefficients for a search iteration.</summary>
    /// <param name="iteration">Search iteration at which this operation is invoked.</param>
    /// <returns>The coefficients to use for this iteration.</returns>
    public PsoVelocityCoefficients GetCoefficients( // Obtains the velocity-update coefficients for a search iteration.
        long iteration) // Search iteration at which this operation is invoked.
    { // Resolve the requested value from the available inputs and state.
        double progress = // Keep the progress local to the operation that uses it below.
            Math.Clamp( // Project the value into the lower and upper limits supplied below.
                iteration / // Project this proposed value into the permitted interval.
                    (double)TransitionIterations, // Use this denominator to scale the numerator.
                0.0, // Supply the smallest value admitted by the projection.
                1.0); // Supply the largest value admitted by the projection.

        double weight = // Keep the weight local to the operation that uses it below.
            InitialWeight + // Include the initial weight in the accumulated sum.
            ((FinalWeight - InitialWeight) * // Include this value in the accumulated sum.
                progress); // Use the progress as a factor in the product.

        return new( // Package the values below in the result type declared by this method.
            weight, // Initialize the constructed value using the configured weight data.
            1.0); // Use this fixed value in constructor argument 2.
    } // End the lookup after resolving the requested value or its failure path.
} // End the scope of the members that make up LinearInertiaDynamics.