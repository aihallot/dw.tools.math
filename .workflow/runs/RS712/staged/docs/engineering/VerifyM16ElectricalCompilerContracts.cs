#:property PublishAot=false
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;

if(args is not ["--check"])throw new ArgumentException("Expected --check.");
const string sdk="11.0.100";
const string scientificProject="src/projects/dw.tools.math.scientific/dw.tools.math.scientific.csproj";
var repo=Path.GetFullPath(".");
var root=Path.Combine(repo,"build","artifacts","m16-rs712-compiler-"+Guid.NewGuid().ToString("N")[..12]);
Directory.CreateDirectory(root);
void Need(bool condition,string reason)
{
    if(!condition)throw new InvalidDataException("MATH-RS712: "+reason);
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

Need(Require(repo,"--version").Trim()==sdk,"source SDK");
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
    Console.WriteLine("MATH-RS712-ASSEMBLY|name="+name+"|sha256="+hash+"|PASS");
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
    Console.WriteLine("ELECTRICAL-POSITIVE|"+id+"|PASS");
}
static bool Near(FiniteElectricalResponse64 value,string rule,double q,double i)
    => value.Succeeded && value.Status==FiniteElectricalResponseStatus64.Success &&
        value.ChargeCoulombs is double charge && value.CurrentAmperes is double current &&
        global::System.Math.Abs(charge-q)<=1e-12d && global::System.Math.Abs(current-i)<=1e-12d &&
        value.RuleId==rule && !value.ErrorBoundGuaranteed;

var r=new Resistance(Q(3,2));
var current=new ElectricCurrent(Q(-2));
Voltage u=r*current;
Voltage reverse=current*r;
ElectricCurrent inverseCurrent=u/r;
Resistance inverseResistance=u/current;
Check(u.BaseValue==Q(-3)&&reverse==u&&inverseCurrent==current&&inverseResistance==r,"ohm-retained");
var sourceVoltage=new Voltage(Q(3));
ElectricalPower power=ExactDcElectrical.SignedPower(sourceVoltage,current);
Voltage recoveredVoltage=ExactDcElectrical.VoltageFromPower(power,current);
ElectricCurrent recoveredCurrent=ExactDcElectrical.CurrentFromPower(power,sourceVoltage);
DissipatedPower fromCurrent=ExactDcElectrical.DissipationFromCurrent(r,current);
DissipatedPower fromVoltage=ExactDcElectrical.DissipationFromVoltage(r,u);
Resistance series=ExactDcElectrical.SeriesResistance(new Resistance(Q(3)),new Resistance(Q(6)));
Resistance parallel=ExactDcElectrical.ParallelResistance(new Resistance(Q(3)),new Resistance(Q(6)));
Check(power.BaseValue==Q(-6)&&recoveredVoltage==sourceVoltage&&recoveredCurrent==current&&
    fromCurrent.BaseValue==Q(6)&&fromVoltage==fromCurrent&&series.BaseValue==Q(9)&&parallel.BaseValue==Q(2),
    "dc-power-resistors");
var duration=new Duration(Q(4));
Energy energy=ExactDcElectrical.EnergyFromConstantPower(power,duration);
ElectricalPower recoveredPower=ExactDcElectrical.PowerFromConstantEnergy(energy,duration);
Duration recoveredDuration=ExactDcElectrical.DurationFromConstantEnergy(energy,power);
Check(energy.BaseValue==Q(-24)&&recoveredPower==power&&recoveredDuration==duration,"constant-energy");
var capacitance=new Capacitance(Q(3,2));
var capacitorVoltage=new Voltage(Q(-4));
ElectricCharge transported=ExactElectricalStorage.TransportedCharge(current,duration);
ElectricCurrent transportedCurrent=ExactElectricalStorage.CurrentFromTransportedCharge(transported,duration);
Duration transportedDuration=ExactElectricalStorage.DurationFromTransportedCharge(transported,current);
ElectricCharge capacitorCharge=ExactElectricalStorage.CapacitorCharge(capacitance,capacitorVoltage);
Voltage chargeVoltage=ExactElectricalStorage.VoltageFromCapacitorCharge(capacitorCharge,capacitance);
Capacitance recoveredCapacitance=ExactElectricalStorage.CapacitanceFromChargeAndVoltage(capacitorCharge,capacitorVoltage);
Energy capacitorEnergy=ExactElectricalStorage.CapacitorStoredEnergy(capacitance,capacitorVoltage);
Check(transported.BaseValue==Q(-8)&&transportedCurrent==current&&transportedDuration==duration&&
    capacitorCharge.BaseValue==Q(-6)&&chargeVoltage==capacitorVoltage&&recoveredCapacitance==capacitance&&
    capacitorEnergy.BaseValue==Q(12),"transport-capacitance");
