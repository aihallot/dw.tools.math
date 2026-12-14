#:property PublishAot=false
using System.Diagnostics;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text.Json;
using System.Xml.Linq;

if(args is not ["--check"]) throw new ArgumentException("Expected --check.");
const string baseline="38dcf48a5a8dfd8ea97d8d07f9ab2936745734ed";
const string statistics="src/projects/dw.tools.math.statistics/dw.tools.math.statistics.csproj";
const string temporal="src/projects/dw.tools.math.temporal/dw.tools.math.temporal.csproj";
const string zones="src/projects/dw.tools.math.temporal.zones/dw.tools.math.temporal.zones.csproj";
const string scientific="src/projects/dw.tools.math.scientific/dw.tools.math.scientific.csproj";
const string quantities="src/projects/dw.quantities/dw.quantities.csproj";
var root=Path.GetFullPath(".");
static void Need(bool condition,string message)
{
    if(!condition) throw new InvalidDataException("MATH-RS906: "+message);
}
static string Hash(string path)
{
    using var stream=File.OpenRead(path);
    return Convert.ToHexStringLower(SHA256.HashData(stream));
}
string Run(string executable,params string[] arguments)
{
    var info=new ProcessStartInfo(executable){WorkingDirectory=root,UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true};
    info.Environment["DOTNET_CLI_TELEMETRY_OPTOUT"]="1";
    info.Environment["DOTNET_CLI_UI_LANGUAGE"]="en-US";
    foreach(var argument in arguments) info.ArgumentList.Add(argument);
    using var process=Process.Start(info)??throw new InvalidOperationException(executable+" unavailable.");
    var stdout=process.StandardOutput.ReadToEndAsync();
    var stderr=process.StandardError.ReadToEndAsync();
    if(!process.WaitForExit(240000)){process.Kill(entireProcessTree:true);throw new TimeoutException(executable+" "+string.Join(" ",arguments));}
    var output=stdout.GetAwaiter().GetResult();
    var errors=stderr.GetAwaiter().GetResult();
    Need(process.ExitCode==0,executable+" "+string.Join(" ",arguments)+"\n"+output+"\n"+errors);
    return output;
}
void Emit(string kind,object row)=>Console.WriteLine("MATH-RS906-"+kind+"|"+JsonSerializer.Serialize(row));
Need(Run("git","rev-parse","--show-prefix").Trim().Length==0,"repository root required");
var sdk=Run("dotnet","--version").Trim();
Need(Version.TryParse(sdk,out var v)&&v.Major==11&&v.Minor==0&&v.Build>=100&&v.Build<200,"11.0.1xx latestPatch SDK required");
string[] productScope=["src","tests","tools","samples","docs/discovery/qualification","Directory.Build.props","Directory.Build.targets","Directory.Packages.props","NuGet.config","global.json","dw.tools.math.slnx"];
_=Run("git",["diff","--exit-code",baseline,"--",..productScope]);
var tracked=Run("git","ls-files","-z","--","src","tests","tools","samples","docs/discovery/qualification")
    .Split('\0',StringSplitOptions.RemoveEmptyEntries).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();
