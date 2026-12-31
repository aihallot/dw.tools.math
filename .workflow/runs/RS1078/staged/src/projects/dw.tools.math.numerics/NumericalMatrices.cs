using System.Collections.Immutable;
using Dw.Tools.Math.Ir;

namespace Dw.Tools.Math.Numerics;

/// <summary>Explicitly approximate numerical values. No implicit exact-rational conversion.</summary>
public enum NumericalPrecisionKind { FiniteBinary64 }

/// <summary>Bounded, immutable row-major finite binary64 matrix; provider-neutral.</summary>
public sealed class FiniteMatrix64
{
    public const int MaximumElements = 4096;
    public const int MaximumScalarProducts = 65536;
    private readonly ImmutableArray<double> _values;

    private FiniteMatrix64(int rows, int columns, ImmutableArray<double> values)
    {
        Rows = rows;
        Columns = columns;
        _values = values;
    }

    public int Rows { get; }
    public int Columns { get; }
    public NumericalPrecisionKind Precision => NumericalPrecisionKind.FiniteBinary64;

    public static FiniteMatrix64 Create(int rows, int columns, IEnumerable<double> values)
    {
        ArgumentNullException.ThrowIfNull(values);
        ValidateShape(rows, columns);
        var count = checked(rows * columns);
        var entries = values.Take(count + 1).ToImmutableArray();
        return CreateValidated(rows, columns, entries);
    }

    private static FiniteMatrix64 CreateValidated(int rows, int columns, ImmutableArray<double> values)
    {
        if (values.Length != checked(rows * columns))
            throw new ArgumentException("The number of matrix entries must match its shape.", nameof(values));
        foreach (var number in values)
            RequireFinite(number);
        return new(rows, columns, values);
    }

    public static FiniteMatrix64 FromProviderArrayCopy(double[,] values)
    {
        ArgumentNullException.ThrowIfNull(values);
        var rows = values.GetLength(0);
        var columns = values.GetLength(1);
        ValidateShape(rows, columns);
        var copy = new double[checked(rows * columns)];
        for (var row = 0; row < rows; row++)
            for (var column = 0; column < columns; column++)
                copy[row * columns + column] = values[row, column];
        return Create(rows, columns, copy);
    }

    public double[,] ToProviderArrayCopy()
    {
        var copy = new double[Rows, Columns];
        for (var row = 0; row < Rows; row++)
            for (var column = 0; column < Columns; column++)
                copy[row, column] = At(row, column);
        return copy;
    }

