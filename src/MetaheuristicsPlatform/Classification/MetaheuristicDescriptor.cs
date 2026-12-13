namespace MetaheuristicsPlatform.Classification; // Keep the following types in the MetaheuristicsPlatform.Classification namespace.

/// <summary>
/// Multidimensional metadata describing a metaheuristic without imposing an inheritance hierarchy.
/// </summary>
public sealed record MetaheuristicDescriptor // Group the inputs or result fields represented by MetaheuristicDescriptor.
{ // Keep the implementation and owned state for MetaheuristicDescriptor within this type.
    /// <summary>Stable machine-readable identifier.</summary>
    public required string Id { get; init; } // Stable machine-readable identifier.

    /// <summary>Human-readable name.</summary>
    public required string Name { get; init; } // Human-readable name.

    /// <summary>Common acronym when one exists.</summary>
    public string? Acronym { get; init; } // Common acronym when one exists.

    /// <summary>Primary solution multiplicity model.</summary>
    public required MetaheuristicSolutionModel SolutionModel { get; init; } // Primary solution multiplicity model.

    /// <summary>Scientific families to which the method belongs.</summary>
    public MetaheuristicFamily Families { get; init; } // Scientific families to which the method belongs.

    /// <summary>Algorithmic mechanisms used by the method.</summary>
    public MetaheuristicMechanism Mechanisms { get; init; } // Algorithmic mechanisms used by the method.

    /// <summary>Search spaces supported by this implementation.</summary>
    public SearchSpaceKind SearchSpaces { get; init; } // Search spaces supported by this implementation.

    /// <summary>Whether stochastic decisions are intrinsic to the method.</summary>
    public bool IsStochastic { get; init; } // Whether stochastic decisions are intrinsic to the method.

    /// <summary>Scientific references used by this implementation.</summary>
    public IReadOnlyList<ScientificReference> References { get; init; } = // Expose the references through this member.
        Array.Empty<ScientificReference>(); // Expose the references through the property's declared accessors.
} // End the scope of the members that make up MetaheuristicDescriptor.