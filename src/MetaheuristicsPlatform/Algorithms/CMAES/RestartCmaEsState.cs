namespace MetaheuristicsPlatform.Algorithms.CMAES; // Keep the following types in the MetaheuristicsPlatform.Algorithms.CMAES namespace.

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
public sealed record RestartCmaEsState( // Keep the supplied values together in the RestartCmaEsState record.
    int RestartIndex, // Use the caller's restart index to scope this operation.
    RestartCmaEsRegime Regime, // Receive the regime through the RestartCmaEsRegime contract.
    int GenerationInRestart, // Receive the generation in restart through the int contract.
    int PopulationSize, // Use the caller's population size to scope this operation.
    int ParentCount, // Use the caller's parent count to scope this operation.
    double StepSize, // Use the caller's step size to scope this operation.
    double ConditionNumberEstimate, // Receive the condition number estimate through the double contract.
    long LargePopulationEvaluationBudget, // Receive the large population evaluation budget through the long contract.
    long SmallPopulationEvaluationBudget, // Receive the small population evaluation budget through the long contract.
    double? GenerationBestFitness); // Receive the generation best fitness through the double? contract.
