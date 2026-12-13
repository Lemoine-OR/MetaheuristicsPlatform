namespace MetaheuristicsPlatform.Algorithms.Memetic; // Keep the following types in the MetaheuristicsPlatform.Algorithms.Memetic namespace.

/// <summary>Inheritance semantics after individual local learning.</summary>
public enum MemeticLearningMode // Inheritance semantics after individual local learning.
{ // Group the supported values of MemeticLearningMode.
    /// <summary>Writes the local improvement back into the candidate representation.</summary>
    Lamarckian = 0, // Writes the local improvement back into the candidate representation.
    /// <summary>Uses the improved evaluation while preserving the original candidate representation.</summary>
    Baldwinian = 1 // Uses the improved evaluation while preserving the original candidate representation.
} // Close the set of named values used by this enumeration.

/// <summary>Information exposed to the learning policy after local search.</summary>
public readonly record struct MemeticLearningContext( // Keep the supplied values together in the MemeticLearningContext record.
    double GenotypeObjective, // Receive the genotype objective through the double contract.
    double PhenotypeObjective, // Receive the phenotype objective through the double contract.
    bool Improved); // Receive the improved through the bool contract.

/// <summary>
/// Determines whether the locally improved phenotype is inherited and which objective
/// value participates in evolutionary selection.
/// </summary>
public readonly record struct MemeticLearningDecision( // Keep the supplied values together in the MemeticLearningDecision record.
    bool InheritImprovedPhenotype, // Receive the inherit improved phenotype through the bool contract.
    double SelectionObjective); // Receive the selection objective through the double contract.

/// <summary>Defines how a local improvement is incorporated into the candidate and its evaluation.</summary>
public interface IMemeticLearningPolicy // Defines how a local improvement is incorporated into the candidate and its evaluation.
{ // Keep the implementation and owned state for IMemeticLearningPolicy within this type.
    /// <summary>Identifier exposed by the component for lookup and reporting.</summary>
    string Id { get; } // Identifier exposed by the component for lookup and reporting.

    /// <summary>Mode selected for this component.</summary>
    MemeticLearningMode Mode { get; } // Mode selected for this component.

    /// <summary>Computes the policy decision for the supplied state.</summary>
    /// <param name="context">Search state used by this operation.</param>
    /// <returns>The decision selected by the policy.</returns>
    MemeticLearningDecision Decide( // Computes the policy decision for the supplied state.
        in MemeticLearningContext context); // Search state used by this operation.
} // End the scope of the members that make up IMemeticLearningPolicy.

/// <summary>
/// Lamarckian learning: the locally improved phenotype replaces the inherited genotype.
/// </summary>
public sealed class LamarckianMemeticLearningPolicy : // Keep the state and operations for LamarckianMemeticLearningPolicy together.
    IMemeticLearningPolicy // Provide the IMemeticLearningPolicy contract through this implementation.
{ // Keep the implementation and owned state for LamarckianMemeticLearningPolicy within this type.
    /// <summary>Identifier exposed by the component for lookup and reporting.</summary>
    public string Id => // Expose the id through this member.
        MemeticAlgorithmComponentIds.LamarckianLearning; // Resolve the value returned as the id.

    /// <summary>Mode selected for this component.</summary>
    public MemeticLearningMode Mode => // Expose the mode through this member.
        MemeticLearningMode.Lamarckian; // Resolve the value returned as the mode.

    /// <summary>Computes the policy decision for the supplied state.</summary>
    /// <param name="context">Search state used by this operation.</param>
    /// <returns>The decision selected by the policy.</returns>
    public MemeticLearningDecision Decide( // Computes the policy decision for the supplied state.
        in MemeticLearningContext context) => // Search state used by this operation.
        new( // Assemble the target-typed result using the ordered inputs below.
            InheritImprovedPhenotype: true, // Set the inherit improved phenotype input explicitly for the target-typed constructor.
            SelectionObjective: context.PhenotypeObjective); // Set the selection objective input explicitly for the target-typed constructor.
} // End the scope of the members that make up LamarckianMemeticLearningPolicy.

/// <summary>
/// Baldwinian learning: the genotype is retained while selection observes the learned
/// phenotype objective.
/// </summary>
public sealed class BaldwinianMemeticLearningPolicy : // Keep the state and operations for BaldwinianMemeticLearningPolicy together.
    IMemeticLearningPolicy // Provide the IMemeticLearningPolicy contract through this implementation.
{ // Keep the implementation and owned state for BaldwinianMemeticLearningPolicy within this type.
    /// <summary>Identifier exposed by the component for lookup and reporting.</summary>
    public string Id => // Expose the id through this member.
        MemeticAlgorithmComponentIds.BaldwinianLearning; // Resolve the value returned as the id.

    /// <summary>Mode selected for this component.</summary>
    public MemeticLearningMode Mode => // Expose the mode through this member.
        MemeticLearningMode.Baldwinian; // Resolve the value returned as the mode.

    /// <summary>Computes the policy decision for the supplied state.</summary>
    /// <param name="context">Search state used by this operation.</param>
    /// <returns>The decision selected by the policy.</returns>
    public MemeticLearningDecision Decide( // Computes the policy decision for the supplied state.
        in MemeticLearningContext context) => // Search state used by this operation.
        new( // Assemble the target-typed result using the ordered inputs below.
            InheritImprovedPhenotype: false, // Set the inherit improved phenotype input explicitly for the target-typed constructor.
            SelectionObjective: context.PhenotypeObjective); // Set the selection objective input explicitly for the target-typed constructor.
} // End the scope of the members that make up BaldwinianMemeticLearningPolicy.
