using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.CrowSearch; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Crow Search.</summary>
public static class CrowSearchReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>A novel metaheuristic method for solving constrained engineering optimization problems: Crow search algorithm</i> (2016).</summary>
    public static ScientificReference Askarzadeh2016 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Askarzadeh", // Preserve the author attribution and order used by this catalog record.
            2016, // Store the year as a bibliographic field independently of the title.
            "A novel metaheuristic method for solving constrained engineering optimization problems: Crow search algorithm", // Use the publication title for human-readable provenance.
            "Computers & Structures 169, 1-12", // Carry the recorded venue or edition details for citation rendering.
            "10.1016/j.compstruc.2016.03.001"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