    public double At(int row, int column)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(row);
        ArgumentOutOfRangeException.ThrowIfNegative(column);
        if (row >= Rows || column >= Columns)
            throw new ArgumentOutOfRangeException(nameof(row), "Matrix index is outside the admitted shape.");
        return _values[checked(row * Columns + column)];
    }

    /// <summary>Approximate Frobenius norm; refuses a nonfinite final result.</summary>
    public double FrobeniusNorm() => FrobeniusNormCore().Norm;

    private (double Norm, int Scale, int Sum, int Ratios, int Sqrt, int Product, int Auxiliary) FrobeniusNormCore()
    {
        var values = _values.AsSpan();
        var accumulator = new FrobeniusAccumulator64();
        foreach (var value in values) accumulator.ObserveScale(value);
        if (accumulator.HasPositiveScale)
            foreach (var value in values) accumulator.Accumulate(value);
        return accumulator.Finish();
    }

    public FiniteMatrix64 Add(FiniteMatrix64 other)
    {
        ArgumentNullException.ThrowIfNull(other);
        if (Rows != other.Rows || Columns != other.Columns)
            throw new ArgumentException("Matrix addition requires identical dimensions.", nameof(other));
        var sum = ImmutableArray.CreateBuilder<double>(_values.Length);
        for (var i = 0; i < _values.Length; i++)
            sum.Add(RequireFinite(_values[i] + other._values[i]));
        return CreateValidated(Rows, Columns, sum.MoveToImmutable());
    }

    public FiniteMatrix64 Multiply(FiniteMatrix64 other)
    {
        ArgumentNullException.ThrowIfNull(other);
        if (Columns != other.Rows)
            throw new ArgumentException("Matrix multiplication requires compatible inner dimensions.", nameof(other));
        ValidateShape(Rows, other.Columns);
        var operations = (long)Rows * Columns * other.Columns;
        if (operations > MaximumScalarProducts)
            throw new ArgumentOutOfRangeException(nameof(other), "Matrix multiplication work budget exceeded.");
        var result = ImmutableArray.CreateBuilder<double>(checked(Rows * other.Columns));
        var left = _values.AsSpan();
        var right = other._values.AsSpan();
        for (var row = 0; row < Rows; row++)
        {
            var leftRow = left.Slice(row * Columns, Columns);
            for (var column = 0; column < other.Columns; column++)
            {
                var sum = 0d;
                for (var k = 0; k < Columns; k++)
                {
                    var term = RequireFinite(leftRow[k] * right[k * other.Columns + column]);
                    sum = RequireFinite(sum + term);
                }
                result.Add(sum);
            }
        }
        return CreateValidated(Rows, other.Columns, result.MoveToImmutable());
    }

    public FiniteVector64 Multiply(FiniteVector64 vector)
    {
        ArgumentNullException.ThrowIfNull(vector);
        if (Columns != vector.Length)
            throw new ArgumentException("Matrix-vector multiplication requires a compatible vector length.", nameof(vector));
        var result = ImmutableArray.CreateBuilder<double>(Rows);
        var left = _values.AsSpan();
        var right = vector.AsReadOnlySpan();
        for (var row = 0; row < Rows; row++)
        {
            var leftRow = left.Slice(row * Columns, Columns);
            var sum = 0d;
            for (var k = 0; k < Columns; k++)
                sum = RequireFinite(sum + RequireFinite(leftRow[k] * right[k]));
            result.Add(sum);
        }
        return FiniteVector64.CreateValidated(result.MoveToImmutable());
    }

    internal static void ValidateShape(int rows, int columns)
    {
        if (rows <= 0 || columns <= 0 || (long)rows * columns > MaximumElements)
            throw new ArgumentOutOfRangeException(nameof(rows), "Only positive bounded matrices up to 4096 cells are admitted.");
    }

    internal static double RequireFinite(double value)
    {
        if (!double.IsFinite(value))
            throw new ArithmeticException("Nonfinite binary64 input or intermediate result is not admitted.");
        return value;
    }
}

// One scalar responsibility shared by both immutable representations. The
// per-call value counters describe the actual phases, not estimated work.
internal struct FrobeniusAccumulator64
{
    private double _scale, _sum;
    private int _scaleVisits, _sumVisits, _ratios, _sqrt, _product;
    internal readonly bool HasPositiveScale => _scale > 0d;

    internal void ObserveScale(double value)
    {
        var magnitude = global::System.Math.Abs(value);
        _scaleVisits++;
        if (magnitude > _scale) _scale = magnitude;
    }

    internal void Accumulate(double value)
    {
        var ratio = value / _scale;
        _sumVisits++;
        _sum += ratio * ratio;
        _ratios++;
    }

    internal (double Norm, int Scale, int Sum, int Ratios, int Sqrt, int Product, int Auxiliary) Finish()
    {
        if (!HasPositiveScale) return (0d, _scaleVisits, 0, 0, 0, 0, 0);
        var root = global::System.Math.Sqrt(_sum);
        _sqrt++;
        var result = _scale * root;
        _product++;
        return (FiniteMatrix64.RequireFinite(result), _scaleVisits, _sumVisits, _ratios, _sqrt, _product, 0);
    }
}

/// <summary>Bounded immutable vector, separate from exact quantities and binary transport.</summary>
public sealed class FiniteVector64
{
    private readonly ImmutableArray<double> _values;
    private FiniteVector64(ImmutableArray<double> values) => _values = values;

