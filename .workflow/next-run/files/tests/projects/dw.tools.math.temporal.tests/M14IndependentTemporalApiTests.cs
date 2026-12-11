using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Tests;

[TestClass]
public sealed class M14IndependentTemporalApiTests
{
    private const BindingFlags DeclaredPublic = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
    private const string Disposition = "docs/discovery/qualification/m14-temporal-api-disposition-rs807.json";
    private static readonly Type[] ExpectedTypes =
    [
        typeof(SignedElapsedDuration), typeof(TemporalInstant), typeof(CivilDate), typeof(CivilTime),
        typeof(CivilDateTime), typeof(FixedUtcOffset), typeof(OffsetCivilDateTime), typeof(CalendarPeriod),
        typeof(MonthEndPolicy), typeof(LeapBirthdayPolicy), typeof(IsoWeekDate),
        typeof(GregorianCalendarOperations), typeof(InstantInterval), typeof(PhysicalDurationBridge)
    ];

    private static string Parameters(IEnumerable<Type> types) => string.Join(",", types.Select(t => t.ToString()));
    private static string Method(string name, Type result, bool isStatic, params Type[] parameters) =>
        (isStatic ? "static " : "instance ") + result + " " + name + "(" + Parameters(parameters) + ")";
    private static string Method(MethodInfo method) =>
        Method(method.Name, method.ReturnType, method.IsStatic, method.GetParameters().Select(p => p.ParameterType).ToArray());

    private static void Shape(Type type, Type[]? constructor, (string Name, Type Type)[] properties,
        string[] namedMethods, bool record, string[] fields)
    {
        Assert.IsTrue(type.IsPublic && !type.IsGenericType, type.Name);
        var constructors = type.GetConstructors(DeclaredPublic);
        Assert.AreEqual(constructor is null ? 0 : 1, constructors.Length, type.Name);
        if (constructor is not null)
        {
            CollectionAssert.AreEqual(constructor, constructors.Single().GetParameters().Select(p => p.ParameterType).ToArray(), type.Name);
            Assert.IsFalse(constructors.Single().GetParameters().Any(p => p.IsOptional || p.IsOut || p.ParameterType.IsByRef), type.Name);
        }
        CollectionAssert.AreEquivalent(properties.Select(p => p.Name + ":" + p.Type).ToArray(),
            type.GetProperties(DeclaredPublic).Select(p => p.Name + ":" + p.PropertyType).ToArray(), type.Name);
        var expected = new List<string>(namedMethods);
        foreach (var (name, propertyType) in properties)
        {
            var property = type.GetProperty(name, DeclaredPublic)!;
            Assert.IsFalse(property.CanWrite, name);
            Assert.IsNotNull(property.GetMethod, name);
            Assert.IsTrue(property.GetMethod.IsPublic && !property.GetMethod.IsStatic, name);
            Assert.AreEqual(0, property.GetIndexParameters().Length, name);
            expected.Add(Method("get_" + name, propertyType, false));
        }
        if (record)
        {
            Assert.IsTrue(type.IsSealed && !type.IsAbstract, type.Name);
            if (type.IsValueType)
                Assert.IsNotNull(type.GetCustomAttribute<IsReadOnlyAttribute>(), type.Name);
            else
                expected.Add(Method("<Clone>$", type, false));
            expected.AddRange(new[]
            {
                Method("Equals", typeof(bool), false, typeof(object)),
                Method("Equals", typeof(bool), false, type),
                Method("GetHashCode", typeof(int), false),
                Method("ToString", typeof(string), false),
                Method("op_Equality", typeof(bool), true, type, type),
                Method("op_Inequality", typeof(bool), true, type, type)
            });
        }
        else
            Assert.IsTrue(type.IsAbstract && type.IsSealed && !type.IsValueType, type.Name);
        var methods = type.GetMethods(DeclaredPublic);
        CollectionAssert.AreEquivalent(expected.ToArray(), methods.Select(Method).ToArray(), type.Name);
        Assert.IsTrue(methods.All(m => !m.IsGenericMethod && !m.GetParameters().Any(p => p.IsOptional || p.IsOut || p.ParameterType.IsByRef)), type.Name);
        CollectionAssert.AreEquivalent(fields, type.GetFields(DeclaredPublic).Select(f => f.Name).ToArray(), type.Name);
        Assert.AreEqual(0, type.GetEvents(DeclaredPublic).Length, type.Name);
        Assert.AreEqual(0, type.GetNestedTypes(BindingFlags.Public).Length, type.Name);
        Console.WriteLine($"MATH-RS809-API|type={type.Name}|ctors={constructors.Length}|properties={properties.Length}|methods={methods.Length}|fields={fields.Length}|PASS");
    }

