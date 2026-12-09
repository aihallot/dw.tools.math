using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16IndependentThermalOpticalAcousticApiTests
{
    private const BindingFlags DeclaredPublic =
        BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
    private const string DispositionPath = "docs/discovery/qualification/m16-thermal-optical-acoustic-api-disposition-rs734.json";
    private static readonly Type[] ScalarRecords =
    [
        typeof(AbsoluteTemperature), typeof(TemperatureInterval), typeof(SpecificHeatCapacity), typeof(HeatCapacity),
        typeof(HeatTransfer), typeof(WorkBySystem), typeof(InternalEnergyChange), typeof(EntropyChange),
        typeof(Wavelength), typeof(RefractiveIndex), typeof(FocalLength), typeof(ObjectDistance), typeof(ImageDistance),
        typeof(TransverseMagnification), typeof(AcousticPower), typeof(AcousticIntensity)
    ];
    private static readonly Type[] Facades =
    [
        typeof(ExactThermalRelations), typeof(ExactThermalBalance), typeof(ExactReversibleIsothermalEntropy),
        typeof(ExactWaveRelations), typeof(ExactThinLens), typeof(ExactAcousticTransfer),
        typeof(FiniteSnellRefraction64), typeof(FiniteSoundIntensityLevel64)
    ];
    private static readonly Type[] Results = [typeof(FiniteSnellResult64), typeof(FiniteSoundIntensityLevelResult64)];
    private static readonly Type[] Statuses = [typeof(FiniteSnellStatus64), typeof(FiniteSoundIntensityLevelStatus64)];

    [TestMethod]
    public void CompiledNominalRecordsHaveExactlyTheAdmittedShapes()
    {
        foreach (var type in ScalarRecords)
        {
            bool tagged = type == typeof(AbsoluteTemperature) || type == typeof(TemperatureInterval);
            Record(type, 1, tagged ? 11 : 9);
            Assert.IsNotNull(type.GetConstructor(DeclaredPublic, null, [typeof(ExactRational)], null), type.Name);
            Property(type, "BaseValue", typeof(ExactRational));
            Method(type, "ToQuantity", typeof(Quantity), false);
            Method(type, "FromQuantity", type, true, typeof(Quantity), typeof(string), typeof(string));
            if (tagged)
            {
                Method(type, "FromBaseKelvin", type, true, typeof(TemperatureMeasurement));
                Method(type, "ToBaseKelvin", typeof(TemperatureMeasurement), false);
            }
            else
            {
                Assert.IsNull(type.GetMethod("FromBaseKelvin", DeclaredPublic), type.Name);
                Assert.IsNull(type.GetMethod("ToBaseKelvin", DeclaredPublic), type.Name);
            }
            Assert.AreEqual(ExactRational.Zero, (ExactRational)type.GetProperty("BaseValue", DeclaredPublic)!
                .GetValue(Activator.CreateInstance(type))!, type.Name);
        }
        Assert.AreEqual(81, typeof(AbsoluteTemperature).Assembly.GetExportedTypes().Length);
        Console.WriteLine("MATH-RS735-CORE-SHAPES|records=16|taggedBridges=2|coreRoster=81|PASS");
    }

    [TestMethod]
    public void CompiledFacadesFiniteResultsAndStatusesPreserveTheBoundedSurface()
    {
        int[] counts = [7, 3, 3, 5, 4, 3, 1, 2];
        for (int i = 0; i < Facades.Length; i++)
        {
            var type = Facades[i];
            Assert.IsTrue(type.IsPublic && type.IsAbstract && type.IsSealed && !type.IsGenericType, type.Name);
            Shape(type, 0, counts[i], 0, i >= 6 ? 2 : 0);
            Assert.IsTrue(type.GetMethods(DeclaredPublic).All(m => m.IsStatic && !m.IsGenericMethod), type.Name);
            Assert.IsTrue(type.GetFields(DeclaredPublic).All(f => f.IsLiteral && f.FieldType == typeof(string)), type.Name);
        }
        foreach (var type in Results)
            Assert.IsTrue(type.IsPublic && type.IsSealed && !type.IsValueType && !type.IsGenericType, type.Name);
        Shape(Results[0], 8, 8, 0, 0);
        Shape(Results[1], 10, 10, 0, 0);
        foreach (var type in Results)
            foreach (var property in type.GetProperties(DeclaredPublic))
                Property(type, property.Name, property.PropertyType);
        Property(Results[0], "Status", Statuses[0]);
        Property(Results[0], "TransmittedSine", typeof(double?));
        Property(Results[0], "TransmittedRadians", typeof(double?));
        Property(Results[1], "Status", Statuses[1]);
        Property(Results[1], "ReferenceIntensity", typeof(AcousticIntensity));
        Property(Results[1], "Decibels", typeof(double?));
        Property(Results[1], "Ratio", typeof(double?));
        Property(Results[1], "IntensityWattsPerSquareMetre", typeof(double?));
        string[][] names =
        [
            ["Success", "InvalidInput", "ResourceLimit", "OutsideQualifiedRange", "ConversionRefused", "NearCritical",
             "TotalInternalReflection", "NonFiniteResult", "BackendRefused", "Cancelled"],
            ["Success", "InvalidInput", "ResourceLimit", "OutsideQualifiedRange", "ConversionRefused",
             "NonFiniteResult", "BackendRefused", "Cancelled"]
        ];
        for (int i = 0; i < Statuses.Length; i++)
        {
            var status = Statuses[i];
            Assert.IsTrue(status.IsPublic && status.IsEnum);
            Assert.AreEqual(typeof(int), Enum.GetUnderlyingType(status));
            CollectionAssert.AreEqual(names[i], Enum.GetNames(status));
            CollectionAssert.AreEqual(Enumerable.Range(1, names[i].Length).ToArray(),
                Enum.GetValues(status).Cast<object>().Select(v => Convert.ToInt32(v)).ToArray());
        }
        var scientific = Results[0].Assembly;
        Assert.AreEqual(111, scientific.GetExportedTypes().Length);
        var helper = scientific.GetType("Dw.Tools.Math.Scientific.ExactPhysicalLawArithmetic", throwOnError: true)!;
        Assert.IsFalse(helper.IsVisible);
        Assert.IsFalse(scientific.GetExportedTypes().Contains(helper));
        Console.WriteLine("MATH-RS735-SCIENTIFIC-SHAPES|facades=8|namedMethods=28|results=2|statuses=2|scientificRoster=111|PASS");
    }

    [TestMethod]
    public void DocumentaryDispositionBindsEveryActualLawDeclarationExactlyOnce()
    {
        using var ledger = JsonDocument.Parse(File.ReadAllText(Path.Combine(FindRepository(), DispositionPath)));
        var root = ledger.RootElement;
        var expectedTypes = ScalarRecords.Concat(Facades).Concat(Results).Concat(Statuses)
            .ToDictionary(t => t.FullName!, StringComparer.Ordinal);
        var entries = root.GetProperty("entries").EnumerateArray().ToArray();
        Assert.AreEqual(28, entries.Length);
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
            Assert.AreEqual(type.GetMethods(DeclaredPublic).Length, shape.GetProperty("publicDeclaredMethodsIncludingAccessors").GetInt32());
            Assert.AreEqual(type.GetFields(DeclaredPublic).Length, shape.GetProperty("publicDeclaredFields").GetInt32());
            CollectionAssert.AreEquivalent(type.GetProperties(DeclaredPublic).Select(p => p.Name + ":" + TypeName(p.PropertyType)).ToArray(),
                shape.GetProperty("properties").EnumerateArray().Select(p => Text(p, "name") + ":" + Text(p, "type")).ToArray());
            if (shape.TryGetProperty("constructorParameterTypes", out var parameterTypes))
                CollectionAssert.AreEqual(type.GetConstructors(DeclaredPublic).Single().GetParameters().Select(p => TypeName(p.ParameterType)).ToArray(),
                    parameterTypes.EnumerateArray().Select(p => p.GetString()!).ToArray());
        }

        var expectedMethods = Facades.SelectMany(t => t.GetMethods(DeclaredPublic)).ToHashSet();
        Assert.AreEqual(28, expectedMethods.Count);
        var boundMethods = new HashSet<MethodInfo>();
        var laws = root.GetProperty("laws").EnumerateArray().ToArray();
        Assert.AreEqual(28, laws.Length);
        Assert.AreEqual(28, laws.Select(l => Text(l, "lawId")).Distinct(StringComparer.Ordinal).Count());
        Assert.IsTrue(laws.All(l => Text(l, "lawId").StartsWith("math.law.thermal-optical-acoustic.", StringComparison.Ordinal)));
        var rules = new Dictionary<string, (Type Type, string Field, string Id)>(StringComparer.Ordinal)
        {
            ["Transmit"] = (typeof(FiniteSnellRefraction64), "RuleId", "dw-math-finite-snell-forward-1"),
            ["FromIntensity"] = (typeof(FiniteSoundIntensityLevel64), "ForwardRuleId", "dw-math-finite-sound-intensity-level-forward-1"),
            ["FromDecibels"] = (typeof(FiniteSoundIntensityLevel64), "InverseRuleId", "dw-math-finite-sound-intensity-level-inverse-1")
        };
        int finite = 0;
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
            if (rules.TryGetValue(method.Name, out var rule) && method.DeclaringType == rule.Type)
            {
                finite++;
                var field = rule.Type.GetField(rule.Field, DeclaredPublic);
                Assert.IsNotNull(field);
                Assert.IsTrue(field.IsLiteral);
                Assert.AreEqual(rule.Id, (string)field.GetRawConstantValue()!);
                Assert.AreEqual(rule.Id, Text(law, "modelRuleId"));
                Assert.IsFalse(law.GetProperty("errorBoundGuaranteed").GetBoolean());
                Assert.AreEqual("finite-binary64-response-from-explicit-typed-inputs", Text(law, "numericModel"));
            }
            else
                Assert.AreEqual("exact-rational", Text(law, "numericModel"));
        }
        Assert.AreEqual(3, finite);
        Assert.IsTrue(expectedMethods.SetEquals(boundMethods));
        Assert.AreEqual(0, root.GetProperty("addedAgentCallable").GetInt32());
        Assert.AreEqual(0, root.GetProperty("addedBrokerReady").GetInt32());
        Assert.IsFalse(root.GetProperty("completeApiAccounting").GetBoolean());
        Assert.IsFalse(root.GetProperty("publication").GetBoolean());
        Console.WriteLine("MATH-RS735-LAW-BINDINGS|types=28|exact=25|finite=3|distinctIds=28|bindings=28|PASS");
    }

    [TestMethod]
    public void RetainedActualCompilerAttestationMatchesEveryDocumentedCaseAndAssemblyHash()
    {
        var root = FindRepository();
        using var ledger = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, DispositionPath)));
        using var receipt = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, ".aura/workflow/reports/RS733/attempt-001.json")));
        var report = receipt.RootElement;
        Assert.AreEqual("succeeded", Text(report, "outcome"));
        Assert.AreEqual(0, report.GetProperty("boundaryViolations").GetArrayLength());
        var validation = report.GetProperty("validations")[0];
        Assert.AreEqual("math-rs733-actual-thermal-optical-acoustic-compiler-contracts", Text(validation, "Id"));
        Assert.AreEqual(0, validation.GetProperty("ExitCode").GetInt32());
        var lines = Text(validation, "StandardOutput").Split('\n').Select(x => x.Trim()).ToHashSet(StringComparer.Ordinal);
        var compiler = ledger.RootElement.GetProperty("compilerReceipt");
        var positives = compiler.GetProperty("positiveMarkers").EnumerateArray().Select(x => x.GetString()!).ToArray();
        Assert.AreEqual(13, positives.Length);
        foreach (var positive in positives)
            Assert.IsTrue(lines.Contains("MATH-RS733-C04-POSITIVE|" + positive + "|PASS"), positive);
        CollectionAssert.AreEqual(positives, Text(validation, "StandardOutput").Split('\n').Select(x => x.Trim())
            .Where(x => x.StartsWith("MATH-RS733-C04-POSITIVE|", StringComparison.Ordinal))
            .Select(x => x.Split('|')[1]).ToArray());
        var cases = compiler.GetProperty("cases").EnumerateArray().ToArray();
        Assert.AreEqual(42, cases.Length);
        Assert.AreEqual(41, cases.Count(c => c.GetProperty("diagnostic").ValueKind == JsonValueKind.String));
        Assert.AreEqual(42, cases.Select(c => Text(c, "id")).Distinct(StringComparer.Ordinal).Count());
        foreach (var item in cases)
            Assert.IsTrue(lines.Contains("MATH-RS733-CASE|id=" + Text(item, "id") + "|diagnostics=" +
                (item.GetProperty("diagnostic").GetString() ?? "") + "|PASS"), Text(item, "id"));
        var hashes = compiler.GetProperty("assemblyHashes").EnumerateArray().ToArray();
        CollectionAssert.AreEquivalent(new[] { "dw.quantities", "dw.tools.math.scientific" }, hashes.Select(h => Text(h, "assembly")).ToArray());
        foreach (var hash in hashes)
            Assert.IsTrue(lines.Contains("MATH-RS733-ASSEMBLY|name=" + Text(hash, "assembly") + "|sha256=" + Text(hash, "sha256") + "|PASS"));
        Assert.IsTrue(lines.Any(x => x.StartsWith("MATH-RS733-COMPILER|positive=13|compileNegatives=41|actualAssemblies=2|sourceLocks=2|consumerLock=1|sourceUnchanged=true|reportSha256=" +
            Text(compiler, "reportSha256") + "|artifact=", StringComparison.Ordinal) && x.EndsWith("|PASS", StringComparison.Ordinal)));
        Console.WriteLine("MATH-RS735-RETAINED-COMPILER|positive=13|negative=41|cases=42|assemblies=2|attestationOnly=true|PASS");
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
        throw new InvalidOperationException("The retained thermal, optical and acoustic disposition is required.");
    }
}
