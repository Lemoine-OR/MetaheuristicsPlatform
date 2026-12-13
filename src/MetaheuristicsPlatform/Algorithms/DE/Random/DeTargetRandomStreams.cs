using System.Runtime.CompilerServices; // Bring the System.Runtime.CompilerServices contracts into scope for this file.
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Algorithms.DE.Random; // Keep the following types in the MetaheuristicsPlatform.Algorithms.DE.Random namespace.

/// <summary>
/// Deterministic target-owned random streams.
/// Parallel scheduling therefore cannot change the random sequence of a target.
/// </summary>
public sealed class DeTargetRandomStreams // Keep the state and operations for DeTargetRandomStreams together.
{ // Keep the implementation and owned state for DeTargetRandomStreams within this type.
    private readonly IRandomSource[] _streams; // Keep the streams as state owned by this type.

    /// <summary>Initializes the component with the supplied settings.</summary>
    /// <param name="populationSize">Number of candidates for which the component is configured.</param>
    /// <param name="rootSeed">Seed from which independent streams are derived.</param>
    /// <param name="factory">Callback or factory used to create the requested run component.</param>
    /// <exception cref="ArgumentNullException">A required argument is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">A supplied value is outside the range accepted by the component.</exception>
    public DeTargetRandomStreams( // Initializes the component with the supplied settings.
        int populationSize, // Number of candidates for which the component is configured.
        ulong rootSeed, // Seed from which independent streams are derived.
        IRandomSourceFactory factory) // Callback or factory used to create the requested run component.
    { // Establish the initial state of DeTargetRandomStreams.
        if (populationSize <= 0) // Handle the case where the active population size has no positive value.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException( // Reject the supplied value at the boundary that applies the range constraint.
                nameof(populationSize)); // Use the value computed by nameof as an input to ArgumentOutOfRangeException.
        } // Continue into the operation only when the guard permits it.

        ArgumentNullException.ThrowIfNull(factory); // Apply the ThrowIfNull guard before using the current inputs.

        _streams = // Set the streams for later work on this path.
            new IRandomSource[ // Use this value for the streams update.
                populationSize]; // Use this size when allocating the corresponding dimension of the array.

        for (int target = 0; // Index this pass using the active population size as its boundary.
             target < populationSize; // Keep this pass within the range ending at populationSize.
             target++) // Advance the target candidate index after accounting for the current item.
        { // Process the current item selected by the target index.
            ulong streamSeed = // Keep the stream seed local to the operation that uses it below.
                RandomStreamSeed.Derive( // Compute stream seed from the inputs supplied in the following call.
                    rootSeed, // Supply rootSeed as input 1 to Derive.
                    0x4445000000000000UL + // Include this value in the accumulated sum.
                    (ulong)target); // Include this value in the accumulated sum.

            _streams[target] = // Store this step's value in the selected entry of _streams.
                factory.Create( // Compute the next selected buffer entry from the following expression.
                    streamSeed) ?? // Carry the computed stream seed into Create.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "Random-source factory returned null."); // Supply this fixed value at argument 1 of InvalidOperationException.
        } // Finish the current indexed update before advancing target.
    } // Complete DeTargetRandomStreams construction after its initialization steps.

    /// <summary>Retrieves the random stream reserved for a target.</summary>
    /// <param name="target">The zero-based target index in the population.</param>
    /// <returns>The target&apos;s random source.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)] // Retrieves the random stream reserved for a target.
    public IRandomSource Get(int target) => // Expose the result of get through the IRandomSource contract.
        _streams[target]; // Produce the result of Get from this expression.
} // End the scope of the members that make up DeTargetRandomStreams.