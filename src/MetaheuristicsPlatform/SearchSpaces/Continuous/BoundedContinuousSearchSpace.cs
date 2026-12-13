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
        {
            throw new ArgumentException("At least one dimension is required.", nameof(lowerBounds));
        }

        if (lowerBounds.Count != upperBounds.Count)
        {
            throw new ArgumentException("Lower and upper bounds must have the same dimension.");
        }

        _lowerBounds = new double[lowerBounds.Count];
        _upperBounds = new double[upperBounds.Count];

        for (int i = 0; i < lowerBounds.Count; i++)
        { // Process the current item selected by the i index.
            double lower = lowerBounds[i];
            double upper = upperBounds[i];

            if (!double.IsFinite(lower))
            {
                throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                    nameof(lowerBounds),
                    $"Lower bound at dimension {i} must be finite.");
            }

            if (!double.IsFinite(upper))
            {
                throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                    nameof(upperBounds),
                    $"Upper bound at dimension {i} must be finite.");
            }

            if (lower >= upper)
            {
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    $"Lower bound must be strictly smaller than upper bound at dimension {i}.");
            }

            double width = upper - lower;
            if (!double.IsFinite(width))
            {
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    $"The interval width at dimension {i} must be finite.");
            }

            _lowerBounds[i] = lower;
            _upperBounds[i] = upper;
        } // Finish the current indexed update before advancing i.
    } // Complete BoundedContinuousSearchSpace construction after its initialization steps.

    /// <summary>Creates a search space using the same bounds in every dimension.</summary>
    public static BoundedContinuousSearchSpace Uniform( // Creates a search space using the same bounds in every dimension.
        int dimension,
        double lowerBound,
        double upperBound)
    {
        if (dimension <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(dimension));
        }

        double[] lower = new double[dimension];
        double[] upper = new double[dimension];
        Array.Fill(lower, lowerBound);
        Array.Fill(upper, upperBound);

        return new BoundedContinuousSearchSpace(lower, upper);
    }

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
            double lower = _lowerBounds[i];
            double upper = _upperBounds[i];
            destination[i] = lower + ((upper - lower) * random.NextDouble());
        } // Finish the current indexed update before advancing i.
    } // End the sampling operation with the resulting value or output slots.

    /// <inheritdoc />
    public bool Contains(ReadOnlySpan<double> position)
    {
        if (position.Length != _lowerBounds.Length)
        {
            return false;
        }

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
    }

    /// <inheritdoc />
    public void Clamp(Span<double> position)
    {
        ValidateDimension(position.Length, nameof(position));

        for (int i = 0; i < _lowerBounds.Length; i++) // Visit each element of _lowerBounds in index order.
        { // Process the current item selected by the i index.
            double value = position[i];

            if (double.IsNaN(value))
            {
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    $"Position contains NaN at dimension {i}.",
                    nameof(position));
            }

            position[i] = Math.Clamp(value, _lowerBounds[i], _upperBounds[i]);
        } // Finish the current indexed update before advancing i.
    }

    private void ValidateDimension(int dimension, string parameterName)
    { // Check the preconditions handled by ValidateDimension.
        if (dimension != _lowerBounds.Length)
        {
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                $"Expected dimension {_lowerBounds.Length}, received {dimension}.",
                parameterName);
        }
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up BoundedContinuousSearchSpace.