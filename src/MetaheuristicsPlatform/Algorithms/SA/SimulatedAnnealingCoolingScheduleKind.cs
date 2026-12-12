namespace MetaheuristicsPlatform.Algorithms.SA; // Group the catalog choices with the annealing engine that consumes them.

/// <summary>
/// Built-in simulated-annealing cooling laws.
/// Existing numeric values are preserved for backward compatibility.
/// </summary>
public enum SimulatedAnnealingCoolingScheduleKind // Expose the built-in cooling laws as a strongly typed configuration choice.
{ // Keep the published numeric values explicit for persisted settings.
    /// <summary>Multiplies the current temperature by a fixed fraction.</summary>
    Geometric = 0, // Preserve the identifier for fixed-ratio cooling.
    /// <summary>Applies the Lundy–Mees rational temperature update.</summary>
    LundyMees = 1, // Preserve the identifier for the Lundy–Mees update.
    /// <summary>Subtracts a fixed temperature decrement.</summary>
    Linear = 2, // Preserve the identifier for fixed-decrement cooling.
    /// <summary>Uses the catalog's logarithmic temperature schedule.</summary>
    HajekLogarithmic = 3, // Preserve the identifier for logarithmic cooling.
    /// <summary>Uses the Szu–Hartley fast cooling law.</summary>
    SzuHartleyFastCauchy = 4, // Preserve the identifier for the Szu–Hartley fast schedule.
    /// <summary>Uses Ingber's dimension-dependent temperature law.</summary>
    IngberVeryFast = 5, // Preserve the identifier for Ingber's very-fast law.
    /// <summary>Uses the generalized Tsallis–Stariolo temperature law.</summary>
    TsallisStarioloGeneralized = 6, // Preserve the identifier for the generalized temperature law.
    /// <summary>Uses the catalog's Aarts–van Laarhoven statistical update.</summary>
    AartsVanLaarhovenStatistical = 7, // Preserve the identifier for the Aarts–van Laarhoven statistical component.
    /// <summary>Uses the catalog's Huang statistical cooling update.</summary>
    HuangStatistical = 8, // Preserve the identifier for the Huang statistical component.
    /// <summary>Uses the catalog's Triki adaptive cooling update.</summary>
    TrikiAdaptive = 9 // Preserve the identifier for the Triki adaptive component.
} // The choice describes the cooling law applied by the optimizer.
