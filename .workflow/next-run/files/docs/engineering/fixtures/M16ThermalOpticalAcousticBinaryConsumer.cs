using System.Numerics;
using System.Security.Cryptography;
using System.Text.Json;
using dw.quantities;
using Dw.Tools.Math.Scientific;

if (args.Length != 5) throw new ArgumentException("Expected three frozen corpus paths and two exact package DLL SHA-256 values.");
const string referenceId = "rs738.independent.reference";
var One = ExactRational.One;
static void Need(bool condition, string detail)
{
    if (!condition) throw new InvalidDataException("M16-C04-BINARY: " + detail);
}
static void Refuse<T>(Action action, string id) where T : Exception
{
    try { action(); }
    catch (T error) when (error.GetType() == typeof(T)) { return; }
    throw new InvalidDataException("Missing exact refusal: " + id + " " + typeof(T).Name);
}
static string Text(JsonElement row, string key) => row.GetProperty(key).GetString() ?? throw new InvalidDataException("Missing " + key);
static ExactRational Rv(JsonElement row, string key) => ExactRational.ParseInvariant(Text(row, key));
static ExactRational Q(long n, long d = 1) => new(n, d);
static double Binary(ExactRational value) => (double)value.Numerator / (double)value.Denominator;
static bool Near(double? actual, double expected, double tolerance = 1e-12d) =>
    actual is double value && double.IsFinite(value) && Math.Abs(value - expected) <= tolerance;
static bool Relative(double? actual, double expected, double tolerance = 2e-13d) =>
    actual is double value && double.IsFinite(value) && value > 0d && expected > 0d && Math.Abs(value / expected - 1d) <= tolerance;
static FiniteSnellResult64 Snell(ExactRational n1, ExactRational n2, ExactRational angle, CancellationToken token = default) =>
    FiniteSnellRefraction64.Transmit(new RefractiveIndex(n1), new RefractiveIndex(n2), new PlaneAngle(angle), token);
static void SnellIdentity(FiniteSnellResult64 result, string id) =>
    Need(result.RuleId == "dw-math-finite-snell-forward-1" && result.SineProviderId == "dw-math-managed-bcl-special-1" &&
        result.InverseProviderId == "dw-math-managed-bcl-asin-real-1" && !result.ErrorBoundGuaranteed, id + " metadata");
static void SnellSuccess(FiniteSnellResult64 result, JsonElement row, double sineTolerance, double angleTolerance)
{
    var id = Text(row, "id");
    SnellIdentity(result, id);
    Need(result.Status == FiniteSnellStatus64.Success && result.Succeeded &&
        Near(result.TransmittedSine, row.GetProperty("transmittedSine").GetDouble(), sineTolerance) &&
        Near(result.TransmittedRadians, row.GetProperty("transmittedRadians").GetDouble(), angleTolerance), id);
}
static void CheckSnellRefusal(FiniteSnellResult64 result, FiniteSnellStatus64 expected, string id)
{
    SnellIdentity(result, id);
    Need(result.Status == expected && !result.Succeeded && result.TransmittedSine is null && result.TransmittedRadians is null, id);
}
static void SnellRefusal(FiniteSnellStatus64 expected, ExactRational n1, ExactRational n2, ExactRational angle, string id) =>
    CheckSnellRefusal(Snell(n1, n2, angle), expected, id);
FiniteSoundIntensityLevelResult64 Forward(ExactRational intensity, ExactRational reference, CancellationToken token = default) =>
    FiniteSoundIntensityLevel64.FromIntensity(new AcousticIntensity(intensity), new AcousticIntensity(reference), referenceId, token);
FiniteSoundIntensityLevelResult64 Inverse(double db, ExactRational reference, CancellationToken token = default) =>
    FiniteSoundIntensityLevel64.FromDecibels(db, new AcousticIntensity(reference), referenceId, token);
void LevelIdentity(FiniteSoundIntensityLevelResult64 result, bool forward, ExactRational reference, string id) =>
    Need(result.RuleId == (forward ? "dw-math-finite-sound-intensity-level-forward-1" : "dw-math-finite-sound-intensity-level-inverse-1") &&
        result.ProviderId == "dw-math-managed-bcl-special-1" && result.ReferenceId == referenceId &&
        result.ReferenceIntensity == new AcousticIntensity(reference) && !result.ErrorBoundGuaranteed, id + " metadata");
