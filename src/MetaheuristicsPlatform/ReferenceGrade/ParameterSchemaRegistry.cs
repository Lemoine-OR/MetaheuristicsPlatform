namespace MetaheuristicsPlatform.ReferenceGrade; // Keep the following types in the MetaheuristicsPlatform.ReferenceGrade namespace.

/// <summary>Records the type, default, and optional numeric bounds of a parameter.</summary>
/// <param name="Name">Name used to identify the entry.</param>
/// <param name="TypeName">Name of the parameter type recorded in the schema.</param>
/// <param name="DefaultValue">Text representation of the schema default.</param>
/// <param name="Description">Description associated with the entry.</param>
/// <param name="Minimum">Optional lower bound recorded in the parameter schema.</param>
/// <param name="Maximum">Optional upper bound recorded in the parameter schema.</param>
public sealed record ReferenceParameterDescriptor( // Keep the supplied values together in the ReferenceParameterDescriptor record.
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
        if (string.IsNullOrWhiteSpace(Name) || // Reject the invalid input or state before the remaining operation can use it.
            string.IsNullOrWhiteSpace(TypeName) || // Allow this alternative condition to satisfy the check.
            string.IsNullOrWhiteSpace(Description)) // Allow this alternative condition to satisfy the check.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Parameter schema fields must not be empty."); // Supply this fixed value at argument 1 of ArgumentException.

        if (Minimum is not null && // Reject the invalid input or state before the remaining operation can use it.
            Maximum is not null && // Require this additional condition before taking the guarded path.
            Minimum > Maximum) // Require this additional predicate before entering the guarded branch.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Parameter minimum must not exceed maximum."); // Supply this fixed value at argument 1 of ArgumentException.
    } // Return normally once the applicable validation checks have passed.
} // End the scope of the members that make up ReferenceParameterDescriptor.

/// <summary>Stores parameter schemas keyed by stable algorithm identifiers.</summary>
public sealed class ParameterSchemaRegistry // Stores parameter schemas keyed by stable algorithm identifiers.
{ // Keep the implementation and owned state for ParameterSchemaRegistry within this type.
    private readonly Dictionary<string, IReadOnlyList<ReferenceParameterDescriptor>> _schemas = // Keep the schemas as state owned by this type.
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
        if (string.IsNullOrWhiteSpace(algorithmId)) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Algorithm ID must not be empty.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(algorithmId)); // Use the value computed by nameof as an input to ArgumentException.

        ArgumentNullException.ThrowIfNull(descriptors); // Apply the ThrowIfNull guard before using the current inputs.

        ReferenceParameterDescriptor[] items = descriptors.ToArray(); // Keep the items local to the operation that uses it below.
        foreach (ReferenceParameterDescriptor item in items) // Process each item from the supplied sequence.
            item.Validate(); // Check the preconditions enforced by Validate before continuing.

        if (items.Select(x => x.Name).Distinct(StringComparer.Ordinal).Count() != items.Length) // Reject the invalid input or state before the remaining operation can use it.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "Parameter names must be unique within one algorithm schema.", // Supply this fixed value at argument 1 of ArgumentException.
                nameof(descriptors)); // Use the value computed by nameof as an input to ArgumentException.

        if (!_schemas.TryAdd(algorithmId.Trim(), items)) // Reject the invalid input or state before the remaining operation can use it.
            throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                "A parameter schema is already registered for this stable algorithm ID."); // Supply this fixed value at argument 1 of InvalidOperationException.
    } // Return control to the caller after Register completes.

    /// <summary>Looks up the parameter schema associated with an algorithm identifier.</summary>
    /// <param name="algorithmId">The identifier associated with the algorithm.</param>
    /// <returns>The descriptors for the requested algorithm.</returns>
    public IReadOnlyList<ReferenceParameterDescriptor> Get(string algorithmId) // Looks up the parameter schema associated with an algorithm identifier.
    { // Resolve the requested value from the available inputs and state.
        if (!_schemas.TryGetValue(algorithmId, out IReadOnlyList<ReferenceParameterDescriptor>? schema)) // Reject the invalid input or state before the remaining operation can use it.
            throw new KeyNotFoundException( // Stop this path and report the exception instead of returning a partial result.
                "No parameter schema is registered for this stable algorithm ID."); // Supply this fixed value at argument 1 of KeyNotFoundException.

        return schema; // Pass the resulting schema back to the caller.
    } // End the lookup after resolving the requested value or its failure path.
} // End the scope of the members that make up ParameterSchemaRegistry.
