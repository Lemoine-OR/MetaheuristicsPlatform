using MetaheuristicsPlatform.Classification; // Use the shared reference model so cooling citations fit the platform catalog.

namespace MetaheuristicsPlatform.Algorithms.SA; // Publish cooling metadata beside the annealing components it describes.

/// <summary>
/// Discoverable scientific metadata for a built-in SA cooling law.
/// </summary>
public sealed class SimulatedAnnealingCoolingScheduleDescriptor // Expose an immutable descriptor for discovery and experiment metadata.
{ // Keep schedule identity and scientific scope in one entry.
    /// <summary>Creates the metadata entry for a cooling schedule.</summary>
    /// <param name="id">Stable lookup key used by the catalog.</param>
    /// <param name="name">Human-readable name of the cooling law.</param>
    /// <param name="kind">Catalog classification of the schedule.</param>
    /// <param name="implementationType">Concrete type described by the entry.</param>
    /// <param name="isAdaptive">Whether the law adapts to information collected during the run.</param>
    /// <param name="requiresLevelObjectiveStatistics">Whether the law consumes objective statistics for a completed level.</param>
    /// <param name="isComponentOfBroaderAnnealingAlgorithm">Whether the law is a component of a larger published method.</param>
    /// <param name="reference">Optional scientific reference for the law.</param>
    /// <param name="scientificScope">Description of the part of the scientific method represented by the implementation.</param>
    /// <exception cref="ArgumentException">The ID, name, or scientific scope is null, empty, or whitespace.</exception>
    /// <exception cref="ArgumentNullException">The implementation type is null.</exception>
    /// <remarks>The caller supplies the classification and scientific metadata. The constructor stores them for discovery.</remarks>
    public SimulatedAnnealingCoolingScheduleDescriptor( // Collect catalog metadata at registration time.
        string id, // Use a stable key that can be reused in serialized metadata.
        string name, // Accept the label that will be displayed to a user.
        SimulatedAnnealingCoolingScheduleKind kind, // Record the grouping used by the cooling catalog.
        Type implementationType, // Identify the concrete implementation through its runtime type.
        bool isAdaptive, // Record whether the temperature depends on information obtained during the run.
        bool requiresLevelObjectiveStatistics, // Identify laws that need moments measured at a completed level.
        bool isComponentOfBroaderAnnealingAlgorithm, // Mark a scalar law that belongs to a wider published method.
        ScientificReference? reference, // Allow entries with no associated citation.
        string scientificScope) // Describe the scientific scope explicitly so the catalog can qualify the implementation.
    { // Validate required text and type before storing metadata.
        if (string.IsNullOrWhiteSpace(id)) // Reject empty or whitespace keys so entries can be identified.
        { // This branch handles missing identifiers.
            throw new ArgumentException( // Report an invalid catalog registration before storing fields.
                "A stable cooling-schedule ID is required.", // Explain why lookup needs a stable identifier.
                nameof(id)); // Name the registration argument that the caller can correct.
        } // The key now has at least one non-whitespace character.

        if (string.IsNullOrWhiteSpace(name)) // Require a display label independently of the lookup key.
        { // This branch handles missing labels.
            throw new ArgumentException( // Reject a schedule that cannot be named in the catalog.
                "A cooling-schedule name is required.", // Explain the requirement for a human-readable name.
                nameof(name)); // Identify the display-name argument in the failure.
        } // The descriptor can now present both a key and label.

        ArgumentNullException.ThrowIfNull( // Require a runtime type for implementation discovery.
            implementationType); // Use the type value supplied for this cooling law.

        if (string.IsNullOrWhiteSpace( // Require a description of the implementation's scientific scope.
                scientificScope)) // Apply the text guard to the scope supplied by the caller.
        { // This branch handles missing scientific scope.
            throw new ArgumentException( // Reject entries whose implementation scope cannot be presented.
                "Scientific scope is required.", // Explain why the descriptive field is required.
                nameof(scientificScope)); // Identify the argument whose scope text must be supplied.
        } // Required identity, type, and scope checks are complete.

        Id = id; // Keep the validated identity for lookup.
        Name = name; // Keep the validated label for display.
        Kind = kind; // Store the supplied catalog classification.
        ImplementationType = implementationType; // Store the implementation type for discovery.
        IsAdaptive = isAdaptive; // Preserve whether the schedule adapts during a run.
        RequiresLevelObjectiveStatistics = // Record the level-statistics requirement with the descriptor.
            requiresLevelObjectiveStatistics; // Use the capability declared when the schedule was registered.
        IsComponentOfBroaderAnnealingAlgorithm = // Record the relationship to the broader method.
            isComponentOfBroaderAnnealingAlgorithm; // Preserve the caller's classification of the published method's scope.
        Reference = reference; // Store the optional citation for catalog presentation.
        ScientificScope = scientificScope; // Keep the validated explanation attached to this entry.
    } // All metadata is now available through read-only properties.

    /// <summary>Gets the stable key used to identify the schedule in the catalog.</summary>
    public string Id { get; } // Expose the stable key for lookup and reproducibility records.

    /// <summary>Gets the display name for the cooling law.</summary>
    public string Name { get; } // Expose the label for presentation to users.

    /// <summary>Gets the classification used to group comparable cooling laws.</summary>
    public SimulatedAnnealingCoolingScheduleKind Kind { get; } // Expose the grouping used by the catalog.

    /// <summary>Gets the runtime type that implements the described cooling law.</summary>
    public Type ImplementationType { get; } // Expose the runtime type for implementation discovery.

    /// <summary>Gets whether the law adapts to information collected during the run.</summary>
    public bool IsAdaptive { get; } // Expose the run-dependent adaptation flag.

    /// <summary>Gets whether the law requires objective statistics for the completed level.</summary>
    public bool RequiresLevelObjectiveStatistics { get; } // Expose the requirement for statistics from a completed level.

    /// <summary>Gets whether the implemented law represents a component of a broader published algorithm.</summary>
    public bool IsComponentOfBroaderAnnealingAlgorithm { get; } // Expose the flag that distinguishes a component from a complete method.

    /// <summary>Gets the associated scientific reference when one is supplied.</summary>
    public ScientificReference? Reference { get; } // Expose the citation when registration supplied one.

    /// <summary>Gets the description of the scientific method covered by the implementation.</summary>
    public string ScientificScope { get; } // Expose the boundaries of the scientific implementation.
} // The descriptor carries metadata only.
