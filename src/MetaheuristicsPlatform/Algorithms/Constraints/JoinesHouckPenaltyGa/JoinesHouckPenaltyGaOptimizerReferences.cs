using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.Constraints.JoinesHouckPenaltyGa; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Joines Houck Penalty Ga.</summary>
public static class JoinesHouckPenaltyGaOptimizerReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>On the use of non-stationary penalty functions to solve nonlinear constrained optimization problems with GA&apos;s</i> (1994).</summary>
    public static ScientificReference Primary { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Joines & Houck", // Preserve the author attribution and order used by this catalog record.
            1994, // Store the year as a bibliographic field independently of the title.
            "On the use of non-stationary penalty functions to solve nonlinear constrained optimization problems with GA's", // Use the publication title for human-readable provenance.
            "Proceedings of the First IEEE Conference on Evolutionary Computation", // Carry the recorded venue or edition details for citation rendering.
            "10.1109/ICEC.1994.349995"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