    public int Length => _values.Length;
    public NumericalPrecisionKind Precision => NumericalPrecisionKind.FiniteBinary64;

    public static FiniteVector64 Create(IEnumerable<double> values)
    {
        ArgumentNullException.ThrowIfNull(values);
        var copy = values.Take(FiniteMatrix64.MaximumElements + 1).ToImmutableArray();
        return CreateValidated(copy);
    }

    internal static FiniteVector64 CreateValidated(ImmutableArray<double> values)
    {
        if (values.IsDefaultOrEmpty || values.Length > FiniteMatrix64.MaximumElements)
            throw new ArgumentOutOfRangeException(nameof(values), "Vector length must be 1..4096.");
        foreach (var value in values)
            FiniteMatrix64.RequireFinite(value);
        return new(values);
    }

    internal ReadOnlySpan<double> AsReadOnlySpan() => _values.AsSpan();

    public double At(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        if (index >= Length)
            throw new ArgumentOutOfRangeException(nameof(index));
        return _values[index];
    }

    public double Dot(FiniteVector64 other)
    {
        ArgumentNullException.ThrowIfNull(other);
        if (other.Length != Length)
            throw new ArgumentException("Dot product requires equal lengths.", nameof(other));
        var result = 0d;
        var left = _values.AsSpan();
        var right = other._values.AsSpan();
        for (var i = 0; i < left.Length; i++)
            result = FiniteMatrix64.RequireFinite(result +
                FiniteMatrix64.RequireFinite(left[i] * right[i]));
        return result;
    }
}

/// <summary>Admitted sparse storage: sorted, unique, nonzero coordinates; no implicit provider.</summary>
public sealed record SparseEntry64(int Row, int Column, double Value);

public sealed class SparseMatrix64
{
    private SparseMatrix64(int rows, int columns, ImmutableArray<SparseEntry64> entries)
    {
        Rows = rows;
        Columns = columns;
        Entries = entries;
    }

    public int Rows { get; }
    public int Columns { get; }
    public int NonZeroCount => Entries.Length;
    public ImmutableArray<SparseEntry64> Entries { get; }

    public static SparseMatrix64 Create(int rows, int columns, IEnumerable<SparseEntry64> entries)
    {
        ArgumentNullException.ThrowIfNull(entries);
        FiniteMatrix64.ValidateShape(rows, columns);
        var copied = entries.Take(FiniteMatrix64.MaximumElements + 1).ToArray();
        if (copied.Length > FiniteMatrix64.MaximumElements)
            throw new ArgumentOutOfRangeException(nameof(entries), "Sparse entry budget exceeded.");
        var used = new HashSet<(int, int)>();
        foreach (var entry in copied)
        {
            if (entry is null || entry.Row < 0 || entry.Column < 0 ||
                entry.Row >= rows || entry.Column >= columns)
                throw new ArgumentException("Invalid or out-of-range sparse coordinate.", nameof(entries));
            FiniteMatrix64.RequireFinite(entry.Value);
            if (entry.Value == 0 || !used.Add((entry.Row, entry.Column)))
                throw new ArgumentException("Sparse coordinates must be unique and nonzero.", nameof(entries));
        }
        return new(rows, columns, copied.OrderBy(e=>e.Row).ThenBy(e=>e.Column).ToImmutableArray());
    }

    /// <summary>Import canonical compressed sparse rows without sorting or aliasing caller arrays.</summary>
    public static SparseMatrix64 FromCsr(int rows, int columns, int[] rowOffsets, int[] columnIndices, double[] values) =>
        ImportCompressed(rows, columns, false, rowOffsets, columnIndices, values, null);

    /// <summary>Import canonical compressed sparse columns as immutable row-major coordinates.</summary>
    public static SparseMatrix64 FromCsc(int rows, int columns, int[] columnOffsets, int[] rowIndices, double[] values) =>
        ImportCompressed(rows, columns, true, columnOffsets, rowIndices, values, null);

