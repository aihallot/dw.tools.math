using System.Collections.Immutable;
using System.Numerics;
using System.Reflection;
using System.Security.Cryptography;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16IndependentMetrologyTests
{
    private const BindingFlags DeclaredPublic =
        BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

    [TestMethod]
    public void CompiledScientificRosterAndDependencyDirectionAreExplicit()
    {
        // Expected historical roster from the eighteen pre-GREEN scientific source files.
        string[] historical = new string[]{"BoundedExactScientific","BoundedFinancialMath64","BoundedDatedFinancialMath64","BoundedScientificAggregate64","BoundedScientificBoundaryAggregate64","SignedOperandPolicy","ExactScientificAuditResult","ExactScientificBoundaryAudit","ExactScientificStatus","ExactScientificBudget","ExactScientificResult","FiniteGeometryStatus64","FiniteGeometryOutcome64","FiniteGeometry64","FiniteGeometryAuditStatus64","FiniteGeometryAuditResult64","FiniteGeometryBoundaryAudit64","FiniteSignalStatus64","FiniteDirectDftOutcome64","FiniteLinearConvolutionOutcome64","FiniteSignal64","FiniteSignalSamplingPolicy64","FiniteSignalConvolutionPolicy64","FiniteSignalAuditStatus64","FiniteSignalAuditOutcome64","FiniteSignalBoundaryAudit64","FiniteUniformSeriesStatus64","FiniteUniformSeriesOutcome64","FiniteUniformSeries64","FiniteUniformSeriesAuditStatus64","FiniteUniformSeriesAuditOutcome64","FiniteUniformSeriesBoundaryAudit64","M6W02C03UnitPolicy64","M6W02C03BoundaryRequest64","M6W02C03BoundaryStatus64","M6W02C03BoundaryOutcome64","M6W02C03BoundaryAggregate64","M6W02C03Request64","M6W02C03Status64","M6W02C03Outcome64","M6W02C03Contract","FinancialDayCountConvention64","FinancialDatedStatus64","FinancialDatedOutcome64","M6W02C04Boundary64","FinancialMathStatus64","FinancialMathOutcome64","M6W02C04Contract","ManagedBclSpecialFunctionsProvider64","BoundedSpecialFunctions64","SpecialAngleInput64","ComplexLogCutPolicy64","SpecialBoundaryStatus64","SpecialRealBoundaryResult64","SpecialComplexBoundaryResult64","SpecialFunctionBoundaryAudit64","SpecialFunctionKind64","SpecialAngleConvention64","SpecialFunctionStatus64","SpecialFunctionPolicy64","SpecialRealResult64","SpecialComplexResult64","ISpecialFunctionsProvider64"};
        string[] added = new string[]{"QuantityWithStandardUncertainty","PhysicalConstantClassification","PhysicalConstantDescriptor","PhysicalConstantCatalog","MeasurementReport","MeasurementReporting","ReferenceErrorResult","ReferenceErrors","LinearizedVarianceResult","LinearizedVariancePropagation","StandardUncertaintyRoot","StandardUncertaintyPresentation"};
        var scientific = typeof(QuantityWithStandardUncertainty).Assembly;
        var core = typeof(ExactSquareRoot).Assembly;
        Assert.AreEqual("dw.tools.math.scientific", scientific.GetName().Name);
        Assert.AreEqual("dw.quantities", core.GetName().Name);
        var exported = scientific.GetExportedTypes();
        Assert.AreEqual(120, exported.Length);
        Assert.IsTrue(exported.Select(t => t.FullName!).ToHashSet(StringComparer.Ordinal)
            .SetEquals(historical.Concat(added).Append("ExactKinematics").Append("ExactParticleMechanics").Append("ExactFluidRelations").Append("ExactNewtonianShear").Append("ExactDcElectrical").Append("ExactElectricalStorage").Append("ExactElectromagneticRelations").Append("ExactAcElectrical").Append("FiniteElectricalResponseStatus64").Append("FiniteElectricalResponse64").Append("FiniteElectricalTransient64").Append("ExactThermalRelations").Append("ExactThermalBalance").Append("ExactReversibleIsothermalEntropy").Append("ExactWaveRelations").Append("ExactThinLens").Append("ExactAcousticTransfer").Append("FiniteSnellStatus64").Append("FiniteSnellResult64").Append("FiniteSnellRefraction64").Append("FiniteSoundIntensityLevelStatus64").Append("FiniteSoundIntensityLevelResult64").Append("FiniteSoundIntensityLevel64").Append("ChemicalDataProvenance").Append("MolarMassReference").Append("ExactMolarRelations").Append("ExactSolutionRelations").Append("FinitePh64").Append("FinitePhResult64").Append("FinitePhStatus64").Append("StoichiometricSide").Append("ChemicalSpecies").Append("ChemicalEquation").Append("StoichiometryStatus").Append("StoichiometricConservationResult").Append("ExactStoichiometry").Append("StoichiometricBalance").Append("StoichiometricAmount").Append("LimitingReagentResult").Append("ElectronStoichiometry").Append("ExactFaradayRelations").Append("ReactionQuotient").Append("FiniteNernst64").Append("FiniteNernstStatus64").Append("FiniteNernstResult64").Select(n => "Dw.Tools.Math.Scientific." + n)),
            string.Join(", ", exported.Select(t => t.FullName).Order(StringComparer.Ordinal)));
        Assert.IsTrue(NonFrameworkReferences(scientific).SetEquals(new[] { "dw.quantities" }));
        Assert.AreEqual(0, NonFrameworkReferences(core).Count);
        Console.WriteLine("MATH-RS709-SCIENTIFIC-ROSTER|historicalScientific=83|addedTransient=3|addedThermal=2|addedEntropy=1|addedWave=1|addedLens=1|addedAcoustic=1|addedSnell=3|addedSoundLevel=3|addedMolar=3|addedSolution=1|addedPh=3|addedStoichiometry=9|addedFaraday=2|addedNernst=4|scientific=120|scientificToCore=true|reverseEdge=false|PASS");
        foreach (var assembly in new[] { scientific, core })
            Console.WriteLine("MATH-RS709-ASSEMBLY|name=" + assembly.GetName().Name
                + "|sha256=" + Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(assembly.Location))).ToLowerInvariant());
    }

    [TestMethod]
    public void CompiledThirteenTypesHaveOnlyTheAdmittedPublicShapes()
    {
        var root = typeof(ExactSquareRoot);
        Shape(root, 0, 2, 0, true);
        Method(root, "FloorInteger", typeof(BigInteger), true, typeof(BigInteger));
        Method(root, "TryGetRational", typeof(bool), true, typeof(ExactRational), typeof(ExactRational).MakeByRefType());
        var recognition = root.GetMethod("TryGetRational", DeclaredPublic)!;
        Assert.IsTrue(recognition.GetParameters()[1].IsOut);

        var m = typeof(QuantityWithStandardUncertainty);
        Shape(m, 4, 4, 1, false);
        Assert.IsNotNull(m.GetConstructor(DeclaredPublic, null,
            new[] { typeof(Quantity), typeof(Quantity), typeof(string), typeof(string) }, null));
        Properties(m, ("Value", typeof(Quantity)), ("StandardUncertainty", typeof(Quantity)),
            ("QuantityKind", typeof(string)), ("Provenance", typeof(string)));

        var classification = typeof(PhysicalConstantClassification);
        Assert.IsTrue(classification.IsPublic && classification.IsEnum);
        CollectionAssert.AreEqual(new[] { "ExactDefining", "ExactDerived", "MeasuredEstimate" },
            Enum.GetNames(classification));
        CollectionAssert.AreEqual(new[] { 1, 2, 3 },
            Enum.GetValues<PhysicalConstantClassification>().Select(x => (int)x).ToArray());

        var descriptor = typeof(PhysicalConstantDescriptor);
        Shape(descriptor, 9, 9, 0, false);
        Properties(descriptor, ("Id", typeof(string)), ("Classification", classification),
            ("Measurement", m), ("SourceId", typeof(string)), ("SourceEdition", typeof(string)),
            ("SourceReference", typeof(string)), ("UnitText", typeof(string)), ("Condition", typeof(string)),
            ("FactorIds", typeof(ImmutableArray<string>)));

        var catalog = typeof(PhysicalConstantCatalog);
        Shape(catalog, 1, 2, 0, true);
        Property(catalog, "All", typeof(ImmutableArray<PhysicalConstantDescriptor>), true);
        Method(catalog, "GetById", descriptor, true, typeof(string));

        var report = typeof(MeasurementReport);
        Shape(report, 6, 6, 0, false);
        Properties(report, ("OriginalValue", typeof(ExactRational)), ("RoundedValue", typeof(ExactRational)),
            ("Lexeme", typeof(string)), ("DecimalResolutionPower10", typeof(int)),
            ("SignificantFigures", typeof(int?)), ("Rounding", typeof(DecimalRoundingMode)));
        var reporting = typeof(MeasurementReporting);
        Shape(reporting, 0, 2, 0, true);
        Method(reporting, "ReportDecimalPlaces", report, true, typeof(ExactRational), typeof(int), typeof(DecimalRoundingMode));
        Method(reporting, "ReportSignificantFigures", report, true, typeof(ExactRational), typeof(int), typeof(DecimalRoundingMode));

        var error = typeof(ReferenceErrorResult);
        Shape(error, 5, 5, 0, false);
        Properties(error, ("Estimate", m), ("Reference", m), ("AbsoluteError", typeof(Quantity)),
            ("RelativeError", typeof(ExactRational?)), ("RelativeErrorDefined", typeof(bool)));
        var errors = typeof(ReferenceErrors);
        Shape(errors, 0, 1, 0, true);
        Method(errors, "Calculate", error, true, m, m);

        var result = typeof(LinearizedVarianceResult);
        Shape(result, 8, 8, 0, false);
        Properties(result, ("Inputs", typeof(ImmutableArray<QuantityWithStandardUncertainty>)),
            ("CovarianceRowMajor", typeof(ImmutableArray<Quantity>)), ("Sensitivities", typeof(ImmutableArray<Quantity>)),
            ("OutputDimension", typeof(DimensionVector)), ("OutputQuantityKind", typeof(string)),
            ("ModelId", typeof(string)), ("Provenance", typeof(string)), ("Variance", typeof(Quantity)));
        var propagation = typeof(LinearizedVariancePropagation);
        Shape(propagation, 0, 1, 0, true);
        Method(propagation, "Propagate", result, true, typeof(QuantityWithStandardUncertainty[]),
            typeof(Quantity[,]), typeof(Quantity[]), typeof(DimensionVector), typeof(string), typeof(string), typeof(string));

        var uncertainty = typeof(StandardUncertaintyRoot);
        var presentation = typeof(StandardUncertaintyPresentation);
        Shape(uncertainty, 6, 8, 0, false);
        Properties(uncertainty, ("Propagation", result), ("Radicand", typeof(Quantity)),
            ("Dimension", typeof(DimensionVector)), ("QuantityKind", typeof(string)),
            ("ExactRationalValue", typeof(Quantity?)), ("IsRational", typeof(bool)));
        Method(uncertainty, "FromVariance", uncertainty, true, result);
        Method(uncertainty, "ReportDecimalPlaces", presentation, false, typeof(int), typeof(DecimalRoundingMode));
        Shape(presentation, 6, 6, 0, false);
        Properties(presentation, ("Root", uncertainty), ("RoundedValue", typeof(Quantity)),
            ("Lexeme", typeof(string)), ("DecimalPlaces", typeof(int)), ("Rounding", typeof(DecimalRoundingMode)),
            ("IsExact", typeof(bool)));
        Console.WriteLine("MATH-RS684-API|documentedTypes=13|exactDeclaredShapes=true|noImplicitConversions=true|PASS");
    }

    [TestMethod]
    public void IndependentGramConstructionQualifiesSignedProjectionAndNullSpace()
    {
        // Gram rows (3,4), (4,-3), (0,5) have integer norms five.
        // c=(-2,3,1) gives L^T c=(6,-12); its squared norm is 180.
        Quantity[,] matrix =
        {
            { Scalar("25"), Scalar("0"), Scalar("20") },
            { Scalar("0"), Scalar("25"), Scalar("-15") },
            { Scalar("20"), Scalar("-15"), Scalar("25") }
        };
        var inputs = Enumerable.Repeat(Measure("0", "5"), 3).ToArray();
        var result = Propagate(inputs, matrix, [Scalar("-2"), Scalar("3"), Scalar("1")]);
        Assert.AreEqual(Scalar("180"), result.Variance);
        Assert.AreEqual("independent-gram", result.ModelId);
        var root = StandardUncertaintyRoot.FromVariance(result);
        Assert.IsFalse(root.IsRational);
        Assert.IsNull(root.ExactRationalValue);
        Assert.AreEqual("13.416", root.ReportDecimalPlaces(3, DecimalRoundingMode.HalfEven).Lexeme);
        Assert.AreEqual("13.417", root.ReportDecimalPlaces(3, DecimalRoundingMode.Ceiling).Lexeme);
        // (4,-3,-5) lies in the null space of L^T.
        var zero = StandardUncertaintyRoot.FromVariance(Propagate(inputs, matrix,
            [Scalar("4"), Scalar("-3"), Scalar("-5")]));
        Assert.AreEqual<Quantity?>(Scalar("0"), zero.ExactRationalValue);
        Assert.IsTrue(zero.ReportDecimalPlaces(3, DecimalRoundingMode.Ceiling).IsExact);
        Console.WriteLine("MATH-RS684-GRAM|variance=180|nullSpace=0|signed=true|singularPsd=true|PASS");
    }

    [TestMethod]
    public void PairwiseValidButIndefiniteMatrixCannotPassPositiveSelectedProjection()
    {
        // All 2-by-2 principal minors are 225. The vector (-1,1,1)
        // has quadratic form -45; the selected first coordinate alone has +25.
        Quantity[,] matrix =
        {
            { Scalar("25"), Scalar("20"), Scalar("20") },
            { Scalar("20"), Scalar("25"), Scalar("-20") },
            { Scalar("20"), Scalar("-20"), Scalar("25") }
        };
        var inputs = Enumerable.Repeat(Measure("0", "5"), 3).ToArray();
        Assert.ThrowsExactly<ArgumentException>(() =>
            Propagate(inputs, matrix, [Scalar("1"), Scalar("0"), Scalar("0")]));
        Console.WriteLine("MATH-RS684-PSD|positiveProjection=25|negativeWitness=-45|refused=true|PASS");
    }

    [TestMethod]
    public void IndependentConstantFactorAndUncertaintyControlsPreserveScientificMeaning()
    {
        var boltzmann = PhysicalConstantCatalog.GetById("si.boltzmann").Measurement;
        var avogadro = PhysicalConstantCatalog.GetById("si.avogadro").Measurement;
        var charge = PhysicalConstantCatalog.GetById("si.elementary-charge").Measurement;
        var gas = PhysicalConstantCatalog.GetById("si.molar-gas-constant").Measurement;
        var faraday = PhysicalConstantCatalog.GetById("si.faraday-constant").Measurement;
        Assert.AreEqual(boltzmann.Value.Value * avogadro.Value.Value, gas.Value.Value);
        Assert.AreEqual(boltzmann.Value.Dimension + avogadro.Value.Dimension, gas.Value.Dimension);
        Assert.AreEqual(charge.Value.Value * avogadro.Value.Value, faraday.Value.Value);
        Assert.AreEqual(charge.Value.Dimension + avogadro.Value.Dimension, faraday.Value.Dimension);
        var gravity = PhysicalConstantCatalog.GetById("codata.gravitation");
        Assert.AreEqual(PhysicalConstantClassification.MeasuredEstimate, gravity.Classification);
        Assert.AreEqual(new ExactRational(15, 667430),
            gravity.Measurement.StandardUncertainty.Value / gravity.Measurement.Value.Value);
        Assert.AreEqual(new DimensionVector(3, -1, -2, 0, 0, 0, 0, 0), gravity.Measurement.Value.Dimension);
        Assert.AreEqual(ExactRational.Zero, gas.StandardUncertainty.Value);
        Assert.AreEqual(ExactRational.Zero, faraday.StandardUncertainty.Value);
    }

    [TestMethod]
    public void ExplicitReportingAndReferenceErrorsDoNotInferMeasurementUncertainty()
    {
        var original = new ExactRational(-1245, 1000);
        var rounded = MeasurementReporting.ReportDecimalPlaces(original, 2, DecimalRoundingMode.HalfEven);
        Assert.AreEqual("-1.24", rounded.Lexeme);
        Assert.AreEqual(original, rounded.OriginalValue);
        Assert.AreEqual(new ExactRational(-31, 25), rounded.RoundedValue);
        var estimate = Measure("-7", "99");
        var reference = Measure("-8", "0");
        var error = ReferenceErrors.Calculate(estimate, reference);
        Assert.AreEqual(Scalar("1"), error.AbsoluteError);
        Assert.AreEqual<ExactRational?>(new ExactRational(1, 8), error.RelativeError);
        Assert.AreSame(estimate, error.Estimate);
        Assert.IsFalse(ReferenceErrors.Calculate(estimate, Measure("0", "3")).RelativeErrorDefined);
    }

    [TestMethod]
    public void IndependentIntegerFloorAndRationalSquareBoundariesAreExact()
    {
        var k = (BigInteger.One << 1200) + 17;
        var square = k * k;
        Assert.AreEqual(k - 1, ExactSquareRoot.FloorInteger(square - 1));
        Assert.AreEqual(k, ExactSquareRoot.FloorInteger(square + 1));
        var rationalSquare = new ExactRational(121, 169);
        Assert.IsTrue(ExactSquareRoot.TryGetRational(rationalSquare, out var value));
        Assert.AreEqual(new ExactRational(11, 13), value);
        Assert.IsFalse(ExactSquareRoot.TryGetRational(new ExactRational(121, 170), out var notSquare));
        Assert.AreEqual(ExactRational.Zero, notSquare);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactSquareRoot.FloorInteger(-1));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactSquareRoot.FloorInteger(BigInteger.One << 8192));
    }

    private static HashSet<string> NonFrameworkReferences(Assembly assembly) =>
        assembly.GetReferencedAssemblies().Select(a => a.Name!)
            .Where(n => n != "mscorlib" && n != "netstandard" && n != "System" &&
                !n.StartsWith("System.", StringComparison.Ordinal)).ToHashSet(StringComparer.Ordinal);

    private static void Shape(Type type, int properties, int methods, int constructors, bool isStatic)
    {
        Assert.IsTrue(type.IsPublic && type.IsClass && type.IsSealed && !type.IsGenericType, type.Name);
        Assert.AreEqual(isStatic, type.IsAbstract, type.Name);
        Assert.AreEqual(properties, type.GetProperties(DeclaredPublic).Length, type.Name);
        Assert.AreEqual(methods, type.GetMethods(DeclaredPublic).Length, type.Name);
        Assert.AreEqual(constructors, type.GetConstructors(DeclaredPublic).Length, type.Name);
        Assert.AreEqual(0, type.GetFields(DeclaredPublic).Length, type.Name);
        Assert.AreEqual(0, type.GetEvents(DeclaredPublic).Length, type.Name);
        Assert.AreEqual(0, type.GetNestedTypes(BindingFlags.Public).Length, type.Name);
    }

    private static void Properties(Type type, params (string Name, Type Type)[] expected)
    {
        foreach (var (name, valueType) in expected) Property(type, name, valueType, false);
    }

    private static void Property(Type type, string name, Type expectedType, bool isStatic)
    {
        var property = type.GetProperty(name, DeclaredPublic);
        Assert.IsNotNull(property, type.Name + "." + name);
        Assert.AreEqual(expectedType, property.PropertyType, name);
        var getter = property.GetMethod;
        Assert.IsNotNull(getter, name);
        Assert.AreEqual(isStatic, getter.IsStatic, name);
        Assert.IsTrue(getter.IsPublic, name);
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

    private static LinearizedVarianceResult Propagate(QuantityWithStandardUncertainty[] inputs,
        Quantity[,] matrix, Quantity[] sensitivities) =>
        LinearizedVariancePropagation.Propagate(inputs, matrix, sensitivities, DimensionVector.Scalar,
            "scalar", "independent-gram", "independent exact construction");

    private static QuantityWithStandardUncertainty Measure(string value, string uncertainty) =>
        new(Scalar(value), Scalar(uncertainty), "scalar", "independent fixture");

    private static Quantity Scalar(string value) => new(ExactRational.ParseInvariant(value), DimensionVector.Scalar);
}