void LevelSuccess(FiniteSoundIntensityLevelResult64 result, bool forward, ExactRational reference,
    double db, double ratio, double intensity, string id, double dbTolerance = 1e-12d)
{
    LevelIdentity(result, forward, reference, id);
    Need(result.Status == FiniteSoundIntensityLevelStatus64.Success && result.Succeeded &&
        Near(result.Decibels, db, dbTolerance) && Relative(result.Ratio, ratio) &&
        Relative(result.IntensityWattsPerSquareMetre, intensity), id);
}
void CheckLevelRefusal(FiniteSoundIntensityLevelResult64 result, FiniteSoundIntensityLevelStatus64 expected,
    bool forward, ExactRational reference, string id)
{
    LevelIdentity(result, forward, reference, id);
    Need(result.Status == expected && !result.Succeeded && result.Decibels is null &&
        result.Ratio is null && result.IntensityWattsPerSquareMetre is null, id);
}
void LevelRefusal(ExactRational intensity, ExactRational reference, string id) =>
    CheckLevelRefusal(Forward(intensity, reference), FiniteSoundIntensityLevelStatus64.InvalidInput, true, reference, id);

string[] ids = ["dw.quantities", "dw.tools.math.scientific"];
var assemblies = new[] { typeof(AbsoluteTemperature).Assembly, typeof(ExactThermalRelations).Assembly };
Need(assemblies.Distinct().Count() == ids.Length, "assembly ownership");
for (int i = 0; i < assemblies.Length; i++)
{
    var assembly = assemblies[i];
    Need(assembly.GetName().Name == ids[i], "assembly identity " + ids[i]);
    using var dll = File.OpenRead(assembly.Location);
    var hash = Convert.ToHexStringLower(SHA256.HashData(dll));
    Need(hash == args[i + 3], "loaded DLL SHA-256 " + ids[i]);
    Console.WriteLine("M16-C04-BINARY-LOADED|id=" + ids[i] + "|sha256=" + hash + "|PASS");
}
Need(assemblies[0].GetExportedTypes().Length == 77 && assemblies[1].GetExportedTypes().Length == 98, "bounded exported rosters");
using var document = JsonDocument.Parse(File.ReadAllBytes(args[0]));
using var snellDocument = JsonDocument.Parse(File.ReadAllBytes(args[1]));
using var levelDocument = JsonDocument.Parse(File.ReadAllBytes(args[2]));
var corpus = document.RootElement;
var snellCorpus = snellDocument.RootElement;
var levelCorpus = levelDocument.RootElement;
var rowIds = new HashSet<string>(StringComparer.Ordinal);
void Mark(JsonElement row, string section, string corpusId = "RS721") =>
    Need(rowIds.Add(corpusId + "|" + section + "|" + Text(row, "id")), "duplicate row " + Text(row, "id"));

