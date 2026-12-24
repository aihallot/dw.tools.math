#:property PublishAot=false
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;

if(args is not ["--check"])throw new ArgumentException("Expected --check.");
const string sdkFloor="11.0.100";
const string scientificProject="src/projects/dw.tools.math.scientific/dw.tools.math.scientific.csproj";
var repo=Path.GetFullPath(".");
var root=Path.Combine(repo,"build","artifacts","m16-rs733-compiler-"+Guid.NewGuid().ToString("N")[..12]);
Directory.CreateDirectory(root);
void Need(bool condition,string reason)
{
    if(!condition)throw new InvalidDataException("MATH-RS733: "+reason);
}
string Hash(string path)=>Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(path)));
void Write(string name,string value)=>File.WriteAllText(Path.Combine(root,name),value);
string[] assemblies=["dw.quantities","dw.tools.math.scientific"];
string[] policyFiles=["global.json","Directory.Build.props","Directory.Packages.props","NuGet.config"];
string[] SourceFiles()=>
    assemblies.SelectMany(name=>Directory.EnumerateFiles(
        Path.Combine(repo,"src","projects",name),"*",SearchOption.AllDirectories))
    .Concat(policyFiles.Select(name=>Path.Combine(repo,name)))
    .Order(StringComparer.Ordinal).ToArray();
var sourcePaths=SourceFiles();
var sourceHashes=sourcePaths.ToDictionary(path=>path,Hash,StringComparer.Ordinal);
Need(assemblies.All(name=>sourceHashes.ContainsKey(Path.Combine(repo,"src","projects",name,"packages.lock.json"))),
    "two committed source project locks required");

(int Exit,string Output) Run(string cwd,params string[] arguments)
{
    var info=new ProcessStartInfo("dotnet")
    {
        WorkingDirectory=cwd,UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true
    };
    info.Environment["NUGET_PACKAGES"]=Path.Combine(root,"packages");
    info.Environment["DOTNET_CLI_TELEMETRY_OPTOUT"]="1";
    info.Environment["DOTNET_CLI_UI_LANGUAGE"]="en-US";
    info.Environment["VSLANG"]="1033";
    foreach(var argument in arguments)info.ArgumentList.Add(argument);
    using var process=Process.Start(info)??throw new InvalidOperationException("dotnet unavailable.");
    var stdout=process.StandardOutput.ReadToEndAsync();
    var stderr=process.StandardError.ReadToEndAsync();
    if(!process.WaitForExit(120000))
    {
        process.Kill(entireProcessTree:true);
        throw new TimeoutException(string.Join(" ",arguments));
    }
    var output=stdout.GetAwaiter().GetResult()+"\n"+stderr.GetAwaiter().GetResult();
    Need(output.Length<=1048576,"bounded process output");
    return (process.ExitCode,output);
}
string Require(string cwd,params string[] arguments)
{
    var result=Run(cwd,arguments);
    Need(result.Exit==0,string.Join(" ",arguments)+"\n"+result.Output);
    return result.Output;
}

using(var sdkPolicy=JsonDocument.Parse(File.ReadAllText(Path.Combine(repo,"global.json"))))
{
    var selected=sdkPolicy.RootElement.GetProperty("sdk");
    Need(selected.GetProperty("version").GetString()==sdkFloor&&
        selected.GetProperty("rollForward").GetString()=="latestPatch"&&
        !selected.GetProperty("allowPrerelease").GetBoolean(),"stable SDK servicing policy");
}
var sdk=Require(repo,"--version").Trim();
Need(Regex.IsMatch(sdk,@"^11\.0\.1[0-9]{2}$"),"source stable SDK 11.0.1xx latestPatch");
Console.WriteLine("MATH-RS733-SDK|floor="+sdkFloor+"|resolved="+sdk+"|rollForward=latestPatch|PASS");
var sourceRestore=Require(repo,"restore",scientificProject,"--configfile","NuGet.config",
    "--locked-mode","-p:NuGetAudit=true","-p:NuGetAuditMode=all","-warnaserror");
