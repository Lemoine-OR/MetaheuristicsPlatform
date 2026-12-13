namespace MetaheuristicsPlatform.Algorithms.CMAES;

/// <summary>Restart regime exposed through the common algorithm state.</summary>
public enum RestartCmaEsRegime // Restart regime exposed through the common algorithm state.
{ // Group the supported values of RestartCmaEsRegime.
    /// <summary>Uses the initial population regime before a restart.</summary>
    Initial = 0, // Uses the initial population regime before a restart.
    /// <summary>Uses the large-population restart regime.</summary>
    LargePopulation = 1, // Uses the large-population restart regime.
    /// <summary>Uses the small-population restart regime.</summary>
    SmallPopulation = 2 // Uses the small-population restart regime.
} // Close the set of named values used by this enumeration.

/// <summary>Observable state shared by IPOP-CMA-ES and BIPOP-CMA-ES.</summary>
public sealed record RestartCmaEsState(
    int RestartIndex, // Use the caller's restart index to scope this operation.
    RestartCmaEsRegime Regime,
    int GenerationInRestart,
    int PopulationSize, // Use the caller's population size to scope this operation.
    int ParentCount, // Use the caller's parent count to scope this operation.
    double StepSize, // Use the caller's step size to scope this operation.
    double ConditionNumberEstimate,
    long LargePopulationEvaluationBudget,
    long SmallPopulationEvaluationBudget,
    double? GenerationBestFitness);
