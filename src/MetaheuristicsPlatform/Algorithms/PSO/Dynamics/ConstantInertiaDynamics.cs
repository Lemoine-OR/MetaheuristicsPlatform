namespace MetaheuristicsPlatform.Algorithms.PSO.Dynamics;

/// <summary>
/// Constant inertia-weight dynamics.
/// </summary>
public sealed class ConstantInertiaDynamics :
    IPsoVelocityDynamics
{
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="inertiaWeight">Multiplier applied to the previous velocity.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public ConstantInertiaDynamics(double inertiaWeight)
    {
        if (!double.IsFinite(inertiaWeight) ||
            inertiaWeight < 0.0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(inertiaWeight));
        }

        InertiaWeight = inertiaWeight;
    }

    public double InertiaWeight { get; }

    /// <summary>Gets the component identifier reported as <c>constant-inertia</c>.</summary>
    public string Id => "constant-inertia";

    public PsoVelocityCoefficients GetCoefficients(
        long iteration) =>
        new(
            InertiaWeight,
            1.0);
}