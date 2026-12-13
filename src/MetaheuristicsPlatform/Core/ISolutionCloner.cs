namespace MetaheuristicsPlatform.Core; // Keep the following types in the MetaheuristicsPlatform.Core namespace.

/// <summary>
/// Creates a stable snapshot of a candidate when it becomes the best-so-far solution.
/// </summary>
/// <typeparam name="TSolution">Solution representation.</typeparam>
public interface ISolutionCloner<TSolution> // Define the contract that implementations of ISolutionCloner must supply.
{ // Keep the implementation and owned state for ISolutionCloner within this type.
    /// <summary>Creates an independent or immutable snapshot of <paramref name="solution"/>.</summary>
    TSolution Clone(TSolution solution); // Expose the result of clone through the TSolution contract.
} // End the scope of the members that make up ISolutionCloner.

/// <summary>
/// Uses identity as the snapshot operation. This is safe only for immutable solution representations.
/// </summary>
/// <typeparam name="TSolution">Immutable solution representation.</typeparam>
public sealed class ImmutableSolutionCloner<TSolution> : ISolutionCloner<TSolution> // Provide the ISolutionCloner<TSolution> contract through ImmutableSolutionCloner.
{ // Keep the implementation and owned state for ImmutableSolutionCloner within this type.
    /// <inheritdoc />
    public TSolution Clone(TSolution solution) => solution; // Expose the result of clone through the TSolution contract.
} // End the scope of the members that make up ImmutableSolutionCloner.

/// <summary>
/// Adapts a cloning delegate to <see cref="ISolutionCloner{TSolution}"/>.
/// </summary>
/// <typeparam name="TSolution">Solution representation.</typeparam>
public sealed class DelegateSolutionCloner<TSolution> : ISolutionCloner<TSolution> // Provide the ISolutionCloner<TSolution> contract through DelegateSolutionCloner.
{ // Keep the implementation and owned state for DelegateSolutionCloner within this type.
    private readonly Func<TSolution, TSolution> _clone; // Keep the clone as state owned by this type.

    /// <summary>Initializes the cloner.</summary>
    public DelegateSolutionCloner(Func<TSolution, TSolution> clone) // Initializes the cloner.
    { // Establish the initial state of DelegateSolutionCloner.
        _clone = clone ?? throw new ArgumentNullException(nameof(clone)); // Set the clone for later work on this path.
    } // Complete DelegateSolutionCloner construction after its initialization steps.

    /// <inheritdoc />
    public TSolution Clone(TSolution solution) => _clone(solution); // Expose the result of clone through the TSolution contract.
} // End the scope of the members that make up DelegateSolutionCloner.