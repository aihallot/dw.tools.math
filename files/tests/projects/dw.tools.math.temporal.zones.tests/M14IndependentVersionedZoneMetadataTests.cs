using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Zones.Tests;

/// <summary>Compiled signature checks beyond the historical member-name roster.</summary>
[TestClass]
public sealed class M14IndependentVersionedZoneMetadataTests
{
    private const BindingFlags DeclaredPublic = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

    [TestMethod]
    [DataRow(typeof(ZoneRulesetIdentity))]
    [DataRow(typeof(VersionedZoneId))]
    [DataRow(typeof(ZonedTemporalValue))]
    [DataRow(typeof(WindowsZoneMappingIdentity))]
    public void RecordSynthesizedSignaturesAreExact(Type owner)
    {
        Assert.IsTrue(owner.IsSealed);
        Assert.IsTrue(owner.IsClass);
        var methods = owner.GetMethods(DeclaredPublic).Where(m => !m.IsSpecialName || m.Name.StartsWith("op_", StringComparison.Ordinal) || m.Name == "<Clone>$").ToArray();
        // The compiler may mark the clone special; include it by its exact metadata name.
        Assert.AreEqual(7, methods.Length);
        RequireMethod(methods, "<Clone>$", owner, false);
        RequireMethod(methods, "Equals", typeof(bool), false, typeof(object));
        RequireMethod(methods, "Equals", typeof(bool), false, owner);
        RequireMethod(methods, "GetHashCode", typeof(int), false);
        RequireMethod(methods, "ToString", typeof(string), false);
        RequireMethod(methods, "op_Equality", typeof(bool), true, owner, owner);
        RequireMethod(methods, "op_Inequality", typeof(bool), true, owner, owner);
    }

    private static void RequireMethod(MethodInfo[] methods, string name, Type result, bool isStatic, params Type[] parameters)
    {
        var matches = methods.Where(m => m.Name == name && m.GetParameters().Select(p => p.ParameterType).SequenceEqual(parameters)).ToArray();
        Assert.AreEqual(1, matches.Length, name);
        var method = matches[0];
        Assert.AreEqual(result, method.ReturnType, name);
        Assert.AreEqual(isStatic, method.IsStatic, name);
        Assert.IsFalse(method.IsGenericMethod, name);
    }

    [TestMethod]
    public void MappingCandidateNullabilityAndResolvedResultAreExplicit()
    {
        var context = new NullabilityInfoContext();
        var owner = typeof(ZoneLocalMapping);
        foreach (var name in new[] { "First", "Second" })
        {
            var property = owner.GetProperty(name, DeclaredPublic);
            Assert.IsNotNull(property, name);
            Assert.AreEqual(typeof(ZonedTemporalValue), property!.PropertyType, name);
            Assert.AreEqual(NullabilityState.Nullable, context.Create(property).ReadState, name);
            Assert.IsNull(property.SetMethod, name);
        }
        var resolve = owner.GetMethod("Resolve", new[] { typeof(ZoneLocalResolutionPolicy) });
        Assert.IsNotNull(resolve);
        Assert.AreEqual(typeof(ZonedTemporalValue), resolve!.ReturnType);
        Assert.AreEqual(NullabilityState.NotNull, context.Create(resolve.ReturnParameter).ReadState);
        var rawIds = typeof(WindowsZoneMappingResult).GetProperty("RawZoneIds", DeclaredPublic);
        Assert.IsNotNull(rawIds);
        var rawNullability = context.Create(rawIds!);
        Assert.AreEqual(typeof(IReadOnlyList<string>), rawIds!.PropertyType);
        Assert.AreEqual(NullabilityState.NotNull, rawNullability.ReadState);
        Assert.AreEqual(1, rawNullability.GenericTypeArguments.Length);
        Assert.AreEqual(NullabilityState.NotNull, rawNullability.GenericTypeArguments[0].ReadState);
    }
}
