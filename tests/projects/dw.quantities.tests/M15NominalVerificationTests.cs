using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using dw.quantities;
using dw.quantities.standard;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

/// <summary>Independent scoped acceptance of the actual C03 nominal API and numerical contracts.</summary>
[TestClass]
public sealed class M15NominalVerificationTests
{
    private const BindingFlags DeclaredPublic =
        BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
    private static readonly Type[] ExactTypes =
    [
        typeof(Resistance), typeof(ElectricCurrent), typeof(Voltage), typeof(Energy), typeof(Torque),
        typeof(Frequency), typeof(RadioactiveActivity), typeof(PlaneAngle), typeof(DimensionlessScalar)
    ];

    [TestMethod]
    public void CompiledCoreAndStandardRostersPreserveHistoricalTypes()
    {
        var core = typeof(Quantity).Assembly;
        var standard = typeof(ExactLinearUnitCatalog).Assembly;
        Assert.AreEqual("dw.quantities", core.GetName().Name);
        Assert.AreEqual("dw.quantities.standard", standard.GetName().Name);
        // Independent expected roster from the ten pre-GREEN core source files.
        string[] historical = new string[]{"ExactRational","ExactBinaryNumber","DecimalRoundingMode","ExactDecimalFormatter","DimensionVector","Quantity","UnitSystem","UnitTransformKind","UnitDefinition","TemperatureKind","TemperatureMeasurement","ApproximationTolerance","ApproximateEquivalence","QuantityTolerance","ExactQuantityComparison","ExactTemperatureComparison","ExactRationalBudget","ExactInt64ScaleStatus","ExactInt64ScaleResult","ExactRationalWireCodec"};
        var coreExpected = historical.Select(n => "dw.quantities." + n)
            .Concat(ExactTypes.Select(t => t.FullName!))
            .Append(typeof(ExactSquareRoot).FullName!)
            .Concat(new[] { typeof(Distance), typeof(Displacement), typeof(Duration), typeof(Speed),
                typeof(Velocity), typeof(Acceleration), typeof(Mass), typeof(Force), typeof(Momentum), typeof(Area), typeof(Volume), typeof(Pressure), typeof(MassDensity), typeof(VolumetricFlowRate), typeof(DynamicViscosity), typeof(ShearRate), typeof(ShearStress), typeof(ElectricalPower), typeof(DissipatedPower), typeof(ElectricCharge), typeof(Capacitance), typeof(Inductance), typeof(FluxLinkage), typeof(ElectricCurrentRate), typeof(ElectricFieldStrength), typeof(ElectricFlux), typeof(MagneticFluxDensity), typeof(MagneticFlux), typeof(AngularFrequency), typeof(Reactance), typeof(Impedance), typeof(AbsoluteTemperature), typeof(TemperatureInterval), typeof(SpecificHeatCapacity), typeof(HeatCapacity), typeof(HeatTransfer), typeof(WorkBySystem), typeof(InternalEnergyChange), typeof(EntropyChange), typeof(Wavelength), typeof(RefractiveIndex), typeof(FocalLength), typeof(ObjectDistance), typeof(ImageDistance), typeof(TransverseMagnification), typeof(AcousticPower), typeof(AcousticIntensity), typeof(AmountOfSubstance), typeof(MolarMass), typeof(AmountConcentration), typeof(HydrogenIonActivity) }.Select(t => t.FullName!));
        var exported = core.GetExportedTypes();
        Assert.AreEqual(81, exported.Length);
        Assert.IsTrue(exported.Select(t => t.FullName!).ToHashSet(StringComparer.Ordinal)
            .SetEquals(coreExpected), string.Join(", ", exported.Select(t => t.FullName).Order(StringComparer.Ordinal)));
        string[] standardNames = new string[]{"ElectrochemicalUnitProfile","ExactQuantityWireValue","ExactQuantityWireCodec","ExplicitProfileExpressionUnitResolver","InheritedStandardUnitCatalog","PureUnitConverter","StandardExpressionUnitResolver","StandardUnitCatalog","ExactLinearCatalogEntry","ExactLinearUnitCatalog","ExactPrefixUnitCatalog","ExactImperialUnitCatalog","ExactTemperatureUnitCatalog","ApproximateCatalogEntry64","ApproximateUnitConversion64","ApproximateUnitCatalog64","ApproximatePlaneAngle64","ExactNominalUnitConverter"};
        var standardExported = standard.GetExportedTypes();
        Assert.AreEqual(18, standardExported.Length);
        Assert.IsTrue(standardExported.Select(t => t.FullName!).ToHashSet(StringComparer.Ordinal)
            .SetEquals(standardNames.Select(n => "dw.quantities.standard." + n)));
        var helper = core.GetType("dw.quantities.NominalQuantityContract", throwOnError: true)!;
        Assert.IsFalse(helper.IsPublic);
        Assert.IsFalse(exported.Contains(helper));
        Assert.AreEqual(0, NonFrameworkReferences(core).Count);
        Assert.IsTrue(NonFrameworkReferences(standard).SetEquals(
            new[] { "dw.quantities", "dw.quantities.expression" }));
        Console.WriteLine("MATH-RS707-RETAINED-ROSTERS|historicalCore=58|addedAc=3|addedThermal=7|addedEntropy=1|addedWave=2|addedLens=4|addedAcoustic=2|addedMolar=2|addedSolution=1|addedActivity=1|core=81|standard=18|helperInternal=true|PASS");
    }

