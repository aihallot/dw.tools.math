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
var root=Path.Combine(repo,"build","artifacts","m14-rs806-compiler-"+Guid.NewGuid().ToString("N")[..12]);
Directory.CreateDirectory(root);
void Need(bool condition,string reason)
{
    if(!condition)throw new InvalidDataException("MATH-RS806: "+reason);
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
    Console.WriteLine("MATH-RS806-ASSEMBLY|name="+name+"|sha256="+hash+"|PASS");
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
var third=new ExactRational(1,3);
var negative=ExactRationalBudget.Multiply(third,new ExactRational(-1,1),4096);
Check(negative==new ExactRational(-1,3)&&ExactRationalBudget.Add(third,new ExactRational(1,6),4096)==new ExactRational(1,2),"exact-signed-arithmetic");
var duration=new Duration(third);
Check(duration.BaseValue==third&&default(Duration).BaseValue==ExactRational.Zero,"physical-duration");
bool refused=false;
try { _=new Duration(negative); }
catch(ArgumentOutOfRangeException) { refused=true; }
Check(refused,"physical-negative-refused");
var speed=ExactKinematics.AverageSpeed(new Distance(new ExactRational(2,1)),new Duration(new ExactRational(3,1)));
Check(speed.BaseValue==new ExactRational(2,3),"retained-kinematics");
var signed=new SignedElapsedDuration(new ExactRational(-1,3));
var half=new SignedElapsedDuration(new ExactRational(1,2));
Check(signed.Seconds==new ExactRational(-1,3)&&signed.Add(half).Seconds==new ExactRational(1,6)&&
    signed.Subtract(half).Seconds==new ExactRational(-5,6)&&default(SignedElapsedDuration).Seconds==ExactRational.Zero&&
    signed.CompareTo(half)<0,"temporal-signed-exact");
var origin=new TemporalInstant(TemporalInstant.UniformUnixSecondsScaleId,ExactRational.Zero);
var shifted=origin.Add(signed);
Check(origin.ScaleId=="uniform-unix-seconds-v1"&&shifted.EpochSeconds==new ExactRational(-1,3)&&
    origin.DifferenceFrom(shifted).Seconds==new ExactRational(1,3)&&shifted.DifferenceFrom(origin)==signed&&
    shifted.CompareTo(origin)<0&&shifted.Add(new SignedElapsedDuration(new ExactRational(1,3)))==origin,
    "temporal-instant-difference");
var elapsedType=typeof(SignedElapsedDuration);
var instantType=typeof(TemporalInstant);
Check(elapsedType.IsValueType&&elapsedType.IsDefined(typeof(System.Runtime.CompilerServices.IsReadOnlyAttribute),false)&&
    instantType.IsClass&&instantType.IsSealed&&elapsedType.GetProperty("Seconds")?.CanWrite==false&&
    instantType.GetProperty("EpochSeconds")?.CanWrite==false&&instantType.GetProperty("ScaleId")?.CanWrite==false,
    "temporal-compiled-shapes");
var local=new CivilDateTime(new CivilDate(1970,1,1),new CivilTime(third));
var offset=new FixedUtcOffset(1);
var offsetLocal=new OffsetCivilDateTime(local,offset);
var projected=offsetLocal.ToInstant("uniform-unix-seconds-v1");
Check(projected.EpochSeconds==new ExactRational(-2,3)&&
    OffsetCivilDateTime.FromInstant(projected,offset)==offsetLocal&&local.Time.SecondsOfDay==third,
    "civil-offset-exact");
var nextMonth=new CalendarPeriod(1,0).ApplyTo(new CivilDate(2024,1,31),MonthEndPolicy.Clamp);
var birthday=new CivilDate(2000,2,29);
var asOf=new CivilDate(2023,2,28);
var week=GregorianCalendarOperations.GetIsoWeekDate(new CivilDate(2021,1,1));
Check(nextMonth==new CivilDate(2024,2,29)&&
    GregorianCalendarOperations.CompletedYears(birthday,asOf,LeapBirthdayPolicy.February28)==23&&
    GregorianCalendarOperations.CompletedYears(birthday,asOf,LeapBirthdayPolicy.March1)==22&&
    week.IsValid&&week.WeekYear==2020&&week.Week==53&&week.Weekday==5,
    "calendar-policy-week");
var end=new TemporalInstant("uniform-unix-seconds-v1",new ExactRational(4,1));
var insideStart=new TemporalInstant("uniform-unix-seconds-v1",ExactRational.One);
var insideEnd=new TemporalInstant("uniform-unix-seconds-v1",new ExactRational(3,1));
var interval=new InstantInterval(origin,end);
IReadOnlyList<InstantInterval> remainder=interval.Difference(new InstantInterval(insideStart,insideEnd));
Check(interval.Contains(origin)&&!interval.Contains(end)&&remainder.Count==2&&
    remainder[0]==new InstantInterval(origin,insideStart)&&remainder[1]==new InstantInterval(insideEnd,end),
    "interval-typed-result");
Duration physical=PhysicalDurationBridge.ToPhysicalDuration(new SignedElapsedDuration(third));
SignedElapsedDuration roundTrip=PhysicalDurationBridge.FromPhysicalDuration(physical);
bool bridgeRefused=false;
try { _=PhysicalDurationBridge.ToPhysicalDuration(signed); }
catch(ArgumentOutOfRangeException) { bridgeRefused=true; }
Check(physical.BaseValue==third&&roundTrip.Seconds==third&&bridgeRefused,"explicit-physical-bridge");
Type[] expectedTypes=[typeof(SignedElapsedDuration),typeof(TemporalInstant),typeof(CivilDate),
    typeof(CivilTime),typeof(CivilDateTime),typeof(FixedUtcOffset),typeof(OffsetCivilDateTime),
    typeof(CalendarPeriod),typeof(MonthEndPolicy),typeof(LeapBirthdayPolicy),typeof(IsoWeekDate),
    typeof(GregorianCalendarOperations),typeof(InstantInterval),typeof(PhysicalDurationBridge)];
var exported=instantType.Assembly.GetExportedTypes().OrderBy(x=>x.FullName,StringComparer.Ordinal).ToArray();
Check(exported.SequenceEqual(expectedTypes.OrderBy(x=>x.FullName,StringComparer.Ordinal))&&
    expectedTypes.All(x=>x.GetProperties().All(p=>!p.CanWrite))&&
    expectedTypes.All(x=>!x.GetMethods(System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Static|
        System.Reflection.BindingFlags.DeclaredOnly).Any(m=>m.Name is "op_Implicit" or "op_Explicit"))&&
    typeof(InstantInterval).IsSealed&&typeof(CivilDateTime).IsSealed&&typeof(OffsetCivilDateTime).IsSealed,
    "complete-public-kind-inventory");
""";
string[] positiveIds=["exact-signed-arithmetic","physical-duration","physical-negative-refused","retained-kinematics","temporal-signed-exact","temporal-instant-difference","temporal-compiled-shapes","civil-offset-exact","calendar-policy-week","interval-typed-result","explicit-physical-bridge","complete-public-kind-inventory"];
var cases=new (string Id,string? Diagnostic,string Body)[]
{
    ("positive",null,positive),
    ("rational-to-physical-duration","CS0029","Duration value=new ExactRational(-1,3); GC.KeepAlive(value);"),
    ("physical-duration-to-rational","CS0029","ExactRational value=default(Duration); GC.KeepAlive(value);"),
    ("physical-duration-add","CS0019","GC.KeepAlive(default(Duration)+default(Duration));"),
    ("physical-to-signed-elapsed","CS0029","SignedElapsedDuration value=default(Duration); GC.KeepAlive(value);"),
    ("signed-elapsed-to-physical","CS0029","Duration value=default(SignedElapsedDuration); GC.KeepAlive(value);"),
    ("rational-to-signed-elapsed","CS0029","SignedElapsedDuration value=ExactRational.One; GC.KeepAlive(value);"),
    ("signed-elapsed-to-rational","CS0029","ExactRational value=default(SignedElapsedDuration); GC.KeepAlive(value);"),
    ("signed-elapsed-to-quantity","CS0029","Quantity value=default(SignedElapsedDuration); GC.KeepAlive(value);"),
    ("quantity-to-signed-elapsed","CS0029","SignedElapsedDuration value=default(Quantity); GC.KeepAlive(value);"),
    ("elapsed-to-instant","CS0029","TemporalInstant value=default(SignedElapsedDuration); GC.KeepAlive(value);"),
    ("instant-to-elapsed","CS0029","SignedElapsedDuration value=new TemporalInstant(\"uniform-unix-seconds-v1\",ExactRational.Zero); GC.KeepAlive(value);"),
    ("signed-as-physical-kinematics","CS1503","GC.KeepAlive(ExactKinematics.AverageSpeed(new Distance(ExactRational.One),default(SignedElapsedDuration)));"),
    ("elapsed-plus-elapsed-operator","CS0019","GC.KeepAlive(default(SignedElapsedDuration)+default(SignedElapsedDuration));"),
    ("elapsed-seconds-setter","CS0200","var value=default(SignedElapsedDuration); value.Seconds=ExactRational.One; GC.KeepAlive(value);"),
    ("instant-seconds-setter","CS0200","var value=new TemporalInstant(\"uniform-unix-seconds-v1\",ExactRational.Zero); value.EpochSeconds=ExactRational.One; GC.KeepAlive(value);"),
    ("instant-scale-setter","CS0200","var value=new TemporalInstant(\"uniform-unix-seconds-v1\",ExactRational.Zero); value.ScaleId=\"tai\"; GC.KeepAlive(value);"),
    ("instant-with-mutation","CS0200","var value=new TemporalInstant(\"uniform-unix-seconds-v1\",ExactRational.Zero); GC.KeepAlive(value with { EpochSeconds=ExactRational.One });"),
    ("instant-plus-instant-operator","CS0019","var value=new TemporalInstant(\"uniform-unix-seconds-v1\",ExactRational.Zero); GC.KeepAlive(value+value);"),
    ("instant-as-add-duration","CS1503","var value=new TemporalInstant(\"uniform-unix-seconds-v1\",ExactRational.Zero); GC.KeepAlive(value.Add(value));"),
    ("civil-date-to-instant","CS0029","TemporalInstant value=new CivilDate(2024,1,1); GC.KeepAlive(value);"),
    ("local-civil-to-instant","CS0029","TemporalInstant value=new CivilDateTime(new CivilDate(2024,1,1),new CivilTime(ExactRational.Zero)); GC.KeepAlive(value);"),
    ("offset-civil-to-instant","CS0029","TemporalInstant value=new OffsetCivilDateTime(new CivilDateTime(new CivilDate(2024,1,1),new CivilTime(ExactRational.Zero)),default); GC.KeepAlive(value);"),
    ("offset-projection-without-scale","CS7036","var value=new OffsetCivilDateTime(new CivilDateTime(new CivilDate(2024,1,1),new CivilTime(ExactRational.Zero)),default); GC.KeepAlive(value.ToInstant());"),
    ("civil-day-to-elapsed","CS0029","SignedElapsedDuration value=new CivilDate(2024,1,1).AddDays(1); GC.KeepAlive(value);"),
    ("calendar-month-to-elapsed","CS0029","SignedElapsedDuration value=new CalendarPeriod(1,0); GC.KeepAlive(value);"),
    ("calendar-month-to-rational","CS0029","ExactRational value=new CalendarPeriod(1,0); GC.KeepAlive(value);"),
    ("calendar-month-without-policy","CS7036","GC.KeepAlive(new CalendarPeriod(1,0).ApplyTo(new CivilDate(2024,1,31)));"),
    ("age-without-leap-policy","CS7036","GC.KeepAlive(GregorianCalendarOperations.CompletedYears(new CivilDate(2000,2,29),new CivilDate(2023,2,28)));"),
    ("bcl-date-to-civil","CS0029","CivilDate value=new DateOnly(2024,1,1); GC.KeepAlive(value);"),
    ("bcl-duration-to-elapsed","CS0029","SignedElapsedDuration value=TimeSpan.FromDays(1); GC.KeepAlive(value);"),
    ("bcl-offset-to-fixed-offset","CS0029","FixedUtcOffset value=TimeSpan.Zero; GC.KeepAlive(value);"),
    ("civil-time-seconds-setter","CS0200","var value=new CivilTime(ExactRational.Zero); value.SecondsOfDay=ExactRational.One; GC.KeepAlive(value);"),
    ("calendar-months-setter","CS0200","var value=new CalendarPeriod(1,0); value.Months=2; GC.KeepAlive(value);"),
    ("interval-civil-start","CS1503","GC.KeepAlive(new InstantInterval(new CivilDate(2024,1,1),new TemporalInstant(\"uniform-unix-seconds-v1\",ExactRational.Zero)));"),
    ("interval-start-setter","CS0200","var instant=new TemporalInstant(\"uniform-unix-seconds-v1\",ExactRational.Zero); var value=new InstantInterval(instant,instant); value.Start=instant; GC.KeepAlive(value);"),
    ("calendar-period-physical-bridge","CS1503","GC.KeepAlive(PhysicalDurationBridge.ToPhysicalDuration(new CalendarPeriod(1,0)));"),
    ("interval-to-elapsed","CS0029","var instant=new TemporalInstant(\"uniform-unix-seconds-v1\",ExactRational.Zero); SignedElapsedDuration value=new InstantInterval(instant,instant); GC.KeepAlive(value);")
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
        foreach(var marker in observed)Console.WriteLine("MATH-RS806-"+marker);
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
    Console.WriteLine("MATH-RS806-CASE|id="+item.Id+"|diagnostics="+string.Join(",",diagnostics)+"|PASS");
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
    "productionChanged=false","temporalKindContracts=true","providerAdmission=false","publication=false",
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
Console.WriteLine("MATH-RS806-TEMPORAL-COMPILER|positive=12|compileNegatives=37|actualAssemblies=3|sourceLocks=3|consumerLock=1|sourceUnchanged=true|reportSha256="+Hash(evidencePath)+"|artifact="+Path.GetRelativePath(repo,evidencePath).Replace('\\','/')+"|PASS");