int exact = 0;
foreach (var relation in corpus.GetProperty("relations").EnumerateArray())
{
    var model = Text(relation, "id");
    foreach (var row in relation.GetProperty("rows").EnumerateArray())
    {
        Mark(row, model);
        var id = Text(row, "id");
        var left = Rv(row, "left"); var right = Rv(row, "right"); var product = Rv(row, "product");
        switch (model)
        {
            case "heat-capacity":
            {
                var m = new Mass(left); var c = new SpecificHeatCapacity(right); var h = new HeatCapacity(product);
                Need(ExactThermalRelations.CapacityFromMass(m, c) == h &&
                    ExactThermalRelations.MassFromCapacity(h, c) == m && ExactThermalRelations.SpecificCapacityFromMass(h, m) == c, id);
                break;
            }
            case "sensible-heat":
            {
                var h = new HeatCapacity(left); var dt = new TemperatureInterval(right); var heat = new HeatTransfer(product);
                Need(ExactThermalRelations.SensibleHeat(h, dt) == heat && ExactThermalRelations.IntervalFromHeat(heat, h) == dt, id);
                if (right == ExactRational.Zero) Refuse<DivideByZeroException>(() => _ = ExactThermalRelations.CapacityFromHeat(heat, dt), id);
                else Need(ExactThermalRelations.CapacityFromHeat(heat, dt) == h, id + " inverse");
                break;
            }
            case "reversible-isothermal-entropy":
            {
                var t = new AbsoluteTemperature(left); var s = new EntropyChange(right); var heat = new HeatTransfer(product);
                Need(ExactReversibleIsothermalEntropy.HeatFromEntropy(t, s, true) == heat &&
                    ExactReversibleIsothermalEntropy.EntropyFromHeat(heat, t, true) == s, id);
                if (right == ExactRational.Zero) Refuse<DivideByZeroException>(() => _ = ExactReversibleIsothermalEntropy.TemperatureFromHeat(heat, s, true), id);
                else Need(ExactReversibleIsothermalEntropy.TemperatureFromHeat(heat, s, true) == t, id + " inverse");
                break;
            }
            case "wave-speed":
            {
                var w = new Wavelength(left); var f = new Frequency(right); var speed = new Speed(product);
                Need(ExactWaveRelations.SpeedFromWavelength(w, f) == speed &&
                    ExactWaveRelations.WavelengthFromSpeed(speed, f) == w && ExactWaveRelations.FrequencyFromSpeed(speed, w) == f, id);
                break;
            }
            case "acoustic-power-area":
            {
                var intensity = new AcousticIntensity(left); var area = new Area(right); var power = new AcousticPower(product);
                Need(ExactAcousticTransfer.PowerFromIntensity(intensity, area) == power &&
                    ExactAcousticTransfer.IntensityFromPower(power, area) == intensity, id);
                if (left == ExactRational.Zero) Refuse<DivideByZeroException>(() => _ = ExactAcousticTransfer.AreaFromPower(power, intensity), id);
                else Need(ExactAcousticTransfer.AreaFromPower(power, intensity) == area, id + " inverse");
                break;
            }
            default: throw new InvalidDataException("Unknown relation " + model);
        }
        exact++;
    }
}
foreach (var row in corpus.GetProperty("calorimetry").GetProperty("rows").EnumerateArray())
{
    Mark(row, "calorimetry");
    var mass = new Mass(Rv(row, "mass")); var specific = new SpecificHeatCapacity(Rv(row, "specificHeat"));
    var initial = new AbsoluteTemperature(Rv(row, "initialK")); var final = new AbsoluteTemperature(Rv(row, "finalK"));
    var capacity = new HeatCapacity(Rv(row, "capacity")); var heat = new HeatTransfer(Rv(row, "heat"));
    Need(ExactThermalRelations.CapacityFromMass(mass, specific) == capacity &&
        ExactThermalRelations.Calorimetry(mass, specific, initial, final) == heat &&
        ExactThermalRelations.IntervalFromHeat(heat, capacity) == new TemperatureInterval(Rv(row, "deltaK")), Text(row, "id"));
    exact++;
}
foreach (var row in corpus.GetProperty("firstLaw").GetProperty("rows").EnumerateArray())
{
    Mark(row, "first-law");
    var heat = new HeatTransfer(Rv(row, "heat")); var work = new WorkBySystem(Rv(row, "workBySystem"));
    var change = new InternalEnergyChange(Rv(row, "internalEnergyChange"));
    Need(ExactThermalBalance.EnergyChange(heat, work) == change && ExactThermalBalance.HeatFromBalance(change, work) == heat &&
        ExactThermalBalance.WorkFromBalance(heat, change) == work, Text(row, "id"));
    exact++;
}
foreach (var row in corpus.GetProperty("mediumIndex").GetProperty("rows").EnumerateArray())
{
    Mark(row, "medium");
    var n = new RefractiveIndex(Rv(row, "index")); var speed = new Speed(Rv(row, "speed"));
    Need(ExactWaveRelations.OrdinaryMediumSpeed(n) == speed && ExactWaveRelations.OrdinaryMediumIndex(speed) == n, Text(row, "id"));
    exact++;
}
foreach (var row in corpus.GetProperty("lens").GetProperty("rows").EnumerateArray())
{
    Mark(row, "lens");
    var focal = new FocalLength(Rv(row, "focalLength")); var obj = new ObjectDistance(Rv(row, "objectDistance"));
    var image = new ImageDistance(Rv(row, "imageDistance")); var magnification = new TransverseMagnification(Rv(row, "magnification"));
    Need(ExactThinLens.ImageFromObject(focal, obj) == image && ExactThinLens.FocalFromDistances(obj, image) == focal &&
        ExactThinLens.ObjectFromImage(focal, image) == obj && ExactThinLens.MagnificationFromDistances(obj, image) == magnification, Text(row, "id"));
    exact++;
}
int finite = 0;
var refraction = corpus.GetProperty("refraction");
foreach (var row in refraction.GetProperty("rows").EnumerateArray())
{
    Mark(row, "snell");
    var tolerance = refraction.GetProperty("absoluteTolerance").GetDouble();
    SnellSuccess(Snell(Rv(row, "n1"), Rv(row, "n2"), Rv(row, "incidentRadians")), row, tolerance, tolerance);
    finite++;
}
var sound = corpus.GetProperty("soundLevel");
foreach (var row in sound.GetProperty("rows").EnumerateArray())
{
    Mark(row, "sound-level");
    var intensity = Rv(row, "intensity"); var reference = Rv(row, "referenceIntensity");
    var db = row.GetProperty("levelDb").GetDouble(); var ratio = Binary(Rv(row, "ratio"));
    var id = Text(row, "id");
    LevelSuccess(Forward(intensity, reference), true, reference, db, ratio, Binary(intensity), id);
    LevelSuccess(Inverse(db, reference), false, reference, db, ratio, Binary(intensity), id);
    finite++;
}
int conditioning = 0;
foreach (var row in snellCorpus.GetProperty("conditioningRows").EnumerateArray())
{
    Mark(row, "conditioning", "RS728");
    var result = Snell(Rv(row, "n1"), Rv(row, "n2"), Rv(row, "incidentRadians"));
    var status = Enum.Parse<FiniteSnellStatus64>(Text(row, "expectedStatus"));
    if (status == FiniteSnellStatus64.Success)
        SnellSuccess(result, row, snellCorpus.GetProperty("policy").GetProperty("sineAbsoluteTolerance").GetDouble(),
            row.GetProperty("angleAbsoluteTolerance").GetDouble());
    else
    {
        Need(status is FiniteSnellStatus64.NearCritical or FiniteSnellStatus64.TotalInternalReflection, "unexpected conditioning status");
        CheckSnellRefusal(result, status, Text(row, "id"));
    }
    conditioning++;
}
int levelForward = 0, levelInverse = 0;
foreach (var row in levelCorpus.GetProperty("forwardRows").EnumerateArray())
{
    Mark(row, "forward", "RS730");
    var intensity = Rv(row, "intensity"); var reference = Rv(row, "referenceIntensity");
    LevelSuccess(Forward(intensity, reference), true, reference, row.GetProperty("levelDb").GetDouble(),
        Binary(Rv(row, "ratio")), Binary(intensity), Text(row, "id"));
    levelForward++;
}
foreach (var row in levelCorpus.GetProperty("inverseRows").EnumerateArray())
{
    Mark(row, "inverse", "RS730");
    var reference = Rv(row, "referenceIntensity"); var db = row.GetProperty("levelDb").GetDouble();
    LevelSuccess(Inverse(db, reference), false, reference, db, row.GetProperty("ratio").GetDouble(),
        row.GetProperty("intensity").GetDouble(), Text(row, "id"), 0d);
    levelInverse++;
}
int refusals = 0;
foreach (var row in corpus.GetProperty("expectedRefusals").EnumerateArray())
{
    Mark(row, "refusal");
    var id = Text(row, "id");
    var a = row.GetProperty("operands").EnumerateArray().Select(x => ExactRational.ParseInvariant(x.GetString()!)).ToArray();
    switch (id)
    {
        case "ordinary-below-zero":
            Refuse<ArgumentOutOfRangeException>(() =>
                AbsoluteTemperature.FromBaseKelvin(TemperatureMeasurement.Absolute(a[0])), id);
            break;
        case "zero-mass":
            Refuse<ArgumentOutOfRangeException>(() =>
                ExactThermalRelations.CapacityFromMass(new Mass(a[0]), new SpecificHeatCapacity(One)), id);
            break;
        case "negative-specific-capacity":
            Refuse<ArgumentOutOfRangeException>(() => new SpecificHeatCapacity(a[0]), id);
            break;
        case "zero-interval-capacity-inverse":
            Refuse<DivideByZeroException>(() =>
                ExactThermalRelations.CapacityFromHeat(new HeatTransfer(a[0]), new TemperatureInterval(a[1])), id);
            break;
        case "opposed-capacity-inverse":
            Refuse<ArgumentException>(() =>
                ExactThermalRelations.CapacityFromHeat(new HeatTransfer(a[0]), new TemperatureInterval(a[1])), id);
            break;
        case "negative-endpoint":
            Refuse<ArgumentOutOfRangeException>(() => new AbsoluteTemperature(a[0]), id);
            break;
        case "zero-isothermal-point":
            Refuse<ArgumentOutOfRangeException>(() =>
                ExactReversibleIsothermalEntropy.EntropyFromHeat(new HeatTransfer(One),
                    new AbsoluteTemperature(a[0]), isReversibleIsothermal: true), id);
            break;
        case "zero-entropy-temperature-inverse":
            Refuse<DivideByZeroException>(() =>
                ExactReversibleIsothermalEntropy.TemperatureFromHeat(new HeatTransfer(a[0]),
                    new EntropyChange(a[1]), isReversibleIsothermal: true), id);
            break;
        case "nonreversible-isothermal":
            Need(a[0] == ExactRational.Zero, id);
            Refuse<ArgumentException>(() =>
                ExactReversibleIsothermalEntropy.EntropyFromHeat(new HeatTransfer(One),
                    new AbsoluteTemperature(One), isReversibleIsothermal: false), id);
            break;
        case "zero-frequency":
            Refuse<ArgumentOutOfRangeException>(() =>
                ExactWaveRelations.WavelengthFromSpeed(new Speed(One), new Frequency(a[0])), id);
            break;
        case "zero-wavelength":
            Refuse<ArgumentOutOfRangeException>(() =>
                ExactWaveRelations.FrequencyFromSpeed(new Speed(One), new Wavelength(a[0])), id);
            break;
        case "zero-index":
        case "subunity-ordinary-index":
            Refuse<ArgumentOutOfRangeException>(() =>
                ExactWaveRelations.OrdinaryMediumSpeed(new RefractiveIndex(a[0])), id);
            break;
        case "negative-incidence":
        case "beyond-forward-incidence":
            SnellRefusal(FiniteSnellStatus64.InvalidInput, One, One, a[0], id);
            break;
        case "total-internal-reflection":
            SnellRefusal(FiniteSnellStatus64.TotalInternalReflection, a[0], a[1], a[2], id);
            break;
        case "zero-focal-length":
            Refuse<ArgumentOutOfRangeException>(() =>
                ExactThinLens.ImageFromObject(new FocalLength(a[0]), new ObjectDistance(One)), id);
            break;
        case "zero-object-distance":
            Refuse<ArgumentOutOfRangeException>(() =>
                ExactThinLens.ImageFromObject(new FocalLength(One), new ObjectDistance(a[0])), id);
            break;
        case "object-at-focus":
            Refuse<DivideByZeroException>(() =>
                ExactThinLens.ImageFromObject(new FocalLength(a[0]), new ObjectDistance(a[1])), id);
            break;
        case "zero-image-distance":
            Refuse<ArgumentOutOfRangeException>(() =>
                ExactThinLens.FocalFromDistances(new ObjectDistance(One), new ImageDistance(a[0])), id);
            break;
        case "zero-reciprocal-sum":
            Refuse<DivideByZeroException>(() =>
                ExactThinLens.FocalFromDistances(new ObjectDistance(a[0]), new ImageDistance(a[1])), id);
            break;
        case "zero-area":
            Refuse<ArgumentOutOfRangeException>(() =>
                ExactAcousticTransfer.IntensityFromPower(new AcousticPower(One), new Area(a[0])), id);
            break;
        case "negative-average-power":
            Refuse<ArgumentOutOfRangeException>(() => new AcousticPower(a[0]), id);
            break;
        case "zero-intensity-area-inverse":
            Refuse<DivideByZeroException>(() =>
                ExactAcousticTransfer.AreaFromPower(new AcousticPower(a[0]), new AcousticIntensity(a[1])), id);
            break;
        case "zero-intensity-log":
            LevelRefusal(a[0], One, id);
            break;
        case "zero-reference-log":
            LevelRefusal(One, a[0], id);
            break;
        case "negative-intensity-log":
            Refuse<ArgumentOutOfRangeException>(() => new AcousticIntensity(a[0]), id);
            break;
        default:
            throw new InvalidDataException("Unclassified frozen refusal: " + id);
    }

    refusals++;
}
Need(exact == 28 && finite == 10 && refusals == 27 && conditioning == 10 && levelForward == 10 && levelInverse == 9 &&
    rowIds.Count == 94, "frozen two-package corpus coverage");
