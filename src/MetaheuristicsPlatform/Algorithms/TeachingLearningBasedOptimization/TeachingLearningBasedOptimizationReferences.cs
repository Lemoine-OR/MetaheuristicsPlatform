using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.TeachingLearningBasedOptimization; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Teaching Learning Based Optimization.</summary>
public static class TeachingLearningBasedOptimizationReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Teaching-learning-based optimization: A novel method for constrained mechanical design optimization problems</i> (2011).</summary>
    public static ScientificReference RaoSavsaniVakharia2011 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Rao, Savsani & Vakharia", // Preserve the author attribution and order used by this catalog record.
            2011, // Store the year as a bibliographic field independently of the title.
            "Teaching-learning-based optimization: A novel method for constrained mechanical design optimization problems", // Use the publication title for human-readable provenance.
            "Computer-Aided Design 43(3), 303-315", // Carry the recorded venue or edition details for citation rendering.
            "10.1016/j.cad.2010.12.015"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
