using System.Collections.Immutable;
using System.Reflection;
using System.Security.Cryptography;
using dw.quantities;
using Dw.Tools.Math.Ir;
using Dw.Tools.Math.Symbolics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Symbolics.Tests;

[TestClass]
public sealed class M16SymbolicRootCompatibilityTests
{
    [TestMethod]
    public void RetainsHistoricalElementarySolvingPublicContract()
    {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
        var solver = typeof(SymbolicExactRealSolving);
        var method = solver.GetMethod("Solve", flags, null,
            new[] { typeof(IrNode), typeof(IrRelationKind), typeof(IrNode), typeof(IrSymbol), typeof(IrScalarDomain) }, null);
        Assert.IsNotNull(method);
        Assert.AreEqual(typeof(SymbolicRealSolvingResult), method.ReturnType);
        Assert.IsTrue(method.IsStatic && !method.IsGenericMethod);
        Assert.AreEqual(IrScalarDomain.Real, method.GetParameters()[4].DefaultValue);
        Assert.AreEqual(1, solver.GetMethods(flags).Length);
        Assert.AreEqual(2, solver.GetFields(flags).Length);
        Assert.AreEqual("real-elementary-solution-sets/exact/v1", solver.GetField("Rule", flags)!.GetRawConstantValue());
        Assert.AreEqual(128, solver.GetField("MaximumRationalBits", flags)!.GetRawConstantValue());
        CollectionAssert.AreEqual(new[] { "Finite", "Empty", "LowerClosedRay", "UpperClosedRay", "AllReal",
            "Unknown", "Unsupported", "UnsupportedDomain", "UnsupportedUnits", "UnsupportedAssumptions", "BudgetExceeded" },
            Enum.GetNames<SymbolicRealSolvingStatus>());
        var result = typeof(SymbolicRealSolvingResult);
        Assert.IsNotNull(result.GetConstructor(new[] { typeof(SymbolicRealSolvingStatus), typeof(ImmutableArray<ExactRational>),
            typeof(ExactRational?), typeof(string), typeof(string), typeof(string), typeof(string) }));
        (string Name, Type Type)[] properties =
        [
            ("Status", typeof(SymbolicRealSolvingStatus)), ("Roots", typeof(ImmutableArray<ExactRational>)),
            ("ClosedBound", typeof(ExactRational?)), ("RuleId", typeof(string)),
            ("LeftSemanticSha256", typeof(string)), ("RightSemanticSha256", typeof(string)),
            ("VariableIdentity", typeof(string)), ("IsQualified", typeof(bool)), ("IsComplete", typeof(bool))
        ];
        Assert.AreEqual(properties.Length, result.GetProperties(flags).Length);
        foreach (var (name, type) in properties)
        {
            var property = result.GetProperty(name, flags);
            Assert.IsNotNull(property, name);
            Assert.AreEqual(type, property.PropertyType, name);
        }
        var assembly = solver.Assembly;
        Assert.AreEqual("dw.tools.math.symbolics", assembly.GetName().Name);
        Console.WriteLine("MATH-RS684-SYMBOLIC|historicalContract=true|rootBudget=128|sha256="
            + Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(assembly.Location))).ToLowerInvariant() + "|PASS");
    }
}