var projects=tracked.Where(p=>p.EndsWith(".csproj",StringComparison.OrdinalIgnoreCase)).ToArray();
var locks=tracked.Where(p=>Path.GetFileName(p).Equals("packages.lock.json",StringComparison.OrdinalIgnoreCase)).ToArray();
var authority=projects.Concat(locks).Concat(productScope.Where(File.Exists)).Distinct(StringComparer.Ordinal).ToDictionary(p=>p,Hash,StringComparer.Ordinal);
var canonical=projects.ToDictionary(p=>p,p=>p,StringComparer.OrdinalIgnoreCase);
var edges=projects.ToDictionary(p=>p,_=>new HashSet<string>(StringComparer.Ordinal),StringComparer.Ordinal);
var unresolved=new List<string>();
string? Resolve(string owner,string? include)
{
    if(string.IsNullOrWhiteSpace(include)||include.Contains('$')||include.Contains('@')||include.Contains('%')||include.Contains('*')||include.Contains('?')||include.Contains(';'))return null;
    var directory=Path.GetDirectoryName(Path.GetFullPath(owner))!;
    var full=Path.GetFullPath(include.Replace('\\',Path.DirectorySeparatorChar).Replace('/',Path.DirectorySeparatorChar),directory);
    var relative=Path.GetRelativePath(root,full).Replace('\\','/');
    return canonical.GetValueOrDefault(relative);
}
foreach(var project in projects)
{
    var xml=XDocument.Load(project);
    foreach(var item in xml.Descendants().Where(x=>x.Name.LocalName=="ProjectReference"))
    {
        var include=(string?)item.Attribute("Include");
        var target=Resolve(project,include);
        if(target is null)unresolved.Add(project+"|"+(include??"(non-Include item)"));
        else edges[project].Add(target);
    }
    Emit("DECLARED-EDGE",new{project,references=edges[project].Order(StringComparer.Ordinal).ToArray()});
}
foreach(var item in unresolved)Emit("UNRESOLVED-DECLARATION",new{item});
foreach(var project in new[]{statistics,temporal})
{
    using var evaluated=JsonDocument.Parse(Run("dotnet","msbuild",project,"-nologo","-v:quiet","-p:Configuration=Release","-getProperty:TargetFramework,LangVersion","-getItem:ProjectReference"));
    var props=evaluated.RootElement.GetProperty("Properties");
    Need(props.GetProperty("TargetFramework").GetString()=="net11.0"&&props.GetProperty("LangVersion").GetString()=="15.0","evaluated target "+project);
    var items=evaluated.RootElement.GetProperty("Items").GetProperty("ProjectReference").EnumerateArray()
        .Select(item=>Resolve(project,item.GetProperty("Identity").GetString())??throw new InvalidDataException("Unresolved evaluated reference "+project)).ToArray();
    Need(edges[project].SetEquals(items)&&edges[project].SetEquals(new[]{quantities}),"pinned direct references differ: "+project);
    Emit("EVALUATED-EDGE",new{project,references=items});
}
HashSet<string> Reach(string start)
{
    var visited=new HashSet<string>(StringComparer.Ordinal);
    var pending=new Stack<string>();
    pending.Push(start);
    while(pending.TryPop(out var item))
        if(visited.Add(item))foreach(var target in edges[item])pending.Push(target);
    return visited;
}
Need(!Reach(temporal).Contains(statistics),"resolved graph would cycle");
var affected=projects.Where(p=>Reach(p).Contains(statistics)).ToArray();
var affectedDirectories=affected.Select(p=>Path.GetDirectoryName(p)!.Replace('\\','/')).ToHashSet(StringComparer.Ordinal);
foreach(var project in affected)Emit("REVERSE-CANDIDATE",new{project,direct=edges[project].Contains(statistics),existingTemporal=Reach(project).Contains(temporal)});
int lockCandidates=0;
foreach(var path in locks)
{
    using var document=JsonDocument.Parse(File.ReadAllText(path));
    var hits=new List<string>();
    foreach(var framework in document.RootElement.GetProperty("dependencies").EnumerateObject())
        foreach(var dependency in framework.Value.EnumerateObject())
            if(dependency.Name.Equals("dw.tools.math.statistics",StringComparison.OrdinalIgnoreCase)||dependency.Name.Equals("dw.tools.math.temporal",StringComparison.OrdinalIgnoreCase))
                hits.Add(framework.Name+"|"+dependency.Name+"|"+dependency.Value.GetProperty("type").GetString());
    bool candidate=affectedDirectories.Contains(Path.GetDirectoryName(path)!.Replace('\\','/'));
    if(candidate||hits.Count!=0)
    {
        if(candidate)lockCandidates++;
        Emit("LOCK",new{path,sha256=authority[path],reverseGraphCandidate=candidate,hits});
    }
}
foreach(var project in new[]{temporal,zones,statistics,scientific})
{
    var output=Run("dotnet","build",project,"-c","Release","--no-incremental","-p:RestoreLockedMode=true","-p:NuGetAudit=true","-p:NuGetAuditMode=all","-p:NuGetAuditLevel=low","-warnaserror");
    Console.WriteLine(output);
}
var observed=new Dictionary<string,string[]>(StringComparer.Ordinal);
foreach(var project in new[]{temporal,zones,statistics,scientific})
{
    var name=Path.GetFileNameWithoutExtension(project);
    var path=Path.Combine("build","artifacts","bin",name,"Release","net11.0",name+".dll");
    using var stream=File.OpenRead(path);
    using var pe=new PEReader(stream);
    var metadata=pe.GetMetadataReader();
    Need(metadata.GetString(metadata.GetAssemblyDefinition().Name)==name,"assembly identity "+name);
    int publicTypes=0;
    foreach(var handle in metadata.TypeDefinitions)
    {
        var type=metadata.GetTypeDefinition(handle);
        if((type.Attributes&TypeAttributes.VisibilityMask)!=TypeAttributes.Public)continue;
        var full=metadata.GetString(type.Namespace)+"."+metadata.GetString(type.Name);
        var methods=type.GetMethods().Select(h=>metadata.GetMethodDefinition(h))
            .Where(m=>(m.Attributes&MethodAttributes.MemberAccessMask)==MethodAttributes.Public)
            .Select(m=>metadata.GetString(m.Name)).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();
        Need(observed.TryAdd(full,methods),"duplicate public type "+full);
        publicTypes++;
    }
    var references=metadata.AssemblyReferences.Select(h=>metadata.GetString(metadata.GetAssemblyReference(h).Name)).Order(StringComparer.Ordinal).ToArray();
    Emit("ASSEMBLY",new{name,path=path.Replace('\\','/'),sha256=Hash(path),publicTypes,references});
}
(string Type,string? Method)[] retained=[
    ("Dw.Tools.Math.Temporal.CivilDate",null),
    ("Dw.Tools.Math.Temporal.TemporalInstant",null),
    ("Dw.Tools.Math.Temporal.InstantInterval","Contains"),
    ("Dw.Tools.Math.Temporal.Zones.VersionedZoneSource","MapLocal"),
    ("Dw.Tools.Math.Temporal.Zones.ZoneLocalMapping","Resolve"),
    ("Dw.Tools.Math.Temporal.Zones.ZonedTemporalValue",null),
    ("Dw.Tools.Math.Statistics.DescriptiveStatistics64","Analyze"),
    ("Dw.Tools.Math.Statistics.FiniteDescriptiveStatistics64",null),
    ("Dw.Tools.Math.Scientific.BoundedDatedFinancialMath64",null),
    ("Dw.Tools.Math.Scientific.FiniteUniformSeries64",null)];
