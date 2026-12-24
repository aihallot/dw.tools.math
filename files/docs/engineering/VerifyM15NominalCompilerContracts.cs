#:property PublishAot=false
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;

if(args is not ["--check"])throw new ArgumentException("Expected --check.");
const string sdk="11.0.100";
const string standardProject="src/projects/dw.quantities.standard/dw.quantities.standard.csproj";
var repo=Path.GetFullPath(".");
var root=Path.Combine(repo,"build","artifacts","m15-rs671-compiler-"+Guid.NewGuid().ToString("N")[..12]);
Directory.CreateDirectory(root);
void Need(bool condition,string reason)
{
    if(!condition)throw new InvalidDataException("MATH-RS671: "+reason);
}
string Hash(string path)=>Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(path)));
void Write(string name,string value)=>File.WriteAllText(Path.Combine(root,name),value);
string[] assemblies=["dw.quantities","dw.quantities.expression","dw.quantities.standard"];
string[] policyFiles=["global.json","Directory.Build.props","Directory.Packages.props","NuGet.config"];
string[] SourceFiles()=>
    assemblies.SelectMany(name=>Directory.EnumerateFiles(
        Path.Combine(repo,"src","projects",name),"*",SearchOption.AllDirectories))
    .Concat(policyFiles.Select(name=>Path.Combine(repo,name)))
    .Order(StringComparer.Ordinal).ToArray();
var sourcePaths=SourceFiles();
var sourceHashes=sourcePaths.ToDictionary(path=>path,Hash,StringComparer.Ordinal);
Need(assemblies.All(name=>sourceHashes.ContainsKey(Path.Combine(repo,"src","projects",name,"packages.lock.json"))),
    "three committed source project locks required");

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
var sourceRestore=Require(repo,"restore",standardProject,"--configfile","NuGet.config",
    "--locked-mode","-p:NuGetAudit=true","-p:NuGetAuditMode=all","-warnaserror");
var sourceBuild=Require(repo,"build",standardProject,"-c","Release","--no-restore","--no-incremental","-warnaserror");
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
    Console.WriteLine("MATH-RS671-ASSEMBLY|name="+name+"|sha256="+hash+"|PASS");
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
    Console.WriteLine("NOMINAL-POSITIVE|"+id+"|PASS");
}
var r=new Resistance(new ExactRational(3,2));
var i=new ElectricCurrent(new ExactRational(4,3));
Voltage u=r*i;
Voltage reverse=i*r;
ElectricCurrent inverseCurrent=u/r;
Resistance inverseResistance=u/i;
Check(u.BaseValue==new ExactRational(2,1)&&u==reverse&&inverseCurrent==i&&inverseResistance==r,"electrical-law");
Energy e=new Energy(new ExactRational(-7,3))+new Energy(new ExactRational(1,3));
Torque t=new Torque(new ExactRational(-7,3))+new Torque(new ExactRational(1,3));
Check(e.BaseValue==new ExactRational(-2,1)&&t.BaseValue==e.BaseValue&&e.ToQuantity()==t.ToQuantity(),"signed-kinds");
Frequency f=new Frequency(new ExactRational(3,2))-new Frequency(new ExactRational(1,2));
RadioactiveActivity a=new RadioactiveActivity(new ExactRational(3,2))-new RadioactiveActivity(new ExactRational(1,2));
Check(f.BaseValue==ExactRational.One&&a.BaseValue==ExactRational.One&&f.ToQuantity()==a.ToQuantity(),"rate-kinds");
PlaneAngle p=new PlaneAngle(new ExactRational(-3,4))+new PlaneAngle(new ExactRational(1,4));
DimensionlessScalar s=new DimensionlessScalar(new ExactRational(-3,4))+new DimensionlessScalar(new ExactRational(1,4));
Check(p.BaseValue==new ExactRational(-1,2)&&p.ToQuantity()==s.ToQuantity(),"angle-scalar");
Quantity q=r.ToQuantity();
Resistance bridged=Resistance.FromQuantity(q,"resistance","independent-compiler-consumer");
Check(bridged==r&&default(Resistance).BaseValue==ExactRational.Zero&&
    default(ElectricCurrent).BaseValue==ExactRational.Zero&&default(Voltage).BaseValue==ExactRational.Zero&&
    default(Energy).BaseValue==ExactRational.Zero&&default(Torque).BaseValue==ExactRational.Zero&&
    default(Frequency).BaseValue==ExactRational.Zero&&default(RadioactiveActivity).BaseValue==ExactRational.Zero&&
    default(PlaneAngle).BaseValue==ExactRational.Zero&&default(DimensionlessScalar).BaseValue==ExactRational.Zero,
    "dynamic-bridge-defaults");
