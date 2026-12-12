using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Constraints.EnsembleConstraintHandling; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Ensemble Constraint Handling.</summary>
public static class EnsembleConstraintHandlingOptimizerReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Ensemble of constraint handling techniques</i> (2010).</summary>
    public static ScientificReference Primary { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Mallipeddi & Suganthan", // Preserve the author attribution and order used by this catalog record.
            2010, // Store the year as a bibliographic field independently of the title.
            "Ensemble of constraint handling techniques", // Use the publication title for human-readable provenance.
            "IEEE Transactions on Evolutionary Computation 14(4), 561-579", // Carry the recorded venue or edition details for citation rendering.
            "10.1109/TEVC.2009.2033582"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