    /// <summary>Return an immutable canonical compressed-row snapshot.</summary>
    public (ImmutableArray<int> RowOffsets, ImmutableArray<int> ColumnIndices, ImmutableArray<double> Values) ToCsr() =>
        ExportCompressed(false, null);

    /// <summary>Return an immutable canonical compressed-column snapshot.</summary>
    public (ImmutableArray<int> ColumnOffsets, ImmutableArray<int> RowIndices, ImmutableArray<double> Values) ToCsc() =>
        ExportCompressed(true, null);

    // Non-public, per-call observation of the same production loops. Public
    // calls pass null: no observation allocation or shared mutable state.
    private sealed class CompressedTraversal
    {
        public int Offsets, Segments, CheckedEntries, Counts, Prefix, Cursors, Writes;
    }

    private static SparseMatrix64 ImportCompressed(int rows, int columns, bool csc, int[]? offsets, int[]? indices, double[]? values, CompressedTraversal? work)
    {
        ArgumentNullException.ThrowIfNull(offsets);
        ArgumentNullException.ThrowIfNull(indices);
        ArgumentNullException.ThrowIfNull(values);
        FiniteMatrix64.ValidateShape(rows, columns);
        if (offsets.Length > FiniteMatrix64.MaximumElements + 1)
            throw new ArgumentOutOfRangeException(nameof(offsets));
        if (indices.Length > FiniteMatrix64.MaximumElements)
            throw new ArgumentOutOfRangeException(nameof(indices));
        if (values.Length > FiniteMatrix64.MaximumElements)
            throw new ArgumentOutOfRangeException(nameof(values));
        int major = csc ? columns : rows, minor = csc ? rows : columns, n = values.Length;
        if (offsets.Length != major + 1 || indices.Length != n || n > rows * columns)
            throw new ArgumentException("Compressed length mismatch.");
        for (int a = 0; a <= major; a++)
        {
            if (work is not null) work.Offsets++;
            int offset = offsets[a];
            if (offset < 0 || offset > n || (a == 0 && offset != 0) ||
                (a > 0 && offset < offsets[a - 1]) || (a == major && offset != n))
                throw new ArgumentException("Invalid offset.");
        }
        for (int a = 0; a < major; a++)
        {
            if (work is not null) work.Segments++;
            int previous = -1;
            for (int k = offsets[a]; k < offsets[a + 1]; k++)
            {
                if (work is not null) work.CheckedEntries++;
                int b = indices[k];
                if (b < 0 || b >= minor || b <= previous || values[k] == 0d)
                    throw new ArgumentException("Invalid index or zero.");
                FiniteMatrix64.RequireFinite(values[k]);
                previous = b;
            }
        }
        // All input validation completed before constructing any result.
        var entries = ImmutableArray.CreateBuilder<SparseEntry64>(n);
        if (!csc)
        {
            for (int a = 0; a < major; a++)
            {
                if (work is not null) work.Segments++;
                for (int k = offsets[a]; k < offsets[a + 1]; k++)
                {
                    entries.Add(new SparseEntry64(a, indices[k], values[k]));
                    if (work is not null) work.Writes++;
                }
            }
        }
        else
        {
            // Count by row, turn counts into starting cursors, scatter by increasing column.
            var cursor = new int[rows];
            for (int k = 0; k < n; k++) { cursor[indices[k]]++; if (work is not null) work.Counts++; }
            int sum = 0;
            for (int row = 0; row < rows; row++)
            {
                int count = cursor[row]; cursor[row] = sum; sum += count;
                if (work is not null) work.Prefix++;
            }
            entries.Count = n;
            for (int a = 0; a < major; a++)
            {
                if (work is not null) work.Segments++;
                for (int k = offsets[a]; k < offsets[a + 1]; k++)
                {
                    int row = indices[k];
                    entries[cursor[row]++] = new SparseEntry64(row, a, values[k]);
                    if (work is not null) work.Cursors++; if (work is not null) work.Writes++;
                }
            }
        }
        return new(rows, columns, entries.MoveToImmutable());
    }

