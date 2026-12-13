namespace MetaheuristicsPlatform.Algorithms.PSO.BareBones; // Groups the bare-bones position-sampling primitives.

/// <summary>Stores the center and spread used to sample a bare-bones particle coordinate.</summary>
/// <param name="Mean">Center of the sampled distribution.</param>
/// <param name="StandardDeviation">Spread of the sampled distribution.</param>
public readonly record struct BareBonesPsoDistribution( // Stores the two parameters of one coordinate's Gaussian distribution.
    double Mean, // Centers the draw between the two best locations.
    double StandardDeviation) // Uses their separation as the spread.
{ // Exposes a constructor from the search's best positions.
    /// <summary>Builds the sampling distribution from personal and neighborhood best coordinates.</summary>
    /// <param name="personalBest">The coordinate of the particle&apos;s personal best.</param>
    /// <param name="neighborhoodBest">The coordinate of its neighborhood best.</param>
    /// <returns>The coordinate distribution for the next position.</returns>
    public static BareBonesPsoDistribution From( // Converts the two best positions into the parameters for the draw.
        double personalBest, // Supplies the coordinate of the particle's historical best.
        double neighborhoodBest) => // Supplies the coordinate of its neighborhood guide.
        new( // Constructs the value directly without allocating a separate distribution object.
            0.5 * (personalBest + neighborhoodBest), // Places the center halfway between the guides.
            Math.Abs(personalBest - neighborhoodBest)); // Makes spread independent of the order of the guides.
} // Closes the per-coordinate distribution contract.
