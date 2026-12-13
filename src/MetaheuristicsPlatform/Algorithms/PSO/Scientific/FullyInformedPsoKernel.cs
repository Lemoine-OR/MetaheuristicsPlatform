namespace MetaheuristicsPlatform.Algorithms.PSO.Scientific; // Groups helpers for the scientific PSO variants.

/// <summary>Provides operations for computing fully informed particle influences.</summary>
public static class FullyInformedPsoKernel // Keeps the informer scaling independent of topology and state.
{ // Defines the scalar operation shared by velocity updates.
    /// <summary>Divides the acceleration coefficient among the informers.</summary>
    /// <param name="totalAccelerationCoefficient">The aggregate acceleration coefficient before redistribution.</param>
    /// <param name="informerCount">The number of contributing informers.</param>
    /// <returns>The acceleration coefficient per informer.</returns>
    public static double CoefficientPerInformer( // Divides one particle's attraction budget over its informers.
        double totalAccelerationCoefficient, // Supplies the unsplit coefficient.
        int informerCount) // Counts the informers sharing the coefficient.
    { // Validates the inputs before dividing.
        if (!double.IsFinite(totalAccelerationCoefficient) || totalAccelerationCoefficient < 0.0) // Rejects a coefficient that is negative, infinite, or NaN.
            throw new ArgumentOutOfRangeException(nameof(totalAccelerationCoefficient)); // Reports the invalid coefficient to the caller.
        if (informerCount <= 0) // Requires at least one informer to form a meaningful share.
            throw new ArgumentOutOfRangeException(nameof(informerCount)); // Reports the invalid count before it can become a zero divisor.

        return totalAccelerationCoefficient / informerCount; // Preserves the total budget when the equal shares are summed.
    } // Ends the scaling operation.
} // Ends the stateless scaling helper.
