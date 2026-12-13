using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.IteratedGreedy; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Scientific references for canonical and reviewed Iterated Greedy methods.</summary>
public static class IteratedGreedyReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>A simple and effective iterated greedy algorithm for the permutation flowshop scheduling problem</i> (2007).</summary>
    public static ScientificReference RuizStutzle2007 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Rubén Ruiz; Thomas Stützle", // Preserve the author attribution and order used by this catalog record.
        2007, // Store the year as a bibliographic field independently of the title.
        "A simple and effective iterated greedy algorithm for the permutation flowshop scheduling problem", // Use the publication title for human-readable provenance.
        "European Journal of Operational Research 177(3), 2033-2049", // Carry the recorded venue or edition details for citation rendering.
        "10.1016/j.ejor.2005.12.009"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Iterated Greedy</i> (2025).</summary>
    public static ScientificReference StutzleRuiz2025 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Thomas Stützle; Rubén Ruiz", // Preserve the author attribution and order used by this catalog record.
        2025, // Store the year as a bibliographic field independently of the title.
        "Iterated Greedy", // Use the publication title for human-readable provenance.
        "Handbook of Heuristics, 745-777", // Carry the recorded venue or edition details for citation rendering.
        "10.1007/978-3-032-00385-0_10"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>A bounded-search iterated greedy algorithm for the distributed permutation flowshop scheduling problem</i> (2015).</summary>
    public static ScientificReference FernandezViagasFraminan2015 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Victor Fernandez-Viagas; Jose M. Framinan", // Preserve the author attribution and order used by this catalog record.
        2015, // Store the year as a bibliographic field independently of the title.
        "A bounded-search iterated greedy algorithm for the distributed permutation flowshop scheduling problem", // Use the publication title for human-readable provenance.
        "International Journal of Production Research 53(4), 1111-1123", // Carry the recorded venue or edition details for citation rendering.
        "10.1080/00207543.2014.948578"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>An improved iterated greedy algorithm with a Tabu-based reconstruction strategy for the no-wait flowshop scheduling problem</i> (2015).</summary>
    public static ScientificReference DingEtAl2015 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Jian-Ya Ding; Shiji Song; Jatinder N. D. Gupta; Rui Zhang; Raymond Chiong; Cheng Wu", // Preserve the author attribution and order used by this catalog record.
        2015, // Store the year as a bibliographic field independently of the title.
        "An improved iterated greedy algorithm with a Tabu-based reconstruction strategy for the no-wait flowshop scheduling problem", // Use the publication title for human-readable provenance.
        "Applied Soft Computing 30, 604-613", // Carry the recorded venue or edition details for citation rendering.
        "10.1016/j.asoc.2015.02.006"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>An iterated greedy algorithm with optimization of partial solutions for the makespan permutation flowshop problem</i> (2017).</summary>
    public static ScientificReference DuboisLacostePagnozziStutzle2017 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Jérémie Dubois-Lacoste; Federico Pagnozzi; Thomas Stützle", // Preserve the author attribution and order used by this catalog record.
        2017, // Store the year as a bibliographic field independently of the title.
        "An iterated greedy algorithm with optimization of partial solutions for the makespan permutation flowshop problem", // Use the publication title for human-readable provenance.
        "Computers & Operations Research 81, 160-166", // Carry the recorded venue or edition details for citation rendering.
        "10.1016/j.cor.2016.12.021"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Iterated reference greedy algorithm for solving distributed no-idle permutation flowshop scheduling problems</i> (2017).</summary>
    public static ScientificReference IteratedReferenceGreedy2017 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Kuo-Ching Ying; Shih-Wei Lin; Chen-Yang Cheng; Cheng-Ding He", // Preserve the author attribution and order used by this catalog record.
        2017, // Store the year as a bibliographic field independently of the title.
        "Iterated reference greedy algorithm for solving distributed no-idle permutation flowshop scheduling problems", // Use the publication title for human-readable provenance.
        "Computers & Industrial Engineering 110, 413-423", // Carry the recorded venue or edition details for citation rendering.
        "10.1016/j.cie.2017.06.025"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Iterated Greedy methods for the distributed permutation flowshop scheduling problem</i> (2019).</summary>
    public static ScientificReference RuizPanNaderi2019 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Rubén Ruiz; Quan-Ke Pan; Bahman Naderi", // Preserve the author attribution and order used by this catalog record.
        2019, // Store the year as a bibliographic field independently of the title.
        "Iterated Greedy methods for the distributed permutation flowshop scheduling problem", // Use the publication title for human-readable provenance.
        "Omega 83, 213-222", // Carry the recorded venue or edition details for citation rendering.
        "10.1016/j.omega.2018.03.004"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>A best-of-breed iterated greedy for the permutation flowshop scheduling problem with makespan objective</i> (2019).</summary>
    public static ScientificReference FernandezViagasFraminan2019 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Victor Fernandez-Viagas; Jose M. Framinan", // Preserve the author attribution and order used by this catalog record.
        2019, // Store the year as a bibliographic field independently of the title.
        "A best-of-breed iterated greedy for the permutation flowshop scheduling problem with makespan objective", // Use the publication title for human-readable provenance.
        "Computers & Operations Research 112, 104767", // Carry the recorded venue or edition details for citation rendering.
        "10.1016/j.cor.2019.104767"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>An effective Iterated Greedy algorithm for the distributed permutation flowshop scheduling with due windows</i> (2020).</summary>
    public static ScientificReference JingPanGaoWang2020 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Xue-Lei Jing; Quan-Ke Pan; Liang Gao; Yu-Long Wang", // Preserve the author attribution and order used by this catalog record.
        2020, // Store the year as a bibliographic field independently of the title.
        "An effective Iterated Greedy algorithm for the distributed permutation flowshop scheduling with due windows", // Use the publication title for human-readable provenance.
        "Applied Soft Computing 96, 106629", // Carry the recorded venue or edition details for citation rendering.
        "10.1016/j.asoc.2020.106629"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>An Adaptive Iterated Greedy algorithm for distributed mixed no-idle permutation flowshop scheduling problems</i> (2021).</summary>
    public static ScientificReference LiPanLiGaoTasgetiren2021 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Yuan-Zhen Li; Quan-Ke Pan; Jun-Qing Li; Liang Gao; Mehmet Fatih Tasgetiren", // Preserve the author attribution and order used by this catalog record.
        2021, // Store the year as a bibliographic field independently of the title.
        "An Adaptive Iterated Greedy algorithm for distributed mixed no-idle permutation flowshop scheduling problems", // Use the publication title for human-readable provenance.
        "Swarm and Evolutionary Computation 63, 100874", // Carry the recorded venue or edition details for citation rendering.
        "10.1016/j.swevo.2021.100874"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>A two-stage iterated greedy algorithm for distributed blocking flowshop scheduling problem</i> (2026).</summary>
    public static ScientificReference ZhangQianHuLiYang2026 { get; } = new( // Expose the shared bibliographic record under a stable member name.
        "Sen Zhang; Bin Qian; Rong Hu; Kun Li; Jian-Bo Yang", // Preserve the author attribution and order used by this catalog record.
        2026, // Store the year as a bibliographic field independently of the title.
        "A two-stage iterated greedy algorithm for distributed blocking flowshop scheduling problem", // Use the publication title for human-readable provenance.
        "Expert Systems with Applications 300, 130422", // Carry the recorded venue or edition details for citation rendering.
        "10.1016/j.eswa.2025.130422"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