foreach(var witness in retained)
{
    Need(observed.TryGetValue(witness.Type,out var methods)&&(witness.Method is null||methods.Contains(witness.Method,StringComparer.Ordinal)),"missing compiled reuse witness "+witness.Type);
    Emit("RETAINED",new{type=witness.Type,method=witness.Method});
}
string[] proposed=["FinancialDayCountConvention","FinancialDayCountOperations","ZonedCalendarWindow","ZonedCalendarWindowOperations","WindowedSeriesSample64","WindowedSeriesBucket64","WindowedSeriesResult64","WindowedSeriesOperations64"];
foreach(var name in proposed)
{
    var matches=observed.Keys.Where(t=>t.EndsWith("."+name,StringComparison.Ordinal)).ToArray();
    Need(matches.Length==0,"proposed public name is already present; refine RED: "+name);
    Emit("ABSENT-PROPOSED-NAME",new{name});
}
Need(authority.All(pair=>Hash(pair.Key)==pair.Value),"project/lock authority changed");
_=Run("git",["diff","--exit-code",baseline,"--",..productScope]);
Emit("SUMMARY",new{baseline,sdk,projectCount=projects.Length,lockCount=locks.Length,unresolvedDeclarations=unresolved.Count,reverseCandidates=affected.Length,lockCandidates,assemblies=4,retained=retained.Length,absentProposedNames=proposed.Length,sourceUnchanged=true,scope="declared project edges and tracked lock identities; evaluated direct endpoints only; public top-level binary names only; not a universal semantic absence or future restore result",outcome="PASS"});
