using System.Collections.ObjectModel; // Bring the System.Collections.ObjectModel contracts into scope for this file.

namespace MetaheuristicsPlatform.Algorithms.SA; // Keep the following types in the MetaheuristicsPlatform.Algorithms.SA namespace.

/// <summary>
/// Canonical runtime catalog of built-in SA cooling laws.
/// </summary>
public static class SimulatedAnnealingCoolingScheduleCatalog // Keep the state and operations for SimulatedAnnealingCoolingScheduleCatalog together.
{ // Keep the implementation and owned state for SimulatedAnnealingCoolingScheduleCatalog within this type.
    private static readonly ReadOnlyCollection< // Keep the entries as state owned by this type.
        SimulatedAnnealingCoolingScheduleDescriptor> Entries = // Bind ReadOnlyCollection's generic slot 1 to SimulatedAnnealingCoolingScheduleDescriptor.
        Array.AsReadOnly( // Compute entries from the inputs supplied in the following call.
            new[] // Build the sequence from the typed elements supplied below.
            { // List the values in the order expected by the receiving operation.
                new SimulatedAnnealingCoolingScheduleDescriptor( // Set entry 0 in the ordered data supplied by this initializer.
                    SimulatedAnnealingCoolingScheduleIds.Geometric, // Read the geometric value for SimulatedAnnealingCoolingScheduleDescriptor.
                    "Geometric cooling", // Supply this fixed value at argument 2 of SimulatedAnnealingCoolingScheduleDescriptor.
                    SimulatedAnnealingCoolingScheduleKind.Geometric, // Read the geometric value for SimulatedAnnealingCoolingScheduleDescriptor.
                    typeof(GeometricCoolingSchedule), // Supply the SimulatedAnnealingCoolingScheduleDescriptor instance constructed for this argument.
                    isAdaptive: false, // Set the is adaptive input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    requiresLevelObjectiveStatistics: false, // Set the requires level objective statistics input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    isComponentOfBroaderAnnealingAlgorithm: false, // Set the is component of broader annealing algorithm input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    reference: SimulatedAnnealingReferences.KirkpatrickGelattVecchi1983, // Set the reference input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    scientificScope: // Set the scientific scope input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                        "Practical multiplicative baseline T_(k+1)=alpha T_k; no general Hajek-style convergence theorem is claimed for a fixed alpha."), // Include the recorded value in its position in the initialized array.

                new SimulatedAnnealingCoolingScheduleDescriptor( // Set entry 1 in the ordered data supplied by this initializer.
                    SimulatedAnnealingCoolingScheduleIds.LundyMees1986, // Read the lundy mees1986 value for SimulatedAnnealingCoolingScheduleDescriptor.
                    "Lundy-Mees cooling", // Supply this fixed value at argument 2 of SimulatedAnnealingCoolingScheduleDescriptor.
                    SimulatedAnnealingCoolingScheduleKind.LundyMees, // Read the lundy mees value for SimulatedAnnealingCoolingScheduleDescriptor.
                    typeof(LundyMeesCoolingSchedule), // Supply the SimulatedAnnealingCoolingScheduleDescriptor instance constructed for this argument.
                    isAdaptive: false, // Set the is adaptive input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    requiresLevelObjectiveStatistics: false, // Set the requires level objective statistics input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    isComponentOfBroaderAnnealingAlgorithm: false, // Set the is component of broader annealing algorithm input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    reference: SimulatedAnnealingReferences.LundyMees1986, // Set the reference input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    scientificScope: // Set the scientific scope input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                        "Published rational recurrence T_(k+1)=T_k/(1+beta T_k)."), // Include the recorded value in its position in the initialized array.

                new SimulatedAnnealingCoolingScheduleDescriptor( // Set entry 2 in the ordered data supplied by this initializer.
                    SimulatedAnnealingCoolingScheduleIds.Linear, // Read the linear value for SimulatedAnnealingCoolingScheduleDescriptor.
                    "Linear cooling", // Supply this fixed value at argument 2 of SimulatedAnnealingCoolingScheduleDescriptor.
                    SimulatedAnnealingCoolingScheduleKind.Linear, // Read the linear value for SimulatedAnnealingCoolingScheduleDescriptor.
                    typeof(LinearCoolingSchedule), // Supply the SimulatedAnnealingCoolingScheduleDescriptor instance constructed for this argument.
                    isAdaptive: false, // Set the is adaptive input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    requiresLevelObjectiveStatistics: false, // Set the requires level objective statistics input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    isComponentOfBroaderAnnealingAlgorithm: false, // Set the is component of broader annealing algorithm input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    reference: SimulatedAnnealingReferences.StrenskiKirkpatrick1991, // Set the reference input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    scientificScope: // Set the scientific scope input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                        "Classical finite-length additive cooling T_(k+1)=max(0,T_k-beta); no logarithmic asymptotic guarantee is claimed."), // Include the recorded value in its position in the initialized array.

                new SimulatedAnnealingCoolingScheduleDescriptor( // Set entry 3 in the ordered data supplied by this initializer.
                    SimulatedAnnealingCoolingScheduleIds.Hajek1988, // Read the hajek1988 value for SimulatedAnnealingCoolingScheduleDescriptor.
                    "Hajek logarithmic cooling", // Supply this fixed value at argument 2 of SimulatedAnnealingCoolingScheduleDescriptor.
                    SimulatedAnnealingCoolingScheduleKind.HajekLogarithmic, // Read the hajek logarithmic value for SimulatedAnnealingCoolingScheduleDescriptor.
                    typeof(HajekLogarithmicCoolingSchedule), // Supply the SimulatedAnnealingCoolingScheduleDescriptor instance constructed for this argument.
                    isAdaptive: false, // Set the is adaptive input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    requiresLevelObjectiveStatistics: false, // Set the requires level objective statistics input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    isComponentOfBroaderAnnealingAlgorithm: false, // Set the is component of broader annealing algorithm input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    reference: SimulatedAnnealingReferences.Hajek1988, // Set the reference input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    scientificScope: // Set the scientific scope input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                        "Normalized member of the c/log(1+t) family used in Hajek's necessary-and-sufficient convergence analysis."), // Include the recorded value in its position in the initialized array.

                new SimulatedAnnealingCoolingScheduleDescriptor( // Set entry 4 in the ordered data supplied by this initializer.
                    SimulatedAnnealingCoolingScheduleIds.SzuHartley1987, // Read the szu hartley1987 value for SimulatedAnnealingCoolingScheduleDescriptor.
                    "Szu-Hartley fast Cauchy cooling", // Supply this fixed value at argument 2 of SimulatedAnnealingCoolingScheduleDescriptor.
                    SimulatedAnnealingCoolingScheduleKind.SzuHartleyFastCauchy, // Read the szu hartley fast cauchy value for SimulatedAnnealingCoolingScheduleDescriptor.
                    typeof(SzuHartleyFastCauchyCoolingSchedule), // Supply the SimulatedAnnealingCoolingScheduleDescriptor instance constructed for this argument.
                    isAdaptive: false, // Set the is adaptive input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    requiresLevelObjectiveStatistics: false, // Set the requires level objective statistics input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    isComponentOfBroaderAnnealingAlgorithm: true, // Set the is component of broader annealing algorithm input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    reference: SimulatedAnnealingReferences.SzuHartley1987, // Set the reference input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    scientificScope: // Set the scientific scope input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                        "Implements the inverse-linear temperature law only; full FSA also requires the Cauchy visiting distribution."), // Include the recorded value in its position in the initialized array.

                new SimulatedAnnealingCoolingScheduleDescriptor( // Set entry 5 in the ordered data supplied by this initializer.
                    SimulatedAnnealingCoolingScheduleIds.Ingber1989, // Read the ingber1989 value for SimulatedAnnealingCoolingScheduleDescriptor.
                    "Ingber very-fast cooling", // Supply this fixed value at argument 2 of SimulatedAnnealingCoolingScheduleDescriptor.
                    SimulatedAnnealingCoolingScheduleKind.IngberVeryFast, // Read the ingber very fast value for SimulatedAnnealingCoolingScheduleDescriptor.
                    typeof(IngberVeryFastCoolingSchedule), // Supply the SimulatedAnnealingCoolingScheduleDescriptor instance constructed for this argument.
                    isAdaptive: false, // Set the is adaptive input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    requiresLevelObjectiveStatistics: false, // Set the requires level objective statistics input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    isComponentOfBroaderAnnealingAlgorithm: true, // Set the is component of broader annealing algorithm input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    reference: SimulatedAnnealingReferences.Ingber1989, // Set the reference input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    scientificScope: // Set the scientific scope input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                        "Implements T_k=T_0 exp(-c k^(1/D)); full VFSR/ASA includes generating-temperature adaptation and re-annealing."), // Include the recorded value in its position in the initialized array.

                new SimulatedAnnealingCoolingScheduleDescriptor( // Set entry 6 in the ordered data supplied by this initializer.
                    SimulatedAnnealingCoolingScheduleIds.TsallisStariolo1996, // Read the tsallis stariolo1996 value for SimulatedAnnealingCoolingScheduleDescriptor.
                    "Tsallis-Stariolo generalized cooling", // Supply this fixed value at argument 2 of SimulatedAnnealingCoolingScheduleDescriptor.
                    SimulatedAnnealingCoolingScheduleKind.TsallisStarioloGeneralized, // Read the tsallis stariolo generalized value for SimulatedAnnealingCoolingScheduleDescriptor.
                    typeof(TsallisStarioloGeneralizedCoolingSchedule), // Supply the SimulatedAnnealingCoolingScheduleDescriptor instance constructed for this argument.
                    isAdaptive: false, // Set the is adaptive input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    requiresLevelObjectiveStatistics: false, // Set the requires level objective statistics input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    isComponentOfBroaderAnnealingAlgorithm: true, // Set the is component of broader annealing algorithm input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    reference: SimulatedAnnealingReferences.TsallisStariolo1996, // Set the reference input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    scientificScope: // Set the scientific scope input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                        "Implements the GSA visiting-temperature law; full GSA also changes visiting and acceptance distributions."), // Include the recorded value in its position in the initialized array.

                new SimulatedAnnealingCoolingScheduleDescriptor( // Set entry 7 in the ordered data supplied by this initializer.
                    SimulatedAnnealingCoolingScheduleIds.AartsVanLaarhoven1985, // Read the aarts van laarhoven1985 value for SimulatedAnnealingCoolingScheduleDescriptor.
                    "Aarts-van Laarhoven statistical cooling", // Supply this fixed value at argument 2 of SimulatedAnnealingCoolingScheduleDescriptor.
                    SimulatedAnnealingCoolingScheduleKind.AartsVanLaarhovenStatistical, // Read the aarts van laarhoven statistical value for SimulatedAnnealingCoolingScheduleDescriptor.
                    typeof(AartsVanLaarhovenStatisticalCoolingSchedule), // Supply the SimulatedAnnealingCoolingScheduleDescriptor instance constructed for this argument.
                    isAdaptive: true, // Set the is adaptive input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    requiresLevelObjectiveStatistics: true, // Set the requires level objective statistics input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    isComponentOfBroaderAnnealingAlgorithm: false, // Set the is component of broader annealing algorithm input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    reference: SimulatedAnnealingReferences.AartsVanLaarhoven1985, // Set the reference input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    scientificScope: // Set the scientific scope input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                        "Temperature decrement adapts to the empirical objective standard deviation at the current level."), // Include the recorded value in its position in the initialized array.

                new SimulatedAnnealingCoolingScheduleDescriptor( // Set entry 8 in the ordered data supplied by this initializer.
                    SimulatedAnnealingCoolingScheduleIds.HuangEtAl1986, // Read the huang et al1986 value for SimulatedAnnealingCoolingScheduleDescriptor.
                    "Huang-Romeo-Sangiovanni statistical cooling", // Supply this fixed value at argument 2 of SimulatedAnnealingCoolingScheduleDescriptor.
                    SimulatedAnnealingCoolingScheduleKind.HuangStatistical, // Read the huang statistical value for SimulatedAnnealingCoolingScheduleDescriptor.
                    typeof(HuangStatisticalCoolingSchedule), // Supply the SimulatedAnnealingCoolingScheduleDescriptor instance constructed for this argument.
                    isAdaptive: true, // Set the is adaptive input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    requiresLevelObjectiveStatistics: true, // Set the requires level objective statistics input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    isComponentOfBroaderAnnealingAlgorithm: true, // Set the is component of broader annealing algorithm input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    reference: SimulatedAnnealingReferences.HuangRomeoSangiovanniVincentelli1986, // Set the reference input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    scientificScope: // Set the scientific scope input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                        "Implements the adaptive temperature decrement; the complete 1986 schedule also adapts Markov-chain length and detects freezing."), // Include the recorded value in its position in the initialized array.

                new SimulatedAnnealingCoolingScheduleDescriptor( // Set entry 9 in the ordered data supplied by this initializer.
                    SimulatedAnnealingCoolingScheduleIds.TrikiEtAl2005, // Read the triki et al2005 value for SimulatedAnnealingCoolingScheduleDescriptor.
                    "Triki-Collette-Siarry adaptive cooling", // Supply this fixed value at argument 2 of SimulatedAnnealingCoolingScheduleDescriptor.
                    SimulatedAnnealingCoolingScheduleKind.TrikiAdaptive, // Read the triki adaptive value for SimulatedAnnealingCoolingScheduleDescriptor.
                    typeof(TrikiAdaptiveCoolingSchedule), // Supply the SimulatedAnnealingCoolingScheduleDescriptor instance constructed for this argument.
                    isAdaptive: true, // Set the is adaptive input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    requiresLevelObjectiveStatistics: true, // Set the requires level objective statistics input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    isComponentOfBroaderAnnealingAlgorithm: false, // Set the is component of broader annealing algorithm input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    reference: SimulatedAnnealingReferences.TrikiColletteSiarry2005, // Set the reference input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                    scientificScope: // Set the scientific scope input explicitly for SimulatedAnnealingCoolingScheduleDescriptor.
                        "Variance-driven decrement with explicit target mean-objective decrease Delta.") // Finish passing the inputs required by this operation.
            }); // Complete the initialized argument before invoking the surrounding operation.

    /// <summary>All cooling schedules known to the catalog, indexed by kind.</summary>
    public static IReadOnlyList< // Expose the all through this member.
        SimulatedAnnealingCoolingScheduleDescriptor> All => // Bind IReadOnlyList's generic slot 1 to SimulatedAnnealingCoolingScheduleDescriptor.
        Entries; // Resolve the value returned as the all.

    /// <summary>Looks up a descriptor for a supported cooling schedule.</summary>
    /// <param name="kind">The cooling schedule kind used as the catalog key.</param>
    /// <returns>The matching cooling schedule descriptor.</returns>
    public static SimulatedAnnealingCoolingScheduleDescriptor Get( // Looks up a descriptor for a supported cooling schedule.
        SimulatedAnnealingCoolingScheduleKind kind) // The cooling schedule kind used as the catalog key.
    { // Resolve the requested value from the available inputs and state.
        foreach (SimulatedAnnealingCoolingScheduleDescriptor entry in // Process each entry from the supplied sequence.
                 Entries) // Finish specifying the input sequence before processing its entries.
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
                 Entries) // Finish specifying the input sequence before processing its entries.
        { // Handle the current entry from the input sequence.
            if (string.Equals( // Use the predicate's outcome to decide whether to enter the guarded work.
                    entry.Id, // Use entry's id as an input to Equals.
                    id, // Supply id as input 2 to Equals.
                    StringComparison.Ordinal)) // Use StringComparison's ordinal as an input to Equals.
            { // Resolve this case immediately instead of running the rest of the operation.
                return entry; // Pass the resulting entry back to the caller.
            } // Continue into the remaining work only when this early-return condition does not hold.
        } // Finish the current entry before advancing the sequence.

        throw new KeyNotFoundException( // Stop this path and report the exception instead of returning a partial result.
            $"Unknown simulated-annealing cooling-schedule ID '{id}'."); // Report the diagnostic that identifies why this path cannot proceed.
    } // End the lookup after resolving the requested value or its failure path.
} // End the scope of the members that make up SimulatedAnnealingCoolingScheduleCatalog.