    private (ImmutableArray<int> Offsets, ImmutableArray<int> Indices, ImmutableArray<double> Values) ExportCompressed(bool csc, CompressedTraversal? work)
    {
        int major = csc ? Columns : Rows, n = NonZeroCount;
        var offsets = ImmutableArray.CreateBuilder<int>(major + 1);
        offsets.Count = major + 1;
        var indices = ImmutableArray.CreateBuilder<int>(n); indices.Count = n;
        var values = ImmutableArray.CreateBuilder<double>(n); values.Count = n;
        foreach (var e in Entries) { offsets[(csc ? e.Column : e.Row) + 1]++; if (work is not null) work.Counts++; }
        for (int a = 1; a <= major; a++) { offsets[a] += offsets[a - 1]; if (work is not null) work.Prefix++; }
        int[]? cursor = csc ? new int[major] : null;
        if (cursor is not null)
            for (int a = 0; a < major; a++) { cursor[a] = offsets[a]; if (work is not null) work.Cursors++; }
        int k = 0;
        foreach (var e in Entries)
        {
            int destination = cursor is null ? k : cursor[e.Column]++;
            if (cursor is not null && work is not null) work.Cursors++;
            indices[destination] = csc ? e.Row : e.Column;
            values[destination] = e.Value;
            k++; if (work is not null) work.Writes++;
        }
        return (offsets.MoveToImmutable(), indices.MoveToImmutable(), values.MoveToImmutable());
    }

    /// <summary>Approximate Frobenius norm over stored nonzero entries; refuses a nonfinite final result.</summary>
    public double FrobeniusNorm() => FrobeniusNormCore().Norm;

    private (double Norm, int Scale, int Sum, int Ratios, int Sqrt, int Product, int Auxiliary) FrobeniusNormCore()
    {
        var entries = Entries.AsSpan();
        var accumulator = new FrobeniusAccumulator64();
        foreach (var entry in entries) accumulator.ObserveScale(entry.Value);
        if (accumulator.HasPositiveScale)
            foreach (var entry in entries) accumulator.Accumulate(entry.Value);
        return accumulator.Finish();
    }

    public FiniteMatrix64 ToDense()
    {
        var values = new double[checked(Rows * Columns)];
        foreach (var entry in Entries)
            values[entry.Row * Columns + entry.Column] = entry.Value;
        return FiniteMatrix64.Create(Rows, Columns, values);
    }
}

/// <summary>
/// Lossless within the admitted finite binary64 IR subset. Exact IR requires
/// a separate explicit rational-to-binary64 policy, never silent widening.
/// </summary>
public static class NumericalMatrixTransport
{
    public static IrMatrix ToApproximateIr(FiniteMatrix64 matrix)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        var data = matrix.ToProviderArrayCopy();
        var nodes = new List<IrScalar>(checked(matrix.Rows * matrix.Columns));
        for (var row = 0; row < matrix.Rows; row++)
            for (var col = 0; col < matrix.Columns; col++)
                nodes.Add(IrFiniteBinary64Scalar.FromDouble(data[row, col]));
        return IrMatrix.Create(matrix.Rows, matrix.Columns, nodes);
    }

    public static FiniteMatrix64 FromApproximateIr(IrMatrix matrix)
    {
        ArgumentNullException.ThrowIfNull(matrix);
        if (matrix.Elements.Any(node => node is not IrFiniteBinary64Scalar))
            throw new NotSupportedException("No implicit conversion from exact rational IR to binary64.");
        return FiniteMatrix64.Create(matrix.Rows, matrix.Columns,
            matrix.Elements.Cast<IrFiniteBinary64Scalar>().Select(node => node.Value));
    }
}
