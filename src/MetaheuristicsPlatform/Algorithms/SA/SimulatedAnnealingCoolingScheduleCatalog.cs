using System.Collections.ObjectModel;

namespace MetaheuristicsPlatform.Algorithms.SA;

/// <summary>
/// Canonical runtime catalog of built-in SA cooling laws.
/// </summary>
public static class SimulatedAnnealingCoolingScheduleCatalog
{ // Keep the implementation and owned state for SimulatedAnnealingCoolingScheduleCatalog within this type.
    private static readonly ReadOnlyCollection<
        SimulatedAnnealingCoolingScheduleDescriptor> Entries =
        Array.AsReadOnly( // Compute entries from the inputs supplied in the following call.
            new[] // Build the sequence from the typed elements supplied below.
            { // List the values in the order expected by the receiving operation.
                new SimulatedAnnealingCoolingScheduleDescriptor(
                    SimulatedAnnealingCoolingScheduleIds.Geometric,
                    "Geometric cooling", // Supply this fixed value at argument 2 of SimulatedAnnealingCoolingScheduleDescriptor.
                    SimulatedAnnealingCoolingScheduleKind.Geometric,
                    typeof(GeometricCoolingSchedule),
                    isAdaptive: false, // Set the is adaptive input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    requiresLevelObjectiveStatistics: false, // Set the requires level objective statistics input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    isComponentOfBroaderAnnealingAlgorithm: false, // Set the is component of broader annealing algorithm input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    reference: SimulatedAnnealingReferences.KirkpatrickGelattVecchi1983, // Set the reference input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    scientificScope: // Set the scientific scope input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                        "Practical multiplicative baseline T_(k+1)=alpha T_k; no general Hajek-style convergence theorem is claimed for a fixed alpha."),

                new SimulatedAnnealingCoolingScheduleDescriptor(
                    SimulatedAnnealingCoolingScheduleIds.LundyMees1986,
                    "Lundy-Mees cooling", // Supply this fixed value at argument 2 of SimulatedAnnealingCoolingScheduleDescriptor.
                    SimulatedAnnealingCoolingScheduleKind.LundyMees,
                    typeof(LundyMeesCoolingSchedule),
                    isAdaptive: false, // Set the is adaptive input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    requiresLevelObjectiveStatistics: false, // Set the requires level objective statistics input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    isComponentOfBroaderAnnealingAlgorithm: false, // Set the is component of broader annealing algorithm input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    reference: SimulatedAnnealingReferences.LundyMees1986, // Set the reference input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    scientificScope: // Set the scientific scope input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                        "Published rational recurrence T_(k+1)=T_k/(1+beta T_k)."),

                new SimulatedAnnealingCoolingScheduleDescriptor(
                    SimulatedAnnealingCoolingScheduleIds.Linear,
                    "Linear cooling", // Supply this fixed value at argument 2 of SimulatedAnnealingCoolingScheduleDescriptor.
                    SimulatedAnnealingCoolingScheduleKind.Linear,
                    typeof(LinearCoolingSchedule),
                    isAdaptive: false, // Set the is adaptive input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    requiresLevelObjectiveStatistics: false, // Set the requires level objective statistics input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    isComponentOfBroaderAnnealingAlgorithm: false, // Set the is component of broader annealing algorithm input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    reference: SimulatedAnnealingReferences.StrenskiKirkpatrick1991, // Set the reference input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    scientificScope: // Set the scientific scope input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                        "Classical finite-length additive cooling T_(k+1)=max(0,T_k-beta); no logarithmic asymptotic guarantee is claimed."),

                new SimulatedAnnealingCoolingScheduleDescriptor(
                    SimulatedAnnealingCoolingScheduleIds.Hajek1988,
                    "Hajek logarithmic cooling", // Supply this fixed value at argument 2 of SimulatedAnnealingCoolingScheduleDescriptor.
                    SimulatedAnnealingCoolingScheduleKind.HajekLogarithmic,
                    typeof(HajekLogarithmicCoolingSchedule),
                    isAdaptive: false, // Set the is adaptive input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    requiresLevelObjectiveStatistics: false, // Set the requires level objective statistics input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    isComponentOfBroaderAnnealingAlgorithm: false, // Set the is component of broader annealing algorithm input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    reference: SimulatedAnnealingReferences.Hajek1988, // Set the reference input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    scientificScope: // Set the scientific scope input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                        "Normalized member of the c/log(1+t) family used in Hajek's necessary-and-sufficient convergence analysis."),

                new SimulatedAnnealingCoolingScheduleDescriptor(
                    SimulatedAnnealingCoolingScheduleIds.SzuHartley1987,
                    "Szu-Hartley fast Cauchy cooling", // Supply this fixed value at argument 2 of SimulatedAnnealingCoolingScheduleDescriptor.
                    SimulatedAnnealingCoolingScheduleKind.SzuHartleyFastCauchy,
                    typeof(SzuHartleyFastCauchyCoolingSchedule),
                    isAdaptive: false, // Set the is adaptive input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    requiresLevelObjectiveStatistics: false, // Set the requires level objective statistics input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    isComponentOfBroaderAnnealingAlgorithm: true, // Set the is component of broader annealing algorithm input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    reference: SimulatedAnnealingReferences.SzuHartley1987, // Set the reference input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    scientificScope: // Set the scientific scope input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                        "Implements the inverse-linear temperature law only; full FSA also requires the Cauchy visiting distribution."),

                new SimulatedAnnealingCoolingScheduleDescriptor(
                    SimulatedAnnealingCoolingScheduleIds.Ingber1989,
                    "Ingber very-fast cooling", // Supply this fixed value at argument 2 of SimulatedAnnealingCoolingScheduleDescriptor.
                    SimulatedAnnealingCoolingScheduleKind.IngberVeryFast,
                    typeof(IngberVeryFastCoolingSchedule),
                    isAdaptive: false, // Set the is adaptive input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    requiresLevelObjectiveStatistics: false, // Set the requires level objective statistics input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    isComponentOfBroaderAnnealingAlgorithm: true, // Set the is component of broader annealing algorithm input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    reference: SimulatedAnnealingReferences.Ingber1989, // Set the reference input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    scientificScope: // Set the scientific scope input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                        "Implements T_k=T_0 exp(-c k^(1/D)); full VFSR/ASA includes generating-temperature adaptation and re-annealing."),

                new SimulatedAnnealingCoolingScheduleDescriptor(
                    SimulatedAnnealingCoolingScheduleIds.TsallisStariolo1996,
                    "Tsallis-Stariolo generalized cooling", // Supply this fixed value at argument 2 of SimulatedAnnealingCoolingScheduleDescriptor.
                    SimulatedAnnealingCoolingScheduleKind.TsallisStarioloGeneralized,
                    typeof(TsallisStarioloGeneralizedCoolingSchedule),
                    isAdaptive: false, // Set the is adaptive input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    requiresLevelObjectiveStatistics: false, // Set the requires level objective statistics input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    isComponentOfBroaderAnnealingAlgorithm: true, // Set the is component of broader annealing algorithm input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    reference: SimulatedAnnealingReferences.TsallisStariolo1996, // Set the reference input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    scientificScope: // Set the scientific scope input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                        "Implements the GSA visiting-temperature law; full GSA also changes visiting and acceptance distributions."),

                new SimulatedAnnealingCoolingScheduleDescriptor(
                    SimulatedAnnealingCoolingScheduleIds.AartsVanLaarhoven1985,
                    "Aarts-van Laarhoven statistical cooling", // Supply this fixed value at argument 2 of SimulatedAnnealingCoolingScheduleDescriptor.
                    SimulatedAnnealingCoolingScheduleKind.AartsVanLaarhovenStatistical,
                    typeof(AartsVanLaarhovenStatisticalCoolingSchedule),
                    isAdaptive: true, // Set the is adaptive input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    requiresLevelObjectiveStatistics: true, // Set the requires level objective statistics input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    isComponentOfBroaderAnnealingAlgorithm: false, // Set the is component of broader annealing algorithm input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    reference: SimulatedAnnealingReferences.AartsVanLaarhoven1985, // Set the reference input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    scientificScope: // Set the scientific scope input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                        "Temperature decrement adapts to the empirical objective standard deviation at the current level."),

                new SimulatedAnnealingCoolingScheduleDescriptor(
                    SimulatedAnnealingCoolingScheduleIds.HuangEtAl1986,
                    "Huang-Romeo-Sangiovanni statistical cooling", // Supply this fixed value at argument 2 of SimulatedAnnealingCoolingScheduleDescriptor.
                    SimulatedAnnealingCoolingScheduleKind.HuangStatistical,
                    typeof(HuangStatisticalCoolingSchedule),
                    isAdaptive: true, // Set the is adaptive input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    requiresLevelObjectiveStatistics: true, // Set the requires level objective statistics input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    isComponentOfBroaderAnnealingAlgorithm: true, // Set the is component of broader annealing algorithm input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    reference: SimulatedAnnealingReferences.HuangRomeoSangiovanniVincentelli1986, // Set the reference input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    scientificScope: // Set the scientific scope input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                        "Implements the adaptive temperature decrement; the complete 1986 schedule also adapts Markov-chain length and detects freezing."),

                new SimulatedAnnealingCoolingScheduleDescriptor(
                    SimulatedAnnealingCoolingScheduleIds.TrikiEtAl2005,
                    "Triki-Collette-Siarry adaptive cooling", // Supply this fixed value at argument 2 of SimulatedAnnealingCoolingScheduleDescriptor.
                    SimulatedAnnealingCoolingScheduleKind.TrikiAdaptive,
                    typeof(TrikiAdaptiveCoolingSchedule),
                    isAdaptive: true, // Set the is adaptive input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    requiresLevelObjectiveStatistics: true, // Set the requires level objective statistics input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    isComponentOfBroaderAnnealingAlgorithm: false, // Set the is component of broader annealing algorithm input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    reference: SimulatedAnnealingReferences.TrikiColletteSiarry2005, // Set the reference input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    scientificScope: // Set the scientific scope input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                        "Variance-driven decrement with explicit target mean-objective decrease Delta.")
            }); // Complete the initialized argument before invoking the surrounding operation.

    /// <summary>All cooling schedules known to the catalog, indexed by kind.</summary>
    public static IReadOnlyList<
        SimulatedAnnealingCoolingScheduleDescriptor> All =>
        Entries;

    /// <summary>Looks up a descriptor for a supported cooling schedule.</summary>
    /// <param name="kind">The cooling schedule kind used as the catalog key.</param>
    /// <returns>The matching cooling schedule descriptor.</returns>
    public static SimulatedAnnealingCoolingScheduleDescriptor Get( // Looks up a descriptor for a supported cooling schedule.
        SimulatedAnnealingCoolingScheduleKind kind) // The cooling schedule kind used as the catalog key.
    { // Resolve the requested value from the available inputs and state.
        foreach (SimulatedAnnealingCoolingScheduleDescriptor entry in // Process each entry from the supplied sequence.
                 Entries)
        { // Handle the current entry from the input sequence.
            if (entry.Kind == kind) // Apply the case that requires these values to match.
            { // Resolve this case immediately instead of running the rest of the operation.
                return entry; // Pass the resulting entry back to the caller.
            } // Continue into the remaining work only when this early-return condition does not hold.
        } // Finish the current entry before advancing the sequence.

        throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
            nameof(kind)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
    } // End the lookup after resolving the requested value or its failure path.

    /// <summary>Looks up a descriptor for a supported cooling schedule.</summary>
    /// <param name="id">Stable identifier to look up.</param>
    /// <returns>The matching cooling schedule descriptor.</returns>
    public static SimulatedAnnealingCoolingScheduleDescriptor Get( // Looks up a descriptor for a supported cooling schedule.
        string id) // Stable identifier to look up.
    { // Resolve the requested value from the available inputs and state.
        if (string.IsNullOrWhiteSpace(id)) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "A cooling-schedule ID is required.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(id)); // Use the value computed by nameof as an input to ArgumentException.
        } // Continue into the operation only when the guard permits it.

        foreach (SimulatedAnnealingCoolingScheduleDescriptor entry in // Process each entry from the supplied sequence.
                 Entries)
        { // Handle the current entry from the input sequence.
            if (string.Equals(
                    entry.Id, // Use entry's id as an input to Equals.
                    id,
                    StringComparison.Ordinal)) // Use StringComparison's ordinal as an input to Equals.
            { // Resolve this case immediately instead of running the rest of the operation.
                return entry; // Pass the resulting entry back to the caller.
            } // Continue into the remaining work only when this early-return condition does not hold.
        } // Finish the current entry before advancing the sequence.

        throw new KeyNotFoundException( // Stop this path and report the exception instead of returning a partial result.
            $"Unknown simulated-annealing cooling-schedule ID '{id}'.");
    } // End the lookup after resolving the requested value or its failure path.
} // End the scope of the members that make up SimulatedAnnealingCoolingScheduleCatalog.
