using System.Numerics;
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
    private const string CoreDisposition = "docs/discovery/qualification/m14-temporal-api-disposition-rs807.json";
    private const string RepresentationDisposition = "docs/discovery/qualification/m14-temporal-representation-api-disposition-rs831.json";
    private static readonly Type[] CoreTypes =
    [
        typeof(SignedElapsedDuration), typeof(TemporalInstant), typeof(CivilDate), typeof(CivilTime),
        typeof(CivilDateTime), typeof(FixedUtcOffset), typeof(OffsetCivilDateTime), typeof(CalendarPeriod),
        typeof(MonthEndPolicy), typeof(LeapBirthdayPolicy), typeof(IsoWeekDate),
        typeof(GregorianCalendarOperations), typeof(InstantInterval), typeof(PhysicalDurationBridge)
    ];

    private static readonly Type[] RepresentationTypes =
    [
        typeof(CivilSerialConversions), typeof(ClrTickConversions), typeof(ExcelDateSystem),
        typeof(JulianDayConversions), typeof(NtpFieldConversions), typeof(UniformNtpFields),
        typeof(UniformTimestampText), typeof(UniformUnixTimeConversions),
        typeof(UnixTimeRoundedResult), typeof(UnixTimeUnit)
    ];

    private static string Parameters(IEnumerable<Type> types) => string.Join(",", types.Select(t => t.ToString()));
    private static string Method(string name, Type result, bool isStatic, params Type[] parameters) =>
        (isStatic ? "static " : "instance ") + result + " " + name + "(" + Parameters(parameters) + ")";
    private static string Method(MethodInfo method) =>
        Method(method.Name, method.ReturnType, method.IsStatic, method.GetParameters().Select(p => p.ParameterType).ToArray());

    private static void Shape(Type type, Type[]? constructor, (string Name, Type Type)[] properties,
        string[] namedMethods, bool record, string[] fields, bool sealedResult = false)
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
        else if (sealedResult)
            Assert.IsTrue(type.IsClass && type.IsSealed && !type.IsAbstract, type.Name);
        else
            Assert.IsTrue(type.IsAbstract && type.IsSealed && !type.IsValueType, type.Name);
        var methods = type.GetMethods(DeclaredPublic);
        CollectionAssert.AreEquivalent(expected.ToArray(), methods.Select(Method).ToArray(), type.Name);
        Assert.IsTrue(methods.All(m => !m.IsGenericMethod && !m.GetParameters().Any(p => p.IsOptional || p.IsOut || p.ParameterType.IsByRef)), type.Name);
        CollectionAssert.AreEquivalent(fields, type.GetFields(DeclaredPublic).Select(f => f.Name).ToArray(), type.Name);
        Assert.AreEqual(0, type.GetEvents(DeclaredPublic).Length, type.Name);
        Assert.AreEqual(0, type.GetNestedTypes(BindingFlags.Public).Length, type.Name);
        Console.WriteLine($"MATH-RS833-API|type={type.Name}|ctors={constructors.Length}|properties={properties.Length}|methods={methods.Length}|fields={fields.Length}|PASS");
    }

    private static void EnumShape(Type type, int firstValue, params string[] names) =>
        EnumShape(type, Enumerable.Range(firstValue, names.Length).ToArray(), names);

    private static void EnumShape(Type type, int[] values, params string[] names)
    {
        Assert.IsTrue(type.IsPublic && type.IsEnum && !type.IsGenericType, type.Name);
        Assert.AreEqual(typeof(int), Enum.GetUnderlyingType(type), type.Name);
        CollectionAssert.AreEqual(names, Enum.GetNames(type), type.Name);
        CollectionAssert.AreEqual(values, Enum.GetValues(type).Cast<object>().Select(v => Convert.ToInt32(v)).ToArray(), type.Name);
        Assert.AreEqual(0, type.GetConstructors(DeclaredPublic).Length, type.Name);
        Assert.AreEqual(0, type.GetMethods(DeclaredPublic).Length, type.Name);
        Assert.AreEqual(0, type.GetProperties(DeclaredPublic).Length, type.Name);
        Assert.AreEqual(0, type.GetEvents(DeclaredPublic).Length, type.Name);
        Assert.AreEqual(0, type.GetNestedTypes(BindingFlags.Public).Length, type.Name);
        var fields = type.GetFields(DeclaredPublic);
        CollectionAssert.AreEquivalent(new[] { "value__" }.Concat(names).ToArray(), fields.Select(f => f.Name).ToArray(), type.Name);
        Assert.AreEqual(typeof(int), type.GetField("value__", DeclaredPublic)!.FieldType, type.Name);
        Assert.IsTrue(fields.Where(f => f.Name != "value__").All(f => f.IsStatic && f.IsLiteral && f.FieldType == type), type.Name);
        Console.WriteLine($"MATH-RS833-API|type={type.Name}|ctors=0|properties=0|methods=0|fields={fields.Length}|PASS");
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
        EnumShape(typeof(MonthEndPolicy), 1, "Clamp", "Reject");
        EnumShape(typeof(LeapBirthdayPolicy), 1, "February28", "March1");
        Shape(typeof(GregorianCalendarOperations), null, [],
            [Method("CompletedYears", typeof(int), true, typeof(CivilDate), typeof(CivilDate), typeof(LeapBirthdayPolicy)),
             Method("GetIsoWeekDate", typeof(IsoWeekDate), true, typeof(CivilDate)),
             Method("FromIsoWeekDate", typeof(CivilDate), true, typeof(int), typeof(int), typeof(int))], false, []);
        Shape(typeof(PhysicalDurationBridge), null, [],
            [Method("ToPhysicalDuration", typeof(Duration), true, typeof(SignedElapsedDuration)),
             Method("FromPhysicalDuration", typeof(SignedElapsedDuration), true, typeof(Duration))], false, []);
    }

    [TestMethod]
    public void CompiledRepresentationMembersMatchIndependentLiteralSignatures()
    {
        var rational = typeof(ExactRational);
        var instant = typeof(TemporalInstant);
        var elapsed = typeof(SignedElapsedDuration);
        var local = typeof(CivilDateTime);
        var unit = typeof(UnixTimeUnit);
        var mode = typeof(DecimalRoundingMode);
        var count = typeof(ExactInt64ScaleResult);
        var ntp = typeof(UniformNtpFields);
        EnumShape(unit, 1, "Seconds", "Milliseconds", "Microseconds", "Nanoseconds");
        EnumShape(typeof(ExcelDateSystem), 1, "Excel1900", "Excel1904");
        Shape(typeof(UniformUnixTimeConversions), null, [],
            [Method("FromCount", instant, true, typeof(long), unit),
             Method("ToCountExact", count, true, instant, unit),
             Method("ToCountRounded", typeof(UnixTimeRoundedResult), true, instant, unit, mode)], false, []);
        Shape(typeof(UnixTimeRoundedResult), null,
            [("Count", typeof(long)), ("Unit", unit), ("Rounding", mode), ("Source", instant),
             ("Represented", instant), ("Error", elapsed), ("ResolutionSeconds", rational), ("IsExact", typeof(bool))],
            [], false, [], sealedResult: true);
        Shape(typeof(ClrTickConversions), null, [],
            [Method("FromUniformCivilTicks", instant, true, typeof(long), typeof(string)),
             Method("ToUniformCivilTicksExact", typeof(long), true, instant),
             Method("FromElapsedTicks", elapsed, true, typeof(long)),
             Method("ToElapsedTicksExact", count, true, elapsed)], false, []);
        Shape(typeof(UniformTimestampText), null, [],
            [Method("ParseExact", instant, true, typeof(string), typeof(string)),
             Method("FormatExact", typeof(string), true, instant)], false, []);
        Shape(typeof(CivilSerialConversions), null, [],
            [Method("FromOleExact", local, true, rational),
             Method("ToOleCanonicalExact", rational, true, local),
             Method("FromExcelExact", local, true, rational, typeof(ExcelDateSystem)),
             Method("ToExcelExact", rational, true, local, typeof(ExcelDateSystem))], false, []);
        Shape(typeof(JulianDayConversions), null, [],
            [Method("FromUniformJulianDayExact", instant, true, rational, typeof(string)),
             Method("ToUniformJulianDayExact", rational, true, instant),
             Method("FromUniformModifiedJulianDayExact", instant, true, rational, typeof(string)),
             Method("ToUniformModifiedJulianDayExact", rational, true, instant)], false, []);
        Shape(ntp, [typeof(int), typeof(uint), typeof(uint)],
            [("Era", typeof(int)), ("Seconds", typeof(uint)), ("Fraction", typeof(uint))], [], true, []);
        Shape(typeof(NtpFieldConversions), null, [],
            [Method("FromUniformNtpExact", instant, true, ntp, typeof(string)),
             Method("ToUniformNtpExact", ntp, true, instant)], false, []);
    }

    [TestMethod]
    public void CompiledNumericSubstrateDeltaIsOnePublicRoundingMember()
    {
        var rational = typeof(ExactRational);
        var rounding = typeof(DecimalRoundingMode);
        var budget = typeof(ExactRationalBudget);
        var formatter = typeof(ExactDecimalFormatter);
        var result = typeof(ExactInt64ScaleResult);
        var status = typeof(ExactInt64ScaleStatus);
        Shape(budget, null, [],
            [Method("Add", rational, true, rational, rational, typeof(int)),
             Method("Multiply", rational, true, rational, rational, typeof(int)),
             Method("TryScaleToInt64", result, true, rational, typeof(BigInteger), typeof(int)),
             Method("RoundToInteger", typeof(BigInteger), true, rational, rounding, typeof(int))], false, []);
        Shape(formatter, null, [],
            [Method("Format", typeof(string), true, rational, typeof(int), rounding)], false, ["MaximumDecimalPlaces"]);
        var maximum = formatter.GetField("MaximumDecimalPlaces", DeclaredPublic)!;
        Assert.IsTrue(maximum.IsStatic && maximum.IsLiteral);
        Assert.AreEqual(typeof(int), maximum.FieldType);
        Assert.AreEqual(100, (int)maximum.GetRawConstantValue()!);
        Shape(result, null, [("Status", status), ("Value", typeof(long?))], [], false, [], sealedResult: true);
        EnumShape(status, 0, "Success", "NonIntegral", "Overflow", "ResourceLimit");
        EnumShape(rounding, 0, "HalfEven", "HalfAwayFromZero", "TowardZero", "Floor", "Ceiling");
        Assert.IsFalse(budget.Assembly.GetType("dw.quantities.ExactRoundingDecision", throwOnError: true)!.IsVisible);
        Console.WriteLine("MATH-RS833-NUMERIC-DELTA|addedPublicMembers=1|retainedTypes=5|internalHelper=true|PASS");
    }

    [TestMethod]
    public void DocumentaryDispositionMatchesCompleteTemporalRosterAndNumericDelta()
    {
        var expected = CoreTypes.Concat(RepresentationTypes).ToArray();
        var assembly = typeof(TemporalInstant).Assembly;
        Assert.AreEqual("dw.tools.math.temporal", assembly.GetName().Name);
        // Historical C02/C03 ledgers remain immutable; C01 adds exactly nine types.
        Type[] calendarRecurrenceTypes = [typeof(CalendarSystem), typeof(CalendarDate), typeof(RecurrenceFrequency), typeof(RecurrenceInvalidDatePolicy), typeof(CivilRecurrence), typeof(CivilRecurrenceOperations), typeof(BusinessWeekdays), typeof(BusinessDayCalendar), typeof(BusinessDayOperations)];
        Type[] yearPolicyTypes = [typeof(CivilYearPolicyKind), typeof(CivilYearPolicyIdentity), typeof(CivilYearBoundary), typeof(CivilYearPolicy)];
        Type[] periodPolicyTypes = [typeof(CivilYearPeriodKind), typeof(CivilYearPeriod), typeof(CivilYearPeriodPolicy)];
        Type[] teachingTypes = [typeof(TeachingWeekCountMode), typeof(TeachingDayOperations)];
        Type[] financialDayCountTypes = [typeof(FinancialDayCountConvention), typeof(FinancialDayCountOperations)];
        CollectionAssert.AreEquivalent(expected.Concat(calendarRecurrenceTypes).Concat(yearPolicyTypes).Concat(periodPolicyTypes).Concat(teachingTypes).Concat(financialDayCountTypes).ToArray(), assembly.GetExportedTypes());
        Assert.IsFalse(assembly.GetType("Dw.Tools.Math.Temporal.TemporalExactPolicy", throwOnError: true)!.IsVisible);

        // RS807 describes the historical C02 boundary, not the current whole assembly.
        using var coreLedger = JsonDocument.Parse(File.ReadAllText(FindDisposition(CoreDisposition)));
        CheckLedger(coreLedger.RootElement, CoreTypes);
        using var currentLedger = JsonDocument.Parse(File.ReadAllText(FindDisposition(RepresentationDisposition)));
        var root = currentLedger.RootElement;
        CheckLedger(root, expected);
        var substrate = root.GetProperty("substrateEntries").EnumerateArray().ToArray();
        Assert.AreEqual(1, substrate.Length);
        Assert.AreEqual(typeof(ExactRationalBudget).FullName, substrate[0].GetProperty("type").GetString());
        Assert.AreEqual("dw.quantities", substrate[0].GetProperty("assembly").GetString());
        Assert.AreEqual("public static System.Numerics.BigInteger RoundToInteger(ExactRational value, DecimalRoundingMode rounding, int maxBits)", substrate[0].GetProperty("member").GetString());
        Assert.AreEqual("Documented", substrate[0].GetProperty("exposure").GetString());
        Assert.IsFalse(substrate[0].GetProperty("agentCallable").GetBoolean());
        Assert.IsFalse(substrate[0].GetProperty("brokerReady").GetBoolean());
        Console.WriteLine("MATH-RS893-RETAINED-API|historicalCore=14|historicalRepresentation=10|calendarRecurrenceDelta=9|yearPolicyDelta=4|periodPolicyDelta=3|teachingDelta=2|financialDayCountGreenDelta=2|currentTemporal=44|historicalLedgersUnchanged=true|PASS");
    }


    [TestMethod]
    public void CompiledCalendarRecurrenceAndBusinessDayMembersMatchLiteralSignatures()
    {
        var date = typeof(CivilDate);
        var dates = typeof(IReadOnlyList<CivilDate>);
        var calendar = typeof(CalendarDate);
        var system = typeof(CalendarSystem);
        var rule = typeof(CivilRecurrence);
        var frequency = typeof(RecurrenceFrequency);
        var policy = typeof(RecurrenceInvalidDatePolicy);
        var weekdays = typeof(BusinessWeekdays);
        var business = typeof(BusinessDayCalendar);
        EnumShape(system, 1, "Gregorian", "Julian");
        EnumShape(frequency, 1, "Daily", "Weekly", "Monthly", "Yearly");
        EnumShape(policy, 1, "Clamp", "Skip", "Reject");
        EnumShape(weekdays, [0, 1, 2, 4, 8, 16, 32, 64, 127], "None", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday", "All");
        Assert.IsNotNull(weekdays.GetCustomAttribute<FlagsAttribute>());
        foreach (var type in new[] { system, frequency, policy })
            Assert.IsNull(type.GetCustomAttribute<FlagsAttribute>());
        Shape(calendar, [system, typeof(int), typeof(int), typeof(int)],
            [("Calendar", system), ("Year", typeof(int)), ("Month", typeof(int)), ("Day", typeof(int))],
            [Method("ToCivilDate", date, false), Method("FromCivilDate", calendar, true, date, system)], true, []);
        Shape(rule, [date, frequency, typeof(int), policy],
            [("Anchor", date), ("Frequency", frequency), ("Step", typeof(int)), ("InvalidDatePolicy", policy)], [], true, []);
        Shape(typeof(CivilRecurrenceOperations), null, [],
            [Method("Expand", dates, true, rule, date, date, dates, typeof(int), typeof(int), typeof(int))], false, []);
        Shape(business, [weekdays, dates, typeof(int)], [("Weekdays", weekdays)],
            [Method("IsBusinessDay", typeof(bool), false, date)], false, [], sealedResult: true);
        Shape(typeof(BusinessDayOperations), null, [],
            [Method("Count", typeof(int), true, business, date, date, typeof(int)),
             Method("FindFirst", date, true, business, date, date, typeof(int))], false, []);
        var find = typeof(BusinessDayOperations).GetMethod("FindFirst", [business, date, date, typeof(int)])!;
        Assert.AreEqual(NullabilityState.Nullable, new NullabilityInfoContext().Create(find.ReturnParameter).ReadState);
        var expand = typeof(CivilRecurrenceOperations).GetMethod("Expand", [rule, date, date, dates, typeof(int), typeof(int), typeof(int)])!;
        var result = new NullabilityInfoContext().Create(expand.ReturnParameter);
        Assert.AreEqual(NullabilityState.NotNull, result.ReadState);
        Assert.AreEqual(NullabilityState.NotNull, result.GenericTypeArguments.Single().ReadState);
        Console.WriteLine("MATH-RS882-API|newTypes=9|addedMember=1|nullableSearch=true|explicitBounds=true|PASS");
    }

    [TestMethod]
    public void CalendarRecurrenceDocumentaryDeltaMatchesCompiledRoster()
    {
        Type[] expected = [typeof(CalendarSystem), typeof(CalendarDate), typeof(RecurrenceFrequency), typeof(RecurrenceInvalidDatePolicy), typeof(CivilRecurrence), typeof(CivilRecurrenceOperations), typeof(BusinessWeekdays), typeof(BusinessDayCalendar), typeof(BusinessDayOperations), typeof(GregorianCalendarOperations)];
        using var ledger = JsonDocument.Parse(File.ReadAllText(FindDisposition("docs/discovery/qualification/m14-calendar-recurrence-api-disposition-rs882.json")));
        var root = ledger.RootElement;
        CheckLedger(root, expected);
        var entries = root.GetProperty("entries").EnumerateArray().ToArray();
        var member = entries.Single(e => e.GetProperty("type").GetString() == typeof(GregorianCalendarOperations).FullName);
        Assert.AreEqual("public static CivilDate FromIsoWeekDate(int weekYear, int week, int weekday)", member.GetProperty("scope").GetString());
        var inverse = typeof(GregorianCalendarOperations).GetMethod("FromIsoWeekDate", [typeof(int), typeof(int), typeof(int)])!;
        Assert.AreEqual(typeof(CivilDate), inverse.ReturnType);
        Assert.IsTrue(inverse.IsStatic && inverse.IsPublic);
        Assert.IsFalse(inverse.GetParameters().Any(p => p.IsOptional));
        Console.WriteLine("MATH-RS882-DISPOSITION|newTypes=9|addedMember=1|documentedOnly=true|PASS");
    }

    [TestMethod]
    public void CompiledAcademicFiscalAndTeachingMembersMatchLiteralSignatures()
    {
        var date = typeof(CivilDate);
        var yearKind = typeof(CivilYearPolicyKind);
        var identity = typeof(CivilYearPolicyIdentity);
        var year = typeof(CivilYearBoundary);
        var years = typeof(CivilYearPolicy);
        var periodKind = typeof(CivilYearPeriodKind);
        var period = typeof(CivilYearPeriod);
        var periods = typeof(CivilYearPeriodPolicy);
        var weekMode = typeof(TeachingWeekCountMode);
        var calendar = typeof(BusinessDayCalendar);
        var yearList = typeof(IReadOnlyList<CivilYearBoundary>);
        var periodList = typeof(IReadOnlyList<CivilYearPeriod>);
        EnumShape(yearKind, 1, "Academic", "Fiscal");
        EnumShape(periodKind, 1, "Teaching", "Session", "Transition", "Fiscal");
        EnumShape(weekMode, 1, "DistinctMondayWeeks", "CompleteFiveTeachingDayBlocks");
        foreach (var type in new[] { yearKind, periodKind, weekMode })
            Assert.IsNull(type.GetCustomAttribute<FlagsAttribute>());
        Shape(identity, [yearKind, typeof(string), typeof(string)],
            [("Kind", yearKind), ("PolicyId", typeof(string)), ("Version", typeof(string))], [], true, []);
        Shape(year, [typeof(string), date, date],
            [("Label", typeof(string)), ("StartInclusive", date), ("EndExclusive", date), ("DayCount", typeof(int))], [], true, []);
        Shape(years, [identity, yearList, typeof(int)], [("Identity", identity), ("Years", yearList)],
            [Method("FindYear", year, false, date)], false, [], sealedResult: true);
        Shape(period, [typeof(string), typeof(string), periodKind, date, date],
            [("YearLabel", typeof(string)), ("Label", typeof(string)), ("Kind", periodKind),
             ("StartInclusive", date), ("EndExclusive", date), ("DayCount", typeof(int))], [], true, []);
        Shape(periods, [years, periodList, typeof(int)], [("Years", years), ("Periods", periodList)],
            [Method("FindPeriod", period, false, date, periodKind)], false, [], sealedResult: true);
        Shape(typeof(TeachingDayOperations), null, [],
            [Method("CountDays", typeof(int), true, periods, calendar, date, date, typeof(int)),
             Method("CountWeeks", typeof(int), true, periods, calendar, date, date, weekMode, typeof(int))], false, []);
        var nullability = new NullabilityInfoContext();
        Assert.AreEqual(NullabilityState.Nullable, nullability.Create(years.GetMethod("FindYear", [date])!.ReturnParameter).ReadState);
        Assert.AreEqual(NullabilityState.Nullable, nullability.Create(periods.GetMethod("FindPeriod", [date, periodKind])!.ReturnParameter).ReadState);
        foreach (var type in new[] { years, periods })
        {
            var list = type.GetProperty(type == years ? "Years" : "Periods")!;
            var info = nullability.Create(list);
            Assert.AreEqual(NullabilityState.NotNull, info.ReadState);
            Assert.AreEqual(NullabilityState.NotNull, info.GenericTypeArguments.Single().ReadState);
        }
        Console.WriteLine("MATH-RS898-API|newTypes=9|nullableSearch=true|explicitBounds=true|PASS");
    }

    [TestMethod]
    public void AcademicFiscalDocumentaryDeltaMatchesCompiledRoster()
    {
        Type[] expected = [typeof(CivilYearBoundary), typeof(CivilYearPeriod), typeof(CivilYearPeriodKind), typeof(CivilYearPeriodPolicy), typeof(CivilYearPolicy), typeof(CivilYearPolicyIdentity), typeof(CivilYearPolicyKind), typeof(TeachingDayOperations), typeof(TeachingWeekCountMode)];
        using var ledger = JsonDocument.Parse(File.ReadAllText(FindDisposition("docs/discovery/qualification/m14-academic-fiscal-api-disposition-rs899.json")));
        var root = ledger.RootElement;
        CheckLedger(root, expected);
        var assembly = typeof(CivilDate).Assembly;
        foreach (var type in expected)
            Assert.AreSame(type, assembly.GetType(type.FullName!, throwOnError: true));
        Assert.HasCount(44, assembly.GetExportedTypes());
        foreach (var entry in root.GetProperty("entries").EnumerateArray())
            Assert.AreEqual("all declared public members including compiler-synthesized public members", entry.GetProperty("scope").GetString());
        Console.WriteLine("MATH-RS899-DISPOSITION|newTypes=9|financialDayCountGreenDelta=2|currentTemporal=44|documentedOnly=true|PASS");
    }

    [TestMethod]
    public void CompiledFinancialDayCountMembersMatchExplicitGreenSignatures()
    {
        var convention = typeof(FinancialDayCountConvention);
        EnumShape(convention, 1, "Actual360", "Actual365Fixed", "ActualActualIsda", "Thirty360BondBasis", "ThirtyE360");
        Assert.IsNull(convention.GetCustomAttribute<FlagsAttribute>());
        Shape(typeof(FinancialDayCountOperations), null, [],
            [Method("YearFraction", typeof(ExactRational), true, typeof(CivilDate), typeof(CivilDate), convention)], false, []);
        Console.WriteLine("MATH-RS909-API|newTypes=2|greenOnly=true|exactFraction=true|PASS");
    }

    private static void CheckLedger(JsonElement root, Type[] expected)
    {
        var entries = root.GetProperty("entries").EnumerateArray().ToArray();
        CollectionAssert.AreEquivalent(expected.Select(t => t.FullName!).ToArray(),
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
    }

    private static string FindDisposition(string relativePath)
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null)
        {
            var candidate = Path.Combine(directory.FullName, relativePath);
            if (File.Exists(Path.Combine(directory.FullName, "global.json")) && File.Exists(candidate))
                return candidate;
            directory = directory.Parent;
        }
        throw new InvalidOperationException("The retained temporal disposition is required: " + relativePath);
    }
}
