using System.Collections.Immutable;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Dw.Tools.Math.Numerics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Numerics.Tests;

[TestClass]
public sealed class M18SparseStorageVerifyTests
{
    private sealed record Compressed(int[] Offsets, int[] Indices, double[] Values);
    private sealed record Refusal(string Name, int Major, int Minor, int[]? Offsets, int[]? Indices, double[]? Values, Type Expected);

    private static Compressed Scan(double[,] grid, bool csc)
    {
        int major = grid.GetLength(csc ? 1 : 0), minor = grid.GetLength(csc ? 0 : 1);
        var offsets = new List<int> { 0 };
        var indices = new List<int>();
        var values = new List<double>();
        for (int a = 0; a < major; a++)
        {
            for (int b = 0; b < minor; b++)
            {
                double v = csc ? grid[b, a] : grid[a, b];
                if (v == 0d) continue;
                indices.Add(b);
                values.Add(v);
            }
            offsets.Add(values.Count);
        }
        return new(offsets.ToArray(), indices.ToArray(), values.ToArray());
    }

    private static SparseMatrix64 Import(int r, int c, bool csc, int[]? offsets, int[]? indices, double[]? values) =>
        csc ? SparseMatrix64.FromCsc(r, c, offsets!, indices!, values!) : SparseMatrix64.FromCsr(r, c, offsets!, indices!, values!);

    private static (ImmutableArray<int> Offsets, ImmutableArray<int> Indices, ImmutableArray<double> Values) Export(SparseMatrix64 matrix, bool csc) =>
        csc ? matrix.ToCsc() : matrix.ToCsr();

    private static long[] Bits(IEnumerable<double> values) => values.Select(BitConverter.DoubleToInt64Bits).ToArray();

    private static void Equal(Compressed expected, (ImmutableArray<int> Offsets, ImmutableArray<int> Indices, ImmutableArray<double> Values) actual)
    {
        CollectionAssert.AreEqual(expected.Offsets, actual.Offsets.ToArray());
        CollectionAssert.AreEqual(expected.Indices, actual.Indices.ToArray());
        CollectionAssert.AreEqual(Bits(expected.Values), Bits(actual.Values));
    }

    private static void Check(double[,] grid, Compressed csr, Compressed csc)
    {
        int rows = grid.GetLength(0), columns = grid.GetLength(1);
        foreach (bool byColumn in new[] { false, true })
        {
            var input = byColumn ? csc : csr;
            var matrix = Import(rows, columns, byColumn, input.Offsets, input.Indices, input.Values);
            Assert.AreEqual(rows, matrix.Rows);
            Assert.AreEqual(columns, matrix.Columns);
            var dense = matrix.ToDense();
            int k = 0;
            for (int r = 0; r < rows; r++)
            for (int c = 0; c < columns; c++)
            {
                long expected = BitConverter.DoubleToInt64Bits(grid[r,c]);
                Assert.AreEqual(expected, BitConverter.DoubleToInt64Bits(dense.At(r,c)));
                if (grid[r,c] == 0d) continue;
                Assert.IsTrue(k < matrix.Entries.Length);
                var actual = matrix.Entries[k++];
                Assert.AreEqual(r, actual.Row);
                Assert.AreEqual(c, actual.Column);
                Assert.AreEqual(expected, BitConverter.DoubleToInt64Bits(actual.Value));
            }
            Assert.AreEqual(k, matrix.Entries.Length);
            Assert.AreEqual(k, matrix.NonZeroCount);
            Equal(csr, Export(matrix, false));
            Equal(csc, Export(matrix, true));
        }
    }

    [TestMethod]
    public void IndependentLiteralAndCrossFormat()
    {
        double[,] dense = { {0,0,0,0,0,0,2}, {0,0,0,0,0,0,0}, {0,-3,0,0,5,0,0}, {0,0,0,0,0,0,0}, {-7,0,0,0,0,0,11} };
        Check(dense, new([0,1,1,3,3,5], [6,1,4,0,6], [2,-3,5,-7,11]),
            new([0,1,2,2,2,3,3,5], [4,2,2,0,4], [-7,-3,5,2,11]));
    }

    [TestMethod]
    public void IndependentAllMasksAndTransposes()
    {
        int cases = 0;
        for (int mask = 0; mask < 4096; mask++)
        {
            var normal = new double[3,4];
            var transposed = new double[4,3];
            for (int i = 0; i < 12; i++)
            {
                if ((mask & (1 << i)) == 0) continue;
                double v = (i % 2 == 0 ? 1 : -1) * (i + 1);
                normal[i/4,i%4] = v;
                transposed[i%4,i/4] = v;
            }
            foreach (var grid in new[] { normal, transposed })
            {
                Check(grid, Scan(grid, false), Scan(grid, true));
                cases++;
            }
        }
        Assert.AreEqual(8192, cases);
        Console.WriteLine("M18-SPARSE-VERIFY|masks=4096|shapes=8192|PASS");
    }

    [TestMethod]
    public void IndependentBoundsAndExtremeBits()
    {
        foreach (var (rows, columns) in new[] { (1,4096), (4096,1), (64,64) })
        {
            var grid = new double[rows,columns];
            Check(grid, Scan(grid,false), Scan(grid,true));
            for (int r = 0; r < rows; r++)
            for (int c = 0; c < columns; c++)
                grid[r,c] = ((r*columns+c)%2 == 0 ? 1 : -1) * (r*columns+c+1);
            Check(grid, Scan(grid,false), Scan(grid,true));
        }
        double[,] extreme = { {0,0,0,0}, {0,double.MaxValue,-double.MaxValue,0}, {0,double.Epsilon,-double.Epsilon,0}, {0,0,0,0} };
        Check(extreme, Scan(extreme,false), Scan(extreme,true));
    }

    private static Refusal[] RefusalWitnesses()
    {
        var argument = typeof(ArgumentException);
        var range = typeof(ArgumentOutOfRangeException);
        var missing = typeof(ArgumentNullException);
        var arithmetic = typeof(ArithmeticException);
        return
        [
            new("null offsets", 2, 2, null, [0], [1], missing),
            new("null indices", 2, 2, [0, 1, 1], null, [1], missing),
            new("null values", 2, 2, [0, 1, 1], [0], null, missing),
            new("zero major", 0, 2, [0], [], [], range),
            new("negative minor", 2, -1, [0, 0, 0], [], [], range),
            new("over major", 4097, 1, [0], [], [], range),
            new("over minor", 1, 4097, [0, 0], [], [], range),
            new("overflow shape", int.MaxValue, int.MaxValue, [0], [], [], range),
            new("over offsets", 2, 2, new int[4098], [], [], range),
            new("over indices", 2, 2, [0, 0, 0], new int[4097], [], range),
            new("over values", 2, 2, [0, 0, 0], [], new double[4097], range),
            new("short offsets", 2, 2, [0, 1], [0], [1], argument),
            new("extra offsets", 2, 2, [0, 1, 1, 1], [0], [1], argument),
            new("short indices", 2, 2, [0, 1, 1], [], [1], argument),
            new("short values", 2, 2, [0, 1, 1], [0], [], argument),
            new("first nonzero", 2, 2, [1, 1, 1], [0], [1], argument),
            new("last mismatch", 2, 2, [0, 0, 0], [0], [1], argument),
            new("negative offset", 2, 2, [0, -1, 1], [0], [1], argument),
            new("out of range offset", 2, 2, [0, 2, 1], [0], [1], argument),
            new("decreasing offsets", 3, 2, [0, 1, 0, 1], [0], [1], argument),
            new("negative minor index", 2, 2, [0, 1, 1], [-1], [1], argument),
            new("minor index at limit", 2, 2, [0, 1, 1], [2], [1], argument),
            new("duplicate minor index", 2, 2, [0, 2, 2], [0, 0], [1, 2], argument),
            new("descending minor index", 2, 2, [0, 2, 2], [1, 0], [1, 2], argument),
            new("positive zero", 2, 2, [0, 1, 1], [0], [0d], argument),
            new("negative zero", 2, 2, [0, 1, 1], [0], [BitConverter.Int64BitsToDouble(long.MinValue)], argument),
            new("nan", 2, 2, [0, 1, 1], [0], [double.NaN], arithmetic),
            new("positive infinity", 2, 2, [0, 1, 1], [0], [double.PositiveInfinity], arithmetic),
            new("negative infinity", 2, 2, [0, 1, 1], [0], [double.NegativeInfinity], arithmetic)
        ];
    }



    [TestMethod]
    public void IndependentRefusalsOwnershipAndReplay()
    {
        int cases = 0;
        foreach (bool csc in new[] { false, true })
        {
            foreach (var w in RefusalWitnesses())
            {
                Exception? failure = null;
                try { _ = Import(csc ? w.Minor : w.Major, csc ? w.Major : w.Minor, csc, w.Offsets, w.Indices, w.Values); }
                catch (Exception ex) { failure = ex; }
                Assert.IsNotNull(failure, w.Name);
                Assert.AreEqual(w.Expected, failure!.GetType(), w.Name);
                cases++;
            }
            double[,] grid = { {0,2,0}, {-3,0,7} };
            var input = Scan(grid,csc);
            var matrix = Import(2,3,csc,input.Offsets,input.Indices,input.Values);
            Array.Fill(input.Offsets,99); Array.Fill(input.Indices,99); Array.Fill(input.Values,99d);
            foreach (bool exportedCsc in new[] { false, true })
            {
                var first = Export(matrix,exportedCsc);
                var second = Export(matrix,exportedCsc);
                Equal(Scan(grid,exportedCsc),first);
                Equal(Scan(grid,exportedCsc),second);
                Assert.IsFalse(first.Offsets == second.Offsets);
                Assert.IsFalse(first.Indices == second.Indices);
                Assert.IsFalse(first.Values == second.Values);
            }
        }
        Assert.AreEqual(58,cases);
    }

    private static string TypeName(Type t) => t.IsGenericType
        ? t.GetGenericTypeDefinition().FullName!.Split((char)96)[0] + "<" + string.Join(",", t.GetGenericArguments().Select(TypeName)) + ">"
        : t.FullName!;

    private static string[] Strings(JsonElement element) => element.EnumerateArray().Select(x => x.GetString()!).ToArray();

    [TestMethod]
    public void ActualMetadataMatchesDocumentedOnlyDisposition()
    {
        const string relative = "docs/discovery/qualification/m18-sparse-storage-api-disposition.json";
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, relative))) directory = directory.Parent;
        Assert.IsNotNull(directory);
        using var document = JsonDocument.Parse(File.ReadAllText(Path.Combine(directory!.FullName, relative)));
        var root = document.RootElement;
        var type = typeof(SparseMatrix64);
        Assert.AreEqual(1, root.GetProperty("schemaVersion").GetInt32());
        Assert.AreEqual(type.FullName,root.GetProperty("type").GetString());
        Assert.AreEqual(type.Assembly.GetName().Name,root.GetProperty("assembly").GetString());
        Assert.AreEqual("cb9c1a6a2cb8ecabb18e885f67ce7f7d2daa2096",root.GetProperty("sourceGitBlob").GetString());
        Assert.AreEqual("src/projects/dw.tools.math.numerics/NumericalMatrices.cs",root.GetProperty("source").GetString());
        var entries = root.GetProperty("entries").EnumerateArray().ToArray();
        CollectionAssert.AreEqual(new[] {"FromCsr","FromCsc","ToCsr","ToCsc"},entries.Select(e => e.GetProperty("member").GetString()!).ToArray());
        foreach (var entry in entries)
        {
            string name = entry.GetProperty("member").GetString()!;
            var methods = type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.Instance | BindingFlags.DeclaredOnly).Where(m => m.Name == name).ToArray();
            Assert.AreEqual(1,methods.Length);
            var method = methods[0];
            bool importing = name.StartsWith("From",StringComparison.Ordinal);
            bool byColumn = name.EndsWith("Csc",StringComparison.Ordinal);
            Assert.AreEqual(importing,method.IsStatic);
            Assert.AreEqual(method.IsStatic,entry.GetProperty("isStatic").GetBoolean());
            Assert.AreEqual(importing ? type : typeof(ValueTuple<ImmutableArray<int>,ImmutableArray<int>,ImmutableArray<double>>),method.ReturnType);
            Assert.AreEqual(TypeName(method.ReturnType),entry.GetProperty("returnType").GetString());
            var parameters = method.GetParameters();
            string[] names = importing ? ["rows","columns",byColumn?"columnOffsets":"rowOffsets",byColumn?"rowIndices":"columnIndices","values"] : [];
            CollectionAssert.AreEqual(names,parameters.Select(p=>p.Name!).ToArray());
            CollectionAssert.AreEqual(names,Strings(entry.GetProperty("parameterNames")));
            Type[] types = importing ? [typeof(int),typeof(int),typeof(int[]),typeof(int[]),typeof(double[])] : [];
            CollectionAssert.AreEqual(types,parameters.Select(p=>p.ParameterType).ToArray());
            CollectionAssert.AreEqual(types.Select(TypeName).ToArray(),Strings(entry.GetProperty("parameterTypes")));
            string[] tuples = importing ? [] : [byColumn?"ColumnOffsets":"RowOffsets",byColumn?"RowIndices":"ColumnIndices","Values"];
            var attribute = method.ReturnParameter.GetCustomAttribute<TupleElementNamesAttribute>();
            CollectionAssert.AreEqual(tuples,attribute?.TransformNames.ToArray() ?? []);
            CollectionAssert.AreEqual(tuples,Strings(entry.GetProperty("tupleElementNames")));
            Assert.AreEqual("Documented",entry.GetProperty("status").GetString());
            Assert.IsFalse(entry.GetProperty("agentCallable").GetBoolean());
            Assert.IsFalse(entry.GetProperty("brokerReady").GetBoolean());
        }
        Console.WriteLine("M18-SPARSE-VERIFY-METADATA|members=4|documented=4|agentCallable=0|brokerReady=0|PASS");
    }
}