var inductance=new Inductance(Q(5,2));
var rate=new ElectricCurrentRate(Q(-2));
FluxLinkage linkage=ExactElectricalStorage.InductorFluxLinkage(inductance,current);
ElectricCurrent linkageCurrent=ExactElectricalStorage.CurrentFromFluxLinkage(linkage,inductance);
Inductance recoveredInductance=ExactElectricalStorage.InductanceFromFluxLinkage(linkage,current);
Voltage rampVoltage=ExactElectricalStorage.InductorVoltage(inductance,rate);
ElectricCurrentRate recoveredRate=ExactElectricalStorage.CurrentRateFromInductorVoltage(rampVoltage,inductance);
Inductance rampInductance=ExactElectricalStorage.InductanceFromVoltageAndRate(rampVoltage,rate);
Energy inductorEnergy=ExactElectricalStorage.InductorStoredEnergy(inductance,current);
Duration tau=ExactElectricalStorage.RcTimeConstant(r,capacitance);
Resistance recoveredR=ExactElectricalStorage.ResistanceFromRcTimeConstant(tau,capacitance);
Capacitance recoveredC=ExactElectricalStorage.CapacitanceFromRcTimeConstant(tau,r);
Check(linkage.BaseValue==Q(-5)&&linkageCurrent==current&&recoveredInductance==inductance&&
    rampVoltage.BaseValue==Q(-5)&&recoveredRate==rate&&rampInductance==inductance&&inductorEnergy.BaseValue==Q(5)&&
    tau.BaseValue==Q(9,4)&&recoveredR==r&&recoveredC==capacitance,"inductance-rc-time");
var field=new ElectricFieldStrength(Q(3,2));
var charge=new ElectricCharge(Q(-4));
var displacement=new Displacement(Q(-2));
Force force=ExactElectromagneticRelations.ElectricForce(field,charge);
ElectricFieldStrength forceField=ExactElectromagneticRelations.ElectricFieldFromForce(force,charge);
ElectricCharge forceCharge=ExactElectromagneticRelations.ChargeFromElectricForce(force,field);
Voltage drop=ExactElectromagneticRelations.UniformPotentialDrop(field,displacement);
ElectricFieldStrength dropField=ExactElectromagneticRelations.ElectricFieldFromPotentialDrop(drop,displacement);
Displacement dropDisplacement=ExactElectromagneticRelations.DisplacementFromPotentialDrop(drop,field);
Check(force.BaseValue==Q(-6)&&forceField==field&&forceCharge==charge&&
    drop.BaseValue==Q(-3)&&dropField==field&&dropDisplacement==displacement,"force-potential");
var area=new Area(Q(4));
var density=new MagneticFluxDensity(Q(-3,2));
ElectricFlux electricFlux=ExactElectromagneticRelations.UniformElectricFlux(field,area);
ElectricFieldStrength fluxField=ExactElectromagneticRelations.ElectricFieldFromFlux(electricFlux,area);
Area electricArea=ExactElectromagneticRelations.AreaFromElectricFlux(electricFlux,field);
MagneticFlux magneticFlux=ExactElectromagneticRelations.UniformMagneticFlux(density,area);
MagneticFluxDensity fluxDensity=ExactElectromagneticRelations.MagneticFluxDensityFromFlux(magneticFlux,area);
Area magneticArea=ExactElectromagneticRelations.AreaFromMagneticFlux(magneticFlux,density);
Voltage emf=ExactElectromagneticRelations.AverageInducedEmf(linkage,duration);
FluxLinkage emfLinkage=ExactElectromagneticRelations.FluxLinkageChangeFromEmf(emf,duration);
Duration emfDuration=ExactElectromagneticRelations.DurationFromInducedEmf(linkage,emf);
Check(electricFlux.BaseValue==Q(6)&&fluxField==field&&electricArea==area&&
    magneticFlux.BaseValue==Q(-6)&&fluxDensity==density&&magneticArea==area&&
    emf.BaseValue==Q(5,4)&&emfLinkage==linkage&&emfDuration==duration,"flux-induction");