var sourceBuild=Require(repo,"build",scientificProject,"-c","Release","--no-restore","--no-incremental","-warnaserror");
var referenceRoot=Path.Combine(root,"references");
Directory.CreateDirectory(referenceRoot);
var binaryHashes=new Dictionary<string,string>(StringComparer.Ordinal);
foreach(var name in assemblies)
{
    var original=Path.Combine(repo,"build","artifacts","bin",name,"Release","net11.0",name+".dll");
    Need(File.Exists(original),"missing actual source build assembly "+name);
    var copy=Path.Combine(referenceRoot,name+".dll");
    File.Copy(original,copy);
    var hash=Hash(original);
    Need(Hash(copy)==hash,"reference byte identity "+name);
    binaryHashes.Add(name,hash);
    Console.WriteLine("MATH-RS733-ASSEMBLY|name="+name+"|sha256="+hash+"|PASS");
}

// Independent consumer: real rebuilt binary references, no linked source,
// no redeclared quantities, no external package or product project mutation.
Write("global.json",File.ReadAllText(Path.Combine(repo,"global.json")));
Write("Directory.Build.props",File.ReadAllText(Path.Combine(repo,"Directory.Build.props")));
Write("Directory.Build.targets","<Project />\n");
Write("Directory.Packages.props","<Project />\n");
Write("NuGet.config","<configuration><packageSources><clear /></packageSources></configuration>\n");
var project=new XElement("Project",new XAttribute("Sdk","Microsoft.NET.Sdk"),
    new XElement("PropertyGroup",new XElement("OutputType","Exe"),new XElement("IsPackable","false"),
        new XElement("EnableDefaultCompileItems","false"),new XElement("NuGetAudit","true"),
        new XElement("NuGetAuditMode","all"),new XElement("RestorePackagesWithLockFile","true"),
        new XElement("ManagePackageVersionsCentrally","false")),
    new XElement("ItemGroup",new XElement("Compile",new XAttribute("Include","Program.cs")),
        assemblies.Select(name=>new XElement("Reference",new XAttribute("Include",name),
            new XElement("HintPath",Path.Combine(referenceRoot,name+".dll")),new XElement("Private","true")))));
Write("probe.csproj",project.ToString()+"\n");
Need(Require(root,"--version").Trim()==sdk,"consumer SDK");
Write("Program.cs","Console.WriteLine(\"BOOTSTRAP\");\n");
_=Require(root,"restore","probe.csproj","--configfile","NuGet.config","--use-lock-file",
    "-p:NuGetAudit=true","-warnaserror");
_=Require(root,"restore","probe.csproj","--configfile","NuGet.config","--locked-mode",
    "-p:NuGetAudit=true","-warnaserror");
var lockPath=Path.Combine(root,"packages.lock.json");
Need(File.Exists(lockPath),"consumer lock file");
var lockHash=Hash(lockPath);

