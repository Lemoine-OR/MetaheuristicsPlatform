using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.CMAES; // Keep the following types in the MetaheuristicsPlatform.Algorithms.CMAES namespace.

/// <summary>Parameters shared by IPOP-CMA-ES and BIPOP-CMA-ES.</summary>
public sealed class RestartCmaEsParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through RestartCmaEsParameters.
{ // Keep the implementation and owned state for RestartCmaEsParameters within this type.
    /// <summary>
    /// Population size of the initial run. Zero selects
    /// 4 + floor(3 ln(n)).
    /// </summary>
    public int InitialPopulationSize { get; init; } // Expose the initial population size through this member.

    /// <summary>
    /// Number of restarts after the initial run.
    /// Total run count is MaximumRestarts + 1.
    /// </summary>
    public int MaximumRestarts { get; init; } = 5; // Expose the maximum restarts through this member.

    /// <summary>
    /// Local generation limit of one CMA-ES run before a restart is requested.
    /// The global stopping criterion remains authoritative and may stop earlier.
    /// </summary>
    public int MaximumGenerationsPerRestart { get; init; } = 200; // Expose the maximum generations per restart through this member.

    /// <summary>
    /// IPOP population multiplier. The canonical setting is 2.
    /// </summary>
    public double PopulationMultiplier { get; init; } = 2.0; // Expose the population multiplier through this member.

    /// <summary>
    /// Optional mean of the first run. Null selects the center of the box.
    /// Restart means are sampled uniformly in the bounded search space.
    /// </summary>
    public double[]? InitialMean { get; init; } // Expose the initial mean through this member.

    /// <summary>
    /// Optional default initial step size. Null selects 0.3 times
    /// the root-mean-square box width.
    /// </summary>
    public double? InitialStepSize { get; init; } // Expose the initial step size through this member.

    /// <summary>
    /// Numerical covariance eigenvalue floor.
    /// </summary>
    public double MinimumCovarianceEigenvalue { get; init; } = 1e-30; // Expose the minimum covariance eigenvalue through this member.

    /// <summary>
    /// A completed generation requests a restart when the estimated covariance
    /// condition number reaches this threshold.
    /// </summary>
    public double RestartConditionNumberThreshold { get; init; } = 1e14; // Expose the restart condition number threshold through this member.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (InitialPopulationSize < 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(InitialPopulationSize)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (InitialPopulationSize == 1) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(InitialPopulationSize), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                "Restart CMA-ES requires population size zero or at least two."); // Supply this fixed value at argument 2 of ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        if (MaximumRestarts < 0 || MaximumRestarts > 20) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(MaximumRestarts)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (MaximumGenerationsPerRestart <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MaximumGenerationsPerRestart)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        if (!double.IsFinite(PopulationMultiplier) || // Reject the invalid input or state before the remaining operation can use it.
            PopulationMultiplier <= 1.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(PopulationMultiplier)); // Stop this path and report the exception instead of returning a partial result.
        } // Keep the validation failure inside the guard condition.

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

        if (!double.IsFinite(RestartConditionNumberThreshold) || // Reject the invalid input or state before the remaining operation can use it.
            RestartConditionNumberThreshold <= 1.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(RestartConditionNumberThreshold)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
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
} // End the scope of the members that make up RestartCmaEsParameters.
