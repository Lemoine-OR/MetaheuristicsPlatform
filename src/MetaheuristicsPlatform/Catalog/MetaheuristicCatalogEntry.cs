namespace MetaheuristicsPlatform.Catalog; // Keep discovery metadata next to the catalog that publishes it.

/// <summary>Public catalog metadata for one registered algorithm identity.</summary>
/// <param name="Id">Stable key used for catalog lookup.</param>
/// <param name="Name">Display name of the algorithm variant.</param>
/// <param name="ClassName">Name of the implementation type recorded by the catalog.</param>
/// <param name="Category">Catalog category identifier.</param>
/// <param name="Family">Display name of the scientific family.</param>
/// <param name="TimeComplexity">Description of time complexity under the entry's stated assumptions.</param>
/// <param name="SpaceComplexity">Description of space complexity under the entry's stated assumptions.</param>
/// <param name="Applicability">Supported representations or problem conditions.</param>
/// <param name="RequiresComposition">Whether the caller must supply problem-specific components to construct the algorithm.</param>
/// <param name="SourcePath">Repository-relative path to the recorded implementation.</param>
/// <param name="Publication">Bibliographic description stored by the catalog.</param>
/// <param name="Doi">Digital object identifier stored for the entry.</param>
/// <param name="Implementation">Description of the implementation choices or variant boundaries.</param>
public sealed record MetaheuristicCatalogEntry( // Represent one published algorithm entry as a value-oriented record.
    string Id, // Use the same identity as the catalog and factory.
    string Name, // Present a human-readable variant name separately from its stable key.
    string ClassName, // Identify the concrete implementation in source listings.
    string Category, // Group the entry by its catalog category.
    string Family, // Expose the associated scientific family for browsing.
    string TimeComplexity, // Carry the runtime bound and any assumptions as descriptive text.
    string SpaceComplexity, // Carry the stated storage bound as descriptive text.
    string Applicability, // Describe the intended problem class and representation.
    bool RequiresComposition, // Distinguish entries that need domain-specific assembly.
    string SourcePath, // Point readers at the implementation relative to the repository root.
    string Publication, // Carry the recorded citation alongside the implementation.
    string Doi, // Provide the catalog identifier for the publication.
    string Implementation); // Describe how the implementation realizes the catalog variant.
