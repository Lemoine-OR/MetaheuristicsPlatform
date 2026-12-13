using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.Constructive;

/// <summary>Parameters for Reactive GRASP following Prais and Ribeiro.</summary>
public sealed class ReactiveGraspParameters : IMetaheuristicParameters
{ // Keep the implementation and owned state for ReactiveGraspParameters within this type.
    private double[] _alphaValues =
    [
        0.0, 0.1, 0.2, 0.3, 0.4,
        0.5, 0.6, 0.7, 0.8, 0.9, 1.0
    ];

    /// <summary>Maximum number of complete construction + local-search iterations.</summary>
    public int MaximumIterations { get; set; } = 200; // Maximum number of complete construction + local-search iterations.

    /// <summary>
    /// Discrete alpha set sampled by the reactive controller.
    /// The default platform grid is 0.0, 0.1, ..., 1.0.
    /// </summary>
    public double[] AlphaValues
    {
        get => _alphaValues;
        set => _alphaValues =
            value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Number of completed Reactive GRASP observations between probability-update attempts.
    /// An update is performed only after every configured alpha has been observed.
    /// </summary>
    public int ProbabilityUpdatePeriod { get; set; } = 10;

    /// <summary>Safety bound for construction components accepted in one GRASP construction.</summary>
    public int MaximumConstructionSteps { get; set; } = int.MaxValue; // Safety bound for construction components accepted in one GRASP construction.

    /// <inheritdoc />
    public void Validate()
    { // Check the preconditions handled by Validate.
        if (MaximumIterations <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(MaximumIterations));
        }

        if (_alphaValues.Length == 0)
        {
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Reactive GRASP requires at least one alpha value.",
                nameof(AlphaValues));
        }

        for (int i = 0; i < _alphaValues.Length; i++) // Visit each element of _alphaValues in index order.
        { // Process the current item selected by the i index.
            double alpha = _alphaValues[i];

            if (!double.IsFinite(alpha) || alpha < 0.0 || alpha > 1.0)
            {
                throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                    nameof(AlphaValues),
                    "Every Reactive GRASP alpha value must be finite and lie in [0,1].");
            }

            for (int j = 0; j < i; j++)
            { // Process the current item selected by the j index.
                if (_alphaValues[j].Equals(alpha))
                {
                    throw new ArgumentException( // Fail before using arguments that violate the input contract.
                        "Reactive GRASP alpha values must be unique.",
                        nameof(AlphaValues));
                }
            } // Finish the current indexed update before advancing j.
        } // Finish the current indexed update before advancing i.

        if (ProbabilityUpdatePeriod <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(ProbabilityUpdatePeriod));
        }

        if (MaximumConstructionSteps <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(MaximumConstructionSteps));
        }
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up ReactiveGraspParameters.
