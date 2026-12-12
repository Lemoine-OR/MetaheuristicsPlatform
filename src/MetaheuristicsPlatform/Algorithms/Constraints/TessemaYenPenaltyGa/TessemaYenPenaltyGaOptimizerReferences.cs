using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Constraints.TessemaYenPenaltyGa; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Tessema Yen Penalty Ga.</summary>
public static class TessemaYenPenaltyGaOptimizerReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>An Adaptive Penalty Formulation for Constrained Evolutionary Optimization</i> (2009).</summary>
    public static ScientificReference Primary { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Tessema & Yen", // Preserve the author attribution and order used by this catalog record.
            2009, // Store the year as a bibliographic field independently of the title.
            "An Adaptive Penalty Formulation for Constrained Evolutionary Optimization", // Use the publication title for human-readable provenance.
            "IEEE Transactions on Systems, Man, and Cybernetics, Part A 39(3), 565-578", // Carry the recorded venue or edition details for citation rendering.
            "10.1109/TSMCA.2009.2013333"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