Need(corpus.GetProperty("temperature").GetProperty("rows").GetArrayLength() == 6 &&
    snellCorpus.GetProperty("inverseRows").GetArrayLength() == 5, "retained outside-package coverage");

AbsoluteTemperature nominal0=new AbsoluteTemperature(Q(7,3));
Quantity dynamic0=nominal0.ToQuantity();
AbsoluteTemperature bridge0=AbsoluteTemperature.FromQuantity(dynamic0,"absolute-temperature","independent-compiler-consumer");
TemperatureInterval nominal1=new TemperatureInterval(Q(7,3));
Quantity dynamic1=nominal1.ToQuantity();
TemperatureInterval bridge1=TemperatureInterval.FromQuantity(dynamic1,"temperature-interval","independent-compiler-consumer");
Mass nominal2=new Mass(Q(7,3));
Quantity dynamic2=nominal2.ToQuantity();
Mass bridge2=Mass.FromQuantity(dynamic2,"mass","independent-compiler-consumer");
SpecificHeatCapacity nominal3=new SpecificHeatCapacity(Q(7,3));
Quantity dynamic3=nominal3.ToQuantity();
SpecificHeatCapacity bridge3=SpecificHeatCapacity.FromQuantity(dynamic3,"specific-heat-capacity","independent-compiler-consumer");
HeatCapacity nominal4=new HeatCapacity(Q(7,3));
Quantity dynamic4=nominal4.ToQuantity();
HeatCapacity bridge4=HeatCapacity.FromQuantity(dynamic4,"heat-capacity","independent-compiler-consumer");
HeatTransfer nominal5=new HeatTransfer(Q(7,3));
Quantity dynamic5=nominal5.ToQuantity();
HeatTransfer bridge5=HeatTransfer.FromQuantity(dynamic5,"heat-transfer","independent-compiler-consumer");
WorkBySystem nominal6=new WorkBySystem(Q(7,3));
Quantity dynamic6=nominal6.ToQuantity();
WorkBySystem bridge6=WorkBySystem.FromQuantity(dynamic6,"work-by-system","independent-compiler-consumer");
InternalEnergyChange nominal7=new InternalEnergyChange(Q(7,3));
Quantity dynamic7=nominal7.ToQuantity();
InternalEnergyChange bridge7=InternalEnergyChange.FromQuantity(dynamic7,"internal-energy-change","independent-compiler-consumer");
EntropyChange nominal8=new EntropyChange(Q(7,3));
Quantity dynamic8=nominal8.ToQuantity();
EntropyChange bridge8=EntropyChange.FromQuantity(dynamic8,"entropy-change","independent-compiler-consumer");
Wavelength nominal9=new Wavelength(Q(7,3));
Quantity dynamic9=nominal9.ToQuantity();
Wavelength bridge9=Wavelength.FromQuantity(dynamic9,"wavelength","independent-compiler-consumer");
Frequency nominal10=new Frequency(Q(7,3));
Quantity dynamic10=nominal10.ToQuantity();
Frequency bridge10=Frequency.FromQuantity(dynamic10,"frequency","independent-compiler-consumer");
AngularFrequency nominal11=new AngularFrequency(Q(7,3));
Quantity dynamic11=nominal11.ToQuantity();
AngularFrequency bridge11=AngularFrequency.FromQuantity(dynamic11,"angular-frequency","independent-compiler-consumer");
Speed nominal12=new Speed(Q(7,3));
Quantity dynamic12=nominal12.ToQuantity();
Speed bridge12=Speed.FromQuantity(dynamic12,"speed","independent-compiler-consumer");
RefractiveIndex nominal13=new RefractiveIndex(Q(7,3));
Quantity dynamic13=nominal13.ToQuantity();
RefractiveIndex bridge13=RefractiveIndex.FromQuantity(dynamic13,"refractive-index","independent-compiler-consumer");
PlaneAngle nominal14=new PlaneAngle(Q(7,3));
Quantity dynamic14=nominal14.ToQuantity();
PlaneAngle bridge14=PlaneAngle.FromQuantity(dynamic14,"plane-angle","independent-compiler-consumer");
FocalLength nominal15=new FocalLength(Q(7,3));
Quantity dynamic15=nominal15.ToQuantity();
FocalLength bridge15=FocalLength.FromQuantity(dynamic15,"focal-length","independent-compiler-consumer");
ObjectDistance nominal16=new ObjectDistance(Q(7,3));
Quantity dynamic16=nominal16.ToQuantity();
ObjectDistance bridge16=ObjectDistance.FromQuantity(dynamic16,"object-distance","independent-compiler-consumer");
ImageDistance nominal17=new ImageDistance(Q(7,3));
Quantity dynamic17=nominal17.ToQuantity();
ImageDistance bridge17=ImageDistance.FromQuantity(dynamic17,"image-distance","independent-compiler-consumer");
TransverseMagnification nominal18=new TransverseMagnification(Q(7,3));
Quantity dynamic18=nominal18.ToQuantity();
TransverseMagnification bridge18=TransverseMagnification.FromQuantity(dynamic18,"transverse-magnification","independent-compiler-consumer");
AcousticPower nominal19=new AcousticPower(Q(7,3));
Quantity dynamic19=nominal19.ToQuantity();
AcousticPower bridge19=AcousticPower.FromQuantity(dynamic19,"acoustic-power","independent-compiler-consumer");
Area nominal20=new Area(Q(7,3));
Quantity dynamic20=nominal20.ToQuantity();
Area bridge20=Area.FromQuantity(dynamic20,"area","independent-compiler-consumer");
AcousticIntensity nominal21=new AcousticIntensity(Q(7,3));
Quantity dynamic21=nominal21.ToQuantity();
AcousticIntensity bridge21=AcousticIntensity.FromQuantity(dynamic21,"acoustic-intensity","independent-compiler-consumer");
Need(bridge0==nominal0&&
    bridge1==nominal1&&
    bridge2==nominal2&&
    bridge3==nominal3&&
    bridge4==nominal4&&
    bridge5==nominal5&&
    bridge6==nominal6&&
    bridge7==nominal7&&
    bridge8==nominal8&&
    bridge9==nominal9&&
    bridge10==nominal10&&
    bridge11==nominal11&&
    bridge12==nominal12&&
    bridge13==nominal13&&
    bridge14==nominal14&&
    bridge15==nominal15&&
    bridge16==nominal16&&
    bridge17==nominal17&&
    bridge18==nominal18&&
    bridge19==nominal19&&
    bridge20==nominal20&&
    bridge21==nominal21&&
    new HeatCapacity(Q(2)).ToQuantity()==new EntropyChange(Q(2)).ToQuantity()&&
    new HeatTransfer(Q(2)).ToQuantity()==new WorkBySystem(Q(2)).ToQuantity()&&
    new Frequency(Q(2)).ToQuantity()==new AngularFrequency(Q(2)).ToQuantity()&&
    new RefractiveIndex(Q(2)).ToQuantity()==new TransverseMagnification(Q(2)).ToQuantity(),
    "nominal-bridges");

