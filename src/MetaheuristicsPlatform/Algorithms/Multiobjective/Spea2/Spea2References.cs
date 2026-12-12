using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.
namespace MetaheuristicsPlatform.Algorithms.Multiobjective.Spea2; // Keep the citations next to the algorithm or component that uses them.
/// <summary>Provides the bibliographic records associated with Spea2.</summary>
public static class Spea2References // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>SPEA2: Improving the Strength Pareto Evolutionary Algorithm</i> (2001).</summary>
    public static ScientificReference ZitzlerLaumannsThiele2001 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Zitzler, Laumanns & Thiele", // Preserve the author attribution and order used by this catalog record.
            2001, // Store the year as a bibliographic field independently of the title.
            "SPEA2: Improving the Strength Pareto Evolutionary Algorithm", // Use the publication title for human-readable provenance.
            "TIK Report 103, ETH Zurich", // Carry the recorded venue or edition details for citation rendering.
            "10.3929/ethz-a-004284029"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
