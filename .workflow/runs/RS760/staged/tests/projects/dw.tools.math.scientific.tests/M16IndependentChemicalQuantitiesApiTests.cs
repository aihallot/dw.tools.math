using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16IndependentChemicalQuantitiesApiTests
{
    private const BindingFlags DeclaredPublic =
        BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
    private const string DispositionPath = "docs/discovery/qualification/m16-chemical-quantities-api-disposition-rs749.json";
    private static readonly Type[] ScalarRecords =
    [
        typeof(AmountOfSubstance), typeof(MolarMass), typeof(AmountConcentration), typeof(HydrogenIonActivity)
    ];
    private static readonly Type[] Facades = [typeof(ExactMolarRelations), typeof(ExactSolutionRelations), typeof(FinitePh64)];
    private static readonly Type[] CallerData = [typeof(ChemicalDataProvenance), typeof(MolarMassReference)];
    private static readonly Type[] Results = [typeof(FinitePhResult64), typeof(FinitePhStatus64)];

    [TestMethod]
    public void CompiledFourNominalsPreserveExactDeclaredMembers()
    {
        foreach (var type in ScalarRecords)
        {
            Record(type, 1, 9);
            Assert.IsNotNull(type.GetConstructor(DeclaredPublic, null, [typeof(ExactRational)], null), type.Name);
            Property(type, "BaseValue", typeof(ExactRational));
            Method(type, "ToQuantity", typeof(Quantity), false);
            Method(type, "FromQuantity", type, true, typeof(Quantity), typeof(string), typeof(string));
            Assert.AreEqual(ExactRational.Zero, (ExactRational)type.GetProperty("BaseValue", DeclaredPublic)!
                .GetValue(Activator.CreateInstance(type))!, type.Name);
            Assert.IsFalse(type.GetMethods(DeclaredPublic).Any(m => m.Name is "op_Implicit" or "op_Explicit"), type.Name);
        }
        Assert.AreEqual(81, typeof(Quantity).Assembly.GetExportedTypes().Length);
        Console.WriteLine("MATH-RS750-CORE-SHAPES|records=4|explicitBridges=4|coreRoster=81|PASS");
    }

    [TestMethod]
    public void CompiledCallerDataIncludesPreciselyTheSynthesizedRecordSurface()
    {
        var provenance = typeof(ChemicalDataProvenance);
        Assert.IsTrue(provenance.IsPublic && provenance.IsSealed && !provenance.IsValueType && !provenance.IsGenericType);
        Assert.IsTrue(typeof(IEquatable<ChemicalDataProvenance>).IsAssignableFrom(provenance));
        Shape(provenance, 3, 10, 1, 0);
        Assert.IsNotNull(provenance.GetConstructor(DeclaredPublic, null, [typeof(string), typeof(string), typeof(string)], null));
        Property(provenance, "EntityId", typeof(string));
        Property(provenance, "SourceId", typeof(string));
        Property(provenance, "SourceVersion", typeof(string));
        Method(provenance, "Equals", typeof(bool), false, typeof(object));
        Method(provenance, "Equals", typeof(bool), false, provenance);
        Method(provenance, "GetHashCode", typeof(int), false);
        Method(provenance, "ToString", typeof(string), false);
        Method(provenance, "op_Equality", typeof(bool), true, provenance, provenance);
        Method(provenance, "op_Inequality", typeof(bool), true, provenance, provenance);
        Method(provenance, "<Clone>$", provenance, false);
        var original = new ChemicalDataProvenance("fixture.entity", "fixture.source", "1");
        var copy = (ChemicalDataProvenance)Method(provenance, "<Clone>$", provenance, false).Invoke(original, null)!;
        Assert.AreEqual(original, copy);
        Assert.AreNotSame(original, copy);

        var reference = typeof(MolarMassReference);
        Assert.IsTrue(reference.IsPublic && reference.IsSealed && !reference.IsValueType && !reference.IsGenericType);
        Shape(reference, 2, 2, 1, 0);
        Assert.IsNotNull(reference.GetConstructor(DeclaredPublic, null, [typeof(MolarMass), provenance], null));
        Property(reference, "Value", typeof(MolarMass));
        Property(reference, "Provenance", provenance);
        Console.WriteLine("MATH-RS750-CALLER-DATA|types=2|recordMethods=10|recordClone=true|referenceProperties=2|PASS");
    }

    [TestMethod]
    public void CompiledFacadesFiniteResultAndStatusPreserveTheBoundedSurface()
    {
        int[] counts = [3, 4, 2];
        for (int i = 0; i < Facades.Length; i++)
        {
            var type = Facades[i];
            Assert.IsTrue(type.IsPublic && type.IsAbstract && type.IsSealed && !type.IsGenericType, type.Name);
            Shape(type, 0, counts[i], 0, i == 2 ? 4 : 0);
            Assert.IsTrue(type.GetMethods(DeclaredPublic).All(m => m.IsStatic && !m.IsGenericMethod), type.Name);
            Assert.IsTrue(type.GetFields(DeclaredPublic).All(f => f.IsLiteral && f.FieldType == typeof(string)), type.Name);
        }
        var result = typeof(FinitePhResult64);
        Assert.IsTrue(result.IsPublic && result.IsSealed && !result.IsValueType && !result.IsGenericType);
        Shape(result, 9, 9, 0, 0);
        Property(result, "Status", typeof(FinitePhStatus64));
        Property(result, "RuleId", typeof(string));
        Property(result, "ModelId", typeof(string));
        Property(result, "Provenance", typeof(ChemicalDataProvenance));
        Property(result, "ActivityConventionId", typeof(string));
        Property(result, "ReferenceConcentration", typeof(AmountConcentration?));
        Property(result, "Ph", typeof(double?));
        Property(result, "ErrorBoundGuaranteed", typeof(bool));
        Property(result, "Succeeded", typeof(bool));

        var status = typeof(FinitePhStatus64);
        Assert.IsTrue(status.IsPublic && status.IsEnum);
        Assert.AreEqual(typeof(int), Enum.GetUnderlyingType(status));
        CollectionAssert.AreEqual(new[] { "Success", "InvalidInput", "ResourceLimit", "OutsideQualifiedRange",
            "ConversionRefused", "NonFiniteResult", "BackendRefused", "Cancelled" }, Enum.GetNames(status));
        CollectionAssert.AreEqual(Enumerable.Range(1, 8).ToArray(),
            Enum.GetValues(status).Cast<object>().Select(v => Convert.ToInt32(v)).ToArray());
        var scientific = result.Assembly;
        Assert.AreEqual(112, scientific.GetExportedTypes().Length);
        var helper = scientific.GetType("Dw.Tools.Math.Scientific.ExactPhysicalLawArithmetic", throwOnError: true)!;
        Assert.IsFalse(helper.IsVisible);
        Assert.IsFalse(scientific.GetExportedTypes().Contains(helper));
        Console.WriteLine("MATH-RS750-SCIENTIFIC-SHAPES|facades=3|namedMethods=9|resultProperties=9|statuses=8|scientificRoster=112|PASS");
    }

    [TestMethod]
    public void DocumentaryDispositionBindsAllElevenTypesAndNineActualLawDeclarations()
    {
        using var ledger = JsonDocument.Parse(File.ReadAllText(Path.Combine(FindRepository(), DispositionPath)));
        var root = ledger.RootElement;
        var expectedTypes = ScalarRecords.Concat(CallerData).Concat(Facades).Concat(Results)
            .ToDictionary(t => t.FullName!, StringComparer.Ordinal);
        var entries = root.GetProperty("entries").EnumerateArray().ToArray();
        Assert.AreEqual(11, entries.Length);
        CollectionAssert.AreEquivalent(expectedTypes.Keys.ToArray(), entries.Select(e => Text(e, "type")).ToArray());
        foreach (var entry in entries)
        {
            var type = expectedTypes[Text(entry, "type")];
            Assert.AreEqual(type.Assembly.GetName().Name, Text(entry, "assembly"));
            Assert.AreEqual("Documented", Text(entry, "exposure"));
            Assert.IsFalse(entry.GetProperty("agentCallable").GetBoolean());
            Assert.IsFalse(entry.GetProperty("brokerReady").GetBoolean());
            var shape = entry.GetProperty("expectedCompiledShape");
            if (type.IsEnum)
            {
                var values = shape.GetProperty("namedLiteralValues").EnumerateArray().ToArray();
                CollectionAssert.AreEqual(Enum.GetNames(type), values.Select(v => Text(v, "name")).ToArray());
                CollectionAssert.AreEqual(Enum.GetValues(type).Cast<object>().Select(v => Convert.ToInt32(v)).ToArray(),
                    values.Select(v => v.GetProperty("value").GetInt32()).ToArray());
                continue;
            }
            Assert.AreEqual(type.GetConstructors(DeclaredPublic).Length, shape.GetProperty("publicConstructors").GetInt32());
            if (type == typeof(ChemicalDataProvenance))
            {
                Assert.AreEqual("sealed-nonpositional-record-class", Text(shape, "category"));
                Assert.AreEqual(10, type.GetMethods(DeclaredPublic).Length);
                Assert.IsTrue(shape.TryGetProperty("synthesizedRecordMembers", out _));
            }
            else
                Assert.AreEqual(type.GetMethods(DeclaredPublic).Length, shape.GetProperty("publicDeclaredMethodsIncludingAccessors").GetInt32());
            Assert.AreEqual(type.GetFields(DeclaredPublic).Length, shape.GetProperty("publicDeclaredFields").GetInt32());
            CollectionAssert.AreEquivalent(type.GetProperties(DeclaredPublic).Select(p => p.Name + ":" + TypeName(p.PropertyType)).ToArray(),
                shape.GetProperty("properties").EnumerateArray().Select(p => Text(p, "name") + ":" + Text(p, "type")).ToArray());
            if (shape.TryGetProperty("constructorParameterTypes", out var parameterTypes))
                CollectionAssert.AreEqual(type.GetConstructors(DeclaredPublic).Single().GetParameters().Select(p => TypeName(p.ParameterType)).ToArray(),
                    parameterTypes.EnumerateArray().Select(p => p.GetString()!).ToArray());
        }

        // Independently named signatures and IDs; no generation of expected declarations from the ledger.
        const string lawPrefix = "math.law.chemical-quantities.";
        var expected = new Dictionary<string, MethodInfo>(StringComparer.Ordinal)
        {
            [lawPrefix + "molar.mass-from-amount"] = Method(typeof(ExactMolarRelations), "MassFromAmount", typeof(Mass), true, typeof(AmountOfSubstance), typeof(MolarMassReference), typeof(string)),
            [lawPrefix + "molar.amount-from-mass"] = Method(typeof(ExactMolarRelations), "AmountFromMass", typeof(AmountOfSubstance), true, typeof(Mass), typeof(MolarMassReference), typeof(string)),
            [lawPrefix + "molar.molar-mass-from-mass"] = Method(typeof(ExactMolarRelations), "MolarMassFromMass", typeof(MolarMassReference), true, typeof(Mass), typeof(AmountOfSubstance), typeof(ChemicalDataProvenance)),
            [lawPrefix + "solution.amount-from-concentration"] = Method(typeof(ExactSolutionRelations), "AmountFromConcentration", typeof(AmountOfSubstance), true, typeof(AmountConcentration), typeof(Volume), typeof(ChemicalDataProvenance)),
            [lawPrefix + "solution.concentration-from-amount"] = Method(typeof(ExactSolutionRelations), "ConcentrationFromAmount", typeof(AmountConcentration), true, typeof(AmountOfSubstance), typeof(Volume), typeof(ChemicalDataProvenance)),
            [lawPrefix + "solution.volume-from-amount"] = Method(typeof(ExactSolutionRelations), "VolumeFromAmount", typeof(Volume), true, typeof(AmountOfSubstance), typeof(AmountConcentration), typeof(ChemicalDataProvenance)),
            [lawPrefix + "solution.dilute"] = Method(typeof(ExactSolutionRelations), "Dilute", typeof(AmountConcentration), true, typeof(AmountConcentration), typeof(Volume), typeof(Volume), typeof(ChemicalDataProvenance), typeof(ChemicalDataProvenance), typeof(bool)),
            [lawPrefix + "ph.from-activity"] = Method(typeof(FinitePh64), "FromActivity", typeof(FinitePhResult64), true, typeof(HydrogenIonActivity), typeof(ChemicalDataProvenance), typeof(string), typeof(CancellationToken)),
            [lawPrefix + "ph.from-ideal-dilute-concentration"] = Method(typeof(FinitePh64), "FromIdealDiluteConcentration", typeof(FinitePhResult64), true, typeof(AmountConcentration), typeof(AmountConcentration), typeof(ChemicalDataProvenance), typeof(string), typeof(bool), typeof(CancellationToken))
        };
        var actualMethods = Facades.SelectMany(t => t.GetMethods(DeclaredPublic)).ToHashSet();
        Assert.AreEqual(9, actualMethods.Count);
        Assert.IsTrue(actualMethods.SetEquals(expected.Values));
        var laws = root.GetProperty("laws").EnumerateArray().ToArray();
        Assert.AreEqual(9, laws.Length);
        CollectionAssert.AreEquivalent(expected.Keys.ToArray(), laws.Select(l => Text(l, "lawId")).ToArray());
        int finite = 0;
        foreach (var law in laws)
        {
            var id = Text(law, "lawId");
            var method = expected[id];
            Assert.AreEqual("Documented", Text(law, "exposure"));
            Assert.IsFalse(law.GetProperty("registryAdmission").GetBoolean());
            var binding = law.GetProperty("binding");
            var parameters = binding.GetProperty("parameters").EnumerateArray().ToArray();
            Assert.AreEqual(method.DeclaringType!.FullName, Text(binding, "type"), id);
            Assert.AreEqual(method.DeclaringType.Assembly.GetName().Name, Text(binding, "assembly"), id);
            Assert.AreEqual(method.Name, Text(binding, "member"), id);
            Assert.AreEqual(TypeName(method.ReturnType), Text(binding, "resultType"), id);
            Assert.AreEqual(method.GetParameters().Length, parameters.Length, id);
            Assert.IsTrue(method.GetParameters().Zip(parameters).All(pair => ParameterMatches(pair.First, pair.Second)), id);
            if (method.DeclaringType == typeof(FinitePh64))
            {
                finite++;
                bool proxy = method.Name == "FromIdealDiluteConcentration";
                var ruleField = typeof(FinitePh64).GetField(proxy ? "IdealConcentrationRuleId" : "ActivityRuleId", DeclaredPublic)!;
                var modelField = typeof(FinitePh64).GetField(proxy ? "IdealConcentrationModelId" : "ActivityModelId", DeclaredPublic)!;
                var ruleId = proxy ? "dw-math-finite-ph-ideal-concentration-1" : "dw-math-finite-ph-activity-1";
                var modelId = proxy ? "ideal-dilute-aqueous-concentration-proxy" : "supplied-hydrogen-ion-activity";
                Assert.AreEqual(ruleId, (string)ruleField.GetRawConstantValue()!);
                Assert.AreEqual(modelId, (string)modelField.GetRawConstantValue()!);
                Assert.AreEqual(ruleId, Text(law, "ruleId"));
                Assert.AreEqual(modelId, Text(law, "modelId"));
                Assert.AreEqual("finite-binary64-approximate", Text(law, "numericModel"));
                Assert.IsTrue(method.GetParameters()[^1].IsOptional);
            }
            else
            {
                Assert.AreEqual("exact-rational", Text(law, "numericModel"));
                Assert.IsFalse(method.GetParameters().Any(p => p.IsOptional));
            }
        }
        Assert.AreEqual(2, finite);
        Assert.AreEqual(0, root.GetProperty("addedAgentCallable").GetInt32());
        Assert.AreEqual(0, root.GetProperty("addedBrokerReady").GetInt32());
        Assert.IsFalse(root.GetProperty("completeApiAccounting").GetBoolean());
        Assert.IsFalse(root.GetProperty("publication").GetBoolean());
        Console.WriteLine("MATH-RS750-LAW-BINDINGS|types=11|exact=7|finite=2|distinctIds=9|bindings=9|PASS");
    }

    [TestMethod]
    public void RetainedActualCompilerAttestationMatchesEveryDocumentedCaseAndAssemblyHash()
    {
        var root = FindRepository();
        using var ledger = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, DispositionPath)));
        using var receipt = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, ".aura/workflow/reports/RS748/attempt-001.json")));
        var report = receipt.RootElement;
        Assert.AreEqual("succeeded", Text(report, "outcome"));
        Assert.AreEqual(1, report.GetProperty("attempt").GetInt32());
        Assert.IsTrue(report.GetProperty("priorInvocationFailures").GetProperty("firstPassSucceeded").GetBoolean());
        Assert.AreEqual(0, report.GetProperty("boundaryViolations").GetArrayLength());
        var validation = report.GetProperty("validations")[0];
        Assert.AreEqual("math-rs748-actual-chemical-quantity-compiler-contracts", Text(validation, "Id"));
        Assert.AreEqual(0, validation.GetProperty("ExitCode").GetInt32());
        var lines = Text(validation, "StandardOutput").Split('\n').Select(x => x.Trim()).ToHashSet(StringComparer.Ordinal);
        var compiler = ledger.RootElement.GetProperty("compilerReceipt");
        Assert.IsTrue(lines.Contains("MATH-RS748-SDK|floor=11.0.100|resolved=" + Text(compiler, "resolvedSdk") + "|rollForward=latestPatch|PASS"));
        var positives = compiler.GetProperty("positiveMarkers").EnumerateArray().Select(x => x.GetString()!).ToArray();
        Assert.AreEqual(7, positives.Length);
        foreach (var positive in positives)
            Assert.IsTrue(lines.Contains("MATH-RS748-C01-POSITIVE|" + positive + "|PASS"), positive);
        CollectionAssert.AreEqual(positives, Text(validation, "StandardOutput").Split('\n').Select(x => x.Trim())
            .Where(x => x.StartsWith("MATH-RS748-C01-POSITIVE|", StringComparison.Ordinal))
            .Select(x => x.Split('|')[1]).ToArray());
        var cases = compiler.GetProperty("cases").EnumerateArray().ToArray();
        Assert.AreEqual(36, cases.Length);
        Assert.AreEqual(35, cases.Count(c => c.GetProperty("diagnostic").ValueKind == JsonValueKind.String));
        Assert.AreEqual(36, cases.Select(c => Text(c, "id")).Distinct(StringComparer.Ordinal).Count());
        foreach (var item in cases)
            Assert.IsTrue(lines.Contains("MATH-RS748-CASE|id=" + Text(item, "id") + "|diagnostics=" +
                (item.GetProperty("diagnostic").GetString() ?? "") + "|PASS"), Text(item, "id"));
        var hashes = compiler.GetProperty("assemblyHashes").EnumerateArray().ToArray();
        CollectionAssert.AreEquivalent(new[] { "dw.quantities", "dw.tools.math.scientific" }, hashes.Select(h => Text(h, "assembly")).ToArray());
        foreach (var hash in hashes)
            Assert.IsTrue(lines.Contains("MATH-RS748-ASSEMBLY|name=" + Text(hash, "assembly") + "|sha256=" + Text(hash, "sha256") + "|PASS"));
        Assert.IsTrue(lines.Any(x => x.StartsWith("MATH-RS748-COMPILER|positive=7|compileNegatives=35|actualAssemblies=2|sourceLocks=2|consumerLock=1|sourceUnchanged=true|reportSha256=" +
            Text(compiler, "reportSha256") + "|artifact=", StringComparison.Ordinal) && x.EndsWith("|PASS", StringComparison.Ordinal)));
        Console.WriteLine("MATH-RS750-RETAINED-COMPILER|positive=7|negative=35|cases=36|assemblies=2|attestationOnly=true|PASS");
    }

    private static string Text(JsonElement node, string key) => node.GetProperty(key).GetString()!;
    private static string TypeName(Type type) => Nullable.GetUnderlyingType(type) is { } inner
        ? "System.Nullable<" + TypeName(inner) + ">" : type.FullName!;
    private static bool ParameterMatches(ParameterInfo parameter, JsonElement expected)
    {
        var parameterType = parameter.ParameterType;
        string modifier = parameter.IsOut ? "out" : parameterType.IsByRef ? "ref" : "value";
        if (parameterType.IsByRef) parameterType = parameterType.GetElementType()!;
        return parameter.Name == Text(expected, "name") && TypeName(parameterType) == Text(expected, "type") &&
            modifier == Text(expected, "modifier") && parameter.IsOptional == expected.GetProperty("optional").GetBoolean() &&
            (!parameter.IsOptional || (parameter.HasDefaultValue && (parameter.DefaultValue is null ||
                Equals(parameter.DefaultValue, default(System.Threading.CancellationToken)))));
    }

    private static void Record(Type type, int properties, int methods)
    {
        Assert.IsTrue(type.IsPublic && type.IsValueType && type.IsSealed && !type.IsGenericType, type.Name);
        Assert.IsTrue(type.IsDefined(typeof(IsReadOnlyAttribute), inherit: false), type.Name);
        Assert.IsTrue(typeof(IEquatable<>).MakeGenericType(type).IsAssignableFrom(type), type.Name);
        Shape(type, properties, methods, 1, 0);
        Method(type, "Equals", typeof(bool), false, typeof(object));
        Method(type, "Equals", typeof(bool), false, type);
        Method(type, "GetHashCode", typeof(int), false);
        Method(type, "ToString", typeof(string), false);
        Method(type, "op_Equality", typeof(bool), true, type, type);
        Method(type, "op_Inequality", typeof(bool), true, type, type);
    }

    private static void Shape(Type type, int properties, int methods, int constructors, int fields)
    {
        Assert.AreEqual(properties, type.GetProperties(DeclaredPublic).Length, type.Name);
        Assert.AreEqual(methods, type.GetMethods(DeclaredPublic).Length, type.Name);
        Assert.AreEqual(constructors, type.GetConstructors(DeclaredPublic).Length, type.Name);
        Assert.AreEqual(fields, type.GetFields(DeclaredPublic).Length, type.Name);
        Assert.AreEqual(0, type.GetEvents(DeclaredPublic).Length, type.Name);
        Assert.AreEqual(0, type.GetNestedTypes(BindingFlags.Public).Length, type.Name);
    }

    private static void Property(Type type, string name, Type expected)
    {
        var property = type.GetProperty(name, DeclaredPublic);
        Assert.IsNotNull(property, type.Name + "." + name);
        Assert.AreEqual(expected, property.PropertyType, name);
        Assert.IsNull(property.SetMethod, name);
        Assert.AreEqual(0, property.GetIndexParameters().Length, name);
        Method(type, "get_" + name, expected, false);
    }

    private static MethodInfo Method(Type type, string name, Type result, bool isStatic, params Type[] parameterTypes)
    {
        var method = type.GetMethod(name, DeclaredPublic, null, parameterTypes, null);
        Assert.IsNotNull(method, type.Name + "." + name);
        Assert.AreEqual(result, method.ReturnType, name);
        Assert.AreEqual(isStatic, method.IsStatic, name);
        Assert.IsFalse(method.IsGenericMethod, name);
        return method;
    }

    private static string FindRepository()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "global.json")) &&
                File.Exists(Path.Combine(directory.FullName, DispositionPath)))
                return directory.FullName;
            directory = directory.Parent;
        }
        throw new InvalidOperationException("The retained chemical quantity disposition is required.");
    }
}
