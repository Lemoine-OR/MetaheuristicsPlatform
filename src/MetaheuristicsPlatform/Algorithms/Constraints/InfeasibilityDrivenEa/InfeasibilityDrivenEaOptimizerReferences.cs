using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Constraints.InfeasibilityDrivenEa; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Infeasibility Driven Ea.</summary>
public static class InfeasibilityDrivenEaOptimizerReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Infeasibility Driven Evolutionary Algorithm for Constrained Optimization</i> (2009).</summary>
    public static ScientificReference Primary { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Ray, Singh, Isaacs & Smith", // Preserve the author attribution and order used by this catalog record.
            2009, // Store the year as a bibliographic field independently of the title.
            "Infeasibility Driven Evolutionary Algorithm for Constrained Optimization", // Use the publication title for human-readable provenance.
            "Constraint-Handling in Evolutionary Optimization, Studies in Computational Intelligence 198, 145-165", // Carry the recorded venue or edition details for citation rendering.
            "10.1007/978-3-642-00619-7_7"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
