using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.CMAES;

/// <summary>Parameters shared by IPOP-CMA-ES and BIPOP-CMA-ES.</summary>
public sealed class RestartCmaEsParameters : IMetaheuristicParameters
{ // Keep the implementation and owned state for RestartCmaEsParameters within this type.
    /// <summary>
    /// Population size of the initial run. Zero selects
    /// 4 + floor(3 ln(n)).
    /// </summary>
    public int InitialPopulationSize { get; init; }

    /// <summary>
    /// Number of restarts after the initial run.
    /// Total run count is MaximumRestarts + 1.
    /// </summary>
    public int MaximumRestarts { get; init; } = 5;

    /// <summary>
    /// Local generation limit of one CMA-ES run before a restart is requested.
    /// The global stopping criterion remains authoritative and may stop earlier.
    /// </summary>
    public int MaximumGenerationsPerRestart { get; init; } = 200;

    /// <summary>
    /// IPOP population multiplier. The canonical setting is 2.
    /// </summary>
    public double PopulationMultiplier { get; init; } = 2.0;

    /// <summary>
    /// Optional mean of the first run. Null selects the center of the box.
    /// Restart means are sampled uniformly in the bounded search space.
    /// </summary>
    public double[]? InitialMean { get; init; }

    /// <summary>
    /// Optional default initial step size. Null selects 0.3 times
    /// the root-mean-square box width.
    /// </summary>
    public double? InitialStepSize { get; init; }

    /// <summary>
    /// Numerical covariance eigenvalue floor.
    /// </summary>
    public double MinimumCovarianceEigenvalue { get; init; } = 1e-30;

    /// <summary>
    /// A completed generation requests a restart when the estimated covariance
    /// condition number reaches this threshold.
    /// </summary>
    public double RestartConditionNumberThreshold { get; init; } = 1e14;

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (InitialPopulationSize < 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(InitialPopulationSize));
        } // Continue into the operation only when the guard permits it.

        if (InitialPopulationSize == 1)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(InitialPopulationSize),
                "Restart CMA-ES requires population size zero or at least two.");
        } // Continue into the operation only when the guard permits it.

        if (MaximumRestarts < 0 || MaximumRestarts > 20)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(MaximumRestarts));
        } // Continue into the operation only when the guard permits it.

        if (MaximumGenerationsPerRestart <= 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MaximumGenerationsPerRestart));
        } // Continue into the operation only when the guard permits it.

        if (!double.IsFinite(PopulationMultiplier) ||
            PopulationMultiplier <= 1.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(PopulationMultiplier));
        } // Keep the validation failure inside the guard condition.

        if (InitialStepSize.HasValue &&
            (!double.IsFinite(InitialStepSize.Value) ||
             InitialStepSize.Value <= 0.0))
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(InitialStepSize));
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite(MinimumCovarianceEigenvalue) ||
            MinimumCovarianceEigenvalue <= 0.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(MinimumCovarianceEigenvalue));
        } // Keep the validation failure inside the guard condition.

        if (!double.IsFinite(RestartConditionNumberThreshold) ||
            RestartConditionNumberThreshold <= 1.0)
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(RestartConditionNumberThreshold));
        } // Keep the validation failure inside the guard condition.

        if (InitialMean is not null)
        { // Use the optional input only after verifying that it was supplied.
            for (int i = 0; i < InitialMean.Length; i++) // Visit each element of InitialMean in index order.
            { // Process the current item selected by the i index.
                if (!double.IsFinite(InitialMean[i]))
                { // Reject values that fail the numeric validity check before further arithmetic.
                    throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                        nameof(InitialMean),
                        $"InitialMean[{i}] must be finite.");
                } // Keep the validation failure inside the guard condition.
            } // Finish the current indexed update before advancing i.
        } // Rejoin the common path after processing the available optional input.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up RestartCmaEsParameters.