const string positive="""
static ExactRational Q(long n,long d=1)=>new(n,d);
static void Check(bool condition,string id)
{
    if(!condition)throw new InvalidOperationException(id);
    Console.WriteLine("C04-POSITIVE|"+id+"|PASS");
}
static bool Near(double? actual,double expected,double tolerance=1e-12d)
    => actual is double value && double.IsFinite(value) &&
       global::System.Math.Abs(value-expected)<=tolerance;

var mass=new Mass(Q(3,2));
var specific=new SpecificHeatCapacity(Q(4));
HeatCapacity capacity=ExactThermalRelations.CapacityFromMass(mass,specific);
Mass massInverse=ExactThermalRelations.MassFromCapacity(capacity,specific);
SpecificHeatCapacity specificInverse=ExactThermalRelations.SpecificCapacityFromMass(capacity,mass);
Check(capacity.BaseValue==Q(6)&&massInverse==mass&&specificInverse==specific,"capacity");
var interval=new TemperatureInterval(Q(-5));
HeatTransfer sensible=ExactThermalRelations.SensibleHeat(capacity,interval);
TemperatureInterval intervalInverse=ExactThermalRelations.IntervalFromHeat(sensible,capacity);
HeatCapacity capacityInverse=ExactThermalRelations.CapacityFromHeat(sensible,interval);
Check(sensible.BaseValue==Q(-30)&&intervalInverse==interval&&capacityInverse==capacity,"sensible-heat");
var initial=new AbsoluteTemperature(Q(280));
var final=new AbsoluteTemperature(Q(290));
HeatTransfer calorimetry=ExactThermalRelations.Calorimetry(mass,specific,initial,final);
HeatTransfer cooling=ExactThermalRelations.Calorimetry(mass,specific,final,initial);
Check(calorimetry.BaseValue==Q(60)&&cooling.BaseValue==Q(-60)&&
    ExactThermalRelations.Calorimetry(mass,specific,initial,initial).BaseValue==Q(0),"calorimetry");

var heat=new HeatTransfer(Q(17,2));
var work=new WorkBySystem(Q(3,2));
InternalEnergyChange change=ExactThermalBalance.EnergyChange(heat,work);
HeatTransfer heatInverse=ExactThermalBalance.HeatFromBalance(change,work);
WorkBySystem workInverse=ExactThermalBalance.WorkFromBalance(heat,change);
Check(change.BaseValue==Q(7)&&heatInverse==heat&&workInverse==work,"first-law");
var temperature=new AbsoluteTemperature(Q(320));
var entropy=new EntropyChange(Q(-3,2));
HeatTransfer entropyHeat=ExactReversibleIsothermalEntropy.HeatFromEntropy(temperature,entropy,isReversibleIsothermal:true);
EntropyChange entropyInverse=ExactReversibleIsothermalEntropy.EntropyFromHeat(entropyHeat,temperature,isReversibleIsothermal:true);
AbsoluteTemperature temperatureInverse=ExactReversibleIsothermalEntropy.TemperatureFromHeat(entropyHeat,entropy,isReversibleIsothermal:true);
Check(entropyHeat.BaseValue==Q(-480)&&entropyInverse==entropy&&temperatureInverse==temperature,"entropy");

var wavelength=new Wavelength(Q(3,2));
var frequency=new Frequency(Q(8));
Speed speed=ExactWaveRelations.SpeedFromWavelength(wavelength,frequency);
Wavelength wavelengthInverse=ExactWaveRelations.WavelengthFromSpeed(speed,frequency);
Frequency frequencyInverse=ExactWaveRelations.FrequencyFromSpeed(speed,wavelength);
Check(speed.BaseValue==Q(12)&&wavelengthInverse==wavelength&&frequencyInverse==frequency,"wave");
var index=new RefractiveIndex(Q(3,2));
Speed medium=ExactWaveRelations.OrdinaryMediumSpeed(index);
RefractiveIndex indexInverse=ExactWaveRelations.OrdinaryMediumIndex(medium);
Check(medium.BaseValue==Q(599584916,3)&&indexInverse==index,"ordinary-medium");

var focal=new FocalLength(Q(1,10));
var obj=new ObjectDistance(Q(3,10));
ImageDistance image=ExactThinLens.ImageFromObject(focal,obj);
FocalLength focalInverse=ExactThinLens.FocalFromDistances(obj,image);
ObjectDistance objectInverse=ExactThinLens.ObjectFromImage(focal,image);
TransverseMagnification magnification=ExactThinLens.MagnificationFromDistances(obj,image);
Check(image.BaseValue==Q(3,20)&&focalInverse==focal&&objectInverse==obj&&magnification.BaseValue==Q(-1,2),"thin-lens");
var intensity=new AcousticIntensity(Q(3,2));
var area=new Area(Q(4));
AcousticPower power=ExactAcousticTransfer.PowerFromIntensity(intensity,area);
AcousticIntensity intensityInverse=ExactAcousticTransfer.IntensityFromPower(power,area);
Area areaInverse=ExactAcousticTransfer.AreaFromPower(power,intensity);
Check(power.BaseValue==Q(6)&&intensityInverse==intensity&&areaInverse==area,"acoustic-transfer");

FiniteSnellResult64 transmitted=FiniteSnellRefraction64.Transmit(new RefractiveIndex(Q(1)),index,new PlaneAngle(Q(1,2)));
FiniteSnellStatus64 snellStatus=transmitted.Status;
double? transmittedRadians=transmitted.TransmittedRadians;
double? transmittedSine=transmitted.TransmittedSine;
FiniteSnellResult64 tir=FiniteSnellRefraction64.Transmit(index,new RefractiveIndex(Q(1)),new PlaneAngle(Q(1)));
Check(transmitted.Succeeded&&snellStatus==FiniteSnellStatus64.Success&&
    Near(transmittedRadians,0.32532528522279924d)&&Near(transmittedSine,0.3196170257361353d)&&
    transmitted.RuleId=="dw-math-finite-snell-forward-1"&&
    transmitted.SineProviderId=="dw-math-managed-bcl-special-1"&&
    transmitted.InverseProviderId=="dw-math-managed-bcl-asin-real-1"&&!transmitted.ErrorBoundGuaranteed&&
    tir.Status==FiniteSnellStatus64.TotalInternalReflection&&!tir.Succeeded&&
    tir.TransmittedRadians is null&&tir.TransmittedSine is null,"finite-snell");

var reference=new AcousticIntensity(Q(1,1000));
FiniteSoundIntensityLevelResult64 level=FiniteSoundIntensityLevel64.FromIntensity(
    new AcousticIntensity(Q(1,4000)),reference,"independent.reference");
FiniteSoundIntensityLevelResult64 inverseLevel=FiniteSoundIntensityLevel64.FromDecibels(-6.020599913279624d,
    reference,"independent.reference");
FiniteSoundIntensityLevelStatus64 levelStatus=level.Status;
AcousticIntensity retainedReference=level.ReferenceIntensity;
FiniteSoundIntensityLevelResult64 refusedLevel=FiniteSoundIntensityLevel64.FromIntensity(default,reference,"independent.reference");
Check(level.Succeeded&&levelStatus==FiniteSoundIntensityLevelStatus64.Success&&
    Near(level.Decibels,-6.020599913279624d)&&Near(level.Ratio,0.25d)&&Near(level.IntensityWattsPerSquareMetre,0.00025d)&&
    inverseLevel.Succeeded&&Near(inverseLevel.Ratio,0.25d)&&Near(inverseLevel.IntensityWattsPerSquareMetre,0.00025d)&&
    retainedReference==reference&&inverseLevel.ReferenceIntensity==reference&&
    level.ReferenceId=="independent.reference"&&inverseLevel.ReferenceId==level.ReferenceId&&
    level.RuleId=="dw-math-finite-sound-intensity-level-forward-1"&&
    inverseLevel.RuleId=="dw-math-finite-sound-intensity-level-inverse-1"&&
    level.ProviderId=="dw-math-managed-bcl-special-1"&&!level.ErrorBoundGuaranteed&&!inverseLevel.ErrorBoundGuaranteed&&
    refusedLevel.Status==FiniteSoundIntensityLevelStatus64.InvalidInput&&refusedLevel.Decibels is null&&
    refusedLevel.Ratio is null&&refusedLevel.IntensityWattsPerSquareMetre is null,"finite-sound-level");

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
Check(bridge0==nominal0&&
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

TemperatureMeasurement point=temperature.ToBaseKelvin();
TemperatureMeasurement delta=interval.ToBaseKelvin();
AbsoluteTemperature pointBridge=AbsoluteTemperature.FromBaseKelvin(point);
TemperatureInterval deltaBridge=TemperatureInterval.FromBaseKelvin(delta);
Check(point.Kind==TemperatureKind.Absolute&&delta.Kind==TemperatureKind.Interval&&
    pointBridge==temperature&&deltaBridge==interval&&
    default(AbsoluteTemperature).BaseValue==Q(0)&&default(TemperatureInterval).BaseValue==Q(0)&&
    default(AcousticIntensity).BaseValue==Q(0),"tagged-kelvin");
""";
string[] positiveIds=["capacity","sensible-heat","calorimetry","first-law","entropy","wave","ordinary-medium","thin-lens","acoustic-transfer","finite-snell","finite-sound-level","nominal-bridges","tagged-kelvin"];
var cases=new (string Id,string? Diagnostic,string Body)[]
{
    ("positive",null,positive),
    ("absolute-from-interval","CS0029","AbsoluteTemperature value=default(TemperatureInterval); GC.KeepAlive(value);"),
    ("interval-from-absolute","CS0029","TemperatureInterval value=default(AbsoluteTemperature); GC.KeepAlive(value);"),
    ("entropy-from-capacity","CS0029","EntropyChange value=default(HeatCapacity); GC.KeepAlive(value);"),
    ("capacity-from-entropy","CS0029","HeatCapacity value=default(EntropyChange); GC.KeepAlive(value);"),
    ("heat-from-work","CS0029","HeatTransfer value=default(WorkBySystem); GC.KeepAlive(value);"),
    ("work-from-change","CS0029","WorkBySystem value=default(InternalEnergyChange); GC.KeepAlive(value);"),
    ("change-from-heat","CS0029","InternalEnergyChange value=default(HeatTransfer); GC.KeepAlive(value);"),
    ("wavelength-from-distance","CS0029","Wavelength value=default(Distance); GC.KeepAlive(value);"),
    ("focal-from-image","CS0029","FocalLength value=default(ImageDistance); GC.KeepAlive(value);"),
    ("object-from-wavelength","CS0029","ObjectDistance value=default(Wavelength); GC.KeepAlive(value);"),
    ("magnification-from-index","CS0029","TransverseMagnification value=default(RefractiveIndex); GC.KeepAlive(value);"),
    ("acoustic-from-electric-power","CS0029","AcousticPower value=default(ElectricalPower); GC.KeepAlive(value);"),
    ("acoustic-from-dissipated-power","CS0029","AcousticPower value=default(DissipatedPower); GC.KeepAlive(value);"),
    ("ordinary-from-angular-frequency","CS0029","Frequency value=default(AngularFrequency); GC.KeepAlive(value);"),
    ("angle-from-scalar","CS0029","PlaneAngle value=default(DimensionlessScalar); GC.KeepAlive(value);"),
    ("implicit-dynamic-temperature","CS0029","AbsoluteTemperature value=default(Quantity); GC.KeepAlive(value);"),
    ("implicit-intensity-dynamic","CS0029","Quantity value=default(AcousticIntensity); GC.KeepAlive(value);"),
    ("implicit-double-intensity","CS0029","AcousticIntensity value=0.1d; GC.KeepAlive(value);"),
    ("tagged-to-point-implicit","CS0029","AbsoluteTemperature value=default(TemperatureMeasurement); GC.KeepAlive(value);"),
    ("snell-result-as-exact-angle","CS0029","PlaneAngle value=FiniteSnellRefraction64.Transmit(default,default,default); GC.KeepAlive(value);"),
    ("snell-component-as-rational","CS0029","ExactRational value=FiniteSnellRefraction64.Transmit(default,default,default).TransmittedRadians; GC.KeepAlive(value);"),
    ("level-result-as-exact-intensity","CS0029","AcousticIntensity value=FiniteSoundIntensityLevel64.FromDecibels(0d,default,\"ref\"); GC.KeepAlive(value);"),
    ("level-component-as-rational","CS0029","ExactRational value=FiniteSoundIntensityLevel64.FromDecibels(0d,default,\"ref\").Decibels; GC.KeepAlive(value);"),
    ("absolute-plus-absolute","CS0019","GC.KeepAlive(default(AbsoluteTemperature)+default(AbsoluteTemperature));"),
    ("capacity-plus-entropy","CS0019","GC.KeepAlive(default(HeatCapacity)+default(EntropyChange));"),
    ("heat-plus-work","CS0019","GC.KeepAlive(default(HeatTransfer)+default(WorkBySystem));"),
    ("wavelength-frequency-product","CS0019","GC.KeepAlive(default(Wavelength)*default(Frequency));"),
    ("intensity-area-product","CS0019","GC.KeepAlive(default(AcousticIntensity)*default(Area));"),
    ("absolute-as-interval","CS1503","GC.KeepAlive(ExactThermalRelations.SensibleHeat(default,default(AbsoluteTemperature)));"),
    ("interval-as-calorimetric-point","CS1503","GC.KeepAlive(ExactThermalRelations.Calorimetry(default,default,default(TemperatureInterval),default));"),
    ("capacity-as-entropy","CS1503","GC.KeepAlive(ExactReversibleIsothermalEntropy.HeatFromEntropy(default,default(HeatCapacity),true));"),
    ("angular-as-ordinary-frequency","CS1503","GC.KeepAlive(ExactWaveRelations.SpeedFromWavelength(default,default(AngularFrequency)));"),
    ("wavelength-as-focal","CS1503","GC.KeepAlive(ExactThinLens.ImageFromObject(default(Wavelength),default));"),
    ("electrical-as-acoustic-power","CS1503","GC.KeepAlive(ExactAcousticTransfer.IntensityFromPower(default(ElectricalPower),default));"),
    ("scalar-as-snell-angle","CS1503","GC.KeepAlive(FiniteSnellRefraction64.Transmit(default,default,default(DimensionlessScalar)));"),
    ("untyped-intensity-input","CS1503","GC.KeepAlive(FiniteSoundIntensityLevel64.FromIntensity(0.1d,default,\"ref\"));"),
    ("exact-scalar-as-decibels","CS1503","GC.KeepAlive(FiniteSoundIntensityLevel64.FromDecibels(default(DimensionlessScalar),default,\"ref\"));"),
    ("missing-reversibility-declaration","CS7036","GC.KeepAlive(ExactReversibleIsothermalEntropy.EntropyFromHeat(default,default));"),
    ("missing-level-reference-identity","CS7036","GC.KeepAlive(FiniteSoundIntensityLevel64.FromDecibels(0d,default));"),
    ("snell-no-exact-base-value","CS1061","GC.KeepAlive(FiniteSnellRefraction64.Transmit(default,default,default).BaseValue);"),
    ("level-no-exact-quantity-bridge","CS1061","GC.KeepAlive(FiniteSoundIntensityLevel64.FromDecibels(0d,default,\"ref\").ToQuantity());"),
};
var rows=new List<object>();
const string diagnosticPattern=@"(?m)^.*Program\.cs\((\d+),(\d+)\):\s*error\s+(CS\d{4})\s*:";
foreach(var item in cases)
{
    Write("Program.cs","using dw.quantities;\nusing Dw.Tools.Math.Scientific;\n"+item.Body+"\n");
    var build=Run(root,"build","probe.csproj","-c","Release","--no-restore","--no-incremental","-warnaserror");
    var diagnostics=Regex.Matches(build.Output,@"\berror\s+([A-Z]+\d+)\b")
        .Select(match=>match.Groups[1].Value).Distinct().Order(StringComparer.Ordinal).ToArray();
    var locations=Regex.Matches(build.Output,diagnosticPattern)
        .Select(match=>(Line:match.Groups[1].Value,Column:match.Groups[2].Value,Code:match.Groups[3].Value))
        .Distinct().ToArray();
    string runtime="";
    if(item.Diagnostic is null)
    {
        Need(build.Exit==0&&diagnostics.Length==0,"positive compile\n"+build.Output);
        foreach(var name in assemblies)
        {
            var loaded=Path.Combine(root,"build","artifacts","bin","probe","Release","net11.0",name+".dll");
            Need(File.Exists(loaded)&&Hash(loaded)==binaryHashes[name],"consumer copy identity "+name);
        }
        runtime=Require(root,"run","--project","probe.csproj","-c","Release","--no-build","--no-restore");
        var observed=runtime.Split('\n').Select(x=>x.Trim())
            .Where(x=>x.StartsWith("C04-POSITIVE|",StringComparison.Ordinal)).ToArray();
        Need(observed.SequenceEqual(positiveIds.Select(x=>"C04-POSITIVE|"+x+"|PASS"),StringComparer.Ordinal),
            "positive runtime markers\n"+runtime);
        foreach(var marker in observed)Console.WriteLine("MATH-RS733-"+marker);
    }
    else
    {
        var errorLines=build.Output.Split('\n')
            .Where(line=>Regex.IsMatch(line,@"(?:^|\s|:)error\s*(?:[A-Z]+\d+\s*:|:)")).ToArray();
        Need(build.Exit!=0&&diagnostics.SequenceEqual(new[]{item.Diagnostic},StringComparer.Ordinal)&&
            locations.Length==1&&locations[0].Line=="3"&&locations[0].Code==item.Diagnostic&&
            errorLines.Length>0&&errorLines.All(line=>Regex.IsMatch(line,diagnosticPattern)),
            "unexpected negative compiler result "+item.Id+"\n"+build.Output);
    }
    rows.Add(new{item.Id,item.Diagnostic,item.Body,buildExit=build.Exit,diagnostics,
        locations=locations.Select(x=>new{x.Line,x.Column,x.Code}).ToArray(),
        buildOutput=build.Output,runtimeOutput=runtime});
    Console.WriteLine("MATH-RS733-CASE|id="+item.Id+"|diagnostics="+string.Join(",",diagnostics)+"|PASS");
}
Need(SourceFiles().SequenceEqual(sourcePaths,StringComparer.Ordinal)&&
    sourceHashes.All(x=>Hash(x.Key)==x.Value)&&Hash(lockPath)==lockHash,
    "source graph, policy files and locks unchanged");
