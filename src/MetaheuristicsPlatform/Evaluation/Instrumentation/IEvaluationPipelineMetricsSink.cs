namespace MetaheuristicsPlatform.Evaluation.Instrumentation;

/// <summary>
/// Optional sink for evaluation-pipeline performance measurements.
/// </summary>
public interface IEvaluationPipelineMetricsSink
{
    /// <summary>Records measurements associated with a completed evaluation.</summary>
    /// <param name="measurement">Measurements captured for one evaluation.</param>
    void RecordEvaluation(
        in EvaluationPipelineMeasurement measurement);

    /// <summary>Records a request that reused an evaluation cache entry.</summary>
    void RecordCacheHit();

    /// <summary>Records a request that required new cached evaluation work.</summary>
    void RecordCacheMiss();
}