var taggedTemperature=new AbsoluteTemperature(Q(320));
var taggedInterval=new TemperatureInterval(Q(-5));
TemperatureMeasurement point=taggedTemperature.ToBaseKelvin();
TemperatureMeasurement delta=taggedInterval.ToBaseKelvin();
AbsoluteTemperature pointBridge=AbsoluteTemperature.FromBaseKelvin(point);
TemperatureInterval deltaBridge=TemperatureInterval.FromBaseKelvin(delta);
Need(point.Kind==TemperatureKind.Absolute&&delta.Kind==TemperatureKind.Interval&&
    pointBridge==taggedTemperature&&deltaBridge==taggedInterval&&
    default(AbsoluteTemperature).BaseValue==Q(0)&&default(TemperatureInterval).BaseValue==Q(0)&&
    default(AcousticIntensity).BaseValue==Q(0),"tagged-kelvin");

Refuse<ArgumentException>(() => _ = TemperatureInterval.FromQuantity(new AbsoluteTemperature(Q(300)).ToQuantity(), "absolute-temperature", "fixture"), "point versus interval");
Refuse<ArgumentException>(() => _ = EntropyChange.FromQuantity(new HeatCapacity(Q(21,5)).ToQuantity(), "heat-capacity", "fixture"), "capacity versus entropy");
Refuse<ArgumentException>(() => _ = AcousticPower.FromQuantity(new ElectricalPower(Q(5,6)).ToQuantity(), "electrical-power", "fixture"), "acoustic versus electrical power");
var large = new ExactRational(BigInteger.One << 4095, BigInteger.One);
var oversized = new ExactRational(BigInteger.One << 4096, BigInteger.One);
Need(ExactThermalRelations.SensibleHeat(new HeatCapacity(large), new TemperatureInterval(Q(1))) == new HeatTransfer(large), "admitted budget edge");
Refuse<ArithmeticException>(() => _ = ExactThermalRelations.SensibleHeat(new HeatCapacity(large), new TemperatureInterval(Q(2))), "product budget");
Refuse<ArithmeticException>(() => _ = ExactAcousticTransfer.PowerFromIntensity(default, new Area(oversized)), "zero must not bypass admission");
var wide = new ExactRational(5, BigInteger.One << 53);
var huge = new ExactRational(5, BigInteger.One << 4096);
SnellRefusal(FiniteSnellStatus64.ConversionRefused, One, One, wide, "Snell conversion");
SnellRefusal(FiniteSnellStatus64.ResourceLimit, One, One, huge, "Snell resource");
CheckLevelRefusal(Forward(wide, One), FiniteSoundIntensityLevelStatus64.ConversionRefused, true, One, "level conversion");
CheckLevelRefusal(Forward(huge, One), FiniteSoundIntensityLevelStatus64.ResourceLimit, true, One, "level resource");
using var cts = new CancellationTokenSource();
cts.Cancel();
CheckSnellRefusal(Snell(One, One, Q(1,2), cts.Token), FiniteSnellStatus64.Cancelled, "Snell cancelled");
CheckLevelRefusal(Inverse(0d, One, cts.Token), FiniteSoundIntensityLevelStatus64.Cancelled, false, One, "level cancelled");
Need(ExactKinematics.PathDistance(new Speed(Q(7,2)), new Duration(Q(5,2))) == new Distance(Q(35,4)), "historical kinematics");
Need(ExactParticleMechanics.NetForce(new Mass(Q(9,2)), new Acceleration(Q(-4,3))) == new Force(Q(-6)), "historical mechanics");
Need(ExactDcElectrical.SignedPower(new Voltage(Q(-7,3)), new ElectricCurrent(Q(9,2))) == new ElectricalPower(Q(-21,2)), "historical electrical");
Console.WriteLine("M16-C04-BINARY|assemblies=2|exact=28|finite=10|refusals=27|conditioning=10|levelForward=10|levelInverse=9|rows=94|nominalBridges=22|historical=3|budget=true|PASS");
