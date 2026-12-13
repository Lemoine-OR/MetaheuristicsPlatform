using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.SearchSpaces.Continuous; // Keep the following types in the MetaheuristicsPlatform.SearchSpaces.Continuous namespace.

/// <summary>
/// Defines a finite-dimensional continuous box-constrained search space.
/// </summary>
public interface IBoundedContinuousSearchSpace // Define the contract that implementations of IBoundedContinuousSearchSpace must supply.
{ // Keep the implementation and owned state for IBoundedContinuousSearchSpace within this type.
    /// <summary>Gets the number of decision variables.</summary>
    int Dimension { get; } // Gets the number of decision variables.

    /// <summary>Gets lower bounds in variable order.</summary>
    ReadOnlySpan<double> LowerBounds { get; } // Gets lower bounds in variable order.

    /// <summary>Gets upper bounds in variable order.</summary>
    ReadOnlySpan<double> UpperBounds { get; } // Gets upper bounds in variable order.

    /// <summary>Samples one uniformly distributed point inside the box.</summary>
    void Sample(IRandomSource random, Span<double> destination); // Samples one uniformly distributed point inside the box.

    /// <summary>Returns whether a position belongs to the bounded search space.</summary>
    bool Contains(ReadOnlySpan<double> position); // Returns whether a position belongs to the bounded search space.

    /// <summary>Clamps a position component-wise to the box bounds.</summary>
    void Clamp(Span<double> position); // Clamps a position component-wise to the box bounds.
} // End the scope of the members that make up IBoundedContinuousSearchSpace.