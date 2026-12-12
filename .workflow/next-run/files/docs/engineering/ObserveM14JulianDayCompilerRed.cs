#:property PublishAot=false
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Xml.Linq;

if(args is not ["--check"])throw new ArgumentException("Expected --check.");
const string sdkBaseline="11.0.100";
const string scientificProject="src/projects/dw.tools.math.scientific/dw.tools.math.scientific.csproj";
const string temporalProject="src/projects/dw.tools.math.temporal/dw.tools.math.temporal.csproj";
var repo=Path.GetFullPath(".");
var root=Path.Combine(repo,"build","artifacts","m14-rs818-julian-day-red-compiler-"+Guid.NewGuid().ToString("N")[..12]);
Directory.CreateDirectory(root);
void Need(bool condition,string reason)
{
    if(!condition)throw new InvalidDataException("MATH-RS818: "+reason);
}
string Hash(string path)=>Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(path)));
void Write(string name,string value)=>File.WriteAllText(Path.Combine(root,name),value);
string[] assemblies=["dw.quantities","dw.tools.math.scientific","dw.tools.math.temporal"];
string[] policyFiles=["global.json","Directory.Build.props","Directory.Packages.props","NuGet.config","dw.tools.math.slnx","tests/projects/dw.tools.math.temporal.tests/packages.lock.json"];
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

string sdk=Require(repo,"--version").Trim();
Need(Version.TryParse(sdk,out var parsed)&&parsed.Major==11&&parsed.Minor==0&&parsed.Build>=100&&parsed.Build<200,"source SDK must match 11.0.1xx latestPatch policy");
Need(File.Exists(Path.Combine(repo,temporalProject))&&File.Exists(Path.Combine(repo,"tests/projects/dw.tools.math.temporal.tests/packages.lock.json")),"delivered temporal project and test lock required");
Need(File.ReadAllText(Path.Combine(repo,"dw.tools.math.slnx")).Contains(temporalProject,StringComparison.Ordinal),"temporal solution registration missing");
var sourceRestore=Require(repo,"restore",scientificProject,"--configfile","NuGet.config",
    "--locked-mode","-p:NuGetAudit=true","-p:NuGetAuditMode=all","-warnaserror");
var sourceBuild=Require(repo,"build",scientificProject,"-c","Release","--no-restore","--no-incremental","-warnaserror");
sourceRestore+="\n"+Require(repo,"restore",temporalProject,"--configfile","NuGet.config",
    "--locked-mode","-p:NuGetAudit=true","-p:NuGetAuditMode=all","-p:NuGetAuditLevel=low","-warnaserror");
