using MetaheuristicsPlatform.Classification; // Use the platform-wide bibliographic record type.

namespace MetaheuristicsPlatform.Algorithms.SA; // Keep the citations next to the algorithm or component that uses them.

/// <summary>Provides the bibliographic records associated with Simulated Annealing.</summary>
public static class SimulatedAnnealingReferences // Expose the citation records shared by scientific descriptors.
{ // Keep the bibliography separate from executable search state.
    /// <summary>Gets the catalog reference for <i>Equation of State Calculations by Fast Computing Machines</i> (1953).</summary>
    public static ScientificReference MetropolisEtAl1953 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "N. Metropolis, A. W. Rosenbluth, M. N. Rosenbluth, A. H. Teller, E. Teller", // Preserve the author attribution and order used by this catalog record.
            1953, // Store the year as a bibliographic field independently of the title.
            "Equation of State Calculations by Fast Computing Machines", // Use the publication title for human-readable provenance.
            "Journal of Chemical Physics 21(6), 1087-1092", // Carry the recorded venue or edition details for citation rendering.
            "10.1063/1.1699114"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Optimization by Simulated Annealing</i> (1983).</summary>
    public static ScientificReference KirkpatrickGelattVecchi1983 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "S. Kirkpatrick, C. D. Gelatt Jr., M. P. Vecchi", // Preserve the author attribution and order used by this catalog record.
            1983, // Store the year as a bibliographic field independently of the title.
            "Optimization by Simulated Annealing", // Use the publication title for human-readable provenance.
            "Science 220(4598), 671-680", // Carry the recorded venue or edition details for citation rendering.
            "10.1126/science.220.4598.671"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Stochastic Relaxation, Gibbs Distributions, and the Bayesian Restoration of Images</i> (1984).</summary>
    public static ScientificReference GemanGeman1984 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "S. Geman, D. Geman", // Preserve the author attribution and order used by this catalog record.
            1984, // Store the year as a bibliographic field independently of the title.
            "Stochastic Relaxation, Gibbs Distributions, and the Bayesian Restoration of Images", // Use the publication title for human-readable provenance.
            "IEEE Transactions on Pattern Analysis and Machine Intelligence 6(6), 721-741", // Carry the recorded venue or edition details for citation rendering.
            "10.1109/TPAMI.1984.4767596"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Statistical Cooling: A General Approach to Combinatorial Optimization Problems</i> (1985).</summary>
    public static ScientificReference AartsVanLaarhoven1985 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "E. H. L. Aarts, P. J. M. van Laarhoven", // Preserve the author attribution and order used by this catalog record.
            1985, // Store the year as a bibliographic field independently of the title.
            "Statistical Cooling: A General Approach to Combinatorial Optimization Problems", // Use the publication title for human-readable provenance.
            "Philips Journal of Research 40(4), 193-226"); // Carry the recorded venue or edition details for citation rendering.

    /// <summary>Gets the catalog reference for <i>Convergence of an annealing algorithm</i> (1986).</summary>
    public static ScientificReference LundyMees1986 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "M. Lundy, A. Mees", // Preserve the author attribution and order used by this catalog record.
            1986, // Store the year as a bibliographic field independently of the title.
            "Convergence of an annealing algorithm", // Use the publication title for human-readable provenance.
            "Mathematical Programming 34(1), 111-124", // Carry the recorded venue or edition details for citation rendering.
            "10.1007/BF01582166"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>An Efficient General Cooling Schedule for Simulated Annealing</i> (1986).</summary>
    public static ScientificReference HuangRomeoSangiovanniVincentelli1986 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "M. D. Huang, F. Romeo, A. Sangiovanni-Vincentelli", // Preserve the author attribution and order used by this catalog record.
            1986, // Store the year as a bibliographic field independently of the title.
            "An Efficient General Cooling Schedule for Simulated Annealing", // Use the publication title for human-readable provenance.
            "Proceedings of IEEE ICCAD 1986, 381-384"); // Carry the recorded venue or edition details for citation rendering.

    /// <summary>Gets the catalog reference for <i>Fast Simulated Annealing</i> (1987).</summary>
    public static ScientificReference SzuHartley1987 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "H. Szu, R. Hartley", // Preserve the author attribution and order used by this catalog record.
            1987, // Store the year as a bibliographic field independently of the title.
            "Fast Simulated Annealing", // Use the publication title for human-readable provenance.
            "Physics Letters A 122(3-4), 157-162", // Carry the recorded venue or edition details for citation rendering.
            "10.1016/0375-9601(87)90796-1"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Cooling Schedules for Optimal Annealing</i> (1988).</summary>
    public static ScientificReference Hajek1988 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "B. Hajek", // Preserve the author attribution and order used by this catalog record.
            1988, // Store the year as a bibliographic field independently of the title.
            "Cooling Schedules for Optimal Annealing", // Use the publication title for human-readable provenance.
            "Mathematics of Operations Research 13(2), 311-329", // Carry the recorded venue or edition details for citation rendering.
            "10.1287/moor.13.2.311"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Performance of a New Annealing Schedule</i> (1988).</summary>
    public static ScientificReference LamDelosme1988 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "J. Lam, J.-M. Delosme", // Preserve the author attribution and order used by this catalog record.
            1988, // Store the year as a bibliographic field independently of the title.
            "Performance of a New Annealing Schedule", // Use the publication title for human-readable provenance.
            "Proceedings of the 25th ACM/IEEE Design Automation Conference, 306-311", // Carry the recorded venue or edition details for citation rendering.
            "10.1109/DAC.1988.14775"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Simulated Annealing with Constant Thermodynamic Speed</i> (1988).</summary>
    public static ScientificReference SalamonEtAl1988 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "P. Salamon, J. D. Nulton, J. R. Harland, J. Pedersen, G. Ruppeiner, L. Liao", // Preserve the author attribution and order used by this catalog record.
            1988, // Store the year as a bibliographic field independently of the title.
            "Simulated Annealing with Constant Thermodynamic Speed", // Use the publication title for human-readable provenance.
            "Computer Physics Communications 49(3), 423-428", // Carry the recorded venue or edition details for citation rendering.
            "10.1016/0010-4655(88)90003-3"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>The Annealing Algorithm</i> (1989).</summary>
    public static ScientificReference OttenVanGinneken1989 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "R. H. J. M. Otten, L. P. P. P. van Ginneken", // Preserve the author attribution and order used by this catalog record.
            1989, // Store the year as a bibliographic field independently of the title.
            "The Annealing Algorithm", // Use the publication title for human-readable provenance.
            "Kluwer Academic Publishers", // Carry the recorded venue or edition details for citation rendering.
            "10.1007/978-1-4613-1627-5"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Analysis of finite length annealing schedules</i> (1991).</summary>
    public static ScientificReference StrenskiKirkpatrick1991 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "P. N. Strenski, S. Kirkpatrick", // Preserve the author attribution and order used by this catalog record.
            1991, // Store the year as a bibliographic field independently of the title.
            "Analysis of finite length annealing schedules", // Use the publication title for human-readable provenance.
            "Algorithmica 6(3), 346-366"); // Carry the recorded venue or edition details for citation rendering.

    /// <summary>Gets the catalog reference for <i>Very Fast Simulated Re-Annealing</i> (1989).</summary>
    public static ScientificReference Ingber1989 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "L. Ingber", // Preserve the author attribution and order used by this catalog record.
            1989, // Store the year as a bibliographic field independently of the title.
            "Very Fast Simulated Re-Annealing", // Use the publication title for human-readable provenance.
            "Mathematical and Computer Modelling 12(8), 967-973", // Carry the recorded venue or edition details for citation rendering.
            "10.1016/0895-7177(89)90202-1"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Generalized Simulated Annealing</i> (1996).</summary>
    public static ScientificReference TsallisStariolo1996 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "C. Tsallis, D. A. Stariolo", // Preserve the author attribution and order used by this catalog record.
            1996, // Store the year as a bibliographic field independently of the title.
            "Generalized Simulated Annealing", // Use the publication title for human-readable provenance.
            "Physica A 233(1-2), 395-406", // Carry the recorded venue or edition details for citation rendering.
            "10.1016/S0378-4371(96)00271-3"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>Simulated Annealing: Searching for an Optimal Temperature Schedule</i> (1999).</summary>
    public static ScientificReference CohnFielding1999 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "H. Cohn, M. Fielding", // Preserve the author attribution and order used by this catalog record.
            1999, // Store the year as a bibliographic field independently of the title.
            "Simulated Annealing: Searching for an Optimal Temperature Schedule", // Use the publication title for human-readable provenance.
            "SIAM Journal on Optimization 9(3), 779-802", // Carry the recorded venue or edition details for citation rendering.
            "10.1137/S1052623497329683"); // Carry the DOI field used to identify the publication when supplied.

    /// <summary>Gets the catalog reference for <i>A theoretical study on the behavior of simulated annealing leading to a new cooling schedule</i> (2005).</summary>
    public static ScientificReference TrikiColletteSiarry2005 { get; } = // Expose the shared bibliographic record under a stable member name.
        new( // Construct a complete citation once for reuse by descriptors.
            "E. Triki, Y. Collette, P. Siarry", // Preserve the author attribution and order used by this catalog record.
            2005, // Store the year as a bibliographic field independently of the title.
            "A theoretical study on the behavior of simulated annealing leading to a new cooling schedule", // Use the publication title for human-readable provenance.
            "European Journal of Operational Research 166(1), 77-92", // Carry the recorded venue or edition details for citation rendering.
            "10.1016/j.ejor.2004.03.035"); // Carry the DOI field used to identify the publication when supplied.
} // These records can be reused across runs of the associated method.
