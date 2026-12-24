using System.Numerics;
using System.Security.Cryptography;
using System.Text.Json;
using dw.quantities;
using Dw.Tools.Math.Scientific;

if (args.Length != 4) throw new ArgumentException("Expected two frozen corpus paths and two exact package DLL SHA-256 values.");
static void Need(bool condition, string detail)
{
    if (!condition) throw new InvalidDataException("M16-ELECTRICAL-BINARY: " + detail);
}
static void Refuse<T>(Action action, string id) where T : Exception
{
    try { action(); }
    catch (T error) when (error.GetType() == typeof(T)) { return; }
    throw new InvalidDataException("Missing exact refusal: " + id + " " + typeof(T).Name);
}
static string Text(JsonElement row, string key) => row.GetProperty(key).GetString() ?? throw new InvalidDataException("Missing " + key);
static ExactRational Rv(JsonElement row, string key) => ExactRational.ParseInvariant(Text(row, key));
static ExactRational Q(int n, int d = 1) => new(n, d);
static void CheckSuccess(FiniteElectricalResponse64 result, JsonElement row, string rule, double tolerance)
{
    var q = result.ChargeCoulombs;
    var i = result.CurrentAmperes;
    Need(result.Status == FiniteElectricalResponseStatus64.Success && result.Succeeded && q.HasValue && i.HasValue, Text(row, "id") + " response status");
    Need(Math.Abs(q.GetValueOrDefault() - row.GetProperty("charge").GetDouble()) <= tolerance &&
        Math.Abs(i.GetValueOrDefault() - row.GetProperty("current").GetDouble()) <= tolerance, Text(row, "id") + " response values");
    Need(result.RuleId == rule && result.ProviderId == ManagedBclSpecialFunctionsProvider64.ProviderIdentity && !result.ErrorBoundGuaranteed, Text(row, "id") + " response metadata");
}
static void CheckRefusal(FiniteElectricalResponse64 result, FiniteElectricalResponseStatus64 status, string rule)
{
    Need(result.Status == status && !result.Succeeded && result.ChargeCoulombs is null && result.CurrentAmperes is null &&
        result.RuleId == rule && result.ProviderId == ManagedBclSpecialFunctionsProvider64.ProviderIdentity && !result.ErrorBoundGuaranteed, "atomic refusal: " + rule + "/" + status);
}
static FiniteElectricalResponse64 Rc(ExactRational r, ExactRational c, ExactRational u, ExactRational q, ExactRational t) =>
    FiniteElectricalTransient64.RcConstantSource(new Resistance(r), new Capacitance(c), new Voltage(u), new ElectricCharge(q), new Duration(t));
static FiniteElectricalResponse64 Rlc(string model, ExactRational r, ExactRational l, ExactRational c, ExactRational q, ExactRational i, ExactRational t)
{
    var resistance = new Resistance(r); var inductance = new Inductance(l); var capacitance = new Capacitance(c);
    var charge = new ElectricCharge(q); var current = new ElectricCurrent(i); var time = new Duration(t);
    return model switch
    {
        "rlc" => FiniteElectricalTransient64.FreeUnderdampedRlc(resistance, inductance, capacitance, charge, current, time),
        "critical" => FiniteElectricalTransient64.FreeCriticallyDampedRlc(resistance, inductance, capacitance, charge, current, time),
        "overdamped" => FiniteElectricalTransient64.FreeOverdampedRlc(resistance, inductance, capacitance, charge, current, time),
        _ => throw new InvalidDataException("Unknown regime " + model)
    };
}
static string Rule(string model) => model switch
{
    "rc" => "dw-math-finite-series-rc-1",
    "rlc" => "dw-math-finite-free-underdamped-series-rlc-1",
    "critical" => "dw-math-finite-free-critical-series-rlc-1",
    "overdamped" => "dw-math-finite-free-overdamped-series-rlc-1",
    _ => throw new InvalidDataException("Unknown model " + model)
};
static FiniteElectricalResponse64 RlcRow(string model, JsonElement row) => Rlc(model, Rv(row, "resistance"), Rv(row, "inductance"), Rv(row, "capacitance"),
    Rv(row, "initialCharge"), Rv(row, "initialCurrent"), Rv(row, "time"));

