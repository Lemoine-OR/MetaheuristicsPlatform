namespace MetaheuristicsPlatform.Evaluation.Instrumentation; // Keep the following types in the MetaheuristicsPlatform.Evaluation.Instrumentation namespace.

/// <summary>
/// Optional sink for evaluation-pipeline performance measurements.
/// </summary>
public interface IEvaluationPipelineMetricsSink // Define the contract that implementations of IEvaluationPipelineMetricsSink must supply.
{ // Keep the implementation and owned state for IEvaluationPipelineMetricsSink within this type.
    /// <summary>Records measurements associated with a completed evaluation.</summary>
    /// <param name="measurement">Measurements captured for one evaluation.</param>
    void RecordEvaluation( // Records measurements associated with a completed evaluation.
        in EvaluationPipelineMeasurement measurement); // Measurements captured for one evaluation.

    /// <summary>Records a request that reused an evaluation cache entry.</summary>
    void RecordCacheHit(); // Records a request that reused an evaluation cache entry.

    /// <summary>Records a request that required new cached evaluation work.</summary>
    void RecordCacheMiss(); // Records a request that required new cached evaluation work.
} // End the scope of the members that make up IEvaluationPipelineMetricsSink.