var omega=new AngularFrequency(Q(2));
var acC=new Capacitance(Q(1,2));
var acR=new Resistance(Q(3));
Reactance xl=ExactAcElectrical.InductiveReactance(omega,inductance);
Reactance xc=ExactAcElectrical.CapacitiveReactanceMagnitude(omega,acC);
Reactance x=ExactAcElectrical.SeriesReactance(xl,xc);
Impedance impedance=ExactAcElectrical.SeriesRlcImpedance(acR,inductance,acC,omega);
ExactRational squared=ExactAcElectrical.MagnitudeSquared(impedance);
bool rational=ExactAcElectrical.TryGetRationalMagnitude(impedance,out ExactRational magnitude);
bool irrational=ExactAcElectrical.TryGetRationalMagnitude(new Impedance(acR,new Reactance(Q(3))),out ExactRational refused);
Check(xl.BaseValue==Q(5)&&xc.BaseValue==Q(1)&&x.BaseValue==Q(4)&&impedance.Real==acR&&impedance.Imaginary==x&&
    squared==Q(25)&&rational&&magnitude==Q(5)&&!irrational&&refused==Q(0),"ac-impedance");
FiniteElectricalResponse64 rc=FiniteElectricalTransient64.RcConstantSource(acR,new Capacitance(Q(1)),new Voltage(Q(6)),default,new Duration(Q(3)));
FiniteElectricalResponse64 under=FiniteElectricalTransient64.FreeUnderdampedRlc(new Resistance(Q(2)),new Inductance(Q(1)),new Capacitance(Q(1,5)),new ElectricCharge(Q(2)),current,new Duration(Q(1)));
FiniteElectricalResponse64 critical=FiniteElectricalTransient64.FreeCriticallyDampedRlc(new Resistance(Q(2)),new Inductance(Q(1)),new Capacitance(Q(1)),new ElectricCharge(Q(2)),new ElectricCurrent(Q(-1)),new Duration(Q(1)));
FiniteElectricalResponse64 over=FiniteElectricalTransient64.FreeOverdampedRlc(acR,new Inductance(Q(1)),acC,new ElectricCharge(Q(1)),default,new Duration(Q(1)));
Check(Near(rc,"dw-math-finite-series-rc-1",3.792723352971346d,0.7357588823428847d)&&
    Near(under,"dw-math-finite-free-underdamped-series-rlc-1",-0.3061837313484526d,-1.0318635856085965d)&&
    Near(critical,"dw-math-finite-free-critical-series-rlc-1",1.103638323514327d,-0.7357588823428847d)&&
    Near(over,"dw-math-finite-free-overdamped-series-rlc-1",0.600423599106272d,-0.46508831586965926d),"finite-responses");
Quantity dynamicLinkage=linkage.ToQuantity();
FluxLinkage bridged=FluxLinkage.FromQuantity(dynamicLinkage,"flux-linkage","independent-compiler-consumer");
Quantity equalDimensionFlux=new MagneticFlux(Q(-5)).ToQuantity();
Quantity angular=omega.ToQuantity();
Quantity ordinary=new Frequency(Q(2)).ToQuantity();
Check(bridged==linkage&&dynamicLinkage==equalDimensionFlux&&angular==ordinary&&
    new Reactance(Q(3)).ToQuantity()==acR.ToQuantity()&&
    new ElectricalPower(Q(6)).ToQuantity()==fromCurrent.ToQuantity()&&
    default(ElectricCharge).BaseValue==Q(0)&&default(Impedance).Real.BaseValue==Q(0)&&
    default(Impedance).Imaginary.BaseValue==Q(0),"explicit-bridge-defaults");
