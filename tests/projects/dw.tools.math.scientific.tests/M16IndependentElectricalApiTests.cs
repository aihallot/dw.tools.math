using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16IndependentElectricalApiTests
{
    private const BindingFlags DeclaredPublic =
        BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
    private const string DispositionPath = "docs/discovery/qualification/m16-electrical-api-disposition-rs713.json";
    private static readonly Type[] ScalarRecords =
    [
        typeof(AngularFrequency), typeof(Capacitance), typeof(DissipatedPower),
        typeof(ElectricCharge), typeof(ElectricCurrentRate), typeof(ElectricFieldStrength),
        typeof(ElectricFlux), typeof(ElectricalPower), typeof(FluxLinkage), typeof(Inductance),
        typeof(MagneticFlux), typeof(MagneticFluxDensity), typeof(Reactance)
    ];
    private static readonly Type[] Facades =
    [
        typeof(ExactDcElectrical), typeof(ExactElectricalStorage), typeof(ExactElectromagneticRelations),
        typeof(ExactAcElectrical), typeof(FiniteElectricalTransient64)
    ];

    [TestMethod]
    public void CompiledNominalRecordsAndImpedanceHaveExactlyTheAdmittedShapes()
    {
        foreach (var type in ScalarRecords)
        {
            Record(type, 1, 9);
            Assert.IsNotNull(type.GetConstructor(DeclaredPublic, null, [typeof(ExactRational)], null), type.Name);
            Property(type, "BaseValue", typeof(ExactRational));
            Method(type, "ToQuantity", typeof(Quantity), false);
            Method(type, "FromQuantity", type, true, typeof(Quantity), typeof(string), typeof(string));
            var zero = Activator.CreateInstance(type);
            Assert.IsNotNull(zero, type.Name);
            Assert.AreEqual(ExactRational.Zero, (ExactRational)type.GetProperty("BaseValue", DeclaredPublic)!.GetValue(zero)!, type.Name);
        }
        var impedance = typeof(Impedance);
        Record(impedance, 2, 8);
        Assert.IsNotNull(impedance.GetConstructor(DeclaredPublic, null, [typeof(Resistance), typeof(Reactance)], null));
        Property(impedance, "Real", typeof(Resistance));
        Property(impedance, "Imaginary", typeof(Reactance));
        Assert.IsNull(impedance.GetMethod("ToQuantity", DeclaredPublic));
        Assert.IsNull(impedance.GetMethod("FromQuantity", DeclaredPublic));
        Assert.AreEqual(80, typeof(Resistance).Assembly.GetExportedTypes().Length);
        Console.WriteLine("MATH-RS714-CORE-SHAPES|scalarRecords=13|impedancePair=1|coreRoster=80|PASS");
    }

    [TestMethod]
    public void CompiledFacadesFiniteResultAndStatusPreserveTheBoundedSurface()
    {
        int[] counts = [10, 17, 15, 6, 4];
        for (int i = 0; i < Facades.Length; i++)
        {
            var type = Facades[i];
            Assert.IsTrue(type.IsPublic && type.IsAbstract && type.IsSealed && !type.IsGenericType, type.Name);
            Shape(type, 0, counts[i], 0, i == 4 ? 4 : 0);
            Assert.IsTrue(type.GetMethods(DeclaredPublic).All(m => m.IsStatic && !m.IsGenericMethod), type.Name);
        }
        var response = typeof(FiniteElectricalResponse64);
        Assert.IsTrue(response.IsPublic && response.IsSealed && !response.IsValueType && !response.IsGenericType);
        Shape(response, 7, 7, 0, 0);
        Property(response, "Status", typeof(FiniteElectricalResponseStatus64));
        Property(response, "ChargeCoulombs", typeof(double?));
        Property(response, "CurrentAmperes", typeof(double?));
        Property(response, "RuleId", typeof(string));
        Property(response, "ProviderId", typeof(string));
        Property(response, "ErrorBoundGuaranteed", typeof(bool));
        Property(response, "Succeeded", typeof(bool));
        var status = typeof(FiniteElectricalResponseStatus64);
        Assert.IsTrue(status.IsPublic && status.IsEnum);
        Assert.AreEqual(typeof(int), Enum.GetUnderlyingType(status));
        string[] names = ["Success", "InvalidInput", "UnsupportedRegime", "ResourceLimit", "ConversionRefused",
            "OutsideQualifiedRange", "NonFiniteResult", "BackendRefused", "Cancelled"];
        CollectionAssert.AreEqual(names, Enum.GetNames<FiniteElectricalResponseStatus64>());
        CollectionAssert.AreEqual(Enumerable.Range(1, 9).ToArray(),
            Enum.GetValues<FiniteElectricalResponseStatus64>().Select(x => (int)x).ToArray());
        var scientific = response.Assembly;
        Assert.AreEqual(102, scientific.GetExportedTypes().Length);
        var helper = scientific.GetType("Dw.Tools.Math.Scientific.ExactPhysicalLawArithmetic", throwOnError: true)!;
        Assert.IsFalse(helper.IsVisible);
        Assert.IsFalse(scientific.GetExportedTypes().Contains(helper));
        Console.WriteLine("MATH-RS714-SCIENTIFIC-SHAPES|facades=5|namedMethods=52|statusValues=9|scientificRoster=102|PASS");
    }

    [TestMethod]
    public void DocumentaryDispositionBindsEveryActualElectricalLawDeclarationExactlyOnce()
    {
        using var ledger = JsonDocument.Parse(File.ReadAllText(Path.Combine(FindRepository(), DispositionPath)));
        var root = ledger.RootElement;
        var expectedTypes = ScalarRecords.Concat(Facades).Concat([typeof(Impedance),
            typeof(FiniteElectricalResponse64), typeof(FiniteElectricalResponseStatus64)])
            .ToDictionary(t => t.FullName!, StringComparer.Ordinal);
        var entries = root.GetProperty("entries").EnumerateArray().ToArray();
        Assert.AreEqual(21, entries.Length);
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
                CollectionAssert.AreEqual(Enum.GetNames<FiniteElectricalResponseStatus64>(), values.Select(v => Text(v, "name")).ToArray());
                CollectionAssert.AreEqual(Enum.GetValues<FiniteElectricalResponseStatus64>().Select(v => (int)v).ToArray(),
                    values.Select(v => v.GetProperty("value").GetInt32()).ToArray());
                continue;
            }
            Assert.AreEqual(type.GetConstructors(DeclaredPublic).Length, shape.GetProperty("publicConstructors").GetInt32());
            Assert.AreEqual(type.GetMethods(DeclaredPublic).Length, shape.GetProperty("publicDeclaredMethodsIncludingAccessors").GetInt32());
            Assert.AreEqual(type.GetFields(DeclaredPublic).Length, shape.GetProperty("publicDeclaredFields").GetInt32());
            CollectionAssert.AreEquivalent(type.GetProperties(DeclaredPublic).Select(p => p.Name + ":" + TypeName(p.PropertyType)).ToArray(),
                shape.GetProperty("properties").EnumerateArray().Select(p => Text(p, "name") + ":" + Text(p, "type")).ToArray());
            if (shape.TryGetProperty("constructorParameterTypes", out var parameterTypes))
                CollectionAssert.AreEqual(type.GetConstructors(DeclaredPublic).Single().GetParameters().Select(p => TypeName(p.ParameterType)).ToArray(),
                    parameterTypes.EnumerateArray().Select(p => p.GetString()!).ToArray());
        }

        var expectedMethods = Facades.SelectMany(t => t.GetMethods(DeclaredPublic)).ToHashSet();
        expectedMethods.Add(Method(typeof(Resistance), "op_Multiply", typeof(Voltage), true, typeof(Resistance), typeof(ElectricCurrent)));
        expectedMethods.Add(Method(typeof(ElectricCurrent), "op_Multiply", typeof(Voltage), true, typeof(ElectricCurrent), typeof(Resistance)));
        expectedMethods.Add(Method(typeof(Voltage), "op_Division", typeof(ElectricCurrent), true, typeof(Voltage), typeof(Resistance)));
        expectedMethods.Add(Method(typeof(Voltage), "op_Division", typeof(Resistance), true, typeof(Voltage), typeof(ElectricCurrent)));
        Assert.AreEqual(56, expectedMethods.Count);
        var boundMethods = new HashSet<MethodInfo>();
        var laws = root.GetProperty("laws").EnumerateArray().ToArray();
        Assert.AreEqual(56, laws.Length);
        var ids = laws.GroupBy(l => Text(l, "lawId"), StringComparer.Ordinal).ToArray();
        Assert.AreEqual(55, ids.Length);
        Assert.AreEqual("math.law.electrical.ohm.voltage", ids.Single(g => g.Count() == 2).Key);
        Assert.IsTrue(ids.All(g => g.Key.StartsWith("math.law.electrical.", StringComparison.Ordinal)));
        var rules = new Dictionary<string, (string Field, string Id)>(StringComparer.Ordinal)
        {
            ["RcConstantSource"] = ("RcRuleId", "dw-math-finite-series-rc-1"),
            ["FreeUnderdampedRlc"] = ("FreeUnderdampedRlcRuleId", "dw-math-finite-free-underdamped-series-rlc-1"),
            ["FreeCriticallyDampedRlc"] = ("FreeCriticallyDampedRlcRuleId", "dw-math-finite-free-critical-series-rlc-1"),
            ["FreeOverdampedRlc"] = ("FreeOverdampedRlcRuleId", "dw-math-finite-free-overdamped-series-rlc-1")
        };
        foreach (var law in laws)
        {
            Assert.AreEqual("Documented", Text(law, "exposure"));
            Assert.IsFalse(law.GetProperty("registryAdmission").GetBoolean());
            var binding = law.GetProperty("binding");
            var parameters = binding.GetProperty("parameters").EnumerateArray().ToArray();
            var matches = expectedMethods.Where(m =>
                m.DeclaringType!.FullName == Text(binding, "type") &&
                m.DeclaringType.Assembly.GetName().Name == Text(binding, "assembly") &&
                m.Name == Text(binding, "member") && TypeName(m.ReturnType) == Text(binding, "resultType") &&
                m.GetParameters().Length == parameters.Length &&
                m.GetParameters().Zip(parameters).All(pair => ParameterMatches(pair.First, pair.Second))).ToArray();
            Assert.AreEqual(1, matches.Length, Text(law, "lawId"));
            var method = matches.Single();
            Assert.IsTrue(boundMethods.Add(method), Text(law, "lawId"));
            if (rules.TryGetValue(method.Name, out var rule))
            {
                var field = typeof(FiniteElectricalTransient64).GetField(rule.Field, DeclaredPublic);
                Assert.IsNotNull(field);
                Assert.IsTrue(field.IsLiteral);
                Assert.AreEqual(rule.Id, (string)field.GetRawConstantValue()!);
                Assert.AreEqual(rule.Id, Text(law, "modelRuleId"));
                Assert.IsFalse(law.GetProperty("errorBoundGuaranteed").GetBoolean());
                Assert.AreEqual("finite-binary64-response-from-exact-typed-inputs", Text(law, "numericModel"));
            }
            else
                Assert.AreEqual(method.DeclaringType!.Assembly == typeof(Resistance).Assembly
                    ? "retained-exact-rational-unbudgeted-nominal-operator" : "exact-rational", Text(law, "numericModel"));
        }
        Assert.IsTrue(expectedMethods.SetEquals(boundMethods));
        Assert.AreEqual(0, root.GetProperty("addedAgentCallable").GetInt32());
        Assert.AreEqual(0, root.GetProperty("addedBrokerReady").GetInt32());
        Assert.IsFalse(root.GetProperty("completeApiAccounting").GetBoolean());
        Assert.IsFalse(root.GetProperty("publication").GetBoolean());
        Console.WriteLine("MATH-RS714-LAW-BINDINGS|types=21|namedMethods=52|retainedOhmForms=4|distinctIds=55|bindings=56|PASS");
    }

    [TestMethod]
    public void RetainedActualCompilerAttestationMatchesEveryDocumentedCaseAndAssemblyHash()
    {
        var root = FindRepository();
        using var ledger = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, DispositionPath)));
        using var receipt = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, ".aura/workflow/reports/RS712/attempt-001.json")));
        var report = receipt.RootElement;
        Assert.AreEqual("succeeded", Text(report, "outcome"));
        Assert.AreEqual(0, report.GetProperty("boundaryViolations").GetArrayLength());
        var validation = report.GetProperty("validations")[0];
        Assert.AreEqual("math-rs712-actual-electrical-compiler-contracts", Text(validation, "Id"));
        Assert.AreEqual(0, validation.GetProperty("ExitCode").GetInt32());
        var lines = Text(validation, "StandardOutput").Split('\n').Select(x => x.Trim()).ToHashSet(StringComparer.Ordinal);
        var compiler = ledger.RootElement.GetProperty("compilerReceipt");
        var positives = compiler.GetProperty("positiveMarkers").EnumerateArray().Select(x => x.GetString()!).ToArray();
        Assert.AreEqual(10, positives.Length);
        foreach (var positive in positives)
            Assert.IsTrue(lines.Contains("MATH-RS712-ELECTRICAL-POSITIVE|" + positive + "|PASS"), positive);
        var cases = compiler.GetProperty("cases").EnumerateArray().ToArray();
        Assert.AreEqual(27, cases.Length);
        Assert.AreEqual(26, cases.Count(c => c.GetProperty("diagnostic").ValueKind == JsonValueKind.String));
        Assert.AreEqual(27, cases.Select(c => Text(c, "id")).Distinct(StringComparer.Ordinal).Count());
        foreach (var item in cases)
            Assert.IsTrue(lines.Contains("MATH-RS712-CASE|id=" + Text(item, "id") + "|diagnostics=" +
                (item.GetProperty("diagnostic").GetString() ?? "") + "|PASS"), Text(item, "id"));
        var hashes = compiler.GetProperty("assemblyHashes").EnumerateArray().ToArray();
        CollectionAssert.AreEquivalent(new[] { "dw.quantities", "dw.tools.math.scientific" }, hashes.Select(h => Text(h, "assembly")).ToArray());
        foreach (var hash in hashes)
            Assert.IsTrue(lines.Contains("MATH-RS712-ASSEMBLY|name=" + Text(hash, "assembly") + "|sha256=" + Text(hash, "sha256") + "|PASS"));
        Assert.IsTrue(lines.Any(x => x.StartsWith("MATH-RS712-COMPILER|positive=10|compileNegatives=26|actualAssemblies=2|sourceLocks=2|consumerLock=1|sourceUnchanged=true|reportSha256=" +
            Text(compiler, "reportSha256") + "|artifact=", StringComparison.Ordinal) && x.EndsWith("|PASS", StringComparison.Ordinal)));
        Console.WriteLine("MATH-RS714-RETAINED-COMPILER|positive=10|negative=26|cases=27|assemblies=2|attestationOnly=true|PASS");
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
        throw new InvalidOperationException("The retained electrical disposition is required.");
    }
}
