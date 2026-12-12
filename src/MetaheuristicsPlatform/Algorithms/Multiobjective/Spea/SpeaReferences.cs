using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Multiobjective.Spea; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Spea.</summary>
public static class SpeaReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Multiobjective Evolutionary Algorithms: A Comparative Case Study and the Strength Pareto Approach</i> (1999).</summary>
    public static ScientificReference ZitzlerThiele1999 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Zitzler & Thiele", // Preserve the author attribution and order used by this catalog record.
            1999, // Store the year as a bibliographic field independently of the title.
            "Multiobjective Evolutionary Algorithms: A Comparative Case Study and the Strength Pareto Approach", // Use the publication title for human-readable provenance.
            "IEEE Transactions on Evolutionary Computation 3(4), 257-271", // Carry the recorded venue or edition details for citation rendering.
            "10.1109/4235.797969"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