var si=ExactLinearUnitCatalog.SiV1;
var prefix=ExactPrefixUnitCatalog.V1;
Resistance cr=ExactNominalUnitConverter.ResistanceFromUnit(new ExactRational(2,1),prefix,"si.kiloohm");
ElectricCurrent ci=ExactNominalUnitConverter.ElectricCurrentFromUnit(new ExactRational(3,1),prefix,"si.milliampere");
Voltage cv=ExactNominalUnitConverter.VoltageFromUnit(new ExactRational(6000,1),prefix,"si.millivolt");
Energy ce=ExactNominalUnitConverter.EnergyFromUnit(new ExactRational(-2,1),si,"si.kilojoule");
Frequency cf=ExactNominalUnitConverter.FrequencyFromUnit(new ExactRational(3,2),si,"si.kilohertz");
RadioactiveActivity ca=ExactNominalUnitConverter.RadioactiveActivityFromUnit(new ExactRational(7,4),prefix,"si.kilobecquerel");
PlaneAngle cp=ExactNominalUnitConverter.PlaneAngleFromUnit(new ExactRational(-250,1),si,"si.milliradian");
Check(cr.BaseValue==new ExactRational(2000,1)&&ci.BaseValue==new ExactRational(3,1000)&&
    cv==cr*ci&&cv.BaseValue==new ExactRational(6,1)&&
    ce.BaseValue==new ExactRational(-2000,1)&&cf.BaseValue==new ExactRational(1500,1)&&
    ca.BaseValue==new ExactRational(1750,1)&&cp.BaseValue==new ExactRational(-1,4)&&
    ExactNominalUnitConverter.ToUnit(cr,prefix,"si.kiloohm")==new ExactRational(2,1)&&
    ExactNominalUnitConverter.ToUnit(ci,prefix,"si.milliampere")==new ExactRational(3,1)&&
    ExactNominalUnitConverter.ToUnit(cv,prefix,"si.millivolt")==new ExactRational(6000,1)&&
    ExactNominalUnitConverter.ToUnit(ce,si,"si.kilojoule")==new ExactRational(-2,1)&&
    ExactNominalUnitConverter.ToUnit(cf,si,"si.kilohertz")==new ExactRational(3,2)&&
    ExactNominalUnitConverter.ToUnit(ca,prefix,"si.kilobecquerel")==new ExactRational(7,4)&&
    ExactNominalUnitConverter.ToUnit(cp,si,"si.milliradian")==new ExactRational(-250,1),"standard-conversions");
ApproximatePlaneAngle64 approximate=ApproximatePlaneAngle64.FromUnit(180d,"angle.degree");
ApproximateUnitConversion64 presentation=approximate.ToUnit("angle.turn");
Check(Math.Abs(approximate.Radians-3.141592653589793d)<1e-14&&
    Math.Abs(presentation.Value-0.5d)<1e-14&&
    approximate.PolicyId=="math.binary64-bounded-unit-v1"&&
    presentation.PolicyId==approximate.PolicyId&&!presentation.ErrorBoundGuaranteed&&
    !approximate.ErrorBoundGuaranteed&&default(ApproximatePlaneAngle64).Radians==0d,"approximate-policy");