    [TestMethod]
    public void ExactNominalRecordsHaveOnlyTheAdmittedCompiledSignatures()
    {
        foreach (var type in ExactTypes)
        {
            Assert.IsTrue(type.IsPublic && type.IsValueType && type.IsSealed && !type.IsGenericType, type.Name);
            Assert.IsTrue(type.IsDefined(typeof(IsReadOnlyAttribute), inherit: false), type.Name);
            int extra = type == typeof(Voltage) ? 2 :
                type == typeof(Resistance) || type == typeof(ElectricCurrent) ? 1 : 0;
            Shape(type, 1, 11 + extra, 1);
            Assert.IsNotNull(type.GetConstructor(DeclaredPublic, binder: null,
                types: new[] { typeof(ExactRational) }, modifiers: null), type.Name);
            Property(type, "BaseValue", typeof(ExactRational));
            Method(type, "ToQuantity", typeof(Quantity), false);
            Method(type, "FromQuantity", type, true, typeof(Quantity), typeof(string), typeof(string));
            Method(type, "op_Addition", type, true, type, type);
            Method(type, "op_Subtraction", type, true, type, type);
            RecordMembers(type);
            Assert.IsTrue(typeof(IEquatable<>).MakeGenericType(type).IsAssignableFrom(type), type.Name);
        }
        Method(typeof(Resistance), "op_Multiply", typeof(Voltage), true,
            typeof(Resistance), typeof(ElectricCurrent));
        Method(typeof(ElectricCurrent), "op_Multiply", typeof(Voltage), true,
            typeof(ElectricCurrent), typeof(Resistance));
        Method(typeof(Voltage), "op_Division", typeof(ElectricCurrent), true,
            typeof(Voltage), typeof(Resistance));
        Method(typeof(Voltage), "op_Division", typeof(Resistance), true,
            typeof(Voltage), typeof(ElectricCurrent));
        Console.WriteLine("MATH-RS673-EXACT-API|records=9|synthesizedMethods=54|lawOverloads=4|declaredShape=true|PASS");
    }

