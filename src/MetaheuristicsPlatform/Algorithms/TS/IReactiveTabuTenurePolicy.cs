namespace MetaheuristicsPlatform.Algorithms.TS;

/// <summary>
/// Stateful feedback controller for Reactive Tabu Search tenure and escape requests.
/// </summary>
public interface IReactiveTabuTenurePolicy
{
    /// <summary>Tabu tenure currently used by the policy.</summary>
    int CurrentTenure { get; } // Tabu tenure currently used by the policy.
    /// <summary>Moving estimate of the length of repetition cycles.</summary>
    double MovingAverageCycleLength { get; } // Moving estimate of the length of repetition cycles.
    /// <summary>Number of previously visited configurations detected by the policy.</summary>
    long RepetitionsObserved { get; } // Number of previously visited configurations detected by the policy.

    /// <summary>Processes the current trajectory observation under the reactive policy.</summary>
    /// <param name="context">Search state used by this operation.</param>
    /// <returns>The tenure and any diversification request.</returns>
    ReactiveTabuReaction Observe( // Processes the current trajectory observation under the reactive policy.
        in ReactiveTabuTenureContext context); // Search state used by this operation.

    /// <summary>Informs the tenure policy that diversification has been acknowledged.</summary>
    void AcknowledgeDiversification(); // Informs the tenure policy that diversification has been acknowledged.
}
