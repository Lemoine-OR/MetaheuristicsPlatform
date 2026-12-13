using MetaheuristicsPlatform.Algorithms.PSO.Social; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Algorithms.PSO.Topologies; // Bring the algorithm family under evaluation into scope.
using MetaheuristicsPlatform.Core; // Share the library's common optimization contracts.
using MetaheuristicsPlatform.Graphs;
using MetaheuristicsPlatform.Random; // Use the platform abstraction for controlled stochastic draws.

namespace MetaheuristicsPlatform.Tests; // Keep verification fixtures in the test assembly's namespace.

public sealed class PsoInfluencePolicyTests // Group the scenarios that exercise this feature or implementation.
{ // Keep scenario setup and checks for PsoInfluencePolicyTests together.
    [Fact] // Run this scenario once with its fixed fixture.
    public void CanonicalInfluence_IsReproducibleForFixedSeed()
    { // Set up the input and exercise the contract under test.
        PsoSocialContext context = CreateFullyConnectedContext(); // Compute the context carrying run state and services once for the operations that follow.
        var policy =
            new CanonicalBestInfluencePolicy( // Construct the value used for policy before invoking its consumers.
                2.05,
                2.05);

        double[] first = new double[2];
        double[] second = new double[2];

        policy.ComputeAttraction(
            0,
            context, // Pass the context carrying run state and services to ComputeAttraction.
            new Xoshiro256StarStarRandomSource(123UL),
            first);

        policy.ComputeAttraction(
            0,
            context, // Pass the context carrying run state and services to ComputeAttraction.
            new Xoshiro256StarStarRandomSource(123UL),
            second);

        Assert.Equal(first, second);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void Fips_UsesAllTopologyDefinedInformers()
    { // Set up the input and exercise the contract under test.
        double[][] positions =
        { // Initialize array storage in representation order.
            new[] { 0.0 },
            new[] { 0.0 },
            new[] { 0.0 }
        }; // Complete the ordered fixture data before the next operation.

        double[][] personalBest =
        { // Initialize array storage in representation order.
            new[] { 1.0 },
            new[] { 2.0 },
            new[] { 3.0 }
        }; // Complete the ordered fixture data before the next operation.

        double[] fitness = { 3.0, 2.0, 1.0 };

        var topology =
            new FullyConnectedTopology( // Construct the value used for topology before invoking its consumers.
                includeSelf: true); // Set the include self input explicitly for FullyConnectedTopology.

        NeighborhoodGraph graph =
            topology.CreateGraph( // Compute graph from the inputs supplied in the following call.
                new PsoTopologyContext(
                    3,
                    0,
                    OptimizationSense.Minimize),
                new Xoshiro256StarStarRandomSource(1UL));

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new PsoSocialContext( // Construct the value used for the context carrying run state and services before invoking its consumers.
                positions, // Pass the particle coordinates to PsoSocialContext.
                personalBest, // Pass the particle's historical best state to PsoSocialContext.
                fitness, // Pass the fitness data to PsoSocialContext.
                graph,
                OptimizationSense.Minimize);

        var fips =
            new FullyInformedInfluencePolicy( // Construct the value used for fips before invoking its consumers.
                totalAccelerationCoefficient: 4.1); // Set the total acceleration coefficient input explicitly for FullyInformedInfluencePolicy.

        double[] attraction = new double[1];

        fips.ComputeAttraction(
            0,
            context, // Pass the context carrying run state and services to ComputeAttraction.
            new ConstantHalfRandomSource(),
            attraction);

        // 4.1 / 3 * 0.5 * (1 + 2 + 3) = 4.1
        Assert.Equal(4.1, attraction[0], 12);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void Fips_RespectsTopologyRatherThanGlobalPopulation()
    { // Set up the input and exercise the contract under test.
        double[][] positions =
        { // Initialize array storage in representation order.
            new[] { 0.0 },
            new[] { 0.0 },
            new[] { 0.0 },
            new[] { 0.0 },
            new[] { 0.0 }
        }; // Complete the ordered fixture data before the next operation.

        double[][] personalBest =
        { // Initialize array storage in representation order.
            new[] { 1.0 },
            new[] { 2.0 },
            new[] { 1000.0 },
            new[] { 1000.0 },
            new[] { 5.0 }
        }; // Complete the ordered fixture data before the next operation.

        double[] fitness = { 1, 2, 3, 4, 5 };

        var ring =
            new RingTopology( // Construct the value used for ring before invoking its consumers.
                radius: 1, // Set the radius input explicitly for RingTopology.
                includeSelf: true); // Set the include self input explicitly for RingTopology.

        NeighborhoodGraph graph =
            ring.CreateGraph( // Compute graph from the inputs supplied in the following call.
                new PsoTopologyContext(
                    5,
                    0,
                    OptimizationSense.Minimize),
                new Xoshiro256StarStarRandomSource(1UL));

        var context = // Prepare the state object that carries this operation's inputs and bookkeeping.
            new PsoSocialContext( // Construct the value used for the context carrying run state and services before invoking its consumers.
                positions, // Pass the particle coordinates to PsoSocialContext.
                personalBest, // Pass the particle's historical best state to PsoSocialContext.
                fitness, // Pass the fitness data to PsoSocialContext.
                graph,
                OptimizationSense.Minimize);

        var fips =
            new FullyInformedInfluencePolicy(3.0); // Construct the value used for fips before invoking its consumers.

        double[] attraction = new double[1];

        fips.ComputeAttraction(
            0,
            context, // Pass the context carrying run state and services to ComputeAttraction.
            new ConstantHalfRandomSource(),
            attraction);

        // Particle 0 informers are 0,1,4 only.
        // coefficient = 3/3 = 1; random=.5; deltas 1,2,5 => 4.
        Assert.Equal(4.0, attraction[0], 12);
    } // End the scenario after all assertions have been evaluated.

    [Fact] // Run this scenario once with its fixed fixture.
    public void WeightedFullyInformed_EqualWeightsMatchesFips()
    { // Set up the input and exercise the contract under test.
        PsoSocialContext context = // Compute the context carrying run state and services once for the operations that follow.
            CreateFullyConnectedContext(); // Compute the context carrying run state and services using the operation and inputs below.

        var fips =
            new FullyInformedInfluencePolicy(4.1); // Construct the value used for fips before invoking its consumers.

        var weighted =
            new WeightedFullyInformedInfluencePolicy( // Construct the value used for weighted before invoking its consumers.
                4.1,
                EqualInformerWeightProvider.Instance);

        double[] first = new double[2];
        double[] second = new double[2];

        fips.ComputeAttraction(
            1,
            context, // Pass the context carrying run state and services to ComputeAttraction.
            new Xoshiro256StarStarRandomSource(99UL),
            first);

        weighted.ComputeAttraction(
            1,
            context, // Pass the context carrying run state and services to ComputeAttraction.
            new Xoshiro256StarStarRandomSource(99UL),
            second);

        Assert.Equal(first, second);
    } // End the scenario after all assertions have been evaluated.

    private static PsoSocialContext CreateFullyConnectedContext()
    { // Assemble the fixture supplied by CreateFullyConnectedContext.
        double[][] positions =
        { // Initialize array storage in representation order.
            new[] { 0.0, 0.0 },
            new[] { 1.0, 1.0 },
            new[] { 2.0, 2.0 }
        }; // Complete the ordered fixture data before the next operation.

        double[][] personalBest =
        { // Initialize array storage in representation order.
            new[] { 0.5, -0.5 },
            new[] { 0.0, 0.0 },
            new[] { -1.0, 1.0 }
        }; // Complete the ordered fixture data before the next operation.

        double[] fitness =
        { // Initialize array storage in representation order.
            2.0, // Set the fixture entry at index 0 in the fitness data.
            1.0, // Set the fixture entry at index 1 in the fitness data.
            3.0 // Set the fixture entry at index 2 in the fitness data.
        }; // Complete the ordered fixture data before the next operation.

        var topology =
            new FullyConnectedTopology( // Construct the value used for topology before invoking its consumers.
                includeSelf: true); // Set the include self input explicitly for FullyConnectedTopology.

        NeighborhoodGraph graph =
            topology.CreateGraph( // Compute graph from the inputs supplied in the following call.
                new PsoTopologyContext(
                    3,
                    0,
                    OptimizationSense.Minimize),
                new Xoshiro256StarStarRandomSource(1UL));

        return new PsoSocialContext( // Package this path's result using PsoSocialContext.
            positions, // Pass the particle coordinates to PsoSocialContext.
            personalBest, // Pass the particle's historical best state to PsoSocialContext.
            fitness, // Pass the fitness data to PsoSocialContext.
            graph,
            OptimizationSense.Minimize);
    } // Keep fixture construction outside the assertions so the test can focus on the outcome.

    private sealed class ConstantHalfRandomSource : IRandomSource
    { // Keep scenario setup and checks for ConstantHalfRandomSource together.
        public ulong Seed => 0UL;

        public ulong NextUInt64() =>
            0x8000000000000000UL;

        public double NextDouble() => 0.5;

        public int NextInt32(int exclusiveMax) =>
            exclusiveMax <= 0
                ? throw new ArgumentOutOfRangeException(nameof(exclusiveMax))
                : exclusiveMax / 2;

        public int NextInt32(
            int inclusiveMin,
            int exclusiveMax)
        { // Prepare the local state needed to produce the result of NextInt32.
            if (inclusiveMin >= exclusiveMax)
            { // Stop at the input or state boundary when the preceding guard fails.
                throw new ArgumentOutOfRangeException(nameof(exclusiveMax));
            } // Continue into the operation only when the guard permits it.

            return inclusiveMin +
                ((exclusiveMax - inclusiveMin) / 2);
        } // End NextInt32 after resolving its result or failure path.

        public void Fill(Span<byte> buffer) =>
            buffer.Fill(128);
    } // End the fixture scope for ConstantHalfRandomSource.
} // End the fixture scope for PsoInfluencePolicyTests.