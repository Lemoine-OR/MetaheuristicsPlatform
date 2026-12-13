namespace MetaheuristicsPlatform.Algorithms.PSO.Social; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO.Social namespace.

/// <summary>Representative PSO influence-policy factory catalog.</summary>
public static class PsoInfluenceCatalog // Representative PSO influence-policy factory catalog.
{ // Keep the implementation and owned state for PsoInfluenceCatalog within this type.
    /// <summary>Builds representative configurations for the available influence policies.</summary>
    /// <returns>The collection of default influence configurations.</returns>
    public static IReadOnlyList<IPsoInfluencePolicy> CreateRepresentativeDefaults() => // Builds representative configurations for the available influence policies.
        new IPsoInfluencePolicy[] // Produce the result of CreateRepresentativeDefaults from this expression.
        { // List the values in the order expected by the receiving operation.
            new CanonicalBestInfluencePolicy( // Set entry 0 in the ordered data supplied by this initializer.
                cognitiveCoefficient: 2.05, // Set the cognitive coefficient input explicitly for CanonicalBestInfluencePolicy.
                socialCoefficient: 2.05), // Set the social coefficient input explicitly for CanonicalBestInfluencePolicy.

            new FullyInformedInfluencePolicy( // Set entry 1 in the ordered data supplied by this initializer.
                totalAccelerationCoefficient: 4.10), // Set the total acceleration coefficient input explicitly for FullyInformedInfluencePolicy.

            new WeightedFullyInformedInfluencePolicy( // Set entry 2 in the ordered data supplied by this initializer.
                totalAccelerationCoefficient: 4.10, // Set the total acceleration coefficient input explicitly for WeightedFullyInformedInfluencePolicy.
                EqualInformerWeightProvider.Instance) // Read the instance value for WeightedFullyInformedInfluencePolicy.
        }; // Complete the initialized value before exposing it to subsequent work.
} // End the scope of the members that make up PsoInfluenceCatalog.