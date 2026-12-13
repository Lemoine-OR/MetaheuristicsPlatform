using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.HarmonySearch; // Keep the citations next to the algorithm or component that uses them.

/// <summary>
/// Scientific provenance for the canonical Harmony Search foundation and explicitly
/// separated later variants.
/// </summary>
public static class HarmonySearchReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>A New Heuristic Optimization Algorithm: Harmony Search</i> (2001).</summary>
    public static ScientificReference GeemKimLoganathan2001 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Z. W. Geem, J. H. Kim, G. V. Loganathan", // Preserve the author attribution and order used by this catalog record.
            2001, // Store the year as a bibliographic field independently of the title.
            "A New Heuristic Optimization Algorithm: Harmony Search", // Use the publication title for human-readable provenance.
            "SIMULATION 76(2), 60-68", // Carry the recorded venue or edition details for citation rendering.
            "10.1177/003754970107600201"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>An improved harmony search algorithm for solving optimization problems</i> (2007).</summary>
    public static ScientificReference MahdaviFesangharyDamangir2007 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "M. Mahdavi, M. Fesanghary, E. Damangir", // Preserve the author attribution and order used by this catalog record.
            2007, // Store the year as a bibliographic field independently of the title.
            "An improved harmony search algorithm for solving optimization problems", // Use the publication title for human-readable provenance.
            "Applied Mathematics and Computation 188(2), 1567-1579", // Carry the recorded venue or edition details for citation rendering.
            "10.1016/j.amc.2006.11.033"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Global-best harmony search</i> (2008).</summary>
    public static ScientificReference OmranMahdavi2008 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "M. G. H. Omran, M. Mahdavi", // Preserve the author attribution and order used by this catalog record.
            2008, // Store the year as a bibliographic field independently of the title.
            "Global-best harmony search", // Use the publication title for human-readable provenance.
            "Applied Mathematics and Computation 198(2), 643-656", // Carry the recorded venue or edition details for citation rendering.
            "10.1016/j.amc.2007.09.004"); // Carry the DOI field used to identify the publication when supplied.
    /// <summary>Gets the catalog reference for <i>A self-adaptive global best harmony search algorithm for continuous optimization problems</i> (2010).</summary>
    public static ScientificReference PanSuganthanTasgetirenLiang2010 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Q.-K. Pan, P. N. Suganthan, M. F. Tasgetiren, J. J. Liang", // Preserve the author attribution and order used by this catalog record.
            2010, // Store the year as a bibliographic field independently of the title.
            "A self-adaptive global best harmony search algorithm for continuous optimization problems", // Use the publication title for human-readable provenance.
            "Applied Mathematics and Computation 216(3), 830-848", // Carry the recorded venue or edition details for citation rendering.
            "10.1016/j.amc.2010.01.088"); // Carry the DOI field used to identify the publication when supplied.
    /// <summary>Gets the catalog reference for <i>A novel global harmony search algorithm for reliability problems</i> (2010).</summary>
    public static ScientificReference ZouGaoWuLi2010NovelGlobal { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "D. X. Zou, L. Q. Gao, J. H. Wu, S. Li, Y. Li", // Preserve the author attribution and order used by this catalog record.
            2010, // Store the year as a bibliographic field independently of the title.
            "A novel global harmony search algorithm for reliability problems", // Use the publication title for human-readable provenance.
            "Computers & Industrial Engineering 58(2), 307-316", // Carry the recorded venue or edition details for citation rendering.
            "10.1016/j.cie.2009.11.003"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Novel global harmony search algorithm for unconstrained problems</i> (2010).</summary>
    public static ScientificReference ZouGaoWuLi2010Unconstrained { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "D. Zou, L. Gao, J. Wu, S. Li", // Preserve the author attribution and order used by this catalog record.
            2010, // Store the year as a bibliographic field independently of the title.
            "Novel global harmony search algorithm for unconstrained problems", // Use the publication title for human-readable provenance.
            "Neurocomputing 73(16-18), 3308-3318", // Carry the recorded venue or edition details for citation rendering.
            "10.1016/j.neucom.2010.07.010"); // Carry the DOI field used to identify the publication when supplied.
    /// <summary>Gets the catalog reference for <i>Parameter-setting-free harmony search algorithm</i> (2010).</summary>
    public static ScientificReference GeemSim2010ParameterSettingFree { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Z. W. Geem, K.-B. Sim", // Preserve the author attribution and order used by this catalog record.
            2010, // Store the year as a bibliographic field independently of the title.
            "Parameter-setting-free harmony search algorithm", // Use the publication title for human-readable provenance.
            "Applied Mathematics and Computation 217(8), 3881-3889", // Carry the recorded venue or edition details for citation rendering.
            "10.1016/j.amc.2010.09.049"); // Carry the DOI field used to identify the publication when supplied.
    /// <summary>Gets the catalog reference for <i>Advanced Parameter-Setting-Free Harmony Search Algorithm</i> (2020).</summary>
    public static ScientificReference JeongParkGeemSim2020AdvancedParameterSettingFree { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "Y.-W. Jeong, S.-M. Park, Z. W. Geem, K.-B. Sim", // Preserve the author attribution and order used by this catalog record.
            2020, // Store the year as a bibliographic field independently of the title.
            "Advanced Parameter-Setting-Free Harmony Search Algorithm", // Use the publication title for human-readable provenance.
            "Applied Sciences 10(7), 2586", // Carry the recorded venue or edition details for citation rendering.
            "10.3390/app10072586"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>An Improved Harmony Search Algorithm with Differential Mutation Operator</i> (2009).</summary>
    public static ScientificReference ChakrabortyRoyDasJainAbraham2009 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "P. Chakraborty, G. G. Roy, S. Das, D. Jain, A. Abraham", // Preserve the author attribution and order used by this catalog record.
            2009, // Store the year as a bibliographic field independently of the title.
            "An Improved Harmony Search Algorithm with Differential Mutation Operator", // Use the publication title for human-readable provenance.
            "Fundamenta Informaticae 95(4), 401-426", // Carry the recorded venue or edition details for citation rendering.
            "10.3233/FI-2009-157"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Exploratory Power of the Harmony Search Algorithm: Analysis and Improvements for Global Numerical Optimization</i> (2011).</summary>
    public static ScientificReference DasMukhopadhyayRoyAbrahamPanigrahi2011 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "S. Das, A. Mukhopadhyay, A. Roy, A. Abraham, B. K. Panigrahi", // Preserve the author attribution and order used by this catalog record.
            2011, // Store the year as a bibliographic field independently of the title.
            "Exploratory Power of the Harmony Search Algorithm: Analysis and Improvements for Global Numerical Optimization", // Use the publication title for human-readable provenance.
            "IEEE Transactions on Systems, Man, and Cybernetics, Part B 41(1), 89-106", // Carry the recorded venue or edition details for citation rendering.
            "10.1109/TSMCB.2010.2046035"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Theoretical and Empirical Analyses of an Improved Harmony Search Algorithm Based on Differential Mutation Operator</i> (2012).</summary>
    public static ScientificReference YongLiuZhangFeng2012 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "L. Yong, S. Liu, J. Zhang, Q. Feng", // Preserve the author attribution and order used by this catalog record.
            2012, // Store the year as a bibliographic field independently of the title.
            "Theoretical and Empirical Analyses of an Improved Harmony Search Algorithm Based on Differential Mutation Operator", // Use the publication title for human-readable provenance.
            "Journal of Applied Mathematics 2012, Article 147950", // Carry the recorded venue or edition details for citation rendering.
            "10.1155/2012/147950"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>A Novel Self-Adaptive Harmony Search Algorithm</i> (2013).</summary>
    public static ScientificReference Luo2013NovelSelfAdaptive { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "K. Luo", // Preserve the author attribution and order used by this catalog record.
            2013, // Store the year as a bibliographic field independently of the title.
            "A Novel Self-Adaptive Harmony Search Algorithm", // Use the publication title for human-readable provenance.
            "Journal of Applied Mathematics 2013, Article 653749", // Carry the recorded venue or edition details for citation rendering.
            "10.1155/2013/653749"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>A New Differential Mutation Based Adaptive Harmony Search Algorithm for Global Optimization</i> (2020).</summary>
    public static ScientificReference ZhaoLiHaoLiuYuan2020 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "X. Zhao, R. Li, J. Hao, Z. Liu, J. Yuan", // Preserve the author attribution and order used by this catalog record.
            2020, // Store the year as a bibliographic field independently of the title.
            "A New Differential Mutation Based Adaptive Harmony Search Algorithm for Global Optimization", // Use the publication title for human-readable provenance.
            "Applied Sciences 10(8), 2916", // Carry the recorded venue or edition details for citation rendering.
            "10.3390/app10082916"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