    private static void EnumShape(Type type, string first, string second)
    {
        Assert.IsTrue(type.IsPublic && type.IsEnum && !type.IsGenericType, type.Name);
        Assert.AreEqual(typeof(int), Enum.GetUnderlyingType(type), type.Name);
        CollectionAssert.AreEqual(new[] { first, second }, Enum.GetNames(type), type.Name);
        CollectionAssert.AreEqual(new[] { 1, 2 }, Enum.GetValues(type).Cast<object>().Select(v => Convert.ToInt32(v)).ToArray(), type.Name);
        Assert.AreEqual(0, type.GetConstructors(DeclaredPublic).Length, type.Name);
        Assert.AreEqual(0, type.GetMethods(DeclaredPublic).Length, type.Name);
        Assert.AreEqual(0, type.GetProperties(DeclaredPublic).Length, type.Name);
        Assert.AreEqual(0, type.GetEvents(DeclaredPublic).Length, type.Name);
        Assert.AreEqual(0, type.GetNestedTypes(BindingFlags.Public).Length, type.Name);
        var fields = type.GetFields(DeclaredPublic);
        CollectionAssert.AreEquivalent(new[] { "value__", first, second }, fields.Select(f => f.Name).ToArray(), type.Name);
        Assert.AreEqual(typeof(int), type.GetField("value__", DeclaredPublic)!.FieldType, type.Name);
        Assert.IsTrue(fields.Where(f => f.Name != "value__").All(f => f.IsStatic && f.IsLiteral && f.FieldType == type), type.Name);
        Console.WriteLine($"MATH-RS809-API|type={type.Name}|ctors=0|properties=0|methods=0|fields=3|PASS");
    }

    [TestMethod]
    public void CompiledRecordMembersMatchIndependentLiteralSignatures()
    {
        var rational = typeof(ExactRational);
        var elapsed = typeof(SignedElapsedDuration);
        var instant = typeof(TemporalInstant);
        var date = typeof(CivilDate);
        var time = typeof(CivilTime);
        var local = typeof(CivilDateTime);
        var offset = typeof(FixedUtcOffset);
        var label = typeof(OffsetCivilDateTime);
        var period = typeof(CalendarPeriod);
        var week = typeof(IsoWeekDate);
        var interval = typeof(InstantInterval);
        var segments = typeof(IReadOnlyList<InstantInterval>);
        Shape(elapsed, [rational], [("Seconds", rational)],
            [Method("Add", elapsed, false, elapsed), Method("Subtract", elapsed, false, elapsed), Method("CompareTo", typeof(int), false, elapsed)], true, []);
        Shape(instant, [typeof(string), rational], [("ScaleId", typeof(string)), ("EpochSeconds", rational)],
            [Method("Add", instant, false, elapsed), Method("DifferenceFrom", elapsed, false, instant), Method("CompareTo", typeof(int), false, instant)], true, ["UniformUnixSecondsScaleId"]);
        var scale = instant.GetField("UniformUnixSecondsScaleId", DeclaredPublic)!;
        Assert.IsTrue(scale.IsStatic && scale.IsLiteral);
        Assert.AreEqual(typeof(string), scale.FieldType);
        Assert.AreEqual("uniform-unix-seconds-v1", (string)scale.GetRawConstantValue()!);
        Shape(date, [typeof(int), typeof(int), typeof(int)], [("Year", typeof(int)), ("Month", typeof(int)), ("Day", typeof(int))],
            [Method("AddDays", date, false, typeof(int))], true, []);
        Shape(time, [rational], [("SecondsOfDay", rational)], [], true, []);
        Shape(local, [date, time], [("Date", date), ("Time", time)], [], true, []);
        Shape(offset, [typeof(int)], [("Seconds", typeof(int))], [], true, []);
        Shape(label, [local, offset], [("LocalDateTime", local), ("Offset", offset)],
            [Method("ToInstant", instant, false, typeof(string)), Method("FromInstant", label, true, instant, offset)], true, []);
        Shape(period, [typeof(int), typeof(int)], [("Months", typeof(int)), ("Days", typeof(int))],
            [Method("FromYears", period, true, typeof(int)), Method("FromWeeks", period, true, typeof(int)),
             Method("ApplyTo", date, false, date, typeof(MonthEndPolicy))], true, []);
        Shape(week, null, [("WeekYear", typeof(int)), ("Week", typeof(int)), ("Weekday", typeof(int)), ("IsValid", typeof(bool))], [], true, []);
        Shape(interval, [instant, instant], [("Start", instant), ("End", instant), ("IsEmpty", typeof(bool))],
            [Method("Contains", typeof(bool), false, instant), Method("Intersect", segments, false, interval),
             Method("Union", segments, false, interval), Method("Difference", segments, false, interval)], true, []);
    }

