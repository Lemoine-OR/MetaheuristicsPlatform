using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.SearchSpaces.Continuous; // Keep the following types in the MetaheuristicsPlatform.SearchSpaces.Continuous namespace.

/// <summary>
/// Immutable box-constrained continuous search space.
/// </summary>
public sealed class BoundedContinuousSearchSpace : IBoundedContinuousSearchSpace // Provide the IBoundedContinuousSearchSpace contract through BoundedContinuousSearchSpace.
{ // Keep the implementation and owned state for BoundedContinuousSearchSpace within this type.
    private readonly double[] _lowerBounds; // Keep the lower bounds as state owned by this type.
    private readonly double[] _upperBounds; // Keep the upper bounds as state owned by this type.

    /// <summary>
    /// Initializes a bounded continuous search space from component-wise bounds.
    /// Defensive copies are created.
    /// </summary>
    public BoundedContinuousSearchSpace( // Initialize a BoundedContinuousSearchSpace with the state supplied by its caller.
        IReadOnlyList<double> lowerBounds, // Receive the lower bounds through the IReadOnlyList<double> contract.
        IReadOnlyList<double> upperBounds) // Receive the upper bounds through the IReadOnlyList<double> contract.
    { // Establish the initial state of BoundedContinuousSearchSpace.
        ArgumentNullException.ThrowIfNull(lowerBounds); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(upperBounds); // Apply the ThrowIfNull guard before using the current inputs.

        if (lowerBounds.Count == 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException("At least one dimension is required.", nameof(lowerBounds)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        if (lowerBounds.Count != upperBounds.Count) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException("Lower and upper bounds must have the same dimension."); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        _lowerBounds = new double[lowerBounds.Count]; // Set the lower bounds for later work on this path.
        _upperBounds = new double[upperBounds.Count]; // Set the upper bounds for later work on this path.

        for (int i = 0; i < lowerBounds.Count; i++) // Process the indexed range using i to select the current entry.
        { // Process the current item selected by the i index.
            double lower = lowerBounds[i]; // Read the lower bound from the relevant indexed position.
            double upper = upperBounds[i]; // Read the upper bound from the relevant indexed position.

            if (!double.IsFinite(lower)) // Reject the invalid input or state before the remaining operation can use it.
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                    nameof(lowerBounds), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                    $"Lower bound at dimension {i} must be finite."); // Report the diagnostic that identifies why this path cannot proceed.
            } // Keep the validation failure inside the guard condition.

            if (!double.IsFinite(upper)) // Reject the invalid input or state before the remaining operation can use it.
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                    nameof(upperBounds), // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
                    $"Upper bound at dimension {i} must be finite."); // Report the diagnostic that identifies why this path cannot proceed.
            } // Keep the validation failure inside the guard condition.