    [TestMethod]
    public void StandardNominalTypesHaveOnlyTheAdmittedCompiledSignatures()
    {
        var angle = typeof(ApproximatePlaneAngle64);
        Assert.IsTrue(angle.IsPublic && angle.IsValueType && angle.IsSealed && !angle.IsGenericType);
        Assert.IsTrue(angle.IsDefined(typeof(IsReadOnlyAttribute), inherit: false));
        Shape(angle, 5, 13, 0);
        Property(angle, "Radians", typeof(double));
        Property(angle, "CatalogId", typeof(string));
        Property(angle, "CatalogVersion", typeof(string));
        Property(angle, "PolicyId", typeof(string));
        Property(angle, "ErrorBoundGuaranteed", typeof(bool));
        Method(angle, "FromUnit", angle, true, typeof(double), typeof(string));
        Method(angle, "ToUnit", typeof(ApproximateUnitConversion64), false, typeof(string));
        RecordMembers(angle);
        Assert.IsTrue(typeof(IEquatable<ApproximatePlaneAngle64>).IsAssignableFrom(angle));

        var converter = typeof(ExactNominalUnitConverter);
        Assert.IsTrue(converter.IsPublic && converter.IsAbstract && converter.IsSealed && !converter.IsGenericType);
        Shape(converter, 0, 14, 0);
        Type[] convertible =
        [
            typeof(Resistance), typeof(ElectricCurrent), typeof(Voltage), typeof(Energy),
            typeof(Frequency), typeof(RadioactiveActivity), typeof(PlaneAngle)
        ];
        foreach (var type in convertible)
        {
            Method(converter, type.Name + "FromUnit", type, true,
                typeof(ExactRational), typeof(ExactLinearUnitCatalog), typeof(string));
            Method(converter, "ToUnit", typeof(ExactRational), true,
                type, typeof(ExactLinearUnitCatalog), typeof(string));
        }
        Console.WriteLine("MATH-RS673-STANDARD-API|approximateProperties=5|approximateMethods=13|converterMethods=14|publicApproximateConstructors=0|PASS");
    }

