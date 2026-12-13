using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.Constructive; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Constructive namespace.

/// <summary>Parameters for canonical GRASP.</summary>
public sealed class GraspParameters : IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through GraspParameters.
{ // Keep the implementation and owned state for GraspParameters within this type.
    /// <summary>
    /// Maximum number of complete construction + local-search GRASP iterations.
    /// </summary>
    public int MaximumIterations { get; set; } = 100; // Expose the maximum iterations through this member.

    /// <summary>
    /// Threshold-RCL greediness/randomization parameter in [0,1].
    /// Alpha=0 keeps only greedily best ties; alpha=1 admits the complete candidate list.
    /// </summary>
    public double Alpha { get; set; } = 0.2; // Expose the alpha through this member.

    /// <summary>
    /// Safety limit for the number of components accepted during one construction phase.
    /// </summary>
    public int MaximumConstructionSteps { get; set; } = int.MaxValue; // Expose the maximum construction steps through this member.

    /// <inheritdoc />
    public void Validate() // Check the supplied state or options before letting downstream operations use them.
    { // Check the preconditions handled by Validate.
        if (MaximumIterations <= 0) // Reject configurations that permit no search iteration.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(MaximumIterations)); // Identify the invalid iteration limit in the validation error.
        } // Continue into the operation only when the guard permits it.

        if (!double.IsFinite(Alpha) || Alpha < 0.0 || Alpha > 1.0) // Reject the invalid input or state before the remaining operation can use it.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException(nameof(Alpha)); // Stop this path and report the exception instead of returning a partial result.
        } // Keep the validation failure inside the guard condition.

        if (MaximumConstructionSteps <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(MaximumConstructionSteps)); // Stop this path and report the exception instead of returning a partial result.
        } // Continue into the operation only when the guard permits it.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up GraspParameters.