foreach(var name in assemblies)
{
    var original=Path.Combine(repo,"build","artifacts","bin",name,"Release","net11.0",name+".dll");
    Need(Hash(original)==binaryHashes[name]&&Hash(Path.Combine(referenceRoot,name+".dll"))==binaryHashes[name],
        "source and consumer reference unchanged "+name);
}
var relativeHashes=sourceHashes.ToDictionary(
    x=>Path.GetRelativePath(repo,x.Key).Replace('\\','/'),x=>x.Value,StringComparer.Ordinal);
var evidence=JsonSerializer.SerializeToUtf8Bytes(new{schemaVersion=1,sdk,sdkFloor,rollForward="latestPatch",tfm="net11.0",language="15.0",
    sourceProject=scientificProject,sourceHashes=relativeHashes,binaryHashes,consumerLockSha256=lockHash,
    sourceRestore,sourceBuild,positiveIds,cases=rows,lockedRestore=true,auditEnabled=true,
    actualBinaryReferences=true,prototypeRedeclarations=false,productionChanged=false,
    providerAdmission=false,publication=false},new JsonSerializerOptions{WriteIndented=true});
Need(evidence.Length<=1048576,"report bound");
var evidencePath=Path.Combine(root,"compiler-report.json");
File.WriteAllBytes(evidencePath,evidence);
Console.WriteLine("MATH-RS733-COMPILER|positive=13|compileNegatives=41|actualAssemblies=2|sourceLocks=2|consumerLock=1|sourceUnchanged=true|reportSha256="+
    Convert.ToHexStringLower(SHA256.HashData(evidence))+"|artifact="+Path.GetRelativePath(repo,evidencePath).Replace('\\','/')+"|PASS");