    [TestMethod]
    public void IndependentElectricalLawAndPresentationGoldensAreExact()
    {
        var prefix = ExactPrefixUnitCatalog.V1;
        var resistance = ExactNominalUnitConverter.ResistanceFromUnit(
            new ExactRational(7, 5), prefix, "si.kiloohm");
        var current = ExactNominalUnitConverter.ElectricCurrentFromUnit(
            new ExactRational(-9, 7), prefix, "si.milliampere");
        Voltage voltage = resistance * current;
        Assert.AreEqual(new ExactRational(1400, 1), resistance.BaseValue);
        Assert.AreEqual(new ExactRational(-9, 7000), current.BaseValue);
        Assert.AreEqual(new ExactRational(-9, 5), voltage.BaseValue);
        Assert.AreEqual(voltage, current * resistance);
        Assert.AreEqual(current, voltage / resistance);
        Assert.AreEqual(resistance, voltage / current);
        Assert.AreEqual(new ExactRational(-1800, 1),
            ExactNominalUnitConverter.ToUnit(voltage, prefix, "si.millivolt"));
        Assert.AreEqual(new ExactRational(7, 5),
            ExactNominalUnitConverter.ToUnit(resistance, prefix, "si.kiloohm"));
        Assert.AreEqual(new ExactRational(-9, 7),
            ExactNominalUnitConverter.ToUnit(current, prefix, "si.milliampere"));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            _ = voltage / new ElectricCurrent(ExactRational.One));
        Assert.ThrowsExactly<DivideByZeroException>(() => _ = voltage / default(ElectricCurrent));
        Assert.ThrowsExactly<DivideByZeroException>(() => _ = voltage / default(Resistance));
        Assert.AreEqual(default(Voltage), default(Resistance) * current);
        Console.WriteLine("MATH-RS673-OHM|ohm=1400|ampere=-9/7000|volt=-9/5|millivolt=-1800|PASS");
    }

    [TestMethod]
    public void IndependentSignedAndRateConversionsPreserveKindAndDomain()
    {
        var si = ExactLinearUnitCatalog.SiV1;
        var prefix = ExactPrefixUnitCatalog.V1;
        var energy = ExactNominalUnitConverter.EnergyFromUnit(new ExactRational(-7, 8), si, "si.kilojoule");
        var torque = new Torque(new ExactRational(-875, 1));
        var frequency = ExactNominalUnitConverter.FrequencyFromUnit(new ExactRational(7, 8), si, "si.kilohertz");
        var activity = ExactNominalUnitConverter.RadioactiveActivityFromUnit(new ExactRational(9, 8), prefix, "si.kilobecquerel");
        var angle = ExactNominalUnitConverter.PlaneAngleFromUnit(new ExactRational(-375, 1), si, "si.milliradian");
        Assert.AreEqual(new ExactRational(-875, 1), energy.BaseValue);
        Assert.AreEqual(new ExactRational(875, 1), frequency.BaseValue);
        Assert.AreEqual(new ExactRational(1125, 1), activity.BaseValue);
        Assert.AreEqual(new ExactRational(-3, 8), angle.BaseValue);
        Assert.AreEqual(energy.ToQuantity(), torque.ToQuantity());
        Assert.AreEqual(angle.ToQuantity(), new DimensionlessScalar(new ExactRational(-3, 8)).ToQuantity());
        Assert.AreEqual(new ExactRational(-7, 8), ExactNominalUnitConverter.ToUnit(energy, prefix, "si.kilojoule"));
        Assert.AreEqual(new ExactRational(875, 1), ExactNominalUnitConverter.ToUnit(frequency, prefix, "si.hertz"));
        Assert.AreEqual(new ExactRational(9, 8), ExactNominalUnitConverter.ToUnit(activity, si, "si.kilobecquerel"));
        Assert.AreEqual(new ExactRational(-375, 1), ExactNominalUnitConverter.ToUnit(angle, prefix, "si.milliradian"));
        Assert.ThrowsExactly<ArgumentException>(() => Torque.FromQuantity(energy.ToQuantity(), "energy", "verification"));
        Assert.ThrowsExactly<ArgumentException>(() => Frequency.FromQuantity(activity.ToQuantity(), "activity", "verification"));
        Assert.ThrowsExactly<ArgumentException>(() => DimensionlessScalar.FromQuantity(angle.ToQuantity(), "plane-angle", "verification"));
        Assert.ThrowsExactly<ArgumentException>(() => ExactNominalUnitConverter.ToUnit(frequency, si, "si.becquerel"));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _ = default(Frequency) - frequency);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _ = default(RadioactiveActivity) - activity);
        Assert.AreEqual(default(Frequency), frequency - frequency);
        Assert.AreEqual(default(RadioactiveActivity), activity - activity);
        Console.WriteLine("MATH-RS673-KINDS|joule=-875|hertz=875|becquerel=1125|radian=-3/8|PASS");
    }

    [TestMethod]
    public void HistoricalUnknownKindWireCannotAuthorizeNominalAdmission()
    {
        var q = new Quantity(new ExactRational(11, 7), new DimensionVector(2, 1, -3, -2, 0, 0, 0, 0));
        var wire = new ExactQuantityWireValue(q, "math.si-electrochemical",
            "2026-11-electrochemical-exact-v1", "si", "si.ohm", "unknown");
        const string expected = "{\"version\":\"math-quantity/1\",\"base\":{\"version\":\"math-rational/1\",\"numerator\":\"11\",\"denominator\":\"7\"},\"dimensions\":[2,1,-3,-2,0,0,0,0],\"catalogue\":\"math.si-electrochemical\",\"catalogueVersion\":\"2026-11-electrochemical-exact-v1\",\"profile\":\"si\",\"unit\":\"si.ohm\",\"kind\":\"unknown\"}";
        byte[] bytes = ExactQuantityWireCodec.Encode(wire);
        Assert.AreEqual(expected, Encoding.UTF8.GetString(bytes));
        var decoded = ExactQuantityWireCodec.Decode(bytes);
        Assert.AreEqual(wire, decoded);
        Assert.ThrowsExactly<ArgumentException>(() =>
            Resistance.FromQuantity(decoded.BaseQuantity, decoded.Kind, "wire-v1"));
        Assert.ThrowsExactly<ArgumentException>(() =>
            ExactQuantityWireCodec.Encode(wire with { Kind = "resistance" }));
        Assert.ThrowsExactly<ArgumentException>(() =>
            ExactQuantityWireCodec.Encode(wire with
            {
                CatalogueId = ExactPrefixUnitCatalog.V1.CatalogId,
                CatalogueVersion = ExactPrefixUnitCatalog.V1.Version
            }));
        // Explicit caller declaration is a different admission input, not a kind inferred from wire.
        Assert.AreEqual(new Resistance(new ExactRational(11, 7)),
            Resistance.FromQuantity(decoded.BaseQuantity, "resistance", "explicit-caller-declaration"));
        Assert.ThrowsExactly<ArgumentException>(() =>
            Resistance.FromQuantity(decoded.BaseQuantity, "resistance", " "));
        Console.WriteLine("MATH-RS673-WIRE|canonicalHistorical=true|unknownKindRefused=true|newSelectorRefused=true|PASS");
    }

    [TestMethod]
    public void IndependentApproximateAngleGoldensAndAdjacentRefusals()
    {
        var angle = ApproximatePlaneAngle64.FromUnit(-60d, "angle.degree");
        Assert.AreEqual(-1.0471975511965976d, angle.Radians, 1e-14);
        var turn = angle.ToUnit("angle.turn");
        Assert.AreEqual(-0.16666666666666666d, turn.Value, 1e-14);
        Assert.AreEqual("math.binary64-bounded-unit-v1", angle.PolicyId);
        Assert.AreEqual(angle.PolicyId, turn.PolicyId);
        Assert.AreEqual("plane-angle", turn.QuantityKind);
        Assert.IsFalse(angle.ErrorBoundGuaranteed);
        Assert.IsFalse(turn.ErrorBoundGuaranteed);
        Assert.AreEqual(0d, default(ApproximatePlaneAngle64).ToUnit("angle.turn").Value);
        foreach (var endpoint in new[] { -1e6, -1e-100, 1e-100, 1e6 })
            Assert.AreEqual(endpoint, ApproximatePlaneAngle64.FromUnit(endpoint, "si.radian").Radians);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            ApproximatePlaneAngle64.FromUnit(Math.BitDecrement(-1e6), "si.radian"));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            ApproximatePlaneAngle64.FromUnit(Math.BitIncrement(-1e-100), "si.radian"));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            ApproximatePlaneAngle64.FromUnit(-1e6, "angle.turn"));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            ApproximatePlaneAngle64.FromUnit(-1e-100, "angle.degree"));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            ApproximatePlaneAngle64.FromUnit(-1e-100, "si.radian").ToUnit("angle.turn"));
        Assert.ThrowsExactly<ArgumentException>(() => angle.ToUnit("ratio.amplitude"));
        Console.WriteLine("MATH-RS673-APPROX|degrees=-60|turn=-1/6-approximate|identityEndpoints=4|refusals=6|certifiedErrorBound=false|PASS");
    }

    [TestMethod]
    public void DurableDispositionAndActualCompilerReceiptReconcile()
    {
        const string ledgerPath = "docs/discovery/qualification/m15-nominal-api-disposition-rs672.json";
        string root = FindRepository(ledgerPath);
        using var ledgerDocument = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, ledgerPath)));
        var disposition = ledgerDocument.RootElement;
        Assert.AreEqual("0d69a843ba96980aa0efcc7661aa0881d2db2632", disposition.GetProperty("sourceResultCommit").GetString());
        Assert.AreEqual("5890e590b235993ddde74939e07613ea7780a784", disposition.GetProperty("preGreenResultCommit").GetString());
        Assert.IsFalse(disposition.GetProperty("completeApiAccounting").GetBoolean());
        Assert.AreEqual(0, disposition.GetProperty("addedAgentCallable").GetInt32());
        Assert.AreEqual(0, disposition.GetProperty("addedBrokerReady").GetInt32());
        var expected = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["dw.quantities.Resistance"] = "bf268b97dd06595c14d04cff0bc1968c3ed8b20b",
            ["dw.quantities.ElectricCurrent"] = "a29cab892327a266cd2f8ec5ba6405dc477ccf87",
            ["dw.quantities.Voltage"] = "8ab6dde9da9968708e8272c1e42cdc057b513247",
            ["dw.quantities.Energy"] = "5e8ddeb48fe92229918a3a0713154a7b51514bbc",
            ["dw.quantities.Torque"] = "6572bd02b0565d8c2d4b77d773f9601589bb598e",
            ["dw.quantities.Frequency"] = "de411a3a616dc456f2962458709290ffaaf89775",
            ["dw.quantities.RadioactiveActivity"] = "3677665f6db0d83313d0c87d689841dc3bfc4f67",
            ["dw.quantities.PlaneAngle"] = "b514a8edeb3a81a1c35ae1b6d42b05a86355e0a4",
            ["dw.quantities.DimensionlessScalar"] = "bd7c61df9607a7624c2d0d001d548b1587ec47e0",
            ["dw.quantities.standard.ApproximatePlaneAngle64"] = "7de71bf8060ac9273f52d6b15d49b7787cea00e8",
            ["dw.quantities.standard.ExactNominalUnitConverter"] = "57d26be9e95465db80bf119f3fce993115616c3c",
        };
        var entries = disposition.GetProperty("entries").EnumerateArray().ToArray();
        Assert.AreEqual(11, entries.Length);
        foreach (var entry in entries)
        {
            string name = entry.GetProperty("type").GetString()!;
            Assert.IsTrue(expected.Remove(name, out string? blob), name);
            Assert.AreEqual(blob, entry.GetProperty("sourceGitBlob").GetString(), name);
            Assert.AreEqual("Documented", entry.GetProperty("exposure").GetString());
            Assert.IsFalse(entry.GetProperty("agentCallable").GetBoolean());
            Assert.IsFalse(entry.GetProperty("brokerReady").GetBoolean());
        }
        Assert.AreEqual(0, expected.Count);
        Assert.IsFalse(disposition.GetProperty("internalSource").GetProperty("public").GetBoolean());
        CollectionAssert.AreEqual(new string[]{"math.quantity.exact-pipeline.evaluate","math.replay.try-evaluate","math.ir.canonical.encode","math.ir.hash.semantic"},
            disposition.GetProperty("admittedCapabilityIds").EnumerateArray().Select(x => x.GetString()!).ToArray());
        var compiler = disposition.GetProperty("compilerEvidence");
        using var reportDocument = JsonDocument.Parse(File.ReadAllText(Path.Combine(root,
            compiler.GetProperty("report").GetString()!)));
        var report = reportDocument.RootElement;
        Assert.AreEqual("succeeded", report.GetProperty("outcome").GetString());
        Assert.AreEqual(1, report.GetProperty("attempt").GetInt32());
        Assert.AreEqual(0, report.GetProperty("boundaryViolations").GetArrayLength());
        var validations = report.GetProperty("validations");
        Assert.AreEqual(1, validations.GetArrayLength());
        var validation = validations[0];
        Assert.AreEqual("math-rs671-actual-nominal-compiler-contracts", validation.GetProperty("Id").GetString());
        Assert.AreEqual(0, validation.GetProperty("ExitCode").GetInt32());
        var markers = validation.GetProperty("StandardOutput").GetString()!
            .Split('\n').Select(x => x.Trim()).ToHashSet(StringComparer.Ordinal);
        string[] assemblyMarkers = new string[]{"MATH-RS671-ASSEMBLY|name=dw.quantities|sha256=0fdcee79685c0fe2218c0403d4c7cf55505ec2e247144890586621ef08596fa7|PASS","MATH-RS671-ASSEMBLY|name=dw.quantities.expression|sha256=3615c406089ff5ebceb46b047d4b5af64dce9b560d9035322a9e7efbdd10449f|PASS","MATH-RS671-ASSEMBLY|name=dw.quantities.standard|sha256=f813fb4df1b06ec61e02e79e5e8949d066dd64ee5c13467724db61b062b3e91d|PASS"};
        string[] positiveMarkers = new string[]{"MATH-RS671-NOMINAL-POSITIVE|electrical-law|PASS","MATH-RS671-NOMINAL-POSITIVE|signed-kinds|PASS","MATH-RS671-NOMINAL-POSITIVE|rate-kinds|PASS","MATH-RS671-NOMINAL-POSITIVE|angle-scalar|PASS","MATH-RS671-NOMINAL-POSITIVE|dynamic-bridge-defaults|PASS","MATH-RS671-NOMINAL-POSITIVE|standard-conversions|PASS","MATH-RS671-NOMINAL-POSITIVE|approximate-policy|PASS","MATH-RS671-NOMINAL-POSITIVE|exact-numeric|PASS"};
        string[] negativeMarkers = new string[]{"MATH-RS671-CASE|id=energy-torque|diagnostics=CS0019|PASS","MATH-RS671-CASE|id=frequency-activity|diagnostics=CS0019|PASS","MATH-RS671-CASE|id=angle-scalar|diagnostics=CS0019|PASS","MATH-RS671-CASE|id=resistance-product|diagnostics=CS0019|PASS","MATH-RS671-CASE|id=wrong-law-result|diagnostics=CS0029|PASS","MATH-RS671-CASE|id=implicit-dynamic-to-nominal|diagnostics=CS0029|PASS","MATH-RS671-CASE|id=implicit-nominal-to-dynamic|diagnostics=CS0029|PASS","MATH-RS671-CASE|id=implicit-double-to-exact|diagnostics=CS0029|PASS","MATH-RS671-CASE|id=implicit-approximate-to-exact|diagnostics=CS0029|PASS","MATH-RS671-CASE|id=implicit-exact-to-approximate|diagnostics=CS0029|PASS"};
        foreach (var marker in assemblyMarkers.Concat(positiveMarkers).Concat(negativeMarkers))
            Assert.IsTrue(markers.Contains(marker), marker);
        Assert.IsTrue(markers.Contains("MATH-RS671-CASE|id=positive|diagnostics=|PASS"));
        string summary = "MATH-RS671-COMPILER|positive=8|compileNegatives=10|actualAssemblies=3|sourceLocks=3|consumerLock=1|sourceUnchanged=true|reportSha256=" +
            compiler.GetProperty("reportSha256").GetString() + "|artifact=" +
            compiler.GetProperty("localReportPath").GetString() + "|PASS";
        Assert.IsTrue(markers.Contains(summary));
        // Durable receipt reconciliation only; the ignored local diagnostic report is not required.
        Console.WriteLine("MATH-RS673-EVIDENCE|documented=11|compilerPositive=8|compilerNegative=10|assemblies=3|addedAgentCallable=0|addedBrokerReady=0|PASS");
    }

    private static HashSet<string> NonFrameworkReferences(Assembly assembly) =>
        assembly.GetReferencedAssemblies().Select(a => a.Name!)
            .Where(n => n != "mscorlib" && n != "netstandard" && n != "System" &&
                !n.StartsWith("System.", StringComparison.Ordinal))
            .ToHashSet(StringComparer.Ordinal);

    private static void Shape(Type type, int properties, int methods, int constructors)
    {
        Assert.AreEqual(properties, type.GetProperties(DeclaredPublic).Length, type.Name);
        Assert.AreEqual(methods, type.GetMethods(DeclaredPublic).Length, type.Name);
        Assert.AreEqual(constructors, type.GetConstructors(DeclaredPublic).Length, type.Name);
        Assert.AreEqual(0, type.GetFields(DeclaredPublic).Length, type.Name);
        Assert.AreEqual(0, type.GetEvents(DeclaredPublic).Length, type.Name);
        Assert.AreEqual(0, type.GetNestedTypes(BindingFlags.Public).Length, type.Name);
    }

    private static void Property(Type type, string name, Type expectedType)
    {
        var property = type.GetProperty(name, DeclaredPublic);
        Assert.IsNotNull(property, type.Name + "." + name);
        Assert.AreEqual(expectedType, property.PropertyType, name);
        var getter = property.GetMethod;
        Assert.IsNotNull(getter, name);
        Assert.IsTrue(getter.IsPublic && !getter.IsStatic, name);
        Assert.IsNull(property.SetMethod, name);
        Assert.AreEqual(0, property.GetIndexParameters().Length, name);
    }

    private static void Method(Type type, string name, Type result, bool isStatic, params Type[] parameterTypes)
    {
        var method = type.GetMethod(name, DeclaredPublic, binder: null, types: parameterTypes, modifiers: null);
        Assert.IsNotNull(method, type.Name + "." + name);
        Assert.AreEqual(result, method.ReturnType, name);
        Assert.AreEqual(isStatic, method.IsStatic, name);
        Assert.IsFalse(method.IsGenericMethod, name);
    }

    private static void RecordMembers(Type type)
    {
        Method(type, "Equals", typeof(bool), false, typeof(object));
        Method(type, "Equals", typeof(bool), false, type);
        Method(type, "GetHashCode", typeof(int), false);
        Method(type, "ToString", typeof(string), false);
        Method(type, "op_Equality", typeof(bool), true, type, type);
        Method(type, "op_Inequality", typeof(bool), true, type, type);
    }

    private static string FindRepository(string ledgerPath)
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "global.json")) &&
                File.Exists(Path.Combine(directory.FullName, ledgerPath)))
                return directory.FullName;
            directory = directory.Parent;
        }
        throw new InvalidOperationException("The pinned repository evidence is required for this source-project verification.");
    }
}
