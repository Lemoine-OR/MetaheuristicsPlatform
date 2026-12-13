using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.CMAES; // Keep the following types in the MetaheuristicsPlatform.Algorithms.CMAES namespace.

/// <summary>
/// Deterministic standard-normal sampler using the polar-free Box-Muller
/// transform over the platform random source.
/// </summary>
internal sealed class CmaEsGaussianSampler // Keep the state and operations for CmaEsGaussianSampler together.
{ // Keep the implementation and owned state for CmaEsGaussianSampler within this type.
    private bool _hasSpare; // Keep the has spare as state owned by this type.
    private double _spare; // Keep the spare as state owned by this type.

    public double Next(IRandomSource random) // Expose the result of next through the double contract.
    { // Prepare the local state needed to produce the result of Next.
        ArgumentNullException.ThrowIfNull(random); // Require the caller's random source for stochastic choices.

        if (_hasSpare) // Use the has spare flag to select this path.
        { // Keep the work that depends on this condition within the guarded path.
            _hasSpare = false; // Set the has spare for later work on this path.
            return _spare; // Pass the resulting spare back to the caller.
        } // Rejoin the enclosing operation after handling this condition.

        double u1 = // Keep the u1 local to the operation that uses it below.
            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                double.Epsilon, // Use this as the first value in the max comparison.
                random.NextDouble()); // Compare against this second value before choosing the max.

        double u2 = // Keep the u2 local to the operation that uses it below.
            random.NextDouble(); // Draw the stochastic input from the current random source.

        if (!double.IsFinite(u1) || // Reject the invalid input or state before the remaining operation can use it.
            !double.IsFinite(u2) || // Allow this alternative condition to satisfy the check.
            u1 <= 0.0 || // Allow this condition as an alternative to the preceding predicate.
            u1 > 1.0 || // Allow this condition as an alternative to the preceding predicate.
            u2 < 0.0 || // Allow this condition as an alternative to the preceding predicate.
            u2 >= 1.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "The random source returned an invalid uniform variate."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Keep the validation failure inside the guard condition.

        double radius = // Keep the radius local to the operation that uses it below.
            Math.Sqrt( // Take the square root of the expression assembled below.
                -2.0 * Math.Log(u1)); // Use the scaled result as input 1 to Sqrt.

        double angle = // Keep the angle local to the operation that uses it below.
            2.0 * Math.PI * u2; // Provide the initial value for the angle.

        double first = // Keep the first local to the operation that uses it below.
            radius * Math.Cos(angle); // Provide the initial value for the first.

        _spare = // Set the spare for later work on this path.
            radius * Math.Sin(angle); // Compute the next spare from the following expression.

        _hasSpare = true; // Set the has spare for later work on this path.
        return first; // Pass the resulting first back to the caller.
    } // End Next after resolving its result or failure path.

    public void Fill( // Perform fill using the supplied inputs.
        IRandomSource random, // Use the supplied random stream so this operation participates in the caller's stochastic sequence.
        Span<double> destination) // Receive the destination through the Span<double> contract.
    { // Limit intermediate state for Fill to the current operation.
        for (int i = 0; i < destination.Length; i++) // Visit each element of destination in index order.
        { // Process the current item selected by the i index.
            destination[i] = Next(random); // Store this step's value in the selected entry of destination.
        } // Finish the current indexed update before advancing i.
    } // Return control to the caller after Fill completes.
} // End the scope of the members that make up CmaEsGaussianSampler.
