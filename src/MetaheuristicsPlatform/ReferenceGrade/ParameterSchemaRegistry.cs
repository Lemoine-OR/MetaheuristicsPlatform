namespace MetaheuristicsPlatform.ReferenceGrade;

/// <summary>Records the type, default, and optional numeric bounds of a parameter.</summary>
/// <param name="Name">Name used to identify the entry.</param>
/// <param name="TypeName">Name of the parameter type recorded in the schema.</param>
/// <param name="DefaultValue">Text representation of the schema default.</param>
/// <param name="Description">Description associated with the entry.</param>
/// <param name="Minimum">Optional lower bound recorded in the parameter schema.</param>
/// <param name="Maximum">Optional upper bound recorded in the parameter schema.</param>
public sealed record ReferenceParameterDescriptor(
    string Name, // Name used to identify the entry.
    string TypeName, // Name of the parameter type recorded in the schema.
    string DefaultValue, // Text representation of the schema default.
    string Description, // Description associated with the entry.
    double? Minimum = null, // Optional lower bound recorded in the parameter schema.
    double? Maximum = null) // Optional upper bound recorded in the parameter schema.
{ // Keep the implementation and owned state for ReferenceParameterDescriptor within this type.
    /// <summary>Checks the declared parameter metadata for consistency.</summary>
    public void Validate() // Checks the declared parameter metadata for consistency.
    { // Check the preconditions handled by Validate.
        if (string.IsNullOrWhiteSpace(Name) ||
            string.IsNullOrWhiteSpace(TypeName) ||
            string.IsNullOrWhiteSpace(Description))
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Parameter schema fields must not be empty.");

        if (Minimum is not null &&
            Maximum is not null &&
            Minimum > Maximum)
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Parameter minimum must not exceed maximum.");
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up ReferenceParameterDescriptor.

/// <summary>Stores parameter schemas keyed by stable algorithm identifiers.</summary>
public sealed class ParameterSchemaRegistry // Stores parameter schemas keyed by stable algorithm identifiers.
{ // Keep the implementation and owned state for ParameterSchemaRegistry within this type.
    private readonly Dictionary<string, IReadOnlyList<ReferenceParameterDescriptor>> _schemas =
        new(StringComparer.Ordinal); // Construct the value used for schemas before invoking its consumers.

    /// <summary>The identifiers for which parameter schemas are registered.</summary>
    public IReadOnlyCollection<string> AlgorithmIds => _schemas.Keys; // The identifiers for which parameter schemas are registered.

    /// <summary>Associates an algorithm identifier with its parameter descriptors.</summary>
    /// <param name="algorithmId">The identifier associated with the algorithm.</param>
    /// <param name="descriptors">The parameter descriptors registered for the algorithm.</param>
    public void Register( // Associates an algorithm identifier with its parameter descriptors.
        string algorithmId, // The identifier associated with the algorithm.
        IEnumerable<ReferenceParameterDescriptor> descriptors) // The parameter descriptors registered for the algorithm.
    { // Limit intermediate state for Register to the current operation.
        if (string.IsNullOrWhiteSpace(algorithmId))
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Algorithm ID must not be empty.",
                nameof(algorithmId));

        ArgumentNullException.ThrowIfNull(descriptors);

        ReferenceParameterDescriptor[] items = descriptors.ToArray();
        foreach (ReferenceParameterDescriptor item in items)
            item.Validate();

        if (items.Select(x => x.Name).Distinct(StringComparer.Ordinal).Count() != items.Length)
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Parameter names must be unique within one algorithm schema.",
                nameof(descriptors));

        if (!_schemas.TryAdd(algorithmId.Trim(), items))
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "A parameter schema is already registered for this stable algorithm ID.");
    } // Return control to the caller after Register completes.

    /// <summary>Looks up the parameter schema associated with an algorithm identifier.</summary>
    /// <param name="algorithmId">The identifier associated with the algorithm.</param>
    /// <returns>The descriptors for the requested algorithm.</returns>
    public IReadOnlyList<ReferenceParameterDescriptor> Get(string algorithmId) // Looks up the parameter schema associated with an algorithm identifier.
    { // Resolve the requested value from the available inputs and state.
        if (!_schemas.TryGetValue(algorithmId, out IReadOnlyList<ReferenceParameterDescriptor>? schema))
            throw new KeyNotFoundException(
                "No parameter schema is registered for this stable algorithm ID.");

        return schema; // Pass the resulting schema back to the caller.
    } // End the lookup after resolving the requested value or its failure path.
} // End the scope of the members that make up ParameterSchemaRegistry.
