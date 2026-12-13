using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.CMAES; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Canonical and reviewed CMA-ES references.</summary>
public static class CmaEsReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Completely Derandomized Self-Adaptation in Evolution Strategies</i> (2001).</summary>
    public static ScientificReference HansenOstermeier2001 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Hansen & Ostermeier", // Preserve the author attribution and order used by this catalog record.
            2001, // Store the year as a bibliographic field independently of the title.
            "Completely Derandomized Self-Adaptation in Evolution Strategies", // Use the publication title for human-readable provenance.
            "Evolutionary Computation 9(2), 159-195", // Carry the recorded venue or edition details for citation rendering.
            "10.1162/106365601750190398"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Reducing the Time Complexity of the Derandomized Evolution Strategy with Covariance Matrix Adaptation (CMA-ES)</i> (2003).</summary>
    public static ScientificReference HansenMullerKoumoutsakos2003 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Hansen, Muller & Koumoutsakos", // Preserve the author attribution and order used by this catalog record.
            2003, // Store the year as a bibliographic field independently of the title.
            "Reducing the Time Complexity of the Derandomized Evolution Strategy with Covariance Matrix Adaptation (CMA-ES)", // Use the publication title for human-readable provenance.
            "Evolutionary Computation 11(1), 1-18", // Carry the recorded venue or edition details for citation rendering.
            "10.1162/106365603321828970"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Tutorial CMA-ES: Evolution Strategies and Covariance Matrix Adaptation</i> (2012).</summary>
    public static ScientificReference AugerHansen2012 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Auger & Hansen", // Preserve the author attribution and order used by this catalog record.
            2012, // Store the year as a bibliographic field independently of the title.
            "Tutorial CMA-ES: Evolution Strategies and Covariance Matrix Adaptation", // Use the publication title for human-readable provenance.
            "GECCO 2012 Companion, 827-847", // Carry the recorded venue or edition details for citation rendering.
            "10.1145/2330784.2330919"); // Carry the DOI field used to identify the publication when supplied.
    /// <summary>Gets the catalog reference for <i>A Simple Modification in CMA-ES Achieving Linear Time and Space Complexity</i> (2008).</summary>
    public static ScientificReference RosHansen2008 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Ros & Hansen", // Preserve the author attribution and order used by this catalog record.
            2008, // Store the year as a bibliographic field independently of the title.
            "A Simple Modification in CMA-ES Achieving Linear Time and Space Complexity", // Use the publication title for human-readable provenance.
            "PPSN X, LNCS 5199, 296-305", // Carry the recorded venue or edition details for citation rendering.
            "10.1007/978-3-540-87700-4_30"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Improving Evolution Strategies through Active Covariance Matrix Adaptation</i> (2006).</summary>
    public static ScientificReference JastrebskiArnold2006 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Jastrebski & Arnold", // Preserve the author attribution and order used by this catalog record.
            2006, // Store the year as a bibliographic field independently of the title.
            "Improving Evolution Strategies through Active Covariance Matrix Adaptation", // Use the publication title for human-readable provenance.
            "IEEE Congress on Evolutionary Computation", // Carry the recorded venue or edition details for citation rendering.
            "10.1109/CEC.2006.1688662"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Benchmarking a Weighted Negative Covariance Matrix Update on the BBOB-2010 Noiseless Testbed</i> (2010).</summary>
    public static ScientificReference HansenRos2010 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Hansen & Ros", // Preserve the author attribution and order used by this catalog record.
            2010, // Store the year as a bibliographic field independently of the title.
            "Benchmarking a Weighted Negative Covariance Matrix Update on the BBOB-2010 Noiseless Testbed", // Use the publication title for human-readable provenance.
            "GECCO 2010 Companion, 1673-1680", // Carry the recorded venue or edition details for citation rendering.
            "10.1145/1830761.1830788"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>A Restart CMA Evolution Strategy with Increasing Population Size</i> (2005).</summary>
    public static ScientificReference AugerHansen2005 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Auger & Hansen", // Preserve the author attribution and order used by this catalog record.
            2005, // Store the year as a bibliographic field independently of the title.
            "A Restart CMA Evolution Strategy with Increasing Population Size", // Use the publication title for human-readable provenance.
            "IEEE CEC 2005, volume 2, 1769-1776", // Carry the recorded venue or edition details for citation rendering.
            "10.1109/CEC.2005.1554902"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Benchmarking a BI-Population CMA-ES on the BBOB-2009 Function Testbed</i> (2009).</summary>
    public static ScientificReference Hansen2009Bipop { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Hansen", // Preserve the author attribution and order used by this catalog record.
            2009, // Store the year as a bibliographic field independently of the title.
            "Benchmarking a BI-Population CMA-ES on the BBOB-2009 Function Testbed", // Use the publication title for human-readable provenance.
            "GECCO 2009 Companion, 2389-2396", // Carry the recorded venue or edition details for citation rendering.
            "10.1145/1570256.1570333"); // Carry the DOI field used to identify the publication when supplied.

} // These records can be reused across runs of the associated method.
