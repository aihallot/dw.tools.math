using System.Numerics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16IndependentElectrochemistryApiTests
{
    private const BindingFlags DeclaredPublic = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
    private const string DispositionPath = "docs/discovery/qualification/m16-electrochemistry-api-disposition-rs776.json";
    private static readonly Type[] ExpectedTypes =
    [
        typeof(ElectronStoichiometry), typeof(ReactionQuotient), typeof(ExactFaradayRelations),
        typeof(FiniteNernst64), typeof(FiniteNernstStatus64), typeof(FiniteNernstResult64)
    ];

    [TestMethod]
    public void CompiledDeclarationRecordsHaveOnlyTheAdmittedIntegerAndRationalSurfaces()
    {
        foreach (var (type, argument, propertyName) in new (Type, Type, string)[]
        {
            (typeof(ElectronStoichiometry), typeof(BigInteger), "Count"),
            (typeof(ReactionQuotient), typeof(ExactRational), "BaseValue")
        })
        {
            Record(type, 1, 7);
            Assert.IsNotNull(type.GetConstructor(DeclaredPublic, null, [argument], null), type.Name);
            Property(type, propertyName, argument);
            Assert.IsFalse(type.GetMethods(DeclaredPublic).Any(m => m.Name is "op_Implicit" or "op_Explicit" or "ToQuantity" or "FromQuantity"), type.Name);
        }
        Assert.AreEqual(BigInteger.Zero, default(ElectronStoichiometry).Count);
        Assert.AreEqual(ExactRational.Zero, default(ReactionQuotient).BaseValue);
        var count = new ElectronStoichiometry(new BigInteger(3));
        var quotient = new ReactionQuotient(new ExactRational(7, 13));
        Assert.AreEqual(new BigInteger(3), count.Count);
        Assert.AreEqual(new ExactRational(7, 13), quotient.BaseValue);
        Assert.AreEqual(count, new ElectronStoichiometry(new BigInteger(3)));
        Assert.AreEqual(quotient, new ReactionQuotient(new ExactRational(7, 13)));
        Console.WriteLine("MATH-RS777-DECLARATIONS|records=2|methodsPerRecord=7|PASS");
    }

    [TestMethod]
    public void CompiledFacadesResultStatusAndExportedRostersAreBounded()
    {
        var faraday = typeof(ExactFaradayRelations);
        var nernst = typeof(FiniteNernst64);
        foreach (var type in new[] { faraday, nernst })
        {
            Assert.IsTrue(type.IsPublic && type.IsAbstract && type.IsSealed && !type.IsGenericType, type.Name);
            Shape(type, 0, type == faraday ? 2 : 1, 0, type == faraday ? 0 : 2);
            Assert.IsTrue(type.GetMethods(DeclaredPublic).All(m => m.IsStatic && !m.IsGenericMethod), type.Name);
        }
        foreach (var (name, expected) in new[] { ("RuleId", "dw-math-finite-nernst-1"), ("ModelId", "supplied-dimensionless-equilibrium-quotient") })
        {
            var field = nernst.GetField(name, DeclaredPublic);
            Assert.IsNotNull(field, name);
            Assert.IsTrue(field.IsStatic && field.IsLiteral);
            Assert.AreEqual(typeof(string), field.FieldType);
            Assert.AreEqual(expected, (string)field.GetRawConstantValue()!);
        }
        EnumShape(typeof(FiniteNernstStatus64),
            ["Success", "InvalidDeclaration", "InvalidInput", "UnsupportedModel", "ResourceLimit",
            "OutsideQualifiedRange", "ConversionRefused", "NonFiniteResult", "BackendRefused", "Cancelled"]);
        var result = typeof(FiniteNernstResult64);
        Assert.IsTrue(result.IsPublic && result.IsSealed && !result.IsAbstract && !result.IsValueType && !result.IsGenericType);
        Shape(result, 10, 10, 0, 0);
        foreach (var (name, propertyType) in new (string, Type)[]
        {
            ("Status", typeof(FiniteNernstStatus64)), ("RuleId", typeof(string)), ("ModelId", typeof(string)),
            ("ReferenceProvenance", typeof(ChemicalDataProvenance)), ("QuotientProvenance", typeof(ChemicalDataProvenance)),
            ("ConventionId", typeof(string)), ("EquilibriumModelDeclared", typeof(bool)), ("PotentialVolts", typeof(double?)),
            ("ErrorBoundGuaranteed", typeof(bool)), ("Succeeded", typeof(bool))
        })
            Property(result, name, propertyType);
        var nullability = new NullabilityInfoContext();
        foreach (var name in new[] { "ReferenceProvenance", "QuotientProvenance", "ConventionId" })
            Assert.AreEqual(NullabilityState.Nullable, nullability.Create(result.GetProperty(name)!).ReadState, name);
        foreach (var name in new[] { "RuleId", "ModelId" })
            Assert.AreEqual(NullabilityState.NotNull, nullability.Create(result.GetProperty(name)!).ReadState, name);
        var assembly = faraday.Assembly;
        var core = typeof(AmountOfSubstance).Assembly;
        Assert.AreEqual("dw.tools.math.scientific", assembly.GetName().Name);
        Assert.AreEqual("dw.quantities", core.GetName().Name);
        Assert.AreEqual(120, assembly.GetExportedTypes().Length);
        Assert.AreEqual(81, core.GetExportedTypes().Length);
        Assert.IsTrue(ExpectedTypes.All(t => assembly.GetExportedTypes().Contains(t) && !core.GetExportedTypes().Any(c => c.Name == t.Name)));
        Assert.IsFalse(assembly.GetType("Dw.Tools.Math.Scientific.ExactPhysicalLawArithmetic", throwOnError: true)!.IsVisible);
        Console.WriteLine("MATH-RS777-SHAPES|facades=2|namedMethods=3|resultProperties=10|statuses=10|coreRoster=81|scientificRoster=120|PASS");
    }

    [TestMethod]
    public void DocumentaryDispositionMatchesTheSixCompiledPublicTypes()
    {
        using var ledger = ReadLedger();
        var root = ledger.RootElement;
        var entries = root.GetProperty("entries").EnumerateArray().ToArray();
        var types = ExpectedTypes.ToDictionary(t => t.FullName!, StringComparer.Ordinal);
        Assert.AreEqual(6, entries.Length);
        CollectionAssert.AreEquivalent(types.Keys.ToArray(), entries.Select(e => Text(e, "type")).ToArray());
        foreach (var entry in entries)
        {
            var type = types[Text(entry, "type")];
            Assert.AreEqual(type.Assembly.GetName().Name, Text(entry, "assembly"));
            Assert.AreEqual("Documented", Text(entry, "exposure"));
            Assert.IsFalse(entry.GetProperty("agentCallable").GetBoolean());
            Assert.IsFalse(entry.GetProperty("brokerReady").GetBoolean());
            var shape = entry.GetProperty("expectedCompiledShape");
            Assert.AreEqual(shape.GetProperty("publicConstructors").GetInt32(), type.GetConstructors(DeclaredPublic).Length);
            Assert.AreEqual(shape.GetProperty("publicDeclaredMethodsIncludingAccessors").GetInt32(), type.GetMethods(DeclaredPublic).Length);
            if (type.IsEnum)
            {
                Assert.AreEqual("enum-int32", Text(shape, "category"));
                var values = shape.GetProperty("values").EnumerateArray().ToArray();
                CollectionAssert.AreEqual(Enum.GetNames(type), values.Select(e => Text(e, "name")).ToArray());
                CollectionAssert.AreEqual(Enum.GetValues(type).Cast<object>().Select(x => Convert.ToInt32(x)).ToArray(),
                    values.Select(e => e.GetProperty("value").GetInt32()).ToArray());
                Assert.AreEqual(shape.GetProperty("publicStaticLiteralFields").GetInt32(), type.GetFields(DeclaredPublic).Count(f => f.IsStatic && f.IsLiteral));
                Assert.IsNotNull(type.GetField(Text(shape, "enumUnderlyingValueField"), DeclaredPublic));
                continue;
            }
            Assert.AreEqual(type.IsValueType ? "readonly-nonpositional-record-struct" : type.IsAbstract ? "static-class" : "sealed-class", Text(shape, "category"));
            Assert.AreEqual(shape.GetProperty("publicDeclaredFields").GetInt32(), type.GetFields(DeclaredPublic).Length);
            var expectedProperties = shape.GetProperty("properties").EnumerateArray().ToArray();
            CollectionAssert.AreEquivalent(type.GetProperties(DeclaredPublic).Select(p => p.Name + ":" + TypeName(p.PropertyType)).ToArray(),
                expectedProperties.Select(p => Text(p, "name") + ":" + Text(p, "type")).ToArray());
            CollectionAssert.AreEqual(type.GetConstructors(DeclaredPublic).SelectMany(c => c.GetParameters()).Select(p => TypeName(p.ParameterType)).ToArray(),
                shape.GetProperty("constructorParameterTypes").EnumerateArray().Select(p => p.GetString()!).ToArray());
            foreach (var property in expectedProperties)
            {
                var member = type.GetProperty(Text(property, "name"), DeclaredPublic)!;
                Assert.IsFalse(member.CanWrite, member.Name);
                if (!member.PropertyType.IsValueType)
                {
                    var nullable = property.TryGetProperty("referenceNullable", out var flag) && flag.GetBoolean();
                    Assert.AreEqual(nullable ? NullabilityState.Nullable : NullabilityState.NotNull,
                        new NullabilityInfoContext().Create(member).ReadState, member.Name);
                }
            }
            if (type.IsValueType)
            {
                Assert.IsFalse(shape.GetProperty("explicitQuantityBridge").GetBoolean());
                Assert.IsFalse(shape.GetProperty("explicitTaggedKelvinBridge").GetBoolean());
                continue;
            }
            var methods = type.GetMethods(DeclaredPublic).Where(m => !m.IsSpecialName).ToArray();
            var declared = shape.GetProperty("namedMethods").EnumerateArray().ToArray();
            CollectionAssert.AreEquivalent(methods.Select(m => m.Name).ToArray(), declared.Select(m => Text(m, "member")).ToArray());
            foreach (var declaration in declared)
                AssertSignature(methods.Single(m => m.Name == Text(declaration, "member")), declaration);
            if (shape.TryGetProperty("literalFields", out var literals))
            {
                var fields = literals.EnumerateArray().ToArray();
                CollectionAssert.AreEquivalent(type.GetFields(DeclaredPublic).Select(f => f.Name).ToArray(), fields.Select(f => Text(f, "name")).ToArray());
                foreach (var literal in fields)
                {
                    var field = type.GetField(Text(literal, "name"), DeclaredPublic)!;
                    Assert.IsTrue(field.IsLiteral);
                    Assert.AreEqual(TypeName(field.FieldType), Text(literal, "type"));
                    Assert.AreEqual(Text(literal, "value"), (string)field.GetRawConstantValue()!);
                }
            }
        }
        Assert.AreEqual(0, root.GetProperty("addedAgentCallable").GetInt32());
        Assert.AreEqual(0, root.GetProperty("addedBrokerReady").GetInt32());
        Assert.IsFalse(root.GetProperty("completeApiAccounting").GetBoolean());
        Assert.IsFalse(root.GetProperty("publication").GetBoolean());
        Console.WriteLine("MATH-RS777-DISPOSITION|types=6|documentedOnly=true|PASS");
    }

    [TestMethod]
    public void ThreeDocumentaryLawBindingsMatchIndependentCompiledSignatures()
    {
        var faraday = typeof(ExactFaradayRelations);
        var nernst = typeof(FiniteNernst64);
        var count = typeof(ElectronStoichiometry);
        var provenance = typeof(ChemicalDataProvenance);
        var expected = new Dictionary<string, (MethodInfo Method, string Model)>(StringComparer.Ordinal)
        {
            ["math.law.electrochemistry.faraday.charge-magnitude-from-amount"] =
                (Method(faraday, "ChargeMagnitudeFromAmount", typeof(ElectricCharge), true, typeof(AmountOfSubstance), count, provenance), "exact-rational"),
            ["math.law.electrochemistry.faraday.amount-from-charge-magnitude"] =
                (Method(faraday, "AmountFromChargeMagnitude", typeof(AmountOfSubstance), true, typeof(ElectricCharge), count, provenance), "exact-rational"),
            ["math.law.electrochemistry.nernst.evaluate"] =
                (Method(nernst, "Evaluate", typeof(FiniteNernstResult64), true, typeof(AbsoluteTemperature), count, typeof(ReactionQuotient),
                    typeof(Voltage), provenance, provenance, typeof(string), typeof(bool), typeof(CancellationToken)), "finite-binary64-approximate")
        };
        Assert.IsTrue(faraday.GetMethods(DeclaredPublic).Concat(nernst.GetMethods(DeclaredPublic)).ToHashSet().SetEquals(expected.Values.Select(v => v.Method)));
        using var ledger = ReadLedger();
        var root = ledger.RootElement;
        var laws = root.GetProperty("laws").EnumerateArray().ToArray();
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
            if (item.Method.DeclaringType == nernst)
            {
                Assert.IsTrue(parameters[^1].IsOptional);
                Assert.IsTrue(parameters.Take(parameters.Length - 1).All(p => !p.IsOptional));
                Assert.AreEqual("cancellationToken", parameters[^1].Name);
                Assert.AreEqual("dw-math-finite-nernst-1", Text(law, "runtimeRuleId"));
                Assert.AreEqual("supplied-dimensionless-equilibrium-quotient", Text(law, "runtimeModelId"));
                Assert.IsFalse(law.GetProperty("errorBoundGuaranteed").GetBoolean());
            }
            else Assert.IsTrue(parameters.All(p => !p.IsOptional));
        }
        var policy = root.GetProperty("lawIdentityPolicy");
        Assert.AreEqual(3, policy.GetProperty("namedSignatures").GetInt32());
        Assert.AreEqual(2, policy.GetProperty("exactNamedSignatures").GetInt32());
        Assert.AreEqual(1, policy.GetProperty("finiteNamedSignatures").GetInt32());
        Assert.IsFalse(policy.GetProperty("qualifiedRegistryAdmission").GetBoolean());
        Console.WriteLine("MATH-RS777-BINDINGS|exactLaws=2|finiteLaws=1|PASS");
    }

    [TestMethod]
    public void RetainedActualCompilerAttestationMatchesEveryDocumentedCaseAndAssemblyHash()
    {
        using var ledger = ReadLedger();
        using var receipt = JsonDocument.Parse(File.ReadAllText(Path.Combine(FindRepository(), ".aura/workflow/reports/RS775/attempt-001.json")));
        var report = receipt.RootElement;
        Assert.AreEqual("succeeded", Text(report, "outcome"));
        Assert.AreEqual(1, report.GetProperty("attempt").GetInt32());
        Assert.IsTrue(report.GetProperty("priorInvocationFailures").GetProperty("firstPassSucceeded").GetBoolean());
        Assert.AreEqual(0, report.GetProperty("boundaryViolations").GetArrayLength());
        var validation = report.GetProperty("validations")[0];
        Assert.AreEqual("math-rs775-actual-electrochemistry-compiler-contracts", Text(validation, "Id"));
        Assert.AreEqual(0, validation.GetProperty("ExitCode").GetInt32());
        var lines = Text(validation, "StandardOutput").Split('\n').Select(x => x.Trim()).ToArray();
        var compiler = ledger.RootElement.GetProperty("compilerReceipt");
        Assert.IsTrue(lines.Contains("MATH-RS775-SDK|floor=11.0.100|resolved=" + Text(compiler, "resolvedSdk") + "|rollForward=latestPatch|PASS"));
        var positives = compiler.GetProperty("positiveMarkers").EnumerateArray().Select(x => x.GetString()!).ToArray();
        Assert.AreEqual(7, positives.Length);
        CollectionAssert.AreEqual(positives.Select(x => "MATH-RS775-C03-POSITIVE|" + x + "|PASS").ToArray(),
            lines.Where(x => x.StartsWith("MATH-RS775-C03-POSITIVE|", StringComparison.Ordinal)).ToArray());
        var cases = compiler.GetProperty("cases").EnumerateArray().ToArray();
        Assert.AreEqual(37, cases.Length);
        Assert.AreEqual(36, cases.Count(c => c.GetProperty("diagnostic").ValueKind == JsonValueKind.String));
        Assert.AreEqual(37, cases.Select(c => Text(c, "id")).Distinct(StringComparer.Ordinal).Count());
        CollectionAssert.AreEqual(cases.Select(c => "MATH-RS775-CASE|id=" + Text(c, "id") + "|diagnostics=" +
            (c.GetProperty("diagnostic").GetString() ?? "") + "|PASS").ToArray(),
            lines.Where(x => x.StartsWith("MATH-RS775-CASE|", StringComparison.Ordinal)).ToArray());
        var hashes = compiler.GetProperty("assemblyHashes").EnumerateArray().ToArray();
        CollectionAssert.AreEquivalent(new[] { "dw.quantities", "dw.tools.math.scientific" }, hashes.Select(h => Text(h, "name")).ToArray());
        foreach (var hash in hashes)
            Assert.IsTrue(lines.Contains("MATH-RS775-ASSEMBLY|name=" + Text(hash, "name") + "|sha256=" + Text(hash, "sha256") + "|PASS"));
        Assert.IsTrue(lines.Any(x => x.StartsWith("MATH-RS775-COMPILER|positive=7|compileNegatives=36|actualAssemblies=2|sourceLocks=2|consumerLock=1|sourceUnchanged=true|reportSha256=" +
            Text(compiler, "reportSha256") + "|artifact=", StringComparison.Ordinal) && x.EndsWith("|PASS", StringComparison.Ordinal)));
        Console.WriteLine("MATH-RS777-RETAINED-COMPILER|positive=7|negative=36|cases=37|assemblies=2|attestationOnly=true|PASS");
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
            if (!type.IsValueType)
            {
                var nullable = expected.TryGetProperty("referenceNullable", out var flag) && flag.GetBoolean();
                Assert.AreEqual(nullable ? NullabilityState.Nullable : NullabilityState.NotNull,
                    new NullabilityInfoContext().Create(parameter).ReadState, parameter.Name);
            }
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
        throw new InvalidOperationException("The retained electrochemistry disposition is required.");
    }
}
