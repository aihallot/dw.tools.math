using System.Collections.Immutable;
using System.Numerics;
using System.Reflection;
using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16IndependentStoichiometryApiTests
{
    private const BindingFlags DeclaredPublic = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
    private const string DispositionPath = "docs/discovery/qualification/m16-stoichiometry-api-disposition-rs763.json";
    private static readonly Type[] ExpectedTypes =
    [
        typeof(StoichiometricSide), typeof(ChemicalSpecies), typeof(ChemicalEquation),
        typeof(StoichiometryStatus), typeof(StoichiometricConservationResult), typeof(ExactStoichiometry),
        typeof(StoichiometricBalance), typeof(StoichiometricAmount), typeof(LimitingReagentResult)
    ];

    [TestMethod]
    public void CompiledDeclarationAndResultShapesAreExact()
    {
        Shape(typeof(ChemicalSpecies), 4, [typeof(ChemicalDataProvenance), typeof(StoichiometricSide), typeof(ImmutableArray<BigInteger>), typeof(BigInteger?)],
            ("Provenance", typeof(ChemicalDataProvenance)), ("Side", typeof(StoichiometricSide)),
            ("ComponentCounts", typeof(ImmutableArray<BigInteger>)), ("Charge", typeof(BigInteger?)));
        Shape(typeof(ChemicalEquation), 3, null,
            ("ComponentIds", typeof(ImmutableArray<string>)), ("Species", typeof(ImmutableArray<ChemicalSpecies>)));
        Shape(typeof(StoichiometricConservationResult), 3, null,
            ("Status", typeof(StoichiometryStatus)), ("Residuals", typeof(ImmutableArray<BigInteger>)), ("IsBalanced", typeof(bool?)));
        Shape(typeof(StoichiometricBalance), 4, null,
            ("Status", typeof(StoichiometryStatus)), ("Coefficients", typeof(ImmutableArray<BigInteger>)),
            ("Rank", typeof(int?)), ("Nullity", typeof(int?)));
        Shape(typeof(StoichiometricAmount), 2, [typeof(string), typeof(AmountOfSubstance)],
            ("EntityId", typeof(string)), ("Amount", typeof(AmountOfSubstance)));
        Shape(typeof(LimitingReagentResult), 5, null,
            ("Status", typeof(StoichiometryStatus)), ("ExtentInMoles", typeof(ExactRational?)),
            ("LimitingInputIds", typeof(ImmutableArray<string>)), ("RemainingInputs", typeof(ImmutableArray<StoichiometricAmount>)),
            ("ProducedOutputs", typeof(ImmutableArray<StoichiometricAmount>)));
        var nullability = new NullabilityInfoContext();
        Assert.AreEqual(NullabilityState.Nullable, nullability.Create(typeof(ChemicalSpecies).GetProperty("Provenance")!).ReadState);
        Assert.AreEqual(NullabilityState.Nullable, nullability.Create(typeof(StoichiometricAmount).GetProperty("EntityId")!).ReadState);
        Console.WriteLine("MATH-RS764-DECLARATION-RESULT-SHAPES|classes=6|PASS");
    }

    [TestMethod]
    public void CompiledEnumsFacadeAndExportedRostersAreBounded()
    {
        EnumShape(typeof(StoichiometricSide), ["Left", "Right"]);
        EnumShape(typeof(StoichiometryStatus), ["Success", "InvalidDeclaration", "UnsupportedModel", "ResourceLimit",
            "Cancelled", "InvalidBalance", "InvalidAmount", "NoNonzeroBalance", "Underdetermined", "NoStrictlyPositiveBalance"]);
        var facade = typeof(ExactStoichiometry);
        Assert.IsTrue(facade.IsPublic && facade.IsAbstract && facade.IsSealed && !facade.IsGenericType);
        Assert.AreEqual(0, facade.GetConstructors(DeclaredPublic).Length);
        Assert.AreEqual(0, facade.GetProperties(DeclaredPublic).Length);
        Assert.AreEqual(0, facade.GetFields(DeclaredPublic).Length);
        Assert.AreEqual(0, facade.GetEvents(DeclaredPublic).Length);
        Assert.AreEqual(3, facade.GetMethods(DeclaredPublic).Length);
        Assert.IsTrue(facade.GetMethods(DeclaredPublic).All(m => m.IsStatic && !m.IsGenericMethod));
        var assembly = facade.Assembly;
        Assert.AreEqual(120, assembly.GetExportedTypes().Length);
        Assert.AreEqual(81, typeof(AmountOfSubstance).Assembly.GetExportedTypes().Length);
        Assert.IsTrue(ExpectedTypes.All(t => assembly.GetExportedTypes().Contains(t)));
        var context = assembly.GetType("Dw.Tools.Math.Scientific.StoichiometryArithmeticContext", throwOnError: true)!;
        Assert.IsFalse(context.IsVisible);
        Console.WriteLine("MATH-RS764-ENUMS-FACADE|enums=2|facadeMethods=3|coreRoster=81|scientificRoster=120|PASS");
    }

    [TestMethod]
    public void DocumentaryDispositionMatchesTheNineCompiledPublicTypes()
    {
        using var ledger = ReadLedger();
        var root = ledger.RootElement;
        var entries = root.GetProperty("entries").EnumerateArray().ToArray();
        var types = ExpectedTypes.ToDictionary(t => t.FullName!, StringComparer.Ordinal);
        Assert.AreEqual(9, entries.Length);
        CollectionAssert.AreEquivalent(types.Keys.ToArray(), entries.Select(e => Text(e, "type")).ToArray());
        foreach (var entry in entries)
        {
            var type = types[Text(entry, "type")];
            Assert.AreEqual(type.Assembly.GetName().Name, Text(entry, "assembly"));
            Assert.AreEqual("Documented", Text(entry, "exposure"));
            Assert.IsFalse(entry.GetProperty("agentCallable").GetBoolean());
            Assert.IsFalse(entry.GetProperty("brokerReady").GetBoolean());
            var shape = entry.GetProperty("expectedCompiledShape");
            Assert.AreEqual(type.GetConstructors(DeclaredPublic).Length, shape.GetProperty("publicConstructors").GetInt32());
            Assert.AreEqual(type.GetMethods(DeclaredPublic).Length, shape.GetProperty("publicDeclaredMethodsIncludingAccessors").GetInt32());
            if (type.IsEnum)
            {
                Assert.AreEqual("enum-int32", Text(shape, "category"));
                var values = shape.GetProperty("values").EnumerateArray().ToArray();
                CollectionAssert.AreEqual(Enum.GetNames(type), values.Select(e => Text(e, "name")).ToArray());
                CollectionAssert.AreEqual(Enum.GetValues(type).Cast<object>().Select(x => Convert.ToInt32(x)).ToArray(),
                    values.Select(e => e.GetProperty("value").GetInt32()).ToArray());
                Assert.AreEqual(type.GetFields(DeclaredPublic).Count(f => f.IsStatic && f.IsLiteral), shape.GetProperty("publicStaticLiteralFields").GetInt32());
                Assert.IsNotNull(type.GetField(Text(shape, "enumUnderlyingValueField"), DeclaredPublic));
                continue;
            }
            Assert.AreEqual(type.IsAbstract ? "static-class" : "sealed-class", Text(shape, "category"));
            Assert.AreEqual(type.GetFields(DeclaredPublic).Length, shape.GetProperty("publicDeclaredFields").GetInt32());
            CollectionAssert.AreEquivalent(type.GetProperties(DeclaredPublic).Select(p => p.Name + ":" + TypeName(p.PropertyType)).ToArray(),
                shape.GetProperty("properties").EnumerateArray().Select(p => Text(p, "name") + ":" + Text(p, "type")).ToArray());
            CollectionAssert.AreEqual(type.GetConstructors(DeclaredPublic).SelectMany(c => c.GetParameters()).Select(p => TypeName(p.ParameterType)).ToArray(),
                shape.GetProperty("constructorParameterTypes").EnumerateArray().Select(p => p.GetString()!).ToArray());
            var members = type.GetMethods(DeclaredPublic).Where(m => !m.IsSpecialName).ToArray();
            var declared = shape.GetProperty("namedMethods").EnumerateArray().ToArray();
            CollectionAssert.AreEquivalent(members.Select(m => m.Name).ToArray(), declared.Select(m => Text(m, "member")).ToArray());
            foreach (var declaration in declared)
                AssertSignature(members.Single(m => m.Name == Text(declaration, "member")), declaration);
        }
        Assert.AreEqual(0, root.GetProperty("addedAgentCallable").GetInt32());
        Assert.AreEqual(0, root.GetProperty("addedBrokerReady").GetInt32());
        Assert.IsFalse(root.GetProperty("completeApiAccounting").GetBoolean());
        Assert.IsFalse(root.GetProperty("publication").GetBoolean());
        Console.WriteLine("MATH-RS764-DISPOSITION|types=9|documentedOnly=true|PASS");
    }

    [TestMethod]
    public void ThreeLawBindingsAndSeparateAdmissionMatchIndependentCompiledSignatures()
    {
        var equation = typeof(ChemicalEquation);
        var facade = typeof(ExactStoichiometry);
        var coefficients = typeof(ImmutableArray<BigInteger>);
        var token = typeof(CancellationToken);
        var expected = new Dictionary<string, (MethodInfo Method, string Model)>(StringComparer.Ordinal)
        {
            ["math.law.stoichiometry.check-conservation"] = (Method(facade, "CheckConservation", typeof(StoichiometricConservationResult), equation, coefficients, typeof(int), token), "exact-integer-signed-residuals"),
            ["math.law.stoichiometry.balance"] = (Method(facade, "Balance", typeof(StoichiometricBalance), equation, typeof(int), token), "exact-rational-nullity-one-positive-primitive"),
            ["math.law.stoichiometry.limiting-extent"] = (Method(facade, "CalculateLimitingExtent", typeof(LimitingReagentResult), equation, coefficients, typeof(ImmutableArray<StoichiometricAmount>), typeof(bool), typeof(int), token), "exact-rational-complete-conversion-supplied-balance")
        };
        var admission = Method(equation, "TryCreate", typeof(StoichiometryStatus), typeof(ImmutableArray<string>),
            typeof(ImmutableArray<ChemicalSpecies>), equation.MakeByRefType(), token);
        Assert.IsTrue(admission.GetParameters()[2].IsOut);
        Assert.IsTrue(facade.GetMethods(DeclaredPublic).ToHashSet().SetEquals(expected.Values.Select(v => v.Method)));
        using var ledger = ReadLedger();
        var laws = ledger.RootElement.GetProperty("laws").EnumerateArray().ToArray();
        Assert.AreEqual(3, laws.Length);
        CollectionAssert.AreEquivalent(expected.Keys.ToArray(), laws.Select(x => Text(x, "lawId")).ToArray());
        foreach (var law in laws)
        {
            var item = expected[Text(law, "lawId")];
            Assert.AreEqual(item.Model, Text(law, "numericModel"));
            Assert.AreEqual("Documented", Text(law, "exposure"));
            Assert.IsFalse(law.GetProperty("registryAdmission").GetBoolean());
            AssertBinding(item.Method, law.GetProperty("binding"));
            var parameters = item.Method.GetParameters();
            Assert.AreEqual("maximumOperations", parameters[^2].Name);
            Assert.AreEqual(65536, (int)parameters[^2].DefaultValue!);
            Assert.IsTrue(parameters[^2].IsOptional && parameters[^1].IsOptional);
            Assert.AreEqual("cancellationToken", parameters[^1].Name);
            Assert.IsTrue(parameters.Take(parameters.Length - 2).All(p => !p.IsOptional));
        }
        var binding = ledger.RootElement.GetProperty("admissionBinding");
        Assert.AreEqual("Documented", Text(binding, "exposure"));
        Assert.IsFalse(binding.GetProperty("registryAdmission").GetBoolean());
        Assert.IsFalse(binding.TryGetProperty("lawId", out _));
        AssertBinding(admission, binding);
        Assert.IsTrue(admission.GetParameters()[^1].IsOptional);
        Assert.IsTrue(admission.GetParameters().Take(3).All(p => !p.IsOptional));
        Console.WriteLine("MATH-RS764-BINDINGS|exactLaws=3|admission=1|PASS");
    }

    [TestMethod]
    public void RetainedActualCompilerAttestationMatchesEveryDocumentedCaseAndAssemblyHash()
    {
        using var ledger = ReadLedger();
        using var receipt = JsonDocument.Parse(File.ReadAllText(Path.Combine(FindRepository(), ".aura/workflow/reports/RS762/attempt-001.json")));
        var report = receipt.RootElement;
        Assert.AreEqual("succeeded", Text(report, "outcome"));
        Assert.AreEqual(1, report.GetProperty("attempt").GetInt32());
        Assert.IsTrue(report.GetProperty("priorInvocationFailures").GetProperty("firstPassSucceeded").GetBoolean());
        Assert.AreEqual(0, report.GetProperty("boundaryViolations").GetArrayLength());
        var validation = report.GetProperty("validations")[0];
        Assert.AreEqual("math-rs762-actual-stoichiometry-compiler-contracts", Text(validation, "Id"));
        Assert.AreEqual(0, validation.GetProperty("ExitCode").GetInt32());
        var lines = Text(validation, "StandardOutput").Split('\n').Select(x => x.Trim()).ToArray();
        var compiler = ledger.RootElement.GetProperty("compilerReceipt");
        Assert.IsTrue(lines.Contains("MATH-RS762-SDK|floor=11.0.100|resolved=" + Text(compiler, "resolvedSdk") + "|rollForward=latestPatch|PASS"));
        var positives = compiler.GetProperty("positiveMarkers").EnumerateArray().Select(x => x.GetString()!).ToArray();
        Assert.AreEqual(8, positives.Length);
        CollectionAssert.AreEqual(positives.Select(x => "MATH-RS762-C02-POSITIVE|" + x + "|PASS").ToArray(),
            lines.Where(x => x.StartsWith("MATH-RS762-C02-POSITIVE|", StringComparison.Ordinal)).ToArray());
        var cases = compiler.GetProperty("cases").EnumerateArray().ToArray();
        Assert.AreEqual(34, cases.Length);
        Assert.AreEqual(33, cases.Count(c => c.GetProperty("diagnostic").ValueKind == JsonValueKind.String));
        Assert.AreEqual(34, cases.Select(c => Text(c, "id")).Distinct(StringComparer.Ordinal).Count());
        CollectionAssert.AreEqual(cases.Select(c => "MATH-RS762-CASE|id=" + Text(c, "id") + "|diagnostics=" +
            (c.GetProperty("diagnostic").GetString() ?? "") + "|PASS").ToArray(),
            lines.Where(x => x.StartsWith("MATH-RS762-CASE|", StringComparison.Ordinal)).ToArray());
        var hashes = compiler.GetProperty("assemblyHashes").EnumerateArray().ToArray();
        CollectionAssert.AreEquivalent(new[] { "dw.quantities", "dw.tools.math.scientific" }, hashes.Select(h => Text(h, "name")).ToArray());
        foreach (var hash in hashes)
            Assert.IsTrue(lines.Contains("MATH-RS762-ASSEMBLY|name=" + Text(hash, "name") + "|sha256=" + Text(hash, "sha256") + "|PASS"));
        Assert.IsTrue(lines.Any(x => x.StartsWith("MATH-RS762-COMPILER|positive=8|compileNegatives=33|actualAssemblies=2|sourceLocks=2|consumerLock=1|sourceUnchanged=true|reportSha256=" +
            Text(compiler, "reportSha256") + "|artifact=", StringComparison.Ordinal) && x.EndsWith("|PASS", StringComparison.Ordinal)));
        Console.WriteLine("MATH-RS764-RETAINED-COMPILER|positive=8|negative=33|cases=34|assemblies=2|attestationOnly=true|PASS");
    }

    private static void Shape(Type type, int methods, Type[]? constructor, params (string Name, Type Type)[] expectedProperties)
    {
        Assert.IsTrue(type.IsPublic && type.IsSealed && !type.IsAbstract && !type.IsValueType && !type.IsGenericType, type.Name);
        Assert.AreEqual(constructor is null ? 0 : 1, type.GetConstructors(DeclaredPublic).Length, type.Name);
        if (constructor is not null)
            Assert.IsNotNull(type.GetConstructor(DeclaredPublic, null, constructor, null), type.Name);
        Assert.AreEqual(methods, type.GetMethods(DeclaredPublic).Length, type.Name);
        Assert.AreEqual(0, type.GetFields(DeclaredPublic).Length, type.Name);
        Assert.AreEqual(0, type.GetEvents(DeclaredPublic).Length, type.Name);
        Assert.AreEqual(expectedProperties.Length, type.GetProperties(DeclaredPublic).Length, type.Name);
        foreach (var (name, propertyType) in expectedProperties)
        {
            var property = type.GetProperty(name, DeclaredPublic)!;
            Assert.IsNotNull(property, name);
            Assert.AreEqual(propertyType, property.PropertyType, name);
            Assert.IsTrue(property.GetMethod is { IsPublic: true, IsStatic: false }, name);
            Assert.IsFalse(property.CanWrite, name);
            Assert.AreEqual(0, property.GetIndexParameters().Length, name);
        }
    }

    private static void EnumShape(Type type, string[] names)
    {
        Assert.IsTrue(type.IsPublic && type.IsEnum);
        Assert.AreEqual(typeof(int), Enum.GetUnderlyingType(type));
        CollectionAssert.AreEqual(names, Enum.GetNames(type));
        CollectionAssert.AreEqual(Enumerable.Range(1, names.Length).ToArray(),
            Enum.GetValues(type).Cast<object>().Select(v => Convert.ToInt32(v)).ToArray());
        Assert.AreEqual(0, type.GetConstructors(DeclaredPublic).Length);
        Assert.AreEqual(0, type.GetMethods(DeclaredPublic).Length);
        Assert.AreEqual(0, type.GetProperties(DeclaredPublic).Length);
        Assert.AreEqual(names.Length + 1, type.GetFields(DeclaredPublic).Length);
        Assert.AreEqual(names.Length, type.GetFields(DeclaredPublic).Count(f => f.IsStatic && f.IsLiteral));
        Assert.AreEqual(typeof(int), type.GetField("value__", DeclaredPublic)!.FieldType);
    }

    private static MethodInfo Method(Type type, string name, Type result, params Type[] parameters)
    {
        var method = type.GetMethod(name, DeclaredPublic, null, parameters, null)!;
        Assert.IsNotNull(method, name);
        Assert.AreEqual(result, method.ReturnType, name);
        Assert.IsTrue(method.IsStatic && !method.IsGenericMethod, name);
        return method;
    }

    private static string Text(JsonElement node, string key) => node.GetProperty(key).GetString()!;
    private static string TypeName(Type type) => type.IsGenericType
        ? type.GetGenericTypeDefinition().FullName!.Split((char)96)[0] + "<" + string.Join(",", type.GetGenericArguments().Select(TypeName)) + ">"
        : type.FullName!;
    private static void AssertBinding(MethodInfo method, JsonElement binding)
    {
        Assert.AreEqual(method.DeclaringType!.FullName, Text(binding, "type"));
        Assert.AreEqual(method.DeclaringType.Assembly.GetName().Name, Text(binding, "assembly"));
        AssertSignature(method, binding);
    }
    private static void AssertSignature(MethodInfo method, JsonElement declaration)
    {
        Assert.AreEqual(method.Name, Text(declaration, "member"));
        Assert.AreEqual(TypeName(method.ReturnType), Text(declaration, "resultType"));
        var parameters = declaration.GetProperty("parameters").EnumerateArray().ToArray();
        Assert.AreEqual(method.GetParameters().Length, parameters.Length);
        foreach (var (parameter, expected) in method.GetParameters().Zip(parameters))
        {
            var type = parameter.ParameterType;
            string modifier = parameter.IsOut ? "out" : type.IsByRef ? "ref" : "value";
            if (type.IsByRef) type = type.GetElementType()!;
            Assert.AreEqual(parameter.Name, Text(expected, "name"));
            Assert.AreEqual(TypeName(type), Text(expected, "type"));
            Assert.AreEqual(modifier, Text(expected, "modifier"));
            Assert.AreEqual(parameter.IsOptional, expected.GetProperty("optional").GetBoolean());
            if (!parameter.IsOptional) continue;
            Assert.IsTrue(parameter.HasDefaultValue);
            var defaultValue = expected.GetProperty("defaultValue");
            if (defaultValue.ValueKind == JsonValueKind.Number)
                Assert.AreEqual(defaultValue.GetInt32(), (int)parameter.DefaultValue!);
            else
            {
                Assert.AreEqual("default", defaultValue.GetString());
                Assert.AreEqual(typeof(CancellationToken), type);
                Assert.IsTrue(parameter.DefaultValue is null || Equals(parameter.DefaultValue, default(CancellationToken)));
            }
        }
    }
    private static JsonDocument ReadLedger() => JsonDocument.Parse(File.ReadAllText(Path.Combine(FindRepository(), DispositionPath)));
    private static string FindRepository()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "global.json")) &&
                File.Exists(Path.Combine(directory.FullName, DispositionPath))) return directory.FullName;
            directory = directory.Parent;
        }
        throw new InvalidOperationException("The retained stoichiometry disposition is required.");
    }
}
