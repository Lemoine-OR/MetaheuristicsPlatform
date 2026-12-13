using MetaheuristicsPlatform.Algorithms.PSO.Dynamics; // Bring the MetaheuristicsPlatform.Algorithms.PSO.Dynamics contracts into scope for this file.
using MetaheuristicsPlatform.Algorithms.PSO.Execution; // Bring the MetaheuristicsPlatform.Algorithms.PSO.Execution contracts into scope for this file.
using MetaheuristicsPlatform.Algorithms.PSO.Social; // Bring the MetaheuristicsPlatform.Algorithms.PSO.Social contracts into scope for this file.
using MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Bring the MetaheuristicsPlatform.Algorithms.PSO.Topologies contracts into scope for this file.
using MetaheuristicsPlatform.Execution; // Use the common execution options and scheduling contracts.
using MetaheuristicsPlatform.Parameters; // Share common constraints for optimizer settings.

namespace MetaheuristicsPlatform.Algorithms.PSO; // Keep the following types in the MetaheuristicsPlatform.Algorithms.PSO namespace.

/// <summary>
/// Strongly typed parameters for continuous Particle Swarm Optimization.
/// </summary>
public sealed class PsoParameters : // Keep the state and operations for PsoParameters together.
    IMetaheuristicParameters // Provide the IMetaheuristicParameters contract through this implementation.
{ // Keep the implementation and owned state for PsoParameters within this type.
    private PsoExecutionOptions _movementExecution = // Keep the movement execution as state owned by this type.
        new(); // Construct the value used for movement execution before invoking its consumers.

    /// <summary>Gets the configured number of particles in the swarm.</summary>
    public int SwarmSize { get; init; } = 40; // Expose the particle count used when the swarm is initialized.

    /// <summary>Topology used to determine particle neighborhoods.</summary>
    public IPsoTopology Topology { get; init; } = // Expose the topology through this member.
        new FullyConnectedTopology(); // Expose the topology through the property's declared accessors.

    /// <summary>The policy that selects the particle influences used in the velocity update.</summary>
    public IPsoInfluencePolicy InfluencePolicy { get; init; } = // Expose the influence policy through this member.
        new CanonicalBestInfluencePolicy( // Construct the CanonicalBestInfluencePolicy value consumed at this point.
            cognitiveCoefficient: 2.05, // Set the cognitive coefficient input explicitly for CanonicalBestInfluencePolicy.
            socialCoefficient: 2.05); // Set the social coefficient input explicitly for CanonicalBestInfluencePolicy.

    /// <summary>Policy used to compute velocity coefficients.</summary>
    public IPsoVelocityDynamics VelocityDynamics { get; init; } = // Expose the velocity dynamics through this member.
        new ClercKennedyConstrictionDynamics( // Construct the ClercKennedyConstrictionDynamics value consumed at this point.
            phi: 4.10); // Set the phi input explicitly for ClercKennedyConstrictionDynamics.

    /// <summary>Fraction of the coordinate range used to initialize particle velocities.</summary>
    public double InitialVelocityRangeFraction { get; init; } = // Expose the initial velocity range fraction through this member.
        0.5; // Expose the initial velocity range fraction through the property's declared accessors.

    /// <summary>Gets the configured velocity limit range fraction for the search.</summary>
    /// <remarks>The property initializer supplies <c>1.0</c>.</remarks>
    public double? VelocityLimitRangeFraction { get; init; } = // Expose the velocity limit range fraction through this member.
        1.0; // Expose the velocity limit range fraction through the property's declared accessors.

    /// <summary>Policy used to handle candidate coordinates outside the search bounds.</summary>
    public PsoBoundaryHandling BoundaryHandling { get; init; } = // Expose the boundary handling through this member.
        PsoBoundaryHandling.Clamp; // Expose the boundary handling through the property's declared accessors.

    /// <summary>
    /// Execution controls for homogeneous PSO movement/social kernels.
    /// </summary>
    public PsoExecutionOptions MovementExecution // Expose the movement execution through this member.
    { // Keep the property's read and write policies with its declaration.
        get => _movementExecution; // Read the value exposed by this property.
        init => // Use the following expression to initialize or update the property.
            _movementExecution = // Set the movement execution for later work on this path.
                value ?? // Compute the next movement execution from the following expression.
                throw new ArgumentNullException( // Report the missing input before using it in this operation.
                    nameof(value)); // Use the value computed by nameof as an input to ArgumentNullException.
    } // Close the access contract before the next type member.

    /// <summary>
    /// Backward-compatible alias for MovementExecution.
    /// </summary>
    public PsoExecutionOptions Execution // Expose the execution through this member.
    { // Keep the property's read and write policies with its declaration.
        get => _movementExecution; // Read the value exposed by this property.
        init => // Use the following expression to initialize or update the property.
            _movementExecution = // Set the movement execution for later work on this path.
                value ?? // Compute the next movement execution from the following expression.
                throw new ArgumentNullException( // Report the missing input before using it in this operation.
                    nameof(value)); // Use the value computed by nameof as an input to ArgumentNullException.
    } // Close the access contract before the next type member.

    /// <summary>
    /// Generic objective/candidate evaluation execution policy.
    /// </summary>
    public EvaluationExecutionOptions EvaluationExecution { get; init; } = // Expose the evaluation execution through this member.
        new(); // Start with a freshly constructed value using its default configuration.

    /// <summary>
    /// Compatibility master switch. False forces sequential objective evaluation.
    /// </summary>
    public bool EnableParallelObjectiveEvaluation { get; init; } = // Expose the enable parallel objective evaluation through this member.
        true; // Expose the enable parallel objective evaluation through the property's declared accessors.

    /// <summary>Checks algorithm-specific parameter constraints before the configuration is used.</summary>
    public void Validate() // Keep parameter checks at the configuration boundary.
    { // Check the preconditions handled by Validate.
        if (SwarmSize <= 0) // Reject the invalid input or state before the remaining operation can use it.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(SwarmSize)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        ArgumentNullException.ThrowIfNull(Topology); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(InfluencePolicy); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(VelocityDynamics); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(MovementExecution); // Apply the ThrowIfNull guard before using the current inputs.
        ArgumentNullException.ThrowIfNull(EvaluationExecution); // Apply the ThrowIfNull guard before using the current inputs.

        if (!double.IsFinite( // Reject the invalid input or state before the remaining operation can use it.
                InitialVelocityRangeFraction) || // Supply InitialVelocityRangeFraction as input 1 to IsFinite.
            InitialVelocityRangeFraction < 0.0) // Allow this final alternative to satisfy the branch condition.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(InitialVelocityRangeFraction)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        if (VelocityLimitRangeFraction.HasValue && // Reject the invalid input or state before the remaining operation can use it.
            (!double.IsFinite( // Require this additional condition before taking the guarded path.
                 VelocityLimitRangeFraction.Value) || // Use VelocityLimitRangeFraction's value as an input to IsFinite.
             VelocityLimitRangeFraction.Value <= 0.0)) // Require this additional predicate before entering the guarded branch.
        { // Reject values that fail the numeric validity check before further arithmetic.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(VelocityLimitRangeFraction)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Keep the validation failure inside the guard condition.

        MovementExecution.Validate(); // Check the preconditions enforced by Validate before continuing.
        EvaluationExecution.Validate(); // Check the preconditions enforced by Validate before continuing.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up PsoParameters.
