using MetaheuristicsPlatform.Algorithms.LargeNeighborhoodSearch;

namespace MetaheuristicsPlatform.Algorithms.AdaptiveLargeNeighborhoodSearch;

public sealed class AdaptiveLargeNeighborhoodDestroyOperator<TSolution,TRemoved>
{
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="id">Stable identifier under which the component can be selected.</param>
    /// <param name="operator">Implementation invoked for the registered operation.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public AdaptiveLargeNeighborhoodDestroyOperator(
        string id,
        ILargeNeighborhoodDestroyOperator<TSolution,TRemoved> @operator)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("Adaptive LNS destroy-operator ID must be non-empty.", nameof(id));

        Id = id;
        Operator = @operator ?? throw new ArgumentNullException(nameof(@operator));
    }

    public string Id { get; }
    public ILargeNeighborhoodDestroyOperator<TSolution,TRemoved> Operator { get; }
}

public sealed class AdaptiveLargeNeighborhoodRepairOperator<TSolution,TRemoved>
{
    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="id">Stable identifier under which the component can be selected.</param>
    /// <param name="operator">Implementation invoked for the registered operation.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    public AdaptiveLargeNeighborhoodRepairOperator(
        string id,
        ILargeNeighborhoodRepairOperator<TSolution,TRemoved> @operator)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentException("Adaptive LNS repair-operator ID must be non-empty.", nameof(id));

        Id = id;
        Operator = @operator ?? throw new ArgumentNullException(nameof(@operator));
    }

    public string Id { get; }
    public ILargeNeighborhoodRepairOperator<TSolution,TRemoved> Operator { get; }
}