sourceBuild+="\n"+Require(repo,"build",temporalProject,"-c","Release","--no-restore","--no-incremental","-warnaserror");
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
    Console.WriteLine("MATH-RS818-ASSEMBLY|name="+name+"|sha256="+hash+"|PASS");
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
    Console.WriteLine("TEMPORAL-POSITIVE|"+id+"|PASS");
}
static bool Scalar(ExactRational value,long n,long d)=>value.Numerator==n&&value.Denominator==d;
const string scale="uniform-unix-seconds-v1";
Check(Scalar(ExactRationalBudget.Add(new ExactRational(4881175,2),new ExactRational(-4881175,2),4096),0,1),"substrate-jd-epoch-displacement");
Check(Scalar(ExactRationalBudget.Add(new ExactRational(40587,1),new ExactRational(-40587,1),4096),0,1),"substrate-mjd-epoch-displacement");
var jdNoonDisplacement=ExactRationalBudget.Add(new ExactRational(2440588,1),new ExactRational(-4881175,2),4096);
Check(Scalar(jdNoonDisplacement,1,2)&&Scalar(ExactRationalBudget.Multiply(jdNoonDisplacement,new ExactRational(86400,1),4096),43200,1),"substrate-jd-noon");
var mjdHalfBefore=ExactRationalBudget.Add(new ExactRational(81173,2),new ExactRational(-40587,1),4096);
Check(Scalar(mjdHalfBefore,-1,2)&&Scalar(ExactRationalBudget.Multiply(mjdHalfBefore,new ExactRational(86400,1),4096),-43200,1),"substrate-mjd-negative-half-day");
var referenceDisplacement=ExactRationalBudget.Add(new ExactRational(2451545,1),new ExactRational(-4881175,2),4096);
Check(Scalar(ExactRationalBudget.Multiply(referenceDisplacement,new ExactRational(86400,1),4096),946728000,1),"substrate-2000-noon");
Check(Scalar(ExactRationalBudget.Add(new ExactRational(4881175,2),new ExactRational(-40587,1),4096),4800001,2),"substrate-jd-mjd-origin-shift");
Check(Scalar(ExactRationalBudget.Multiply(new ExactRational(1,7),new ExactRational(86400,1),4096),86400,7),"substrate-nondecimal-day-fraction");
var label=new OffsetCivilDateTime(new CivilDateTime(new CivilDate(2000,1,1),new CivilTime(new ExactRational(43200,1))),new FixedUtcOffset(0));
Check(Scalar(label.ToInstant(scale).EpochSeconds,946728000,1),"core-gregorian-noon");
var signed=new TemporalInstant(scale,new ExactRational(-1,7));
Check(Scalar(signed.EpochSeconds,-1,7),"core-signed-rational-instant");
var large=new TemporalInstant(scale,new ExactRational(System.Numerics.BigInteger.One<<2047,1));
Check(large.EpochSeconds.Numerator.GetBitLength()==2048,"core-admitted-noncivil-coordinate");
bool resourceRefused=false,scaleRefused=false;
try { _=new TemporalInstant(scale,new ExactRational(System.Numerics.BigInteger.One<<2048,1)); } catch(ArithmeticException) { resourceRefused=true; }
try { _=new TemporalInstant("tt",ExactRational.Zero); } catch(ArgumentException) { scaleRefused=true; }
Check(resourceRefused&&scaleRefused,"core-resource-and-scale-refusals");
""";
string[] positiveIds=["substrate-jd-epoch-displacement","substrate-mjd-epoch-displacement","substrate-jd-noon","substrate-mjd-negative-half-day","substrate-2000-noon","substrate-jd-mjd-origin-shift","substrate-nondecimal-day-fraction","core-gregorian-noon","core-signed-rational-instant","core-admitted-noncivil-coordinate","core-resource-and-scale-refusals"];
var cases=new (string Id,string? Diagnostic,string Body)[]
{
    ("positive",null,positive),
    ("missing-julian-day-facade","CS0246","GC.KeepAlive(typeof(JulianDayConversions));"),
    ("untyped-julian-day-to-instant","CS0029","TemporalInstant value=new ExactRational(4881175,2); GC.KeepAlive(value);"),
    ("instant-to-untyped-day","CS0029","ExactRational value=new TemporalInstant(TemporalInstant.UniformUnixSecondsScaleId,ExactRational.Zero); GC.KeepAlive(value);"),
    ("civil-label-to-instant","CS0029","TemporalInstant value=new CivilDateTime(new CivilDate(2000,1,1),new CivilTime(ExactRational.Zero)); GC.KeepAlive(value);"),
};
var rows=new List<string>();
const string diagnosticPattern=@"(?m)^.*Program\.cs\((\d+),(\d+)\):\s*error\s+(CS\d{4})\s*:";
foreach(var item in cases)
{
    Write("Program.cs","using dw.quantities;\nusing Dw.Tools.Math.Scientific;\nusing Dw.Tools.Math.Temporal;\n"+item.Body+"\n");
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
            .Where(x=>x.StartsWith("TEMPORAL-POSITIVE|",StringComparison.Ordinal)).ToArray();
        Need(observed.SequenceEqual(positiveIds.Select(x=>"TEMPORAL-POSITIVE|"+x+"|PASS"),StringComparer.Ordinal),
            "positive runtime markers\n"+runtime);
        foreach(var marker in observed)Console.WriteLine("MATH-RS818-"+marker);
    }
    else
    {
        var errorLines=build.Output.Split('\n')
            .Where(line=>Regex.IsMatch(line,@"(?:^|\s|:)error\s*(?:[A-Z]+\d+\s*:|:)")).ToArray();
        Need(build.Exit!=0&&diagnostics.SequenceEqual(new[]{item.Diagnostic},StringComparer.Ordinal)&&
            locations.Length==1&&locations[0].Line=="4"&&locations[0].Code==item.Diagnostic&&
            errorLines.Length>0&&errorLines.All(line=>Regex.IsMatch(line,diagnosticPattern)),
            "unexpected negative compiler result "+item.Id+"\n"+build.Output);
    }
    rows.Add("case="+item.Id+"\nexpectedDiagnostic="+item.Diagnostic+"\nbody="+item.Body+
        "\nexit="+build.Exit+"\ndiagnostics="+string.Join(",",diagnostics)+
        "\nlocations="+string.Join(";",locations.Select(x=>x.Line+":"+x.Column+":"+x.Code))+
        "\nbuildOutput:\n"+build.Output+"\nruntimeOutput:\n"+runtime);
    Console.WriteLine("MATH-RS818-CASE|id="+item.Id+"|diagnostics="+string.Join(",",diagnostics)+"|PASS");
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
var evidenceLines=new List<string>
{
    "schemaVersion=1","sdkBaseline="+sdkBaseline,"sdk="+sdk,"tfm=net11.0","language=15.0",
    "sourceProjects="+scientificProject+";"+temporalProject,"consumerLockSha256="+lockHash,
    "lockedRestore=true","auditEnabled=true","actualBinaryReferences=true","prototypeRedeclarations=false",
    "productionChanged=false","representationRedObservation=true","providerAdmission=false","publication=false",
    "sourceRestore:\n"+sourceRestore,"sourceBuild:\n"+sourceBuild
};
foreach(var pair in sourceHashes.OrderBy(x=>x.Key,StringComparer.Ordinal))
    evidenceLines.Add("source="+Path.GetRelativePath(repo,pair.Key).Replace('\\','/')+"|sha256="+pair.Value);
foreach(var pair in binaryHashes.OrderBy(x=>x.Key,StringComparer.Ordinal))
    evidenceLines.Add("assembly="+pair.Key+"|sha256="+pair.Value);
evidenceLines.AddRange(rows);
string evidence=string.Join("\n",evidenceLines)+"\n";
var evidencePath=Path.Combine(root,"compiler-report.txt");
Need(System.Text.Encoding.UTF8.GetByteCount(evidence)<=2097152,"report bound");
File.WriteAllText(evidencePath,evidence,new System.Text.UTF8Encoding(false));
Console.WriteLine("MATH-RS818-JULIAN-DAY-RED-COMPILER|positive=11|compileNegatives=4|actualAssemblies=3|sourceLocks=3|consumerLock=1|sourceUnchanged=true|reportSha256="+Hash(evidencePath)+"|artifact="+Path.GetRelativePath(repo,evidencePath).Replace('\\','/')+"|PASS");