    [TestMethod]
    public void CompiledPolicyEnumsAndFacadesMatchIndependentLiteralSignatures()
    {
        EnumShape(typeof(MonthEndPolicy), "Clamp", "Reject");
        EnumShape(typeof(LeapBirthdayPolicy), "February28", "March1");
        Shape(typeof(GregorianCalendarOperations), null, [],
            [Method("CompletedYears", typeof(int), true, typeof(CivilDate), typeof(CivilDate), typeof(LeapBirthdayPolicy)),
             Method("GetIsoWeekDate", typeof(IsoWeekDate), true, typeof(CivilDate))], false, []);
        Shape(typeof(PhysicalDurationBridge), null, [],
            [Method("ToPhysicalDuration", typeof(Duration), true, typeof(SignedElapsedDuration)),
             Method("FromPhysicalDuration", typeof(SignedElapsedDuration), true, typeof(Duration))], false, []);
    }

    [TestMethod]
    public void DocumentaryDispositionMatchesTheActualFourteenTypeRoster()
    {
        var assembly = typeof(TemporalInstant).Assembly;
        Assert.AreEqual("dw.tools.math.temporal", assembly.GetName().Name);
        CollectionAssert.AreEquivalent(ExpectedTypes, assembly.GetExportedTypes());
        Assert.IsFalse(assembly.GetType("Dw.Tools.Math.Temporal.TemporalExactPolicy", throwOnError: true)!.IsVisible);
        using var ledger = JsonDocument.Parse(File.ReadAllText(FindDisposition()));
        var root = ledger.RootElement;
        var entries = root.GetProperty("entries").EnumerateArray().ToArray();
        CollectionAssert.AreEquivalent(ExpectedTypes.Select(t => t.FullName!).ToArray(),
            entries.Select(e => e.GetProperty("type").GetString()!).ToArray());
        foreach (var entry in entries)
        {
            Assert.AreEqual("dw.tools.math.temporal", entry.GetProperty("assembly").GetString());
            Assert.AreEqual("Documented", entry.GetProperty("exposure").GetString());
            Assert.IsFalse(entry.GetProperty("agentCallable").GetBoolean());
            Assert.IsFalse(entry.GetProperty("brokerReady").GetBoolean());
        }
        Assert.AreEqual(0, root.GetProperty("addedAgentCallable").GetArrayLength());
        Assert.AreEqual(0, root.GetProperty("addedBrokerReady").GetArrayLength());
        Assert.IsFalse(root.GetProperty("completeApiAccounting").GetBoolean());
        Assert.IsFalse(root.GetProperty("publication").GetBoolean());
        Console.WriteLine("MATH-RS809-DISPOSITION|types=14|documentedOnly=true|PASS");
    }

    private static string FindDisposition()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null)
        {
            var candidate = Path.Combine(directory.FullName, Disposition);
            if (File.Exists(Path.Combine(directory.FullName, "global.json")) && File.Exists(candidate))
                return candidate;
            directory = directory.Parent;
        }
        throw new InvalidOperationException("The retained temporal disposition is required.");
    }
}
