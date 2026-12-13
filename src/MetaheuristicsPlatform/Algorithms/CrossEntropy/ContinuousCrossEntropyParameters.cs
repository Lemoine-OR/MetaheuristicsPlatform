using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.CrossEntropy; // Keep the following types in the MetaheuristicsPlatform.Algorithms.CrossEntropy namespace.

/// <summary>
/// Parameters of the diagonal-normal continuous Cross-Entropy Method.
/// </summary>
public sealed class ContinuousCrossEntropyParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through ContinuousCrossEntropyParameters.
{ // Keep the implementation and owned state for ContinuousCrossEntropyParameters within this type.
    /// <summary>Number of sampled candidates per complete CE iteration.</summary>
    public int SampleCount { get; init; } = 100; // Number of sampled candidates per complete CE iteration.

    /// <summary>Fraction of the sampled population retained as elite.</summary>
    public double EliteFraction { get; init; } = 0.10; // Fraction of the sampled population retained as elite.

    /// <summary>Maximum number of complete CE iterations.</summary>
    public int MaximumIterations { get; init; } = 500; // Maximum number of complete CE iterations.

    /// <summary>
    /// Fixed smoothing coefficient for the elite mean update.
    /// Kroese et al. discuss values between 0.5 and 0.9.
    /// </summary>
    public double MeanSmoothing { get; init; } = 0.70; // Expose the mean smoothing through this member.

    /// <summary>
    /// Base coefficient beta of the dynamic standard-deviation smoothing law.
    /// </summary>
    public double StandardDeviationSmoothingBase { get; init; } = 0.90; // Expose the standard deviation smoothing base through this member.

    /// <summary>
    /// Exponent q of beta_t = beta - beta(1 - 1/t)^q.
    /// </summary>
    public double DynamicSmoothingExponent { get; init; } = 5.0; // Expose the dynamic smoothing exponent through this member.

    /// <summary>
    /// Initial coordinate standard deviation as a fraction of box width.
    /// </summary>
    public double InitialStandardDeviationScale { get; init; } = 0.50; // Expose the initial standard deviation scale through this member.

    /// <summary>
    /// Numerical floor and local distribution-collapse threshold.
    /// </summary>
    public double MinimumStandardDeviation { get; init; } = 1e-8; // Expose the minimum standard deviation through this member.

    /// <summary>
    /// Optional first mean. Null selects the center of the bounded box.
    /// </summary>
    public double[]? InitialMean { get; init; } // Expose the initial mean through this member.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (SampleCount < 2) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(SampleCount)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (!double.IsFinite(EliteFraction) || // Reject the invalid input or state before the remaining operation can use it.
            EliteFraction <= 0.0 || // Allow this condition as an alternative to the preceding predicate.
            EliteFraction >= 1.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(EliteFraction)); // Stop this path and report the exception instead of returning a partial result.
        } // Keep the validation failure inside the guard condition.

        if (MaximumIterations <= 0) // Reject configurations that permit no search iteration.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(MaximumIterations)); // Identify the invalid iteration limit in the validation error.
        } // Continue into the operation only when the guard permits it.

        if (!double.IsFinite(MeanSmoothing) || // Reject the invalid input or state before the remaining operation can use it.
            MeanSmoothing <= 0.0 || // Allow this condition as an alternative to the preceding predicate.
            MeanSmoothing > 1.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(MeanSmoothing)); // Stop this path and report the exception instead of returning a partial result.
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite(StandardDeviationSmoothingBase) || // Reject the invalid input or state before the remaining operation can use it.
            StandardDeviationSmoothingBase <= 0.0 || // Allow this condition as an alternative to the preceding predicate.
            StandardDeviationSmoothingBase >= 1.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(StandardDeviationSmoothingBase)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite(DynamicSmoothingExponent) || // Reject the invalid input or state before the remaining operation can use it.
            DynamicSmoothingExponent <= 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(DynamicSmoothingExponent)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite(InitialStandardDeviationScale) || // Reject the invalid input or state before the remaining operation can use it.
            InitialStandardDeviationScale <= 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(InitialStandardDeviationScale)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite(MinimumStandardDeviation) || // Reject the invalid input or state before the remaining operation can use it.
            MinimumStandardDeviation <= 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MinimumStandardDeviation)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        if (InitialMean is not null) // Use the completed condition to select whether this branch may proceed.
        { // Use the optional input only after verifying that it was supplied.
            for (int i = 0; i < InitialMean.Length; i++) // Visit each element of InitialMean in index order.
            { // Process the current item selected by the i index.
                if (!double.IsFinite(InitialMean[i])) // Reject the invalid input or state before the remaining operation can use it.
                { // Reject values that fail the numeric validity check before further arithmetic.
                    throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                        nameof(InitialMean), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                        $"InitialMean[{i}] must be finite."); // Report the diagnostic that identifies why this path cannot proceed.
                } // Keep the validation failure inside the guard condition.
            } // Finish the current indexed update before advancing i.
        } // Rejoin the common path after processing the available optional input.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up ContinuousCrossEntropyParameters.
