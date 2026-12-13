using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.Constructive; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Constructive namespace.

/// <summary>Parameters for Reactive GRASP following Prais and Ribeiro.</summary>
public sealed class ReactiveGraspParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through ReactiveGraspParameters.
{ // Keep the implementation and owned state for ReactiveGraspParameters within this type.
    private double[] _alphaValues = // Keep the alpha values as state owned by this type.
    [ // Provide the following sequence in the order expected by its consumer.
        0.0, 0.1, 0.2, 0.3, 0.4, // Include this entry in the order expected by the collection's consumer.
        0.5, 0.6, 0.7, 0.8, 0.9, 1.0 // Include this entry in the order expected by the collection's consumer.
    ]; // Complete the sequence of values supplied as this input.

    /// <summary>Maximum number of complete construction + local-search iterations.</summary>
    public int MaximumIterations { get; set; } = 200; // Maximum number of complete construction + local-search iterations.

    /// <summary>
    /// Discrete alpha set sampled by the reactive controller.
    /// The default platform grid is 0.0, 0.1, ..., 1.0.
    /// </summary>
    public double[] AlphaValues // Expose the alpha values through this member.
    { // Keep the property's read and write policies with its declaration.
        get => _alphaValues; // Read the value exposed by this property.
        set => _alphaValues = // Store the value for the alpha values update.
            value ?? throw new ArgumentNullException(nameof(value)); // Compute the next alpha values from the following expression.
    } // Close the access contract before the next type member.

    /// <summary>
    /// Number of completed Reactive GRASP observations between probability-update attempts.
    /// An update is performed only after every configured alpha has been observed.
    /// </summary>
    public int ProbabilityUpdatePeriod { get; set; } = 10; // Expose the probability update period through this member.

    /// <summary>Safety bound for construction components accepted in one GRASP construction.</summary>
    public int MaximumConstructionSteps { get; set; } = int.MaxValue; // Safety bound for construction components accepted in one GRASP construction.

    /// <inheritdoc />
    public void Validate() // Check the supplied state or options before letting downstream operations use them.
    { // Check the preconditions handled by Validate.
        if (MaximumIterations <= 0) // Reject configurations that permit no search iteration.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(MaximumIterations)); // Identify the invalid iteration limit in the validation error.
        } // Continue into the operation only when the guard permits it.

        if (_alphaValues.Length == 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Reactive GRASP requires at least one alpha value.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(AlphaValues)); // Use the value computed by nameof as an input to ArgumentException.
        } // Continue into the operation only when the guard permits it.

        for (int i = 0; i < _alphaValues.Length; i++) // Visit each element of _alphaValues in index order.
        { // Process the current item selected by the i index.
            double alpha = _alphaValues[i]; // Keep the alpha local to the operation that uses it below.

            if (!double.IsFinite(alpha) || alpha < 0.0 || alpha > 1.0) // Reject the invalid input or state before the remaining operation can use it.
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                    nameof(AlphaValues), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                    "Every Reactive GRASP alpha value must be finite and lie in [0,1]."); // Supply this fixed value at argument 2 of ArgumentOutOfRangeException.
            } // Keep the validation failure inside the guard condition.

            for (int j = 0; j < i; j++) // Process the indexed range using j to select the current entry.
            { // Process the current item selected by the j index.
                if (_alphaValues[j].Equals(alpha)) // Reject the invalid input or state before the remaining operation can use it.
                { // Stop at the input or state boundary when the preceding guard fails.
                    throw new ArgumentException( // Fail before using arguments that violate the input contract.
                        "Reactive GRASP alpha values must be unique.", // Supply this fixed value at argument 1 of ArgumentException.
                        nameof(AlphaValues)); // Use the value computed by nameof as an input to ArgumentException.
                } // Continue into the operation only when the guard permits it.
            } // Finish the current indexed update before advancing j.
        } // Finish the current indexed update before advancing i.

        if (ProbabilityUpdatePeriod <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(ProbabilityUpdatePeriod)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (MaximumConstructionSteps <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(MaximumConstructionSteps)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up ReactiveGraspParameters.
