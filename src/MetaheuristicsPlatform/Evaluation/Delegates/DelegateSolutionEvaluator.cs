namespace MetaheuristicsPlatform.Evaluation.Delegates;

public sealed class DelegateSolutionEvaluator<TSolution> :
    ISolutionEvaluator<TSolution>
{
    private readonly SolutionEvaluatorDelegate<TSolution> _evaluate;

    public DelegateSolutionEvaluator(
        SolutionEvaluatorDelegate<TSolution> evaluate)
    {
        _evaluate =
            evaluate ??
            throw new ArgumentNullException(
                nameof(evaluate));
    }

    /// <summary>Obtains the objective value for one decoded solution.</summary>
    /// <param name="solution">Problem solution to evaluate.</param>
    /// <param name="cancellationToken">Token the objective evaluation can observe.</param>
    /// <returns>The solution's objective value.</returns>
    public double Evaluate(
        TSolution solution,
        CancellationToken cancellationToken = default) =>
        _evaluate(
            solution,
            cancellationToken);
}