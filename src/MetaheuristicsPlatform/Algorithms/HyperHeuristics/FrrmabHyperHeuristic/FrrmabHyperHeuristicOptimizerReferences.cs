using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.HyperHeuristics.FrrmabHyperHeuristic; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Frrmab Hyper Heuristic.</summary>
public static class FrrmabHyperHeuristicOptimizerReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Adaptive Operator Selection With Bandits for a Multiobjective Evolutionary Algorithm Based on Decomposition</i> (2014).</summary>
    public static ScientificReference Primary { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Li, Fialho, Kwong & Zhang", // Preserve the author attribution and order used by this catalog record.
            2014, // Store the year as a bibliographic field independently of the title.
            "Adaptive Operator Selection With Bandits for a Multiobjective Evolutionary Algorithm Based on Decomposition", // Use the publication title for human-readable provenance.
            "IEEE Transactions on Evolutionary Computation 18(1), 114-130", // Carry the recorded venue or edition details for citation rendering.
            "10.1109/TEVC.2013.2239648"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
