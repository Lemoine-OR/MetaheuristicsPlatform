namespace MetaheuristicsPlatform.Algorithms.SA;

/// <summary>
/// Statistical temperature decrement introduced by Huang, Romeo and
/// Sangiovanni-Vincentelli.
/// </summary>
/// <remarks>
/// T_(k+1) = T_k exp(-lambda T_k / sigma_k), 0 &lt; lambda &lt;= 1.
/// The original 1986 schedule also controls Markov-chain length and freezing;
/// this class implements the published temperature-decrement component.
/// </remarks>
public sealed class HuangStatisticalCoolingSchedule :
    ISimulatedAnnealingStatisticalCoolingSchedule
{ // Keep the implementation and owned state for HuangStatisticalCoolingSchedule within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="lambda">Configured scale parameter of the Huang cooling law.</param>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public HuangStatisticalCoolingSchedule( // Initializes the component with the supplied settings.
        double lambda = 0.6) // Configured scale parameter of the Huang cooling law.
    { // Establish the initial state of HuangStatisticalCoolingSchedule.
        if (!double.IsFinite(lambda) ||
            lambda <= 0.0 ||
            lambda > 1.0)
        {
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(lambda));
        }

        Lambda = lambda;
    } // Complete HuangStatisticalCoolingSchedule construction after its initialization steps.

    /// <summary>The cooling parameter scaling the effect of observed objective variation.</summary>
    public double Lambda { get; } // The cooling parameter scaling the effect of observed objective variation.

    /// <summary>Gets the stable identifier of the cooling schedule.</summary>
    public string Id =>
        SimulatedAnnealingCoolingScheduleIds.HuangEtAl1986;

    /// <summary>Computes the next temperature proposed by this cooling law.</summary>
    /// <param name="context">Temperature and transition statistics available when the cooling level ends.</param>
    /// <returns>The temperature proposed for the next annealing level.</returns>
    public double GetNextTemperature( // Computes the next temperature proposed by this cooling law.
        in SimulatedAnnealingCoolingContext context) // Temperature and transition statistics available when the cooling level ends.
    {
        double sigma =
            RequireStandardDeviation(
                in context);

        if (sigma == 0.0)
        {
            return 0.0;
        }

        return
            context.CurrentTemperature *
            Math.Exp(
                -Lambda *
                context.CurrentTemperature /
                sigma);
    }

    private static double RequireStandardDeviation(
        in SimulatedAnnealingCoolingContext context)
    {
        if (context.LevelObjectiveSamples < 2)
        {
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Huang cooling requires at least two objective samples in the completed temperature level.");
        }

        double variance =
            context.LevelObjectiveVariance;

        if (!double.IsFinite(variance) ||
            variance < 0.0)
        {
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "Huang cooling requires a finite non-negative level objective variance.");
        }

        return
            Math.Sqrt(
                Math.Max(
                    0.0,
                    variance));
    }
} // End the scope of the members that make up HuangStatisticalCoolingSchedule.
