namespace MetaheuristicsPlatform.Algorithms.PSO.BareBones;

/// <summary>Stores the center and spread used to sample a bare-bones particle coordinate.</summary>
/// <param name="Mean">Center of the sampled distribution.</param>
/// <param name="StandardDeviation">Spread of the sampled distribution.</param>
public readonly record struct BareBonesPsoDistribution(
    double Mean,
    double StandardDeviation)
{
    public static BareBonesPsoDistribution From(
        double personalBest,
        double neighborhoodBest) =>
        new(
            0.5 * (personalBest + neighborhoodBest),
            Math.Abs(personalBest - neighborhoodBest));
}
