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
var root=Path.Combine(repo,"build","artifacts","m16-rs695-compiler-"+Guid.NewGuid().ToString("N")[..12]);
Directory.CreateDirectory(root);
void Need(bool condition,string reason)
{
    if(!condition)throw new InvalidDataException("MATH-RS695: "+reason);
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
    Console.WriteLine("MATH-RS695-ASSEMBLY|name="+name+"|sha256="+hash+"|PASS");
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
static void Check(bool condition,string id)
{
    if(!condition)throw new InvalidOperationException(id);
    Console.WriteLine("MECHANICS-POSITIVE|"+id+"|PASS");
}
var t=new Duration(new ExactRational(2,1));
var d=new Distance(new ExactRational(6,1));
Speed s=ExactKinematics.AverageSpeed(d,t);
Distance path=ExactKinematics.PathDistance(s,t);
Duration elapsed=ExactKinematics.ElapsedTimeFromDistance(d,s);
Check(s.BaseValue==new ExactRational(3,1)&&path==d&&elapsed==t,"speed");
var x=new Displacement(new ExactRational(-6,1));
Velocity v=ExactKinematics.AverageVelocity(x,t);
Displacement displacement=ExactKinematics.DisplacementFromVelocity(v,t);
Duration velocityTime=ExactKinematics.ElapsedTimeFromDisplacement(x,v);
Check(v.BaseValue==new ExactRational(-3,1)&&displacement==x&&velocityTime==t,"velocity");
var change=new Velocity(new ExactRational(-4,1));
Acceleration a=ExactKinematics.AverageAccelerationFromVelocityChange(change,t);
Velocity changeResult=ExactKinematics.VelocityChange(a,t);
Duration accelerationTime=ExactKinematics.ElapsedTimeFromVelocityChange(change,a);
Check(a.BaseValue==new ExactRational(-2,1)&&changeResult==change&&accelerationTime==t,"acceleration");
var m=new Mass(new ExactRational(4,1));
Force force=ExactParticleMechanics.NetForce(m,a);
Acceleration inverseAcceleration=ExactParticleMechanics.AccelerationFromNetForce(force,m);
Mass inverseForceMass=ExactParticleMechanics.MassFromNetForce(force,a);
Momentum momentum=ExactParticleMechanics.LinearMomentum(m,v);
Velocity inverseVelocity=ExactParticleMechanics.VelocityFromMomentum(momentum,m);
Mass inverseMomentumMass=ExactParticleMechanics.MassFromMomentum(momentum,v);
Check(force.BaseValue==new ExactRational(-8,1)&&inverseAcceleration==a&&inverseForceMass==m&&
    momentum.BaseValue==new ExactRational(-12,1)&&inverseVelocity==v&&inverseMomentumMass==m,"particle");
Energy energy=ExactParticleMechanics.KineticEnergy(m,s);
bool rational=ExactParticleMechanics.TryGetSpeedFromKineticEnergy(energy,m,out Speed recovered);
Mass inverseEnergyMass=ExactParticleMechanics.MassFromKineticEnergy(energy,s);
bool irrational=ExactParticleMechanics.TryGetSpeedFromKineticEnergy(new Energy(ExactRational.One),new Mass(ExactRational.One),out Speed refused);
Check(energy.BaseValue==new ExactRational(18,1)&&rational&&recovered==s&&inverseEnergyMass==m&&
    !irrational&&refused==default,"kinetic");
var area=new Area(new ExactRational(2,1));
var volume=new Volume(new ExactRational(6,1));
var normal=new Force(new ExactRational(8,1));
Pressure pressure=ExactFluidRelations.NormalPressure(normal,area);
Force normalResult=ExactFluidRelations.NormalForceMagnitude(pressure,area);
Area pressureArea=ExactFluidRelations.AreaFromNormalPressure(normal,pressure);
MassDensity density=ExactFluidRelations.MeanMassDensity(m,volume);
Mass densityMass=ExactFluidRelations.MassFromDensity(density,volume);
Volume densityVolume=ExactFluidRelations.VolumeFromDensity(m,density);
Check(pressure.BaseValue==new ExactRational(4,1)&&normalResult==normal&&pressureArea==area&&
    density.BaseValue==new ExactRational(2,3)&&densityMass==m&&densityVolume==volume,"pressure-density");
VolumetricFlowRate flow=ExactFluidRelations.AverageVolumetricFlow(volume,t);
Volume flowVolume=ExactFluidRelations.TransportedVolume(flow,t);
Duration flowTime=ExactFluidRelations.ElapsedTimeFromVolumeFlow(volume,flow);
VolumetricFlowRate sectionFlow=ExactFluidRelations.CrossSectionFlow(area,s);
Speed sectionSpeed=ExactFluidRelations.MeanNormalSpeed(sectionFlow,area);
Area sectionArea=ExactFluidRelations.AreaFromCrossSectionFlow(sectionFlow,s);
Check(flow.BaseValue==new ExactRational(3,1)&&flowVolume==volume&&flowTime==t&&
    sectionFlow.BaseValue==new ExactRational(6,1)&&sectionSpeed==s&&sectionArea==area,"volumetric-flow");
var gap=new Distance(new ExactRational(1,2));
var plateSpeed=new Speed(new ExactRational(2,1));
var viscosity=new DynamicViscosity(new ExactRational(3,2));
var plateArea=new Area(new ExactRational(3,1));
ShearRate rate=ExactNewtonianShear.ShearRateFromPlateMotion(plateSpeed,gap);
Speed inversePlateSpeed=ExactNewtonianShear.PlateSpeed(rate,gap);
Distance inverseGap=ExactNewtonianShear.GapFromPlateMotion(plateSpeed,rate);
ShearStress stress=ExactNewtonianShear.StressFromShearRate(viscosity,rate);
ShearRate inverseRate=ExactNewtonianShear.ShearRateFromStress(stress,viscosity);
DynamicViscosity inverseViscosity=ExactNewtonianShear.ViscosityFromStress(stress,rate);
Force plateForce=ExactNewtonianShear.PlateForceMagnitude(stress,plateArea);
ShearStress inverseStress=ExactNewtonianShear.ShearStressFromPlateForce(plateForce,plateArea);
Check(rate.BaseValue==new ExactRational(4,1)&&inversePlateSpeed==plateSpeed&&inverseGap==gap&&
    stress.BaseValue==new ExactRational(6,1)&&inverseRate==rate&&inverseViscosity==viscosity&&
    plateForce.BaseValue==new ExactRational(18,1)&&inverseStress==stress,"shear");
Quantity q=stress.ToQuantity();
ShearStress bridged=ShearStress.FromQuantity(q,"shear-stress","independent-compiler-consumer");
Check(bridged==stress&&q==new Pressure(new ExactRational(6,1)).ToQuantity()&&
    rate.ToQuantity()==new Frequency(new ExactRational(4,1)).ToQuantity()&&
    default(DynamicViscosity).BaseValue==ExactRational.Zero&&default(Mass).BaseValue==ExactRational.Zero,
    "explicit-bridge-defaults");
""";
string[] positiveIds=["speed","velocity","acceleration","particle","kinetic","pressure-density","volumetric-flow","shear","explicit-bridge-defaults"];
var cases=new (string Id,string? Diagnostic,string Body)[]
{
    ("positive",null,positive),
    ("distance-displacement","CS0029","Displacement value=default(Distance); GC.KeepAlive(value);"),
    ("speed-velocity","CS0029","Speed value=default(Velocity); GC.KeepAlive(value);"),
    ("stress-pressure","CS0029","Pressure value=default(ShearStress); GC.KeepAlive(value);"),
    ("rate-frequency","CS0029","Frequency value=default(ShearRate); GC.KeepAlive(value);"),
    ("energy-speed","CS0029","Speed value=ExactParticleMechanics.KineticEnergy(default,default); GC.KeepAlive(value);"),
    ("implicit-dynamic-to-mass","CS0029","Mass value=default(Quantity); GC.KeepAlive(value);"),
    ("implicit-pressure-to-dynamic","CS0029","Quantity value=default(Pressure); GC.KeepAlive(value);"),
    ("implicit-double-to-speed","CS0029","Speed value=0.1d; GC.KeepAlive(value);"),
    ("distance-displacement-add","CS0019","GC.KeepAlive(default(Distance)+default(Displacement));"),
    ("pressure-stress-add","CS0019","GC.KeepAlive(default(Pressure)+default(ShearStress));"),
    ("mass-acceleration-product","CS0019","GC.KeepAlive(default(Mass)*default(Acceleration));"),
    ("signed-velocity-as-speed","CS1503","GC.KeepAlive(ExactParticleMechanics.KineticEnergy(default,default(Velocity)));"),
    ("pressure-as-shear","CS1503","GC.KeepAlive(ExactNewtonianShear.PlateForceMagnitude(default(Pressure),default));"),
    ("frequency-as-shear-rate","CS1503","GC.KeepAlive(ExactNewtonianShear.StressFromShearRate(default,default(Frequency)));")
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
            .Where(x=>x.StartsWith("MECHANICS-POSITIVE|",StringComparison.Ordinal)).ToArray();
        Need(observed.SequenceEqual(positiveIds.Select(x=>"MECHANICS-POSITIVE|"+x+"|PASS"),StringComparer.Ordinal),
            "positive runtime markers\n"+runtime);
        foreach(var marker in observed)Console.WriteLine("MATH-RS695-"+marker);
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
    Console.WriteLine("MATH-RS695-CASE|id="+item.Id+"|diagnostics="+string.Join(",",diagnostics)+"|PASS");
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
Console.WriteLine("MATH-RS695-COMPILER|positive=9|compileNegatives=14|actualAssemblies=2|sourceLocks=2|consumerLock=1|sourceUnchanged=true|reportSha256="+
    Convert.ToHexStringLower(SHA256.HashData(evidence))+"|artifact="+Path.GetRelativePath(repo,evidencePath).Replace('\\','/')+"|PASS");
