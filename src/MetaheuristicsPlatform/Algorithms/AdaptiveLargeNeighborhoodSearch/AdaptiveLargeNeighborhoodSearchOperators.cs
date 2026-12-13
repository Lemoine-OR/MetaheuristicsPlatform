using MetaheuristicsPlatform.Algorithms.LargeNeighborhoodSearch; // Bring the MetaheuristicsPlatform.Algorithms.LargeNeighborhoodSearch contracts into scope for this file.

namespace MetaheuristicsPlatform.Algorithms.AdaptiveLargeNeighborhoodSearch; // Keep the following types in the MetaheuristicsPlatform.Algorithms.AdaptiveLargeNeighborhoodSearch namespace.

/// <summary>Wraps a named strategy that removes candidate components for subsequent repair.</summary>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
/// <typeparam name="TRemoved">Information removed during destruction and retained for repair.</typeparam>
public sealed class AdaptiveLargeNeighborhoodDestroyOperator<TSolution,TRemoved> // Keep the state and operations for AdaptiveLargeNeighborhoodDestroyOperator together.
{ // Keep the implementation and owned state for AdaptiveLargeNeighborhoodDestroyOperator within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="id">Stable identifier under which the component can be selected.</param>
    /// <param name="operator">Implementation invoked for the registered operation.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public AdaptiveLargeNeighborhoodDestroyOperator( // Initializes the component with the supplied settings.
        string id, // Stable identifier under which the component can be selected.
        ILargeNeighborhoodDestroyOperator<TSolution,TRemoved> @operator) // Implementation invoked for the registered operation.
    { // Establish the initial state of AdaptiveLargeNeighborhoodDestroyOperator.
        if (string.IsNullOrWhiteSpace(id)) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentException("Adaptive LNS destroy-operator ID must be non-empty.", nameof(id)); // Stop this path and report the exception instead of returning a partial result.

        Id = id; // Set the id for later work on this path.
        Operator = @operator ?? throw new ArgumentNullException(nameof(@operator)); // Set the operator for later work on this path.
    } // Complete AdaptiveLargeNeighborhoodDestroyOperator construction after its initialization steps.

    /// <summary>Identifier exposed by the component for lookup and reporting.</summary>
    public string Id { get; } // Identifier exposed by the component for lookup and reporting.
    /// <summary>Operation invoked by the component.</summary>
    public ILargeNeighborhoodDestroyOperator<TSolution,TRemoved> Operator { get; } // Operation invoked by the component.
} // End the scope of the members that make up AdaptiveLargeNeighborhoodDestroyOperator.

/// <summary>Wraps a named strategy that reconstructs a destroyed candidate.</summary>
/// <typeparam name="TSolution">Solution representation used by the search.</typeparam>
/// <typeparam name="TRemoved">Information removed during destruction and retained for repair.</typeparam>
public sealed class AdaptiveLargeNeighborhoodRepairOperator<TSolution,TRemoved> // Keep the state and operations for AdaptiveLargeNeighborhoodRepairOperator together.
{ // Keep the implementation and owned state for AdaptiveLargeNeighborhoodRepairOperator within this type.
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="id">Stable identifier under which the component can be selected.</param>
    /// <param name="operator">Implementation invoked for the registered operation.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public AdaptiveLargeNeighborhoodRepairOperator( // Initializes the component with the supplied settings.
        string id, // Stable identifier under which the component can be selected.
        ILargeNeighborhoodRepairOperator<TSolution,TRemoved> @operator) // Implementation invoked for the registered operation.
    { // Establish the initial state of AdaptiveLargeNeighborhoodRepairOperator.
        if (string.IsNullOrWhiteSpace(id)) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentException("Adaptive LNS repair-operator ID must be non-empty.", nameof(id)); // Stop this path and report the exception instead of returning a partial result.

        Id = id; // Set the id for later work on this path.
        Operator = @operator ?? throw new ArgumentNullException(nameof(@operator)); // Set the operator for later work on this path.
    } // Complete AdaptiveLargeNeighborhoodRepairOperator construction after its initialization steps.

    /// <summary>Identifier exposed by the component for lookup and reporting.</summary>
    public string Id { get; } // Identifier exposed by the component for lookup and reporting.
    /// <summary>Operation invoked by the component.</summary>
    public ILargeNeighborhoodRepairOperator<TSolution,TRemoved> Operator { get; } // Operation invoked by the component.
} // End the scope of the members that make up AdaptiveLargeNeighborhoodRepairOperator.