string[] ids = ["dw.quantities", "dw.tools.math.scientific"];
var assemblies = new[] { typeof(Resistance).Assembly, typeof(ExactDcElectrical).Assembly };
Need(assemblies.Distinct().Count() == ids.Length, "assembly ownership");
for (int index = 0; index < assemblies.Length; index++)
{
    var assembly = assemblies[index];
    Need(assembly.GetName().Name == ids[index], "assembly identity " + ids[index]);
    using var dll = File.OpenRead(assembly.Location);
    var hash = Convert.ToHexStringLower(SHA256.HashData(dll));
    Need(hash == args[index + 2], "loaded DLL SHA-256 " + ids[index]);
    Console.WriteLine("M16-ELECTRICAL-BINARY-LOADED|id=" + ids[index] + "|sha256=" + hash + "|PASS");
}
Need(assemblies[0].GetExportedTypes().Length == 61 && assemblies[1].GetExportedTypes().Length == 86, "historical rosters");
using var document = JsonDocument.Parse(File.ReadAllBytes(args[0]));
using var secondDocument = JsonDocument.Parse(File.ReadAllBytes(args[1]));
var corpus = document.RootElement; var remaining = secondDocument.RootElement;
var rowIds = new HashSet<string>(StringComparer.Ordinal);
void Mark(JsonElement row, string prefix = "RS702") => Need(rowIds.Add(prefix + ":" + Text(row, "id")), "duplicate row " + Text(row, "id"));
int relations = 0;
foreach (var relation in corpus.GetProperty("relations").EnumerateArray())
{
    var model = Text(relation, "id");
    foreach (var row in relation.GetProperty("rows").EnumerateArray())
    {
        Mark(row);
        var id = Text(row, "id");
        var left = Rv(row, "left"); var right = Rv(row, "right"); var product = Rv(row, "product");
        switch (model)
        {
            case "ohm":
            {
                var resistance = new Resistance(left); var current = new ElectricCurrent(right); var voltage = new Voltage(product);
                Need(resistance * current == voltage && current * resistance == voltage, id + " forward");
                if (left == ExactRational.Zero) Refuse<DivideByZeroException>(() => _ = voltage / resistance, id + " zero resistance");
                else Need(voltage / resistance == current, id + " current inverse");
                if (right == ExactRational.Zero) Refuse<DivideByZeroException>(() => _ = voltage / current, id + " zero current");
                else Need(voltage / current == resistance, id + " resistance inverse");
                break;
            }
            case "signed-power":
            {
                var L = new Voltage(left); var R = new ElectricCurrent(right); var P = new ElectricalPower(product);
                Need(ExactDcElectrical.SignedPower(L, R) == P, id + " forward");
                if (right == ExactRational.Zero)
                    Refuse<DivideByZeroException>(() => _ = ExactDcElectrical.VoltageFromPower(P, R), id + " left inverse");
                else Need(ExactDcElectrical.VoltageFromPower(P, R) == L, id + " left inverse");
                if (left == ExactRational.Zero)
                    Refuse<DivideByZeroException>(() => _ = ExactDcElectrical.CurrentFromPower(P, L), id + " right inverse");
                else Need(ExactDcElectrical.CurrentFromPower(P, L) == R, id + " right inverse");
                break;
            }
            case "transported-charge":
            {
                var L = new ElectricCurrent(left); var R = new Duration(right); var P = new ElectricCharge(product);
                Need(ExactElectricalStorage.TransportedCharge(L, R) == P, id + " forward");
                if (right == ExactRational.Zero)
                    Refuse<DivideByZeroException>(() => _ = ExactElectricalStorage.CurrentFromTransportedCharge(P, R), id + " left inverse");
                else Need(ExactElectricalStorage.CurrentFromTransportedCharge(P, R) == L, id + " left inverse");
                if (left == ExactRational.Zero)
                    Refuse<DivideByZeroException>(() => _ = ExactElectricalStorage.DurationFromTransportedCharge(P, L), id + " right inverse");
                else Need(ExactElectricalStorage.DurationFromTransportedCharge(P, L) == R, id + " right inverse");
                break;
            }
            case "capacitor-charge":
            {
                var L = new Capacitance(left); var R = new Voltage(right); var P = new ElectricCharge(product);
                Need(ExactElectricalStorage.CapacitorCharge(L, R) == P, id + " forward");
                if (right == ExactRational.Zero)
                    Refuse<DivideByZeroException>(() => _ = ExactElectricalStorage.CapacitanceFromChargeAndVoltage(P, R), id + " left inverse");
                else Need(ExactElectricalStorage.CapacitanceFromChargeAndVoltage(P, R) == L, id + " left inverse");
                if (left == ExactRational.Zero)
                    Refuse<DivideByZeroException>(() => _ = ExactElectricalStorage.VoltageFromCapacitorCharge(P, L), id + " right inverse");
                else Need(ExactElectricalStorage.VoltageFromCapacitorCharge(P, L) == R, id + " right inverse");
                break;
            }
            case "inductor-linkage":
            {
                var L = new Inductance(left); var R = new ElectricCurrent(right); var P = new FluxLinkage(product);
                Need(ExactElectricalStorage.InductorFluxLinkage(L, R) == P, id + " forward");
                if (right == ExactRational.Zero)
                    Refuse<DivideByZeroException>(() => _ = ExactElectricalStorage.InductanceFromFluxLinkage(P, R), id + " left inverse");
                else Need(ExactElectricalStorage.InductanceFromFluxLinkage(P, R) == L, id + " left inverse");
                if (left == ExactRational.Zero)
                    Refuse<DivideByZeroException>(() => _ = ExactElectricalStorage.CurrentFromFluxLinkage(P, L), id + " right inverse");
                else Need(ExactElectricalStorage.CurrentFromFluxLinkage(P, L) == R, id + " right inverse");
                break;
            }
            case "electric-force":
            {
                var L = new ElectricFieldStrength(left); var R = new ElectricCharge(right); var P = new Force(product);
                Need(ExactElectromagneticRelations.ElectricForce(L, R) == P, id + " forward");
                if (right == ExactRational.Zero)
                    Refuse<DivideByZeroException>(() => _ = ExactElectromagneticRelations.ElectricFieldFromForce(P, R), id + " left inverse");
                else Need(ExactElectromagneticRelations.ElectricFieldFromForce(P, R) == L, id + " left inverse");
                if (left == ExactRational.Zero)
                    Refuse<DivideByZeroException>(() => _ = ExactElectromagneticRelations.ChargeFromElectricForce(P, L), id + " right inverse");
                else Need(ExactElectromagneticRelations.ChargeFromElectricForce(P, L) == R, id + " right inverse");
                break;
            }
            case "uniform-potential-drop":
            {
                var L = new ElectricFieldStrength(left); var R = new Displacement(right); var P = new Voltage(product);
                Need(ExactElectromagneticRelations.UniformPotentialDrop(L, R) == P, id + " forward");
                if (right == ExactRational.Zero)
                    Refuse<DivideByZeroException>(() => _ = ExactElectromagneticRelations.ElectricFieldFromPotentialDrop(P, R), id + " left inverse");
                else Need(ExactElectromagneticRelations.ElectricFieldFromPotentialDrop(P, R) == L, id + " left inverse");
                if (left == ExactRational.Zero)
                    Refuse<DivideByZeroException>(() => _ = ExactElectromagneticRelations.DisplacementFromPotentialDrop(P, L), id + " right inverse");
                else Need(ExactElectromagneticRelations.DisplacementFromPotentialDrop(P, L) == R, id + " right inverse");
                break;
            }
            case "uniform-magnetic-flux":
            {
                var L = new MagneticFluxDensity(left); var R = new Area(right); var P = new MagneticFlux(product);
                Need(ExactElectromagneticRelations.UniformMagneticFlux(L, R) == P, id + " forward");
                if (right == ExactRational.Zero)
                    Refuse<DivideByZeroException>(() => _ = ExactElectromagneticRelations.MagneticFluxDensityFromFlux(P, R), id + " left inverse");
                else Need(ExactElectromagneticRelations.MagneticFluxDensityFromFlux(P, R) == L, id + " left inverse");
                if (left == ExactRational.Zero)
                    Refuse<DivideByZeroException>(() => _ = ExactElectromagneticRelations.AreaFromMagneticFlux(P, L), id + " right inverse");
                else Need(ExactElectromagneticRelations.AreaFromMagneticFlux(P, L) == R, id + " right inverse");
                break;
            }
            case "uniform-electric-flux":
            {
                var L = new ElectricFieldStrength(left); var R = new Area(right); var P = new ElectricFlux(product);
                Need(ExactElectromagneticRelations.UniformElectricFlux(L, R) == P, id + " forward");
                if (right == ExactRational.Zero)
                    Refuse<DivideByZeroException>(() => _ = ExactElectromagneticRelations.ElectricFieldFromFlux(P, R), id + " left inverse");
                else Need(ExactElectromagneticRelations.ElectricFieldFromFlux(P, R) == L, id + " left inverse");
                if (left == ExactRational.Zero)
                    Refuse<DivideByZeroException>(() => _ = ExactElectromagneticRelations.AreaFromElectricFlux(P, L), id + " right inverse");
                else Need(ExactElectromagneticRelations.AreaFromElectricFlux(P, L) == R, id + " right inverse");
                break;
            }
            case "constant-energy-transfer":
            {
                var L = new ElectricalPower(left); var R = new Duration(right); var P = new Energy(product);
                Need(ExactDcElectrical.EnergyFromConstantPower(L, R) == P, id + " forward");
                if (right == ExactRational.Zero)
                    Refuse<DivideByZeroException>(() => _ = ExactDcElectrical.PowerFromConstantEnergy(P, R), id + " left inverse");
                else Need(ExactDcElectrical.PowerFromConstantEnergy(P, R) == L, id + " left inverse");
                if (left == ExactRational.Zero)
                    Refuse<DivideByZeroException>(() => _ = ExactDcElectrical.DurationFromConstantEnergy(P, L), id + " right inverse");
                else Need(ExactDcElectrical.DurationFromConstantEnergy(P, L) == R, id + " right inverse");
                break;
            }
            case "rc-time-constant":
            {
                var L = new Resistance(left); var R = new Capacitance(right); var P = new Duration(product);
                Need(ExactElectricalStorage.RcTimeConstant(L, R) == P, id + " forward");
                if (right == ExactRational.Zero)
                    Refuse<DivideByZeroException>(() => _ = ExactElectricalStorage.ResistanceFromRcTimeConstant(P, R), id + " left inverse");
                else Need(ExactElectricalStorage.ResistanceFromRcTimeConstant(P, R) == L, id + " left inverse");
                if (left == ExactRational.Zero)
                    Refuse<DivideByZeroException>(() => _ = ExactElectricalStorage.CapacitanceFromRcTimeConstant(P, L), id + " right inverse");
                else Need(ExactElectricalStorage.CapacitanceFromRcTimeConstant(P, L) == R, id + " right inverse");
                break;
            }
            case "passive-inductor-voltage":
            {
                var L = new Inductance(left); var R = new ElectricCurrentRate(right); var P = new Voltage(product);
                Need(ExactElectricalStorage.InductorVoltage(L, R) == P, id + " forward");
                if (right == ExactRational.Zero)
                    Refuse<DivideByZeroException>(() => _ = ExactElectricalStorage.InductanceFromVoltageAndRate(P, R), id + " left inverse");
                else Need(ExactElectricalStorage.InductanceFromVoltageAndRate(P, R) == L, id + " left inverse");
                if (left == ExactRational.Zero)
                    Refuse<DivideByZeroException>(() => _ = ExactElectricalStorage.CurrentRateFromInductorVoltage(P, L), id + " right inverse");
                else Need(ExactElectricalStorage.CurrentRateFromInductorVoltage(P, L) == R, id + " right inverse");
                break;
            }
            default: throw new InvalidDataException("Unknown relation " + model);
        }
        relations++;
    }
}
int additional = 0;
foreach (var row in corpus.GetProperty("seriesParallel").GetProperty("rows").EnumerateArray())
{
    Mark(row);
    var first = new Resistance(Rv(row, "r1")); var second = new Resistance(Rv(row, "r2"));
    Need(ExactDcElectrical.SeriesResistance(first, second) == new Resistance(Rv(row, "series")) &&
        ExactDcElectrical.ParallelResistance(first, second) == new Resistance(Rv(row, "parallel")), Text(row, "id"));
    additional++;
}
foreach (var row in corpus.GetProperty("dissipation").GetProperty("rows").EnumerateArray())
{
    Mark(row);
    var resistance = new Resistance(Rv(row, "resistance")); var current = new ElectricCurrent(Rv(row, "current"));
    var voltage = new Voltage(Rv(row, "voltage")); var power = new DissipatedPower(Rv(row, "power"));
    Need(resistance * current == voltage && ExactDcElectrical.DissipationFromCurrent(resistance, current) == power, Text(row, "id"));
    if (resistance == default) Refuse<DivideByZeroException>(() => _ = ExactDcElectrical.DissipationFromVoltage(resistance, voltage), Text(row, "id"));
    else Need(ExactDcElectrical.DissipationFromVoltage(resistance, voltage) == power, Text(row, "id"));
    additional++;
}
foreach (var row in corpus.GetProperty("storedEnergy").GetProperty("rows").EnumerateArray())
{
    Mark(row);
    var value = Rv(row, "value"); var component = Rv(row, "component");
    var actual = Text(row, "element") switch
    {
        "capacitance" => ExactElectricalStorage.CapacitorStoredEnergy(new Capacitance(value), new Voltage(component)),
        "inductance" => ExactElectricalStorage.InductorStoredEnergy(new Inductance(value), new ElectricCurrent(component)),
        _ => throw new InvalidDataException("Unknown storage element")
    };
    Need(actual == new Energy(Rv(row, "energy")), Text(row, "id"));
    additional++;
}
foreach (var row in corpus.GetProperty("induction").GetProperty("rows").EnumerateArray())
{
    Mark(row);
    var linkage = new FluxLinkage(Rv(row, "linkageChange")); var time = new Duration(Rv(row, "duration")); var voltage = new Voltage(Rv(row, "emf"));
    Need(ExactElectromagneticRelations.AverageInducedEmf(linkage, time) == voltage &&
        ExactElectromagneticRelations.FluxLinkageChangeFromEmf(voltage, time) == linkage &&
        ExactElectromagneticRelations.DurationFromInducedEmf(linkage, voltage) == time, Text(row, "id"));
    additional++;
}
int ac = 0;
foreach (var row in corpus.GetProperty("impedance").GetProperty("rows").EnumerateArray())
{
    Mark(row);
    var resistance = new Resistance(Rv(row, "resistance")); var l = new Inductance(Rv(row, "inductance"));
    var c = new Capacitance(Rv(row, "capacitance")); var omega = new AngularFrequency(Rv(row, "omega"));
    var xl = new Reactance(Rv(row, "xl")); var xc = new Reactance(Rv(row, "xc")); var x = new Reactance(Rv(row, "imaginary"));
    var z = new Impedance(new Resistance(Rv(row, "real")), x);
    Need(ExactAcElectrical.InductiveReactance(omega, l) == xl && ExactAcElectrical.CapacitiveReactanceMagnitude(omega, c) == xc &&
        ExactAcElectrical.SeriesReactance(xl, xc) == x && ExactAcElectrical.SeriesRlcImpedance(resistance, l, c, omega) == z &&
        ExactAcElectrical.MagnitudeSquared(z) == Rv(row, "magnitudeSquared"), Text(row, "id"));
    var found = ExactAcElectrical.TryGetRationalMagnitude(z, out var magnitude);
    var expectedRoot = row.GetProperty("rationalMagnitude");
    Need(expectedRoot.ValueKind == JsonValueKind.Null ? !found && magnitude == ExactRational.Zero :
        found && magnitude == ExactRational.ParseInvariant(expectedRoot.GetString()!), Text(row, "id") + " magnitude");
    ac++;
}
int finite = 0;
var responses = corpus.GetProperty("responses"); var tolerance = responses.GetProperty("absoluteTolerance").GetDouble();
foreach (var row in responses.GetProperty("rc").EnumerateArray())
{
    Mark(row);
    CheckSuccess(Rc(Rv(row, "resistance"), Rv(row, "capacitance"), Rv(row, "sourceVoltage"), Rv(row, "initialCharge"), Rv(row, "time")), row, Rule("rc"), tolerance);
    finite++;
}
foreach (var row in responses.GetProperty("rlc").EnumerateArray())
{
    Mark(row);
    CheckSuccess(RlcRow("rlc", row), row, Rule("rlc"), tolerance);
    finite++;
}
foreach (var model in new[] { "critical", "overdamped" })
    foreach (var row in remaining.GetProperty(model).EnumerateArray())
    {
        Mark(row, "RS710");
        CheckSuccess(RlcRow(model, row), row, Rule(model), remaining.GetProperty("absoluteTolerance").GetDouble());
        finite++;
    }
int refused = 0;
foreach (var row in corpus.GetProperty("expectedRefusals").EnumerateArray())
{
    Mark(row);
    var id = Text(row, "id");
    var v = row.GetProperty("operands").EnumerateArray().Select(x => ExactRational.ParseInvariant(x.GetString()!)).ToArray();
    switch (id)
    {
        case "negative-passive-resistance": Refuse<ArgumentOutOfRangeException>(() => _ = new Resistance(v[0]), id); break;
        case "zero-ohm-inverse": Refuse<DivideByZeroException>(() => _ = new Voltage(v[0]) / new Resistance(v[1]), id); break;
        case "zero-current-resistance-inverse": Refuse<DivideByZeroException>(() => _ = new Voltage(v[0]) / new ElectricCurrent(v[1]), id); break;
        case "opposed-ohm-inverse": Refuse<ArgumentOutOfRangeException>(() => _ = new Voltage(v[0]) / new ElectricCurrent(v[1]), id); break;
        case "zero-current-power-inverse": Refuse<DivideByZeroException>(() => _ = ExactDcElectrical.VoltageFromPower(new ElectricalPower(v[0]), new ElectricCurrent(v[1])), id); break;
        case "zero-charge-interval": Refuse<ArgumentOutOfRangeException>(() => _ = ExactElectricalStorage.CurrentFromTransportedCharge(new ElectricCharge(v[0]), new Duration(v[1])), id); break;
        case "negative-charge-interval": Refuse<ArgumentOutOfRangeException>(() => _ = ExactElectricalStorage.CurrentFromTransportedCharge(new ElectricCharge(v[0]), new Duration(v[1])), id); break;
        case "zero-capacitance": Refuse<ArgumentOutOfRangeException>(() => _ = ExactElectricalStorage.CapacitorCharge(new Capacitance(v[0]), new Voltage(v[1])), id); break;
        case "zero-voltage-capacitance-inverse": Refuse<DivideByZeroException>(() => _ = ExactElectricalStorage.CapacitanceFromChargeAndVoltage(new ElectricCharge(v[0]), new Voltage(v[1])), id); break;
        case "zero-inductance": Refuse<ArgumentOutOfRangeException>(() => _ = ExactElectricalStorage.InductorFluxLinkage(new Inductance(v[0]), new ElectricCurrent(v[1])), id); break;
        case "zero-current-inductance-inverse": Refuse<DivideByZeroException>(() => _ = ExactElectricalStorage.InductanceFromFluxLinkage(new FluxLinkage(v[0]), new ElectricCurrent(v[1])), id); break;
        case "zero-charge-field-inverse": Refuse<DivideByZeroException>(() => _ = ExactElectromagneticRelations.ElectricFieldFromForce(new Force(v[0]), new ElectricCharge(v[1])), id); break;
        case "zero-displacement-field-inverse": Refuse<DivideByZeroException>(() => _ = ExactElectromagneticRelations.ElectricFieldFromPotentialDrop(new Voltage(v[0]), new Displacement(v[1])), id); break;
        case "zero-magnetic-area": Refuse<ArgumentOutOfRangeException>(() => _ = ExactElectromagneticRelations.MagneticFluxDensityFromFlux(new MagneticFlux(v[0]), new Area(v[1])), id); break;
        case "zero-electric-area": Refuse<ArgumentOutOfRangeException>(() => _ = ExactElectromagneticRelations.ElectricFieldFromFlux(new ElectricFlux(v[0]), new Area(v[1])), id); break;
        case "negative-resistor-pair": Refuse<ArgumentOutOfRangeException>(() => _ = ExactDcElectrical.ParallelResistance(new Resistance(v[0]), new Resistance(v[1])), id); break;
        case "zero-resistance-voltage-dissipation": Refuse<DivideByZeroException>(() => _ = ExactDcElectrical.DissipationFromVoltage(new Resistance(v[0]), new Voltage(v[1])), id); break;
        case "negative-element-energy": Refuse<ArgumentOutOfRangeException>(() => _ = ExactElectricalStorage.CapacitorStoredEnergy(new Capacitance(v[0]), new Voltage(v[1])), id); break;
        case "zero-emf-interval": Refuse<ArgumentOutOfRangeException>(() => _ = ExactElectromagneticRelations.AverageInducedEmf(new FluxLinkage(v[0]), new Duration(v[1])), id); break;
        case "zero-ac-angular-frequency": Refuse<ArgumentOutOfRangeException>(() => _ = ExactAcElectrical.SeriesRlcImpedance(default, new Inductance(Q(1)), new Capacitance(Q(1)), new AngularFrequency(v[0])), id); break;
        case "zero-ac-capacitance": Refuse<ArgumentOutOfRangeException>(() => _ = ExactAcElectrical.CapacitiveReactanceMagnitude(new AngularFrequency(v[1]), new Capacitance(v[0])), id); break;
        case "negative-transient-time": Refuse<ArgumentOutOfRangeException>(() => _ = new Duration(v[0]), id); break;
        case "zero-rc-time-constant":
            CheckRefusal(Rc(v[0], v[1], Q(1), Q(0), Q(0)), FiniteElectricalResponseStatus64.InvalidInput, Rule("rc")); break;
        case "critical-rlc-initial-slice":
        case "overdamped-rlc-initial-slice":
            CheckRefusal(Rlc("rlc", v[0], v[1], v[2], Q(1), Q(0), Q(0)), FiniteElectricalResponseStatus64.UnsupportedRegime, Rule("rlc")); break;
        default: throw new InvalidDataException("Unknown refusal " + id);
    }
    refused++;
}
foreach (var row in remaining.GetProperty("expectedRefusals").EnumerateArray())
{
    Mark(row, "RS710");
    var model = Text(row, "model");
    var status = Enum.Parse<FiniteElectricalResponseStatus64>(Text(row, "status"));
    CheckRefusal(RlcRow(model, row), status, Rule(model));
    refused++;
}
Need(relations == 26 && additional == 13 && ac == 4 && finite == 18 && refused == 33 && rowIds.Count == 94, "frozen corpus coverage");
Refuse<ArgumentException>(() => _ = DissipatedPower.FromQuantity(new ElectricalPower(Q(7, 3)).ToQuantity(), "electrical-power", "fixture"), "power contrast");
Refuse<ArgumentException>(() => _ = FluxLinkage.FromQuantity(new MagneticFlux(Q(5, 4)).ToQuantity(), "magnetic-flux", "fixture"), "flux contrast");
Refuse<ArgumentException>(() => _ = AngularFrequency.FromQuantity(new Frequency(Q(13, 7)).ToQuantity(), "frequency", "fixture"), "frequency contrast");
Refuse<ArgumentException>(() => _ = Reactance.FromQuantity(new Resistance(Q(9, 5)).ToQuantity(), "resistance", "fixture"), "resistance contrast");
var large = new ExactRational(BigInteger.One << 4095, BigInteger.One);
var oversized = new ExactRational(BigInteger.One << 4096, BigInteger.One);
Need(ExactDcElectrical.SignedPower(new Voltage(large), new ElectricCurrent(Q(1))) == new ElectricalPower(large), "admitted budget edge");
Refuse<ArithmeticException>(() => _ = ExactDcElectrical.SignedPower(new Voltage(large), new ElectricCurrent(Q(2))), "product budget");
Refuse<ArithmeticException>(() => _ = ExactDcElectrical.ParallelResistance(default, new Resistance(oversized)), "short must not bypass admission");
CheckRefusal(Rc(Q(2), Q(1, 2), Q(1), new ExactRational(3, BigInteger.One << 53), Q(0)), FiniteElectricalResponseStatus64.ConversionRefused, Rule("rc"));
CheckRefusal(Rc(Q(2), Q(1, 2), Q(1), new ExactRational(3, BigInteger.One << 4096), Q(0)), FiniteElectricalResponseStatus64.ResourceLimit, Rule("rc"));
Need(ExactKinematics.PathDistance(new Speed(Q(7, 2)), new Duration(Q(5, 2))) == new Distance(Q(35, 4)), "historical mechanics kinematics");
Need(ExactParticleMechanics.NetForce(new Mass(Q(9, 2)), new Acceleration(Q(-4, 3))) == new Force(Q(-6)), "historical particle mechanics");
Need(ExactFluidRelations.NormalPressure(new Force(Q(77, 12)), new Area(Q(7, 3))) == new Pressure(Q(11, 4)), "historical fluid mechanics");
Console.WriteLine("M16-ELECTRICAL-BINARY|assemblies=2|relations=26|additionalExact=13|ac=4|finite=18|refusals=33|contrastKinds=4|historical=3|budget=true|PASS");