""";
string[] positiveIds=["ohm-retained","dc-power-resistors","constant-energy","transport-capacitance","inductance-rc-time","force-potential","flux-induction","ac-impedance","finite-responses","explicit-bridge-defaults"];
var cases=new (string Id,string? Diagnostic,string Body)[]
{
    ("positive",null,positive),
    ("power-dissipation","CS0029","DissipatedPower value=default(ElectricalPower); GC.KeepAlive(value);"),
    ("dissipation-power","CS0029","ElectricalPower value=default(DissipatedPower); GC.KeepAlive(value);"),
    ("flux-linkage","CS0029","FluxLinkage value=default(MagneticFlux); GC.KeepAlive(value);"),
    ("linkage-flux","CS0029","MagneticFlux value=default(FluxLinkage); GC.KeepAlive(value);"),
    ("frequency-angular","CS0029","AngularFrequency value=default(Frequency); GC.KeepAlive(value);"),
    ("angular-frequency","CS0029","Frequency value=default(AngularFrequency); GC.KeepAlive(value);"),
    ("reactance-resistance","CS0029","Resistance value=default(Reactance); GC.KeepAlive(value);"),
    ("resistance-reactance","CS0029","Reactance value=default(Resistance); GC.KeepAlive(value);"),
    ("impedance-resistance","CS0029","Resistance value=default(Impedance); GC.KeepAlive(value);"),
    ("implicit-dynamic-charge","CS0029","ElectricCharge value=default(Quantity); GC.KeepAlive(value);"),
    ("implicit-charge-dynamic","CS0029","Quantity value=default(ElectricCharge); GC.KeepAlive(value);"),
    ("implicit-double-charge","CS0029","ElectricCharge value=0.1d; GC.KeepAlive(value);"),
    ("response-as-exact-charge","CS0029","ElectricCharge value=FiniteElectricalTransient64.RcConstantSource(default,default,default,default,default); GC.KeepAlive(value);"),
    ("response-component-as-rational","CS0029","ExactRational value=FiniteElectricalTransient64.RcConstantSource(default,default,default,default,default).ChargeCoulombs; GC.KeepAlive(value);"),
    ("signed-dissipated-power-add","CS0019","GC.KeepAlive(default(ElectricalPower)+default(DissipatedPower));"),
    ("flux-linkage-add","CS0019","GC.KeepAlive(default(MagneticFlux)+default(FluxLinkage));"),
    ("frequency-angular-add","CS0019","GC.KeepAlive(default(Frequency)+default(AngularFrequency));"),
    ("resistance-reactance-add","CS0019","GC.KeepAlive(default(Resistance)+default(Reactance));"),
    ("capacitance-voltage-product","CS0019","GC.KeepAlive(default(Capacitance)*default(Voltage));"),
    ("ordinary-frequency-inductive","CS1503","GC.KeepAlive(ExactAcElectrical.InductiveReactance(default(Frequency),default));"),
    ("single-flux-induction","CS1503","GC.KeepAlive(ExactElectromagneticRelations.AverageInducedEmf(default(MagneticFlux),default));"),
    ("dissipated-power-energy","CS1503","GC.KeepAlive(ExactDcElectrical.EnergyFromConstantPower(default(DissipatedPower),default));"),
    ("reactance-as-real","CS1503","GC.KeepAlive(new Impedance(default(Reactance),default));"),
    ("wrong-root-out-kind","CS1503","GC.KeepAlive(ExactAcElectrical.TryGetRationalMagnitude(default,out Resistance value));"),
    ("untyped-initial-charge","CS1503","GC.KeepAlive(FiniteElectricalTransient64.RcConstantSource(default,default,default,0.1d,default));"),
    ("impedance-no-scalar","CS1061","GC.KeepAlive(default(Impedance).BaseValue);")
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
            .Where(x=>x.StartsWith("ELECTRICAL-POSITIVE|",StringComparison.Ordinal)).ToArray();
        Need(observed.SequenceEqual(positiveIds.Select(x=>"ELECTRICAL-POSITIVE|"+x+"|PASS"),StringComparer.Ordinal),
            "positive runtime markers\n"+runtime);
        foreach(var marker in observed)Console.WriteLine("MATH-RS712-"+marker);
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
    Console.WriteLine("MATH-RS712-CASE|id="+item.Id+"|diagnostics="+string.Join(",",diagnostics)+"|PASS");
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
var evidence=JsonSerializer.SerializeToUtf8Bytes(new{schemaVersion=1,sdk,tfm="net11.0",language="15.0",
    sourceProject=scientificProject,sourceHashes=relativeHashes,binaryHashes,consumerLockSha256=lockHash,
    sourceRestore,sourceBuild,positiveIds,cases=rows,lockedRestore=true,auditEnabled=true,
    actualBinaryReferences=true,prototypeRedeclarations=false,productionChanged=false,
    providerAdmission=false,publication=false},new JsonSerializerOptions{WriteIndented=true});
Need(evidence.Length<=1048576,"report bound");
var evidencePath=Path.Combine(root,"compiler-report.json");
File.WriteAllBytes(evidencePath,evidence);
Console.WriteLine("MATH-RS712-COMPILER|positive=10|compileNegatives=26|actualAssemblies=2|sourceLocks=2|consumerLock=1|sourceUnchanged=true|reportSha256="+
    Convert.ToHexStringLower(SHA256.HashData(evidence))+"|artifact="+Path.GetRelativePath(repo,evidencePath).Replace('\\','/')+"|PASS");
