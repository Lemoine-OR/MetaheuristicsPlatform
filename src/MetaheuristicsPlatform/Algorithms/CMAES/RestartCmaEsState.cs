namespace MetaheuristicsPlatform.Algorithms.CMAES;

/// <summary>Restart regime exposed through the common algorithm state.</summary>
public enum RestartCmaEsRegime
{
    /// <summary>Uses the initial population regime before a restart.</summary>
    Initial = 0,
    /// <summary>Uses the large-population restart regime.</summary>
    LargePopulation = 1,
    /// <summary>Uses the small-population restart regime.</summary>
    SmallPopulation = 2
}

/// <summary>Observable state shared by IPOP-CMA-ES and BIPOP-CMA-ES.</summary>
public sealed record RestartCmaEsState(
    int RestartIndex,
    RestartCmaEsRegime Regime,
    int GenerationInRestart,
    int PopulationSize,
    int ParentCount,
    double StepSize,
    double ConditionNumberEstimate,
    long LargePopulationEvaluationBudget,
    long SmallPopulationEvaluationBudget,
    double? GenerationBestFitness);