Check(ExactRational.ParseInvariantDecimal("0.1")==new ExactRational(1,10)&&
    ExactBinaryNumber.FromDouble(0.1d)==new ExactRational(3602879701896397L,36028797018963968L)&&
    ExactRational.ParseInvariantDecimal("0.1")!=ExactBinaryNumber.FromDouble(0.1d),"exact-numeric");
""";
string[] positiveIds=["electrical-law","signed-kinds","rate-kinds","angle-scalar",
    "dynamic-bridge-defaults","standard-conversions","approximate-policy","exact-numeric"];
var cases=new (string Id,string? Diagnostic,string Body)[]
{
    ("positive",null,positive),
    ("energy-torque","CS0019","GC.KeepAlive(default(Energy)+default(Torque));"),
    ("frequency-activity","CS0019","GC.KeepAlive(default(Frequency)+default(RadioactiveActivity));"),
    ("angle-scalar","CS0019","GC.KeepAlive(default(PlaneAngle)+default(DimensionlessScalar));"),
    ("resistance-product","CS0019","GC.KeepAlive(default(Resistance)*default(Resistance));"),
    ("wrong-law-result","CS0029","ElectricCurrent value=default(Resistance)*default(ElectricCurrent); GC.KeepAlive(value);"),
    ("implicit-dynamic-to-nominal","CS0029","Resistance value=default(Quantity); GC.KeepAlive(value);"),
    ("implicit-nominal-to-dynamic","CS0029","Quantity value=default(Resistance); GC.KeepAlive(value);"),
    ("implicit-double-to-exact","CS0029","PlaneAngle value=0.1d; GC.KeepAlive(value);"),
    ("implicit-approximate-to-exact","CS0029","PlaneAngle value=default(ApproximatePlaneAngle64); GC.KeepAlive(value);"),
    ("implicit-exact-to-approximate","CS0029","ApproximatePlaneAngle64 value=default(PlaneAngle); GC.KeepAlive(value);")
};
var rows=new List<object>();
const string diagnosticPattern=@"(?m)^.*Program\.cs\((\d+),(\d+)\):\s*error\s+(CS\d{4})\s*:";
foreach(var item in cases)
{
    Write("Program.cs","using dw.quantities;\nusing dw.quantities.standard;\n"+item.Body+"\n");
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
            .Where(x=>x.StartsWith("NOMINAL-POSITIVE|",StringComparison.Ordinal)).ToArray();
        Need(observed.SequenceEqual(positiveIds.Select(x=>"NOMINAL-POSITIVE|"+x+"|PASS"),StringComparer.Ordinal),
            "positive runtime markers\n"+runtime);
        foreach(var marker in observed)Console.WriteLine("MATH-RS671-"+marker);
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
    Console.WriteLine("MATH-RS671-CASE|id="+item.Id+"|diagnostics="+string.Join(",",diagnostics)+"|PASS");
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
    sourceProject=standardProject,sourceHashes=relativeHashes,binaryHashes,consumerLockSha256=lockHash,
    sourceRestore,sourceBuild,positiveIds,cases=rows,lockedRestore=true,auditEnabled=true,
    actualBinaryReferences=true,prototypeRedeclarations=false,productionChanged=false,
    providerAdmission=false,publication=false},new JsonSerializerOptions{WriteIndented=true});
Need(evidence.Length<=1048576,"report bound");
var evidencePath=Path.Combine(root,"compiler-report.json");
File.WriteAllBytes(evidencePath,evidence);
Console.WriteLine("MATH-RS671-COMPILER|positive=8|compileNegatives=10|actualAssemblies=3|sourceLocks=3|consumerLock=1|sourceUnchanged=true|reportSha256="+
    Convert.ToHexStringLower(SHA256.HashData(evidence))+"|artifact="+Path.GetRelativePath(repo,evidencePath).Replace('\\','/')+"|PASS");
