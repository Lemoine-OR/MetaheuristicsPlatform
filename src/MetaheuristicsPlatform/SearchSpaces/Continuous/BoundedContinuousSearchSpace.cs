using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.SearchSpaces.Continuous;

/// <summary>
/// Immutable box-constrained continuous search space.
/// </summary>
public sealed class BoundedContinuousSearchSpace : IBoundedContinuousSearchSpace
{ // Keep the implementation and owned state for BoundedContinuousSearchSpace within this type.
    private readonly double[] _lowerBounds;
    private readonly double[] _upperBounds;

    /// <summary>
    /// Initializes a bounded continuous search space from component-wise bounds.
    /// Defensive copies are created.
    /// </summary>
    public BoundedContinuousSearchSpace(
        IReadOnlyList<double> lowerBounds,
        IReadOnlyList<double> upperBounds)
    { // Establish the initial state of BoundedContinuousSearchSpace.
        ArgumentNullException.ThrowIfNull(lowerBounds);
        ArgumentNullException.ThrowIfNull(upperBounds);

        if (lowerBounds.Count == 0)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException("At least one dimension is required.", nameof(lowerBounds));
        } // Continue into the operation only when the guard permits it.

        if (lowerBounds.Count != upperBounds.Count)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException("Lower and upper bounds must have the same dimension.");
        } // Continue into the operation only when the guard permits it.

        _lowerBounds = new double[lowerBounds.Count];
        _upperBounds = new double[upperBounds.Count];

        for (int i = 0; i < lowerBounds.Count; i++)
        { // Process the current item selected by the i index.
            double lower = lowerBounds[i]; // Read the lower bound from the relevant indexed position.
            double upper = upperBounds[i]; // Read the upper bound from the relevant indexed position.

            if (!double.IsFinite(lower))
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                    nameof(lowerBounds),
                    $"Lower bound at dimension {i} must be finite.");
            } // Keep the validation failure inside the guard condition.

            if (!double.IsFinite(upper))
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                    nameof(upperBounds),
                    $"Upper bound at dimension {i} must be finite.");
            } // Keep the validation failure inside the guard condition.

            if (lower >= upper)
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    $"Lower bound must be strictly smaller than upper bound at dimension {i}.");
            } // Continue into the operation only when the guard permits it.

            double width = upper - lower;
            if (!double.IsFinite(width))
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    $"The interval width at dimension {i} must be finite.");
            } // Keep the validation failure inside the guard condition.

            _lowerBounds[i] = lower; // Store this step's value in the selected entry of _lowerBounds.
            _upperBounds[i] = upper; // Store this step's value in the selected entry of _upperBounds.
        } // Finish the current indexed update before advancing i.
    } // Complete BoundedContinuousSearchSpace construction after its initialization steps.

    /// <summary>Creates a search space using the same bounds in every dimension.</summary>
    public static BoundedContinuousSearchSpace Uniform( // Creates a search space using the same bounds in every dimension.
        int dimension, // Use the coordinate count of the representation processed by this operation.
        double lowerBound, // Use the lower bound supplied by the caller.
        double upperBound) // Use the upper bound supplied by the caller.
    { // Prepare the local state needed to produce the result of Uniform.
        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(dimension));
        } // Continue into the operation only when the guard permits it.

        double[] lower = new double[dimension]; // Allocate storage for the lower bound before filling its entries.
        double[] upper = new double[dimension]; // Allocate storage for the upper bound before filling its entries.
        Array.Fill(lower, lowerBound);
        Array.Fill(upper, upperBound);

        return new BoundedContinuousSearchSpace(lower, upper); // Package this path's result using BoundedContinuousSearchSpace.
    } // End Uniform after resolving its result or failure path.

    /// <inheritdoc />
    public int Dimension => _lowerBounds.Length;

    /// <inheritdoc />
    public ReadOnlySpan<double> LowerBounds => _lowerBounds;

    /// <inheritdoc />
    public ReadOnlySpan<double> UpperBounds => _upperBounds;

    /// <inheritdoc />
    public void Sample(IRandomSource random, Span<double> destination)
    { // Draw the values required by the sampling operation.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.
        ValidateDimension(destination.Length, nameof(destination));

        for (int i = 0; i < _lowerBounds.Length; i++) // Visit each element of _lowerBounds in index order.
        { // Process the current item selected by the i index.
            double lower = _lowerBounds[i]; // Read the lower bound from the relevant indexed position.
            double upper = _upperBounds[i]; // Read the upper bound from the relevant indexed position.
            destination[i] = lower + ((upper - lower) * random.NextDouble()); // Store this step's value in the selected entry of destination.
        } // Finish the current indexed update before advancing i.
    } // End the sampling operation with the resulting value or output slots.

    /// <inheritdoc />
    public bool Contains(ReadOnlySpan<double> position)
    { // Prepare the local state needed to produce the result of Contains.
        if (position.Length != _lowerBounds.Length)
        { // Apply the case selected by the size of the inputs or current state.
            return false; // Report that the tested input shape does not satisfy this predicate.
        } // Finish processing the size-dependent case.

        for (int i = 0; i < _lowerBounds.Length; i++) // Visit each element of _lowerBounds in index order.
        { // Process the current item selected by the i index.
            double value = position[i];
            if (double.IsNaN(value) ||
                value < _lowerBounds[i] ||
                value > _upperBounds[i])
            {
                return false;
            }
        } // Finish the current indexed update before advancing i.

        return true;
    } // End Contains after resolving its result or failure path.

    /// <inheritdoc />
    public void Clamp(Span<double> position)
    { // Limit intermediate state for Clamp to the current operation.
        ValidateDimension(position.Length, nameof(position));

        for (int i = 0; i < _lowerBounds.Length; i++) // Visit each element of _lowerBounds in index order.
        { // Process the current item selected by the i index.
            double value = position[i];

            if (double.IsNaN(value))
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    $"Position contains NaN at dimension {i}.",
                    nameof(position));
            } // Continue into the operation only when the guard permits it.

            position[i] = Math.Clamp(value, _lowerBounds[i], _upperBounds[i]); // Store this step's value in the selected entry of position.
        } // Finish the current indexed update before advancing i.
    } // Return control to the caller after Clamp completes.

    private void ValidateDimension(int dimension, string parameterName)
    { // Check the preconditions handled by ValidateDimension.
        if (dimension != _lowerBounds.Length)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                $"Expected dimension {_lowerBounds.Length}, received {dimension}.",
                parameterName);
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up BoundedContinuousSearchSpace.