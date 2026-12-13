namespace MetaheuristicsPlatform.Algorithms.PSO.Dynamics;

/// <summary>
/// Linearly interpolated inertia schedule over a configured iteration horizon.
/// </summary>
public sealed class LinearInertiaDynamics :
    IPsoVelocityDynamics
{
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="initialWeight">Inertia weight used at the beginning of the transition.</param>
    /// <param name="finalWeight">Inertia weight used at the end of the transition.</param>
    /// <param name="transitionIterations">Number of iterations over which the inertia weight transitions.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public LinearInertiaDynamics(
        double initialWeight,
        double finalWeight,
        long transitionIterations)
    { // Establish the initial state of LinearInertiaDynamics.
        if (!double.IsFinite(initialWeight) ||
            initialWeight < 0.0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(initialWeight));
        }

        if (!double.IsFinite(finalWeight) ||
            finalWeight < 0.0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(finalWeight));
        }

        if (transitionIterations <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(transitionIterations));
        }

        InitialWeight = initialWeight;
        FinalWeight = finalWeight;
        TransitionIterations =
            transitionIterations;
    } // Complete LinearInertiaDynamics construction after its initialization steps.

    /// <summary>The inertia weight at the beginning of the linear schedule.</summary>
    public double InitialWeight { get; }
    /// <summary>The inertia weight at the end of the linear schedule.</summary>
    public double FinalWeight { get; }
    /// <summary>Number of iterations available for the parameter transition.</summary>
    public long TransitionIterations { get; }

    /// <summary>Gets the component identifier reported as <c>linear-inertia</c>.</summary>
    public string Id => "linear-inertia";

    /// <summary>Obtains the velocity-update coefficients for a search iteration.</summary>
    /// <param name="iteration">Search iteration at which this operation is invoked.</param>
    /// <returns>The coefficients to use for this iteration.</returns>
    public PsoVelocityCoefficients GetCoefficients(
        long iteration)
    {
        double progress =
            Math.Clamp(
                iteration /
                    (double)TransitionIterations,
                0.0,
                1.0);

        double weight =
            InitialWeight +
            ((FinalWeight - InitialWeight) *
                progress);

        return new(
            weight,
            1.0);
    }
}