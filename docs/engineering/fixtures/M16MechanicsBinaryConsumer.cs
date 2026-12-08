using System.Numerics;
using System.Security.Cryptography;
using System.Text.Json;
using dw.quantities;
using Dw.Tools.Math.Scientific;

if (args.Length != 3) throw new ArgumentException("Expected oracle path and two exact package DLL SHA-256 values.");
static void Need(bool condition, string detail)
{
    if (!condition) throw new InvalidDataException("M16-MECHANICS-BINARY: " + detail);
}
static void Refuse<T>(Action action, string id) where T : Exception
{
    try { action(); }
    catch (T error) when (error.GetType() == typeof(T)) { return; }
    throw new InvalidDataException("Missing exact refusal: " + id + " " + typeof(T).Name);
}
static string Text(JsonElement row, string key) =>
    row.GetProperty(key).GetString() ?? throw new InvalidDataException("Missing " + key);
static ExactRational R(JsonElement row, string key) => ExactRational.ParseInvariant(Text(row, key));
static ExactRational Q(int n, int d = 1) => new(n, d);

string[] ids = ["dw.quantities", "dw.tools.math.scientific"];
var assemblies = new[] { typeof(Distance).Assembly, typeof(ExactKinematics).Assembly };
Need(assemblies.Distinct().Count() == ids.Length, "assembly ownership");
for (int i = 0; i < assemblies.Length; i++)
{
    var assembly = assemblies[i];
    Need(assembly.GetName().Name == ids[i], "assembly identity " + ids[i]);
    using var dll = File.OpenRead(assembly.Location);
    var hash = Convert.ToHexStringLower(SHA256.HashData(dll));
    Need(hash == args[i + 1], "loaded DLL SHA-256 " + ids[i]);
    Console.WriteLine("M16-MECHANICS-BINARY-LOADED|id=" + ids[i] + "|sha256=" + hash + "|PASS");
}
Need(assemblies[0].GetExportedTypes().Length == 47 && assemblies[1].GetExportedTypes().Length == 79, "historical rosters");
using var document = JsonDocument.Parse(File.ReadAllBytes(args[0]));
var corpus = document.RootElement;
int relations = 0;
var relationIds = new HashSet<string>(StringComparer.Ordinal);
var rowIds = new HashSet<string>(StringComparer.Ordinal);
foreach (var relation in corpus.GetProperty("relations").EnumerateArray())
{
    var relationId = Text(relation, "id");
    Need(relationIds.Add(relationId), "duplicate relation");
    foreach (var row in relation.GetProperty("rows").EnumerateArray())
    {
        var id = Text(row, "id");
        Need(rowIds.Add(id), "duplicate relation tuple");
        var left = R(row, "left");
        var right = R(row, "right");
        var product = R(row, "product");
        switch (relationId)
        {
            case "average-speed":
                Need(ExactKinematics.PathDistance(new Speed(left), new Duration(right)) == new Distance(product), id + " forward");
                Need(ExactKinematics.AverageSpeed(new Distance(product), new Duration(right)) == new Speed(left), id + " first inverse");
                if (left == ExactRational.Zero)
                    Refuse<DivideByZeroException>(() => ExactKinematics.ElapsedTimeFromDistance(new Distance(product), new Speed(left)), id + " zero inverse");
                else
                    Need(ExactKinematics.ElapsedTimeFromDistance(new Distance(product), new Speed(left)) == new Duration(right), id + " unique inverse");
                break;
            case "average-velocity":
                Need(ExactKinematics.DisplacementFromVelocity(new Velocity(left), new Duration(right)) == new Displacement(product), id + " forward");
                Need(ExactKinematics.AverageVelocity(new Displacement(product), new Duration(right)) == new Velocity(left), id + " first inverse");
                if (left == ExactRational.Zero)
                    Refuse<DivideByZeroException>(() => ExactKinematics.ElapsedTimeFromDisplacement(new Displacement(product), new Velocity(left)), id + " zero inverse");
                else
                    Need(ExactKinematics.ElapsedTimeFromDisplacement(new Displacement(product), new Velocity(left)) == new Duration(right), id + " unique inverse");
                break;
            case "average-acceleration":
                Need(ExactKinematics.VelocityChange(new Acceleration(left), new Duration(right)) == new Velocity(product), id + " forward");
                Need(ExactKinematics.AverageAccelerationFromVelocityChange(new Velocity(product), new Duration(right)) == new Acceleration(left), id + " first inverse");
                if (left == ExactRational.Zero)
                    Refuse<DivideByZeroException>(() => ExactKinematics.ElapsedTimeFromVelocityChange(new Velocity(product), new Acceleration(left)), id + " zero inverse");
                else
                    Need(ExactKinematics.ElapsedTimeFromVelocityChange(new Velocity(product), new Acceleration(left)) == new Duration(right), id + " unique inverse");
                break;
            case "newton-force":
                Need(ExactParticleMechanics.NetForce(new Mass(left), new Acceleration(right)) == new Force(product), id + " forward");
                Need(ExactParticleMechanics.AccelerationFromNetForce(new Force(product), new Mass(left)) == new Acceleration(right), id + " first inverse");
                if (right == ExactRational.Zero)
                    Refuse<DivideByZeroException>(() => ExactParticleMechanics.MassFromNetForce(new Force(product), new Acceleration(right)), id + " zero inverse");
                else
                    Need(ExactParticleMechanics.MassFromNetForce(new Force(product), new Acceleration(right)) == new Mass(left), id + " unique inverse");
                break;
            case "momentum":
                Need(ExactParticleMechanics.LinearMomentum(new Mass(left), new Velocity(right)) == new Momentum(product), id + " forward");
                Need(ExactParticleMechanics.VelocityFromMomentum(new Momentum(product), new Mass(left)) == new Velocity(right), id + " first inverse");
                if (right == ExactRational.Zero)
                    Refuse<DivideByZeroException>(() => ExactParticleMechanics.MassFromMomentum(new Momentum(product), new Velocity(right)), id + " zero inverse");
                else
                    Need(ExactParticleMechanics.MassFromMomentum(new Momentum(product), new Velocity(right)) == new Mass(left), id + " unique inverse");
                break;
            case "normal-pressure":
                Need(ExactFluidRelations.NormalForceMagnitude(new Pressure(left), new Area(right)) == new Force(product), id + " forward");
                Need(ExactFluidRelations.NormalPressure(new Force(product), new Area(right)) == new Pressure(left), id + " first inverse");
                if (left == ExactRational.Zero)
                    Refuse<DivideByZeroException>(() => ExactFluidRelations.AreaFromNormalPressure(new Force(product), new Pressure(left)), id + " zero inverse");
                else
                    Need(ExactFluidRelations.AreaFromNormalPressure(new Force(product), new Pressure(left)) == new Area(right), id + " unique inverse");
                break;
            case "mean-density":
                Need(ExactFluidRelations.MassFromDensity(new MassDensity(left), new Volume(right)) == new Mass(product), id + " forward");
                Need(ExactFluidRelations.MeanMassDensity(new Mass(product), new Volume(right)) == new MassDensity(left), id + " first inverse");
                if (left == ExactRational.Zero)
                    Refuse<DivideByZeroException>(() => ExactFluidRelations.VolumeFromDensity(new Mass(product), new MassDensity(left)), id + " zero inverse");
                else
                    Need(ExactFluidRelations.VolumeFromDensity(new Mass(product), new MassDensity(left)) == new Volume(right), id + " unique inverse");
                break;
            case "average-volume-flow":
                Need(ExactFluidRelations.TransportedVolume(new VolumetricFlowRate(left), new Duration(right)) == new Volume(product), id + " forward");
                Need(ExactFluidRelations.AverageVolumetricFlow(new Volume(product), new Duration(right)) == new VolumetricFlowRate(left), id + " first inverse");
                if (left == ExactRational.Zero)
                    Refuse<DivideByZeroException>(() => ExactFluidRelations.ElapsedTimeFromVolumeFlow(new Volume(product), new VolumetricFlowRate(left)), id + " zero inverse");
                else
                    Need(ExactFluidRelations.ElapsedTimeFromVolumeFlow(new Volume(product), new VolumetricFlowRate(left)) == new Duration(right), id + " unique inverse");
                break;
            case "cross-section-flow":
                Need(ExactFluidRelations.CrossSectionFlow(new Area(left), new Speed(right)) == new VolumetricFlowRate(product), id + " forward");
                Need(ExactFluidRelations.MeanNormalSpeed(new VolumetricFlowRate(product), new Area(left)) == new Speed(right), id + " first inverse");
                if (right == ExactRational.Zero)
                    Refuse<DivideByZeroException>(() => ExactFluidRelations.AreaFromCrossSectionFlow(new VolumetricFlowRate(product), new Speed(right)), id + " zero inverse");
                else
                    Need(ExactFluidRelations.AreaFromCrossSectionFlow(new VolumetricFlowRate(product), new Speed(right)) == new Area(left), id + " unique inverse");
                break;
            case "newtonian-shear":
                Need(ExactNewtonianShear.StressFromShearRate(new DynamicViscosity(left), new ShearRate(right)) == new ShearStress(product), id + " forward");
                Need(ExactNewtonianShear.ShearRateFromStress(new ShearStress(product), new DynamicViscosity(left)) == new ShearRate(right), id + " first inverse");
                if (right == ExactRational.Zero)
                    Refuse<DivideByZeroException>(() => ExactNewtonianShear.ViscosityFromStress(new ShearStress(product), new ShearRate(right)), id + " zero inverse");
                else
                    Need(ExactNewtonianShear.ViscosityFromStress(new ShearStress(product), new ShearRate(right)) == new DynamicViscosity(left), id + " unique inverse");
                break;
            default: throw new InvalidDataException("Unexpected relation " + relationId);
        }
        relations++;
    }
}
Need(relationIds.Count == 10 && relations == 24, "relation roster");

int kinetic = 0;
foreach (var row in corpus.GetProperty("kineticEnergy").GetProperty("rows").EnumerateArray())
{
    var id = Text(row, "id");
    var mass = new Mass(R(row, "mass"));
    var energy = new Energy(R(row, "energy"));
    var expected = row.GetProperty("rationalSpeed");
    if (expected.ValueKind == JsonValueKind.Null)
        Need(!ExactParticleMechanics.TryGetSpeedFromKineticEnergy(energy, mass, out var refused) && refused == default, id + " nonrational");
    else
    {
        var speed = new Speed(ExactRational.ParseInvariant(expected.GetString()!));
        Need(ExactParticleMechanics.KineticEnergy(mass, speed) == energy, id + " energy");
        Need(ExactParticleMechanics.TryGetSpeedFromKineticEnergy(energy, mass, out var actual) && actual == speed, id + " speed");
        if (speed.BaseValue == ExactRational.Zero)
            Refuse<DivideByZeroException>(() => ExactParticleMechanics.MassFromKineticEnergy(energy, speed), id + " zero speed");
        else
            Need(ExactParticleMechanics.MassFromKineticEnergy(energy, speed) == mass, id + " mass");
    }
    kinetic++;
}
Need(kinetic == 4, "kinetic roster");

var plate = corpus.GetProperty("plateShear").GetProperty("row");
var gap = new Distance(R(plate, "gap"));
var plateArea = new Area(R(plate, "area"));
var plateSpeed = new Speed(R(plate, "speed"));
var viscosity = new DynamicViscosity(R(plate, "viscosity"));
var shearRate = new ShearRate(R(plate, "shearRate"));
var shearStress = new ShearStress(R(plate, "shearStress"));
var plateForce = new Force(R(plate, "force"));
Need(ExactNewtonianShear.ShearRateFromPlateMotion(plateSpeed, gap) == shearRate, "plate rate");
Need(ExactNewtonianShear.PlateSpeed(shearRate, gap) == plateSpeed, "plate speed");
Need(ExactNewtonianShear.GapFromPlateMotion(plateSpeed, shearRate) == gap, "plate gap");
Need(ExactNewtonianShear.StressFromShearRate(viscosity, shearRate) == shearStress, "plate stress");
Need(ExactNewtonianShear.ShearRateFromStress(shearStress, viscosity) == shearRate, "plate inverse rate");
Need(ExactNewtonianShear.ViscosityFromStress(shearStress, shearRate) == viscosity, "plate viscosity");
Need(ExactNewtonianShear.PlateForceMagnitude(shearStress, plateArea) == plateForce, "plate force");
Need(ExactNewtonianShear.ShearStressFromPlateForce(plateForce, plateArea) == shearStress, "plate inverse stress");

int refusals = 0;
var refusalIds = new HashSet<string>(StringComparer.Ordinal);
foreach (var row in corpus.GetProperty("expectedRefusals").EnumerateArray())
{
    var id = Text(row, "id");
    Need(refusalIds.Add(id) && Text(row, "expected") == "refuse", "refusal identity");
    var operands = row.GetProperty("operands").EnumerateArray().Select(x => ExactRational.ParseInvariant(x.GetString()!)).ToArray();
    Need(operands.Length == 2, id + " operands");
    var a = operands[0];
    var z = operands[1];
    switch (id)
    {
        case "zero-elapsed-time":
            Refuse<ArgumentOutOfRangeException>(() => ExactKinematics.AverageSpeed(new Distance(a), new Duration(z)), id);
            break;
        case "negative-elapsed-time":
            Refuse<ArgumentOutOfRangeException>(() => ExactKinematics.AverageVelocity(new Displacement(a), new Duration(z)), id);
            break;
        case "negative-distance":
            Refuse<ArgumentOutOfRangeException>(() => ExactKinematics.AverageSpeed(new Distance(a), new Duration(z)), id);
            break;
        case "zero-speed-inverse-duration":
            Refuse<DivideByZeroException>(() => ExactKinematics.ElapsedTimeFromDistance(new Distance(a), new Speed(z)), id);
            break;
        case "opposed-velocity-inverse-duration":
            Refuse<ArgumentException>(() => ExactKinematics.ElapsedTimeFromDisplacement(new Displacement(a), new Velocity(z)), id);
            break;
        case "zero-acceleration-inverse-duration":
            Refuse<DivideByZeroException>(() => ExactKinematics.ElapsedTimeFromVelocityChange(new Velocity(a), new Acceleration(z)), id);
            break;
        case "zero-mass-force":
            Refuse<ArgumentOutOfRangeException>(() => ExactParticleMechanics.AccelerationFromNetForce(new Force(a), new Mass(z)), id);
            break;
        case "negative-derived-mass":
            Refuse<ArgumentException>(() => ExactParticleMechanics.MassFromNetForce(new Force(a), new Acceleration(z)), id);
            break;
        case "zero-velocity-mass-inverse":
            Refuse<DivideByZeroException>(() => ExactParticleMechanics.MassFromMomentum(new Momentum(a), new Velocity(z)), id);
            break;
        case "zero-area-pressure":
            Refuse<ArgumentOutOfRangeException>(() => ExactFluidRelations.NormalPressure(new Force(a), new Area(z)), id);
            break;
        case "negative-compressive-force":
            Refuse<ArgumentOutOfRangeException>(() => ExactFluidRelations.NormalPressure(new Force(a), new Area(z)), id);
            break;
        case "zero-volume-density":
            Refuse<ArgumentOutOfRangeException>(() => ExactFluidRelations.MeanMassDensity(new Mass(a), new Volume(z)), id);
            break;
        case "negative-transferred-volume":
            Refuse<ArgumentOutOfRangeException>(() => ExactFluidRelations.AverageVolumetricFlow(new Volume(a), new Duration(z)), id);
            break;
        case "zero-section-flow":
            Refuse<ArgumentOutOfRangeException>(() => ExactFluidRelations.MeanNormalSpeed(new VolumetricFlowRate(a), new Area(z)), id);
            break;
        case "zero-shear-rate-viscosity-inverse":
            Refuse<DivideByZeroException>(() => ExactNewtonianShear.ViscosityFromStress(new ShearStress(a), new ShearRate(z)), id);
            break;
        case "zero-viscosity-shear-inverse":
            Refuse<ArgumentOutOfRangeException>(() => ExactNewtonianShear.ShearRateFromStress(new ShearStress(a), new DynamicViscosity(z)), id);
            break;
        case "negative-kinetic-energy":
            Refuse<ArgumentOutOfRangeException>(() => ExactParticleMechanics.TryGetSpeedFromKineticEnergy(new Energy(a), new Mass(z), out _), id);
            break;
        case "zero-mass-kinetic-inverse":
            Refuse<ArgumentOutOfRangeException>(() => ExactParticleMechanics.TryGetSpeedFromKineticEnergy(new Energy(a), new Mass(z), out _), id);
            break;
        case "nonrational-kinetic-inverse":
            Need(!ExactParticleMechanics.TryGetSpeedFromKineticEnergy(new Energy(a), new Mass(z), out var refused) && refused == default, id);
            break;
        default: throw new InvalidDataException("Unexpected refusal " + id);
    }
    refusals++;
}
Need(refusals == 19, "refusal roster");

var pressure = new Pressure(Q(5, 3));
Need(Pressure.FromQuantity(pressure.ToQuantity(), "pressure", "package fixture") == pressure, "explicit bridge");
Refuse<ArgumentException>(() => ShearStress.FromQuantity(pressure.ToQuantity(), "pressure", "package fixture"), "pressure/stress");
var frequency = new Frequency(Q(3, 5));
Refuse<ArgumentException>(() => ShearRate.FromQuantity(frequency.ToQuantity(), "frequency", "package fixture"), "frequency/rate");
var speedMagnitude = new Speed(Q(7, 4));
Refuse<ArgumentException>(() => Velocity.FromQuantity(speedMagnitude.ToQuantity(), "speed", "package fixture"), "speed/velocity");
Need(default(Distance).BaseValue == ExactRational.Zero && default(Speed).BaseValue == ExactRational.Zero, "typed defaults");
var edge = new ExactRational(BigInteger.One << 4095, BigInteger.One);
Need(ExactKinematics.PathDistance(new Speed(edge), new Duration(Q(1))) == new Distance(edge), "resource edge");
Refuse<ArithmeticException>(() => ExactKinematics.PathDistance(new Speed(edge), new Duration(Q(2))), "resource overflow");
Need(ExactSquareRoot.TryGetRational(Q(49, 81), out var square) && square == Q(7, 9), "historical rational root");
Need(ExactSquareRoot.FloorInteger(new BigInteger(80)) == new BigInteger(8), "historical floor");
var gcd = BoundedExactScientific.GreatestCommonDivisor(54, 24);
Need(gcd.Succeeded && gcd.Value == new BigInteger(6), "historical exact integer control");
Console.WriteLine("M16-MECHANICS-BINARY|assemblies=2|relations=24|kinetic=4|plate=1|refusals=19|contrastKinds=3|historical=3|budget=true|PASS");
