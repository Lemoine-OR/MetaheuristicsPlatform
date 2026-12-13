using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.CMAES; // Keep the following types in the MetaheuristicsPlatform.Algorithms.CMAES namespace.

/// <summary>Parameters of the canonical full-covariance CMA-ES implementation.</summary>
public sealed class CmaEsParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through CmaEsParameters.
{ // Keep the implementation and owned state for CmaEsParameters within this type.
    /// <summary>
    /// Offspring population size lambda. Zero selects the canonical
    /// dimension-dependent default 4 + floor(3 ln(n)).
    /// </summary>
    public int PopulationSize { get; init; } // Expose the population size through this member.

    /// <summary>
    /// Number of selected parents mu. Zero selects floor(lambda / 2).
    /// </summary>
    public int ParentCount { get; init; } // Expose the parent count through this member.

    /// <summary>Maximum number of complete generations.</summary>
    public int MaximumGenerations { get; init; } = 1000; // Maximum number of complete generations.

    /// <summary>
    /// Optional initial mean. Null selects the center of the bounded box.
    /// </summary>
    public double[]? InitialMean { get; init; } // Expose the initial mean through this member.

    /// <summary>
    /// Optional initial global step size sigma. Null selects 0.3 times
    /// the root-mean-square box width.
    /// </summary>
    public double? InitialStepSize { get; init; } // Expose the initial step size through this member.

    /// <summary>
    /// Smallest eigenvalue retained by the numerical covariance
    /// eigendecomposition.
    /// </summary>
    public double MinimumCovarianceEigenvalue { get; init; } = 1e-30; // Expose the minimum covariance eigenvalue through this member.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (PopulationSize < 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(PopulationSize)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (ParentCount < 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(ParentCount)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (PopulationSize > 0 && // Reject the invalid input or state before the remaining operation can use it.
            ParentCount > PopulationSize) // Require this additional predicate before entering the guarded branch.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(ParentCount)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (MaximumGenerations <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(MaximumGenerations)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (InitialStepSize.HasValue && // Reject the invalid input or state before the remaining operation can use it.
            (!double.IsFinite(InitialStepSize.Value) || // Require this additional condition before taking the guarded path.
             InitialStepSize.Value <= 0.0)) // Require this additional predicate before entering the guarded branch.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(InitialStepSize)); // Stop this path and report the exception instead of returning a partial result.
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite(MinimumCovarianceEigenvalue) || // Reject the invalid input or state before the remaining operation can use it.
            MinimumCovarianceEigenvalue <= 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MinimumCovarianceEigenvalue)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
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
} // End the scope of the members that make up CmaEsParameters.
