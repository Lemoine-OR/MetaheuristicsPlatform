namespace MetaheuristicsPlatform.Algorithms.CMAES;

/// <summary>
/// Small dependency-free Jacobi eigensolver for real symmetric matrices.
/// Eigenvectors are stored column-major inside a row-major square array:
/// element (row,column) is vectors[(row*n)+column].
/// </summary>
internal static class CmaEsSymmetricEigenSolver
{ // Keep the implementation and owned state for CmaEsSymmetricEigenSolver within this type.
    public static double Decompose(
        ReadOnlySpan<double> matrix,
        int dimension, // Use the coordinate count of the representation processed by this operation.
        double minimumEigenvalue,
        Span<double> eigenvectors,
        Span<double> axisScales)
    { // Prepare the local state needed to produce the result of Decompose.
        if (dimension <= 0) // Reject a representation with no usable decision coordinates.
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentOutOfRangeException(nameof(dimension));
        } // Continue into the operation only when the guard permits it.

        if (matrix.Length != dimension * dimension ||
            eigenvectors.Length != dimension * dimension ||
            axisScales.Length != dimension)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "CMA-ES eigensolver buffer dimensions are inconsistent.");
        } // Continue into the operation only when the guard permits it.

        const int maximumStackDimension = 32;
        bool useStack = dimension <= maximumStackDimension;
        Span<double> a = useStack
            ? stackalloc double[matrix.Length]
            : matrix.ToArray();
        if (useStack)
            matrix.CopyTo(a);

        eigenvectors.Clear();

        for (int i = 0; i < dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
        { // Process the current item selected by the i index.
            eigenvectors[(i * dimension) + i] = 1.0;
        } // Finish the current indexed update before advancing i.

        int maximumSweeps =
            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                32,
                8 * dimension * dimension);

        for (int sweep = 0;
             sweep < maximumSweeps;
             sweep++)
        { // Process the current item selected by the sweep index.
            double offDiagonalMax = 0.0;

            for (int p = 0; p < dimension - 1; p++)
            { // Process the current item selected by the p index.
                int pOffset = p * dimension;
                int pp = pOffset + p;

                for (int q = p + 1; q < dimension; q++) // Index this pass using the number of decision coordinates as its boundary.
                { // Process the current item selected by the q index.
                    int qOffset = q * dimension;
                    int qq = qOffset + q;
                    int pq = pOffset + q;
                    double apq = a[pq];

                    offDiagonalMax =
                        Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                            offDiagonalMax,
                            Math.Abs(apq));

                    double app = a[pp];
                    double aqq = a[qq];

                    double scale =
                        Math.Sqrt( // Take the square root of the expression assembled below.
                            Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                                minimumEigenvalue,
                                Math.Abs(app * aqq)));

                    if (Math.Abs(apq) <=
                        1e-14 * Math.Max(1.0, scale))
                    {
                        continue;
                    }

                    double tau =
                        (aqq - app) /
                        (2.0 * apq);

                    double t =
                        tau >= 0.0
                            ? 1.0 /
                              (tau +
                               Math.Sqrt(1.0 + (tau * tau)))
                            : -1.0 /
                              (-tau +
                               Math.Sqrt(1.0 + (tau * tau)));

                    double c =
                        1.0 /
                        Math.Sqrt(1.0 + (t * t));

                    double s =
                        t * c;

                    double newApp =
                        app - (t * apq);

                    double newAqq =
                        aqq + (t * apq);

                    a[pp] = newApp;
                    a[qq] = newAqq;

                    a[pq] = 0.0;
                    a[qOffset + p] = 0.0;

                    for (int r = 0, rowOffset = 0; // Index this pass using the number of decision coordinates as its boundary.
                         r < dimension;
                         r++, rowOffset += dimension)
                    {
                        if (r == p || r == q)
                        {
                            continue;
                        }

                        int rp = rowOffset + p;
                        int rq = rowOffset + q;
                        double arp = a[rp];
                        double arq = a[rq];

                        double rotatedP =
                            (c * arp) - (s * arq);

                        double rotatedQ =
                            (s * arp) + (c * arq);

                        a[rp] = rotatedP;
                        a[pOffset + r] = rotatedP;
                        a[rq] = rotatedQ;
                        a[qOffset + r] = rotatedQ;
                    }

                    for (int r = 0, rowOffset = 0; // Index this pass using the number of decision coordinates as its boundary.
                         r < dimension;
                         r++, rowOffset += dimension)
                    {
                        int rp = rowOffset + p;
                        int rq = rowOffset + q;
                        double vrp = eigenvectors[rp];
                        double vrq = eigenvectors[rq];

                        eigenvectors[rp] = (c * vrp) - (s * vrq);
                        eigenvectors[rq] = (s * vrp) + (c * vrq);
                    }
                } // Finish the current indexed update before advancing q.
            } // Finish the current indexed update before advancing p.

            if (offDiagonalMax <= 1e-14)
            {
                break;
            }
        } // Finish the current indexed update before advancing sweep.

        double minEigenvalue =
            double.PositiveInfinity;

        double maxEigenvalue =
            0.0;

        for (int i = 0; i < dimension; i++) // Index this pass using the number of decision coordinates as its boundary.
        { // Process the current item selected by the i index.
            double eigenvalue =
                a[(i * dimension) + i];

            if (!double.IsFinite(eigenvalue))
            { // Reject values that fail the numeric validity check before further arithmetic.
                throw new InvalidOperationException( // Report an operational invariant that the current state cannot satisfy.
                    "CMA-ES covariance eigendecomposition produced a non-finite eigenvalue.");
            } // Keep the validation failure inside the guard condition.

            eigenvalue =
                Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                    minimumEigenvalue,
                    eigenvalue);

            minEigenvalue =
                Math.Min( // Choose the smaller operand, preserving the upper bound encoded by the comparison.
                    minEigenvalue,
                    eigenvalue);

            maxEigenvalue =
                Math.Max( // Choose the larger operand, preserving the lower bound encoded by the comparison.
                    maxEigenvalue,
                    eigenvalue);

            axisScales[i] =
                Math.Sqrt(eigenvalue);
        } // Finish the current indexed update before advancing i.

        return
            maxEigenvalue /
            minEigenvalue;
    } // End Decompose after resolving its result or failure path.

    public static void ReconstructPositiveDefinite(
        ReadOnlySpan<double> eigenvectors,
        ReadOnlySpan<double> axisScales,
        Span<double> matrix)
    { // Limit intermediate state for ReconstructPositiveDefinite to the current operation.
        int dimension =
            axisScales.Length;

        if (eigenvectors.Length != dimension * dimension ||
            matrix.Length != dimension * dimension)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "CMA-ES reconstruction buffer dimensions are inconsistent.");
        } // Continue into the operation only when the guard permits it.

        matrix.Clear();

        for (int column = 0; // Index this pass using the number of decision coordinates as its boundary.
             column < dimension;
             column++)
        { // Process the current item selected by the column index.
            double eigenvalue =
                axisScales[column] *
                axisScales[column];

            for (int row = 0; // Index this pass using the number of decision coordinates as its boundary.
                 row < dimension;
                 row++)
            { // Process the current item selected by the row index.
                double vr =
                    eigenvectors[
                        (row * dimension) +
                        column];

                for (int other = 0;
                     other <= row;
                     other++)
                { // Process the current item selected by the other index.
                    double value =
                        matrix[
                            (row * dimension) +
                            other] +
                        (eigenvalue *
                         vr *
                         eigenvectors[
                             (other * dimension) +
                             column]);

                    matrix[
                        (row * dimension) +
                        other] =
                        value;

                    matrix[
                        (other * dimension) +
                        row] =
                        value;
                } // Finish the current indexed update before advancing other.
            } // Finish the current indexed update before advancing row.
        } // Finish the current indexed update before advancing column.
    } // Return control to the caller after ReconstructPositiveDefinite completes.

    public static void Transform(
        ReadOnlySpan<double> eigenvectors,
        ReadOnlySpan<double> axisScales,
        ReadOnlySpan<double> standardNormal,
        Span<double> destination)
    { // Limit intermediate state for Transform to the current operation.
        int dimension =
            axisScales.Length;

        if (eigenvectors.Length != dimension * dimension ||
            standardNormal.Length != dimension ||
            destination.Length != dimension)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "CMA-ES transform buffer dimensions are inconsistent.");
        } // Continue into the operation only when the guard permits it.

        destination.Clear();

        for (int column = 0; // Index this pass using the number of decision coordinates as its boundary.
             column < dimension;
             column++)
        { // Process the current item selected by the column index.
            double scaled =
                axisScales[column] *
                standardNormal[column];

            for (int row = 0; // Index this pass using the number of decision coordinates as its boundary.
                 row < dimension;
                 row++)
            { // Process the current item selected by the row index.
                destination[row] +=
                    eigenvectors[
                        (row * dimension) +
                        column] *
                    scaled;
            } // Finish the current indexed update before advancing row.
        } // Finish the current indexed update before advancing column.
    } // Return control to the caller after Transform completes.

    public static void ApplyInverseSquareRoot(
        ReadOnlySpan<double> eigenvectors,
        ReadOnlySpan<double> axisScales,
        ReadOnlySpan<double> vector,
        Span<double> destination)
    { // Apply the proposed operation to the supplied candidate or state.
        int dimension =
            axisScales.Length;

        if (eigenvectors.Length != dimension * dimension ||
            vector.Length != dimension ||
            destination.Length != dimension)
        { // Stop at the input or state boundary when the preceding guard fails.
            throw new ArgumentException( // Fail before using arguments that violate the input contract.
                "CMA-ES inverse-square-root buffer dimensions are inconsistent.");
        } // Continue into the operation only when the guard permits it.

        double[] projected =
            new double[dimension]; // Allocate one slot per decision coordinate for the value being assembled.

        for (int column = 0; // Index this pass using the number of decision coordinates as its boundary.
             column < dimension;
             column++)
        { // Process the current item selected by the column index.
            double dot = 0.0;

            for (int row = 0; // Index this pass using the number of decision coordinates as its boundary.
                 row < dimension;
                 row++)
            { // Process the current item selected by the row index.
                dot +=
                    eigenvectors[
                        (row * dimension) +
                        column] *
                    vector[row];
            } // Finish the current indexed update before advancing row.

            projected[column] =
                dot /
                axisScales[column];
        } // Finish the current indexed update before advancing column.

        destination.Clear();

        for (int column = 0; // Index this pass using the number of decision coordinates as its boundary.
             column < dimension;
             column++)
        { // Process the current item selected by the column index.
            double coefficient =
                projected[column];

            for (int row = 0; // Index this pass using the number of decision coordinates as its boundary.
                 row < dimension;
                 row++)
            { // Process the current item selected by the row index.
                destination[row] +=
                    eigenvectors[
                        (row * dimension) +
                        column] *
                    coefficient;
            } // Finish the current indexed update before advancing row.
        } // Finish the current indexed update before advancing column.
    } // End the update before the surrounding search consumes the resulting state.
} // End the scope of the members that make up CmaEsSymmetricEigenSolver.
