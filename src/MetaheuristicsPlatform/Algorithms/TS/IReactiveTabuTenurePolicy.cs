namespace MetaheuristicsPlatform.Algorithms.TS; // Keep tabu search policies and trajectory implementations in the same family.

/// <summary>
/// Stateful feedback controller for Reactive Tabu Search tenure and escape requests.
/// </summary>
public interface IReactiveTabuTenurePolicy // Define the contract that implementations of IReactiveTabuTenurePolicy must supply.
{ // Keep the implementation and owned state for IReactiveTabuTenurePolicy within this type.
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
} // End the scope of the members that make up IReactiveTabuTenurePolicy.
