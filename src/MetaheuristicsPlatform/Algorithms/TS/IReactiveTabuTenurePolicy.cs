namespace MetaheuristicsPlatform.Algorithms.TS;

/// <summary>
/// Stateful feedback controller for Reactive Tabu Search tenure and escape requests.
/// </summary>
public interface IReactiveTabuTenurePolicy
{
    /// <summary>Tabu tenure currently used by the policy.</summary>
    int CurrentTenure { get; }
    /// <summary>Moving estimate of the length of repetition cycles.</summary>
    double MovingAverageCycleLength { get; }
    /// <summary>Number of previously visited configurations detected by the policy.</summary>
    long RepetitionsObserved { get; }

    ReactiveTabuReaction Observe(
        in ReactiveTabuTenureContext context);

    void AcknowledgeDiversification();
}