            if (lower >= upper) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    $"Lower bound must be strictly smaller than upper bound at dimension {i}."); // Report the diagnostic that identifies why this path cannot proceed.
            } // Continue into the operation only when the guard permits it.

            double width = upper - lower; // Keep the width local to the operation that uses it below.
            if (!double.IsFinite(width)) // Reject the invalid input or state before the remaining operation can use it.
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    $"The interval width at dimension {i} must be finite."); // Report the diagnostic that identifies why this path cannot proceed.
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
            throw new ArgumentOutOfRangeException(nameof(dimension)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.

        double[] lower = new double[dimension]; // Allocate storage for the lower bound before filling its entries.
        double[] upper = new double[dimension]; // Allocate storage for the upper bound before filling its entries.
        Array.Fill(lower, lowerBound); // Initialize the selected region with a uniform value.
        Array.Fill(upper, upperBound); // Initialize the selected region with a uniform value.

        return new BoundedContinuousSearchSpace(lower, upper); // Package this path's result using BoundedContinuousSearchSpace.
    } // End Uniform after resolving its result or failure path.

    /// <inheritdoc />
    public int Dimension => _lowerBounds.Length; // Expose the dimension through this member.

    /// <inheritdoc />
    public ReadOnlySpan<double> LowerBounds => _lowerBounds; // Expose the lower bounds through this member.

    /// <inheritdoc />
    public ReadOnlySpan<double> UpperBounds => _upperBounds; // Expose the upper bounds through this member.

    /// <inheritdoc />
    public void Sample(IRandomSource random, Span<double> destination) // Perform sample using the supplied inputs.
    { // Draw the values required by the sampling operation.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.
        ValidateDimension(destination.Length, nameof(destination)); // Check the preconditions enforced by ValidateDimension before continuing.

        for (int i = 0; i < _lowerBounds.Length; i++) // Visit each element of _lowerBounds in index order.
        { // Process the current item selected by the i index.
            double lower = _lowerBounds[i]; // Read the lower bound from the relevant indexed position.
            double upper = _upperBounds[i]; // Read the upper bound from the relevant indexed position.
            destination[i] = lower + ((upper - lower) * random.NextDouble()); // Store this step's value in the selected entry of destination.
        } // Finish the current indexed update before advancing i.
    } // End the sampling operation with the resulting value or output slots.

    /// <inheritdoc />
    public bool Contains(ReadOnlySpan<double> position) // Expose the result of contains through the bool contract.
    { // Prepare the local state needed to produce the result of Contains.
        if (position.Length != _lowerBounds.Length) // Handle the case where the compared values differ.
        { // Apply the case selected by the size of the inputs or current state.
            return false; // Report that the tested input shape does not satisfy this predicate.
        } // Finish processing the size-dependent case.

        for (int i = 0; i < _lowerBounds.Length; i++) // Visit each element of _lowerBounds in index order.
        { // Process the current item selected by the i index.
            double value = position[i]; // Keep the value local to the operation that uses it below.
            if (double.IsNaN(value) || // Take this branch when any of the stated alternatives holds.
                value < _lowerBounds[i] || // Allow this condition as an alternative to the preceding predicate.
                value > _upperBounds[i]) // Allow this final alternative to satisfy the branch condition.
            { // Resolve this case immediately instead of running the rest of the operation.
                return false; // Report the negative outcome for this path.
            } // Continue into the remaining work only when this early-return condition does not hold.
        } // Finish the current indexed update before advancing i.

        return true; // Report the affirmative outcome for this path.
    } // End Contains after resolving its result or failure path.

    /// <inheritdoc />
    public void Clamp(Span<double> position) // Perform clamp using the supplied inputs.
    { // Limit intermediate state for Clamp to the current operation.
        ValidateDimension(position.Length, nameof(position)); // Check the preconditions enforced by ValidateDimension before continuing.

        for (int i = 0; i < _lowerBounds.Length; i++) // Visit each element of _lowerBounds in index order.
        { // Process the current item selected by the i index.
            double value = position[i]; // Keep the value local to the operation that uses it below.

            if (double.IsNaN(value)) // Reject the invalid input or state before the remaining operation can use it.
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new ArgumentException( // Fail before using arguments that violate the input contract.
                    $"Position contains NaN at dimension {i}.", // Supply the ArgumentException instance constructed for this argument.
                    nameof(position)); // Use the value computed by nameof as an input to ArgumentException.
            } // Continue into the operation only when the guard permits it.

            position[i] = Math.Clamp(value, _lowerBounds[i], _upperBounds[i]); // Store this step's value in the selected entry of position.
        } // Finish the current indexed update before advancing i.
    } // Return control to the caller after Clamp completes.

    private void ValidateDimension(int dimension, string parameterName) // Check the supplied state or options before letting downstream operations use them.
    { // Check the preconditions handled by ValidateDimension.
        if (dimension != _lowerBounds.Length) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                $"Expected dimension {_lowerBounds.Length}, received {dimension}.", // Supply the ArgumentException instance constructed for this argument.
                parameterName); // Supply parameterName as input 2 to ArgumentException.
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up BoundedContinuousSearchSpace.