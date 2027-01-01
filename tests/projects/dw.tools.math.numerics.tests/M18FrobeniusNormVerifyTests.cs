using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Dw.Tools.Math.Numerics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Numerics.Tests;

[TestClass]
public sealed class M18FrobeniusNormVerifyTests
{
    private static long Bits(double value) => BitConverter.DoubleToInt64Bits(value);
    private static double NegativeZero => BitConverter.Int64BitsToDouble(long.MinValue);
    private static void Equal(double expected, double actual)
    {
        if (expected == 0d) { Assert.AreEqual(0L, Bits(actual)); return; }
        Assert.IsTrue(double.IsFinite(actual) && actual > 0d);
        if (double.IsSubnormal(expected))
            Assert.IsTrue(global::System.Math.Abs(Bits(actual) - Bits(expected)) <= 2L);
        else
            Assert.IsTrue(global::System.Math.Abs(actual - expected) / expected <= 2e-12);
    }

    private static void Check(int rows, int columns, double[] data, double expected)
    {
        Equal(expected, FiniteMatrix64.Create(rows, columns, data).FrobeniusNorm());
        var entries = data.Select((v,i) => new SparseEntry64(i / columns,i % columns,v)).Where(e => e.Value != 0d);
        Equal(expected, SparseMatrix64.Create(rows, columns, entries).FrobeniusNorm());
    }

    [TestMethod]
    public void IndependentNormLiteralAndCrossFormat()
    {
        var grid = new double[35]; grid[6]=3; grid[15]=-4; grid[18]=12; grid[28]=-84;
        Check(5,7,grid,85);
        Equal(85,SparseMatrix64.FromCsr(5,7,[0,1,1,3,3,4],[6,1,4,0],[3,-4,12,-84]).FrobeniusNorm());
        Equal(85,SparseMatrix64.FromCsc(5,7,[0,1,2,2,2,3,3,4],[4,2,2,0],[-84,-4,12,3]).FrobeniusNorm());
        Check(5,7,grid.Select(v => -v).ToArray(),85);
        Check(5,7,grid.Select(v => 2*v).ToArray(),170);
        var transpose = new double[35];
        for (int i=0;i<35;i++) transpose[(i%7)*5+i/7]=grid[i];
        Check(7,5,transpose,85);
    }

    [TestMethod]
    public void IndependentNormAllMasksAndTransposes()
    {
        int cases=0;
        for (int mask=0;mask<4096;mask++)
        {
            var a=new double[12]; var b=new double[12]; int squares=0;
            for (int i=0;i<12;i++)
            {
                if ((mask & (1<<i)) == 0) continue;
                int magnitude=i+1; int value=(i%2==0?1:-1)*magnitude;
                a[i]=value; b[(i%4)*3+i/4]=value;
                squares+=magnitude*magnitude;
            }
            double expected=global::System.Math.Sqrt(squares);
            Check(3,4,a,expected); Check(4,3,b,expected); cases+=2;
        }
        Assert.AreEqual(8192,cases);
        Console.WriteLine("M18-FROBENIUS-VERIFY|masks=4096|shapes=8192|calls=16384|PASS");
    }

    [TestMethod]
    public void IndependentNormBoundsAndExtremeBits()
    {
        foreach (var (r,c) in new[] {(1,4096),(4096,1),(64,64)})
        {
            var data=new double[4096]; Check(r,c,data,0);
            data[^1]=-7; Check(r,c,data,7);
            for (int i=0;i<data.Length;i++) data[i]=i%2==0?3:-4;
            Check(r,c,data,global::System.Math.Sqrt(51200));
        }
        Check(1,2,[0d,NegativeZero],0);
        foreach (double value in new[] {double.MaxValue,-double.MaxValue,double.Epsilon,-double.Epsilon})
        {
            long expected=Bits(global::System.Math.Abs(value));
            Assert.AreEqual(expected,Bits(FiniteMatrix64.Create(1,1,[value]).FrobeniusNorm()));
            Assert.AreEqual(expected,Bits(SparseMatrix64.Create(1,1,[new SparseEntry64(0,0,value)]).FrobeniusNorm()));
        }
        foreach(int exponent in new[] {900,-900,1020,-1074})
        {
            double a=global::System.Math.ScaleB(3d,exponent), b=global::System.Math.ScaleB(4d,exponent);
            Check(1,2,[a,-b],global::System.Math.ScaleB(5d,exponent));
        }
    }

    [TestMethod]
    public void IndependentNormRefusalsOwnershipAndReplay()
    {
        int refusals=0;
        foreach (var (r,c) in new[] {(0,1),(1,0),(-1,1),(1,-1),(1,4097),(4097,1),(int.MaxValue,int.MaxValue)})
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => FiniteMatrix64.Create(r,c,Array.Empty<double>()));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => SparseMatrix64.Create(r,c,Array.Empty<SparseEntry64>()));
            refusals+=2;
        }
        foreach (double v in new[] {double.NaN,double.PositiveInfinity,double.NegativeInfinity})
        {
            Assert.ThrowsExactly<ArithmeticException>(() => FiniteMatrix64.Create(1,1,[v]));
            Assert.ThrowsExactly<ArithmeticException>(() => SparseMatrix64.Create(1,1,[new SparseEntry64(0,0,v)]));
            refusals+=2;
        }
        Assert.ThrowsExactly<ArgumentException>(() => SparseMatrix64.Create(1,1,[new SparseEntry64(0,0,1),new SparseEntry64(0,0,2)]));
        foreach(double v in new[] {0d,NegativeZero})
            Assert.ThrowsExactly<ArgumentException>(() => SparseMatrix64.Create(1,1,[new SparseEntry64(0,0,v)]));
        refusals+=3;
        var denseOverflow=FiniteMatrix64.Create(1,2,[double.MaxValue,double.MaxValue]);
        var sparseOverflow=SparseMatrix64.Create(1,2,[new SparseEntry64(0,0,double.MaxValue),new SparseEntry64(0,1,double.MaxValue)]);
        Assert.ThrowsExactly<ArithmeticException>(() => denseOverflow.FrobeniusNorm());
        Assert.ThrowsExactly<ArithmeticException>(() => sparseOverflow.FrobeniusNorm());
        refusals+=2; Assert.AreEqual(25,refusals);
        double[] input=[3,-4]; SparseEntry64[] entries=[new(0,0,3),new(0,1,-4)];
        var dense=FiniteMatrix64.Create(1,2,input); var sparse=SparseMatrix64.Create(1,2,entries);
        long d=Bits(dense.FrobeniusNorm()), s=Bits(sparse.FrobeniusNorm());
        input[0]=99; entries[0]=new(0,0,99);
        Assert.AreEqual(3d,dense.At(0,0)); Assert.AreEqual(-4d,dense.At(0,1));
        CollectionAssert.AreEqual(new[] {new SparseEntry64(0,0,3),new SparseEntry64(0,1,-4)},sparse.Entries.ToArray());
        Equal(5,dense.FrobeniusNorm()); Equal(5,sparse.FrobeniusNorm());
        Assert.AreEqual(d,Bits(dense.FrobeniusNorm())); Assert.AreEqual(s,Bits(sparse.FrobeniusNorm()));
        Console.WriteLine("M18-FROBENIUS-VERIFY-REFUSAL|refusals=25|ownership=2|PASS");
    }

    [TestMethod]
    public void ActualNormMetadataMatchesDocumentedOnlyDisposition()
    {
        foreach (var (type,variant) in new[] {(typeof(FiniteMatrix64),"dense"),(typeof(SparseMatrix64),"sparse")})
        {
            string relative=$"docs/discovery/qualification/m18-frobenius-{variant}-api-disposition.json";
            DirectoryInfo? directory=new(AppContext.BaseDirectory);
            while(directory is not null && !File.Exists(Path.Combine(directory.FullName,relative))) directory=directory.Parent;
            Assert.IsNotNull(directory);
            using var doc=JsonDocument.Parse(File.ReadAllText(Path.Combine(directory!.FullName,relative)));
            var root=doc.RootElement;
            Assert.AreEqual(1,root.GetProperty("schemaVersion").GetInt32());
            Assert.AreEqual("bounded-member-disposition",root.GetProperty("kind").GetString());
            Assert.AreEqual(type.FullName,root.GetProperty("type").GetString());
            Assert.AreEqual(type.Assembly.GetName().Name,root.GetProperty("assembly").GetString());
            Assert.AreEqual("2c35a87a3be0f2ea032f010a5bdca4525a8e0648",root.GetProperty("sourceResultCommit").GetString());
            Assert.AreEqual("5992e2b82e56c9edca311a9e63d222c34b48ebae",root.GetProperty("sourceGitBlob").GetString());
            Assert.AreEqual("src/projects/dw.tools.math.numerics/NumericalMatrices.cs",root.GetProperty("source").GetString());
            var entry=root.GetProperty("entries").EnumerateArray().Single();
            Assert.AreEqual("FrobeniusNorm",entry.GetProperty("member").GetString());
            var method=type.GetMethods(BindingFlags.Public|BindingFlags.Instance|BindingFlags.Static|BindingFlags.DeclaredOnly).Single(m=>m.Name=="FrobeniusNorm");
            Assert.IsFalse(method.IsStatic); Assert.IsFalse(method.IsGenericMethod);
            Assert.AreEqual(method.IsStatic,entry.GetProperty("isStatic").GetBoolean());
            Assert.AreEqual(typeof(double),method.ReturnType);
            Assert.AreEqual(method.ReturnType.FullName,entry.GetProperty("returnType").GetString());
            Assert.AreEqual(0,method.GetParameters().Length);
            Assert.IsNull(method.ReturnParameter.GetCustomAttribute<TupleElementNamesAttribute>());
            foreach(string name in new[] {"parameterNames","parameterTypes","tupleElementNames"}) Assert.AreEqual(0,entry.GetProperty(name).GetArrayLength());
            Assert.AreEqual("Documented",entry.GetProperty("status").GetString());
            Assert.IsFalse(entry.GetProperty("agentCallable").GetBoolean()); Assert.IsFalse(entry.GetProperty("brokerReady").GetBoolean());
        }
        Console.WriteLine("M18-FROBENIUS-VERIFY-METADATA|members=2|documented=2|agentCallable=0|brokerReady=0|PASS");
    }
}
