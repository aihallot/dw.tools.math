#:property PublishAot=false
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Xml.Linq;

if(args is not ["--check"])throw new ArgumentException("Expected --check.");
const string sdkBaseline="11.0.100";
const string zoneProject="src/projects/dw.tools.math.temporal.zones/dw.tools.math.temporal.zones.csproj";
var repo=Path.GetFullPath(".");
var root=Path.Combine(repo,"build","artifacts","m14-rs850-zone-source-compiler-"+Guid.NewGuid().ToString("N")[..12]);
Directory.CreateDirectory(root);
void Need(bool condition,string reason)
{
    if(!condition)throw new InvalidDataException("MATH-RS850: "+reason);
}
string Hash(string path)=>Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(path)));
void Write(string name,string value)=>File.WriteAllText(Path.Combine(root,name),value);
string[] assemblies=["dw.quantities","dw.tools.math.temporal","dw.tools.math.temporal.zones"];
string[] policyFiles=["global.json","Directory.Build.props","Directory.Packages.props","NuGet.config","dw.tools.math.slnx","tests/projects/dw.tools.math.temporal.tests/packages.lock.json","tests/projects/dw.tools.math.temporal.zones.tests/packages.lock.json"];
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
Need(File.Exists(Path.Combine(repo,zoneProject))&&File.Exists(Path.Combine(repo,"tests/projects/dw.tools.math.temporal.tests/packages.lock.json")),"delivered temporal project and test lock required");
Need(File.ReadAllText(Path.Combine(repo,"dw.tools.math.slnx")).Contains(zoneProject,StringComparison.Ordinal),"temporal solution registration missing");
Need(File.Exists(Path.Combine(repo,"tests/projects/dw.tools.math.temporal.zones.tests/dw.tools.math.temporal.zones.tests.csproj")) &&
    File.ReadAllText(Path.Combine(repo,"dw.tools.math.slnx")).Contains("tests/projects/dw.tools.math.temporal.zones.tests/dw.tools.math.temporal.zones.tests.csproj",StringComparison.Ordinal),
    "delivered zone test project registration missing");
Need(Hash(Path.Combine(repo,"src/projects/dw.tools.math.temporal.zones/packages.lock.json"))=="78b00651f21caf16f8dc4c4e9b1495661d6391331d0db163ef11047274071a88" &&
    Hash(Path.Combine(repo,"tests/projects/dw.tools.math.temporal.zones.tests/packages.lock.json"))=="c70fad535b9e0aa9a2b5b4a79fef07a67a7e5ace9d7560454022c4be876af344",
    "RS848 exact delivered locks differ");
var sourceRestore=Require(repo,"restore",zoneProject,"--configfile","NuGet.config",
    "--locked-mode","-p:NuGetAudit=true","-p:NuGetAuditMode=all","-p:NuGetAuditLevel=low","-warnaserror");
var sourceBuild=Require(repo,"build",zoneProject,"-c","Release","--no-restore","--no-incremental","-warnaserror");
var providerAsset=Path.Combine(root,"packages","nodatime","3.3.7","lib","net8.0","NodaTime.dll");
const string providerHash="65ac20e37ed7c2dcd058588ffa36d50ad26ea22a25eb46c416f7b7a6021867ac";
Need(File.Exists(providerAsset)&&Hash(providerAsset)==providerHash,"exact restored provider binary");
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
    Console.WriteLine("MATH-RS850-ASSEMBLY|name="+name+"|sha256="+hash+"|PASS");
}

File.Copy(providerAsset,Path.Combine(referenceRoot,"NodaTime.dll"));
Need(Hash(Path.Combine(referenceRoot,"NodaTime.dll"))==providerHash,"provider copy identity");

// Independent consumer: real rebuilt Math binaries and exact provider dependency,
// no linked source, no redeclared types, no consumer package resolution.
string[] references=[..assemblies,"NodaTime"];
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
        references.Select(name=>new XElement("Reference",new XAttribute("Include",name),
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
var exact=new TemporalInstant(scale,new ExactRational(-1,1000000000));
var projected=OffsetCivilDateTime.FromInstant(exact,new FixedUtcOffset(0));
Check(projected.LocalDateTime.Date==new CivilDate(1969,12,31)&&Scalar(projected.LocalDateTime.Time.SecondsOfDay,86399999999999L,1000000000)&&projected.ToInstant(scale)==exact,"retained-negative-nanosecond");
var secondOffset=new FixedUtcOffset(561);
var label=new OffsetCivilDateTime(new CivilDateTime(new CivilDate(1970,1,1),new CivilTime(new ExactRational(561,1))),secondOffset);
Check(secondOffset.Seconds==561&&Scalar(label.ToInstant(scale).EpochSeconds,0,1),"retained-second-offset");
var zeroLabel=OffsetCivilDateTime.FromInstant(label.ToInstant(scale),new FixedUtcOffset(0));
Check(zeroLabel!=label&&zeroLabel.ToInstant(scale)==label.ToInstant(scale),"retained-representation-identity");
var third=new TemporalInstant(scale,new ExactRational(1,3));
Check(OffsetCivilDateTime.FromInstant(third,new FixedUtcOffset(0)).ToInstant(scale)==third,"core-retains-non-nanosecond-rational");
var boundary=new OffsetCivilDateTime(new CivilDateTime(new CivilDate(1,1,1),new CivilTime(ExactRational.Zero)),new FixedUtcOffset(3600)).ToInstant(scale);
Check(Scalar(boundary.EpochSeconds,-62135600400L,1),"core-retains-wider-instant-range");
var core=typeof(TemporalInstant).Assembly;
Check(core.GetExportedTypes().Length==24&&!core.GetExportedTypes().Any(t=>t.Namespace=="Dw.Tools.Math.Temporal.Zones")&&
    !core.GetReferencedAssemblies().Any(r=>r.Name=="NodaTime"||r.Name=="dw.tools.math.temporal.zones"),"retained-core-assembly-boundary");

var rules=new ZoneRulesetIdentity("synthetic-zone-v1","A",new string('a',64));
var duplicate=new ZoneRulesetIdentity("synthetic-zone-v1","A",new string('a',64));
var changed=new ZoneRulesetIdentity("synthetic-zone-v1","A",new string('b',64));
Check(rules==duplicate&&rules!=changed&&rules.DatasetId=="synthetic-zone-v1"&&rules.Version=="A"&&
    rules.ContentSha256==new string('a',64)&&(rules with {})==rules,"compiled-ruleset-identity");
var zone=new VersionedZoneId(rules,"Europe/Brussels");
Check(zone==new VersionedZoneId(duplicate,"Europe/Brussels")&&zone!=new VersionedZoneId(changed,"Europe/Brussels")&&
    zone!=new VersionedZoneId(rules,"europe/brussels")&&zone.Ruleset==rules&&zone.ZoneId=="Europe/Brussels"&&
    (zone with {})==zone,"compiled-ordinal-zone-identity");
var expectedTypes=new[]{typeof(ZoneRulesetIdentity),typeof(VersionedZoneId),typeof(ZonedTemporalValue),
    typeof(ZoneLocalResolutionPolicy),typeof(ZoneLocalMapping),typeof(WindowsZoneMappingIdentity),typeof(WindowsZoneMappingResult),typeof(VersionedZoneSource)};
var zoneAssembly=typeof(ZoneRulesetIdentity).Assembly;
Check(zoneAssembly.GetExportedTypes().OrderBy(t=>t.FullName!,StringComparer.Ordinal)
    .SequenceEqual(expectedTypes.OrderBy(t=>t.FullName!,StringComparer.Ordinal))&&
    expectedTypes.All(t=>t.IsSealed)&&zoneAssembly.GetReferencedAssemblies().Any(r=>r.Name=="dw.tools.math.temporal")&&
    zoneAssembly.GetReferencedAssemblies().Any(r=>r.Name=="dw.quantities")&&
    zoneAssembly.GetReferencedAssemblies().Any(r=>r.Name=="NodaTime"),"compiled-zone-type-and-dependency-roster");
static bool PublicProperties(Type owner,params (string Name,Type Type)[] expected)
{
    var properties=owner.GetProperties(System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Public|
        System.Reflection.BindingFlags.DeclaredOnly);
    return properties.Length==expected.Length&&expected.All(e=>properties.Any(p=>p.Name==e.Name&&
        p.PropertyType==e.Type&&p.GetMethod?.IsPublic==true&&p.SetMethod is null));
}
Check(PublicProperties(typeof(ZoneRulesetIdentity),("DatasetId",typeof(string)),("Version",typeof(string)),("ContentSha256",typeof(string)))&&
    PublicProperties(typeof(VersionedZoneId),("Ruleset",typeof(ZoneRulesetIdentity)),("ZoneId",typeof(string)))&&
    PublicProperties(typeof(ZonedTemporalValue),("Zone",typeof(VersionedZoneId)),("OffsetLabel",typeof(OffsetCivilDateTime)),("Instant",typeof(TemporalInstant)))&&
    PublicProperties(typeof(ZoneLocalMapping),("Zone",typeof(VersionedZoneId)),("LocalDateTime",typeof(CivilDateTime)),("Count",typeof(int)),
        ("First",typeof(ZonedTemporalValue)),("Second",typeof(ZonedTemporalValue))),"compiled-getter-only-properties");
static bool PublicConstructor(Type owner,params Type[] signature)
{
    var ctors=owner.GetConstructors();
    return ctors.Length==1&&ctors[0].GetParameters().Select(p=>p.ParameterType).SequenceEqual(signature);
}
static bool InternalConstructor(Type owner,params Type[] signature)
{
    return owner.GetConstructors().Length==0&&owner.GetConstructors(System.Reflection.BindingFlags.Instance|
        System.Reflection.BindingFlags.NonPublic).Any(c=>c.IsAssembly&&c.GetParameters().Select(p=>p.ParameterType).SequenceEqual(signature));
}
Check(PublicConstructor(typeof(ZoneRulesetIdentity),typeof(string),typeof(string),typeof(string))&&
    PublicConstructor(typeof(VersionedZoneId),typeof(ZoneRulesetIdentity),typeof(string))&&
    InternalConstructor(typeof(ZonedTemporalValue),typeof(VersionedZoneId),typeof(OffsetCivilDateTime))&&
    InternalConstructor(typeof(ZoneLocalMapping),typeof(VersionedZoneId),typeof(CivilDateTime),typeof(ZonedTemporalValue),typeof(ZonedTemporalValue)),
    "compiled-constructor-visibility");
var enumValues=Enum.GetValues<ZoneLocalResolutionPolicy>();
var resolve=typeof(ZoneLocalMapping).GetMethod("Resolve",new[]{typeof(ZoneLocalResolutionPolicy)});
Check(enumValues.Select(v=>(int)v).SequenceEqual(new[]{1,2,3})&&
    Enum.GetNames<ZoneLocalResolutionPolicy>().SequenceEqual(new[]{"Strict","Earlier","Later"})&&
    resolve is not null&&resolve.IsPublic&&!resolve.IsStatic&&resolve.ReturnType==typeof(ZonedTemporalValue)&&
    resolve.GetParameters().Length==1&&!resolve.GetParameters()[0].IsOptional,"compiled-explicit-resolution-signature");
Check(expectedTypes.All(t=>!t.GetMethods(System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Static|
        System.Reflection.BindingFlags.DeclaredOnly).Any(m=>m.Name is "op_Implicit" or "op_Explicit"))&&
    new[]{typeof(ZoneRulesetIdentity),typeof(VersionedZoneId),typeof(ZonedTemporalValue)}.All(t=>
        !t.GetMethods(System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Instance|
        System.Reflection.BindingFlags.DeclaredOnly).Any(m=>m.Name=="Deconstruct"))&&
    new[]{typeof(ZonedTemporalValue),typeof(ZoneLocalMapping)}.All(t=>
        !t.GetMethods(System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Static|
        System.Reflection.BindingFlags.DeclaredOnly).Any(m=>m.ReturnType==typeof(ZoneLocalMapping)||m.ReturnType==typeof(ZonedTemporalValue))),
    "compiled-no-conversion-deconstruct-or-public-fabrication");

var admittedRules=new ZoneRulesetIdentity("iana-tzdb-nzd","2026f","b17c31650e9163761b50645b4ab3806649deb24be55c790857fdd004b5611be3");
var admittedMapping=new WindowsZoneMappingIdentity("49","2021a","03428be03201686ee7fceb73a8eda7c68f1dec81325ab53176fbf6d1c602bb76");
Check(admittedMapping==(admittedMapping with {})&&admittedMapping!=new WindowsZoneMappingIdentity("49","2021a",new string('a',64))&&
    PublicConstructor(typeof(WindowsZoneMappingIdentity),typeof(string),typeof(string),typeof(string))&&
    PublicProperties(typeof(WindowsZoneMappingIdentity),("Version",typeof(string)),("MappingTzdbVersion",typeof(string)),("ContentSha256",typeof(string))),
    "compiled-windows-authority-identity");
Check(PublicProperties(typeof(WindowsZoneMappingResult),("Ruleset",typeof(ZoneRulesetIdentity)),("Mapping",typeof(WindowsZoneMappingIdentity)),
    ("WindowsId",typeof(string)),("Territory",typeof(string)),("RawZoneIds",typeof(IReadOnlyList<string>)))&&
    InternalConstructor(typeof(WindowsZoneMappingResult),typeof(ZoneRulesetIdentity),typeof(WindowsZoneMappingIdentity),typeof(string),typeof(string),typeof(IEnumerable<string>))&&
    PublicProperties(typeof(VersionedZoneSource),("Ruleset",typeof(ZoneRulesetIdentity)),("WindowsMapping",typeof(WindowsZoneMappingIdentity)))&&
    typeof(VersionedZoneSource).GetConstructors().Length==0,"compiled-source-result-visibility");
static bool ExactMethod(Type owner,string name,bool isStatic,Type result,params Type[] args)
{
    var method=owner.GetMethod(name,args);
    return method is not null&&method.IsPublic&&method.IsStatic==isStatic&&method.ReturnType==result&&
        method.GetParameters().All(p=>!p.IsOptional);
}
var sourceType=typeof(VersionedZoneSource);
Check(ExactMethod(sourceType,"Open",true,sourceType,typeof(ZoneRulesetIdentity),typeof(WindowsZoneMappingIdentity))&&
    ExactMethod(sourceType,"Canonicalize",false,typeof(VersionedZoneId),typeof(VersionedZoneId))&&
    ExactMethod(sourceType,"MapWindows",false,typeof(WindowsZoneMappingResult),typeof(WindowsZoneMappingIdentity),typeof(string),typeof(string))&&
    ExactMethod(sourceType,"AtInstant",false,typeof(ZonedTemporalValue),typeof(VersionedZoneId),typeof(TemporalInstant))&&
    ExactMethod(sourceType,"MapLocal",false,typeof(ZoneLocalMapping),typeof(VersionedZoneId),typeof(CivilDateTime))&&
    sourceType.GetMethods(System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.DeclaredOnly)
        .Where(m=>!m.IsSpecialName).Select(m=>m.Name).Order(StringComparer.Ordinal)
        .SequenceEqual(new[]{"AtInstant","Canonicalize","MapLocal","MapWindows","Open"}),"compiled-exact-source-methods");
static bool ProviderFree(Type t)
{
    if(t.Assembly.GetName().Name=="NodaTime")return false;
    if(t.HasElementType)return ProviderFree(t.GetElementType()!);
    return !t.IsGenericType||t.GetGenericArguments().All(ProviderFree);
}
var flags=System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.Static|System.Reflection.BindingFlags.DeclaredOnly;
Check(expectedTypes.All(t=>t.GetMethods(flags).All(m=>ProviderFree(m.ReturnType)&&m.GetParameters().All(p=>ProviderFree(p.ParameterType)))&&
    t.GetConstructors().All(c=>c.GetParameters().All(p=>ProviderFree(p.ParameterType)))&&
    t.GetProperties(flags).All(p=>ProviderFree(p.PropertyType))&&t.GetFields(flags).All(f=>ProviderFree(f.FieldType))),
    "compiled-no-provider-public-signature");
var opened=VersionedZoneSource.Open(admittedRules,admittedMapping);
var raw=opened.MapWindows(admittedMapping,"Romance Standard Time","ES");
Check(opened.Ruleset==admittedRules&&opened.WindowsMapping==admittedMapping&&raw.Ruleset==admittedRules&&raw.Mapping==admittedMapping&&
    raw.WindowsId=="Romance Standard Time"&&raw.Territory=="ES"&&raw.RawZoneIds.SequenceEqual(new[]{"Europe/Madrid","Africa/Ceuta"}),
    "compiled-real-source-and-raw-mapping");
var requested=new VersionedZoneId(admittedRules,"Asia/Katmandu");
var aliasValue=opened.AtInstant(requested,new TemporalInstant(scale,ExactRational.Zero));
Check(opened.Canonicalize(requested).ZoneId=="Asia/Kathmandu"&&aliasValue.Zone==requested&&
    aliasValue.Instant.EpochSeconds==ExactRational.Zero&&opened.MapLocal(requested,aliasValue.OffsetLabel.LocalDateTime).Resolve(ZoneLocalResolutionPolicy.Strict)==aliasValue,
    "compiled-exact-bridge-and-alias");
var brusselsZone=new VersionedZoneId(admittedRules,"Europe/Brussels");
var fold=opened.MapLocal(brusselsZone,new CivilDateTime(new CivilDate(2024,10,27),new CivilTime(new ExactRational(9000,1))));
Check(fold.Count==2&&fold.Resolve(ZoneLocalResolutionPolicy.Earlier).Instant.EpochSeconds==new ExactRational(1729989000,1)&&
    fold.Resolve(ZoneLocalResolutionPolicy.Later).Instant.EpochSeconds==new ExactRational(1729992600,1),
    "compiled-explicit-fold-resolution");
""";
string[] positiveIds=["retained-negative-nanosecond","retained-second-offset","retained-representation-identity","core-retains-non-nanosecond-rational","core-retains-wider-instant-range","retained-core-assembly-boundary","compiled-ruleset-identity","compiled-ordinal-zone-identity","compiled-zone-type-and-dependency-roster","compiled-getter-only-properties","compiled-constructor-visibility","compiled-explicit-resolution-signature","compiled-no-conversion-deconstruct-or-public-fabrication","compiled-windows-authority-identity","compiled-source-result-visibility","compiled-exact-source-methods","compiled-no-provider-public-signature","compiled-real-source-and-raw-mapping","compiled-exact-bridge-and-alias","compiled-explicit-fold-resolution"];
var cases=new (string Id,string? Diagnostic,string Body)[]
{
    ("positive",null,positive),
    ("construct-zoned-value","CS0122|CS1729","var rules=new ZoneRulesetIdentity(\"d\",\"v\",new string('a',64)); var zone=new VersionedZoneId(rules,\"Etc/UTC\"); var label=new OffsetCivilDateTime(new CivilDateTime(new CivilDate(1970,1,1),new CivilTime(ExactRational.Zero)),new FixedUtcOffset(0)); GC.KeepAlive(new ZonedTemporalValue(zone,label));"),
    ("construct-local-mapping","CS0122|CS1729","var zone=new VersionedZoneId(new ZoneRulesetIdentity(\"d\",\"v\",new string('a',64)),\"Etc/UTC\"); var label=new CivilDateTime(new CivilDate(1970,1,1),new CivilTime(ExactRational.Zero)); GC.KeepAlive(new ZoneLocalMapping(zone,label,null,null));"),
    ("ruleset-setter","CS0200","var value=new ZoneRulesetIdentity(\"d\",\"v\",new string('a',64)); value.Version=\"other\"; GC.KeepAlive(value);"),
    ("ruleset-with-mutation","CS0200","var value=new ZoneRulesetIdentity(\"d\",\"v\",new string('a',64)); GC.KeepAlive(value with { ContentSha256=new string('b',64) });"),
    ("zone-with-mutation","CS0200","var value=new VersionedZoneId(new ZoneRulesetIdentity(\"d\",\"v\",new string('a',64)),\"Etc/UTC\"); GC.KeepAlive(value with { ZoneId=\"Europe/Brussels\" });"),
    ("zoned-instant-setter","CS0200","ZonedTemporalValue value=null!; value.Instant=new TemporalInstant(\"uniform-unix-seconds-v1\",ExactRational.Zero); GC.KeepAlive(value);"),
    ("zoned-with-mutation","CS0200","ZonedTemporalValue value=null!; GC.KeepAlive(value with { Zone=null! });"),
    ("mapping-count-setter","CS0200","ZoneLocalMapping value=null!; value.Count=1; GC.KeepAlive(value);"),
    ("mapping-first-setter","CS0200","ZoneLocalMapping value=null!; value.First=null; GC.KeepAlive(value);"),
    ("resolve-without-policy","CS7036","ZoneLocalMapping value=null!; GC.KeepAlive(value.Resolve());"),
    ("resolve-with-int","CS1503","ZoneLocalMapping value=null!; GC.KeepAlive(value.Resolve(1));"),
    ("zone-to-instant","CS0029","ZonedTemporalValue value=null!; TemporalInstant instant=value; GC.KeepAlive(instant);"),
    ("offset-to-zone","CS0029","ZonedTemporalValue value=new OffsetCivilDateTime(new CivilDateTime(new CivilDate(1970,1,1),new CivilTime(ExactRational.Zero)),new FixedUtcOffset(0)); GC.KeepAlive(value);"),
    ("zoneid-to-string","CS0029","VersionedZoneId value=new(new ZoneRulesetIdentity(\"d\",\"v\",new string('a',64)),\"Etc/UTC\"); string id=value; GC.KeepAlive(id);"),
    ("mapping-to-zoned","CS0029","ZoneLocalMapping value=null!; ZonedTemporalValue result=value; GC.KeepAlive(result);"),
    ("civil-label-to-instant","CS0029","TemporalInstant value=new CivilDateTime(new CivilDate(1970,1,1),new CivilTime(ExactRational.Zero)); GC.KeepAlive(value);"),
    ("fixed-offset-label-to-instant","CS0029","TemporalInstant value=new OffsetCivilDateTime(new CivilDateTime(new CivilDate(1970,1,1),new CivilTime(ExactRational.Zero)),new FixedUtcOffset(0)); GC.KeepAlive(value);"),
    ("elapsed-to-instant","CS0029","TemporalInstant value=new SignedElapsedDuration(ExactRational.Zero); GC.KeepAlive(value);"),
    ("projection-without-scale","CS7036","GC.KeepAlive(new OffsetCivilDateTime(new CivilDateTime(new CivilDate(1970,1,1),new CivilTime(ExactRational.Zero)),new FixedUtcOffset(0)).ToInstant());"),
    ("source-constructor","CS0122|CS1729","GC.KeepAlive(new VersionedZoneSource());"),
    ("source-load-arbitrary-bytes","CS0117|CS0122","GC.KeepAlive(VersionedZoneSource.LoadVerified(null!,null!,new byte[1]));"),
    ("source-open-without-mapping","CS7036","GC.KeepAlive(VersionedZoneSource.Open(null!));"),
    ("source-open-no-arguments","CS7036","GC.KeepAlive(VersionedZoneSource.Open());"),
    ("source-ruleset-setter","CS0200","VersionedZoneSource value=null!; value.Ruleset=null!;"),
    ("source-mapping-setter","CS0200","VersionedZoneSource value=null!; value.WindowsMapping=null!;"),
    ("windows-result-constructor","CS0122|CS1729","GC.KeepAlive(new WindowsZoneMappingResult(null!,null!,\"W\",\"BE\",new[]{\"Etc/UTC\"}));"),
    ("windows-identity-with-mutation","CS0200","var value=new WindowsZoneMappingIdentity(\"49\",\"2021a\",new string('a',64)); GC.KeepAlive(value with { Version=\"50\" });"),
    ("windows-result-raw-setter","CS0200","WindowsZoneMappingResult value=null!; value.RawZoneIds=null!;"),
    ("windows-result-index-mutation","CS0200","WindowsZoneMappingResult value=null!; value.RawZoneIds[0]=\"Etc/UTC\";"),
    ("map-windows-without-territory","CS7036","VersionedZoneSource value=null!; GC.KeepAlive(value.MapWindows(null!,\"W\"));"),
    ("map-local-wrong-coordinate","CS1503","VersionedZoneSource value=null!; TemporalInstant point=null!; GC.KeepAlive(value.MapLocal(null!,point));"),
    ("at-instant-wrong-coordinate","CS1503","VersionedZoneSource value=null!; CivilDateTime label=null!; GC.KeepAlive(value.AtInstant(null!,label));"),
    ("canonicalize-string","CS1503","VersionedZoneSource value=null!; GC.KeepAlive(value.Canonicalize(\"Etc/UTC\"));"),
    ("windows-identity-to-ruleset","CS0029","WindowsZoneMappingIdentity value=null!; ZoneRulesetIdentity rules=value; GC.KeepAlive(rules);"),
};
var rows=new List<string>();
const string diagnosticPattern=@"(?m)^.*Program\.cs\((\d+),(\d+)\):\s*error\s+(CS\d{4})\s*:";
foreach(var item in cases)
{
    Write("Program.cs","using dw.quantities;\nusing Dw.Tools.Math.Temporal;\nusing Dw.Tools.Math.Temporal.Zones;\n"+item.Body+"\n");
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
                var providerCopy=Path.Combine(root,"build","artifacts","bin","probe","Release","net11.0","NodaTime.dll");
        Need(File.Exists(providerCopy)&&Hash(providerCopy)==providerHash,"consumer provider copy identity");
        runtime=Require(root,"run","--project","probe.csproj","-c","Release","--no-build","--no-restore");
        var observed=runtime.Split('\n').Select(x=>x.Trim())
            .Where(x=>x.StartsWith("TEMPORAL-POSITIVE|",StringComparison.Ordinal)).ToArray();
        Need(observed.SequenceEqual(positiveIds.Select(x=>"TEMPORAL-POSITIVE|"+x+"|PASS"),StringComparer.Ordinal),
            "positive runtime markers\n"+runtime);
        foreach(var marker in observed)Console.WriteLine("MATH-RS850-"+marker);
    }
    else
    {
        var errorLines=build.Output.Split('\n')
            .Where(line=>Regex.IsMatch(line,@"(?:^|\s|:)error\s*(?:[A-Z]+\d+\s*:|:)")).ToArray();
        Need(build.Exit!=0&&diagnostics.Length==1&&item.Diagnostic.Split('|').Contains(diagnostics[0],StringComparer.Ordinal)&&
            locations.Length==1&&locations[0].Line=="4"&&locations[0].Code==diagnostics[0]&&
            errorLines.Length>0&&errorLines.All(line=>Regex.IsMatch(line,diagnosticPattern)),
            "unexpected negative compiler result "+item.Id+"\n"+build.Output);
    }
    rows.Add("case="+item.Id+"\nexpectedDiagnostic="+item.Diagnostic+"\nbody="+item.Body+
        "\nexit="+build.Exit+"\ndiagnostics="+string.Join(",",diagnostics)+
        "\nlocations="+string.Join(";",locations.Select(x=>x.Line+":"+x.Column+":"+x.Code))+
        "\nbuildOutput:\n"+build.Output+"\nruntimeOutput:\n"+runtime);
    Console.WriteLine("MATH-RS850-CASE|id="+item.Id+"|diagnostics="+string.Join(",",diagnostics)+"|PASS");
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
Need(Hash(providerAsset)==providerHash&&Hash(Path.Combine(referenceRoot,"NodaTime.dll"))==providerHash,"provider reference unchanged");
var evidenceLines=new List<string>
{
    "schemaVersion=1","sdkBaseline="+sdkBaseline,"sdk="+sdk,"tfm=net11.0","language=15.0",
    "sourceProject="+zoneProject,"consumerLockSha256="+lockHash,
    "lockedRestore=true","auditEnabled=true","actualBinaryReferences=true","prototypeRedeclarations=false",
    "providerBinarySha256="+providerHash,"productionChanged=false","zoneSourceCompilerQualification=true","providerAdmission=false","publication=false",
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
Console.WriteLine("MATH-RS850-ZONE-SOURCE-COMPILER|positive=20|compileNegatives=34|zoneNegatives=30|retainedNegatives=4|actualAssemblies=3|providerBinaries=1|sourceLocks=3|consumerLock=1|sourceUnchanged=true|reportSha256="+Hash(evidencePath)+"|artifact="+Path.GetRelativePath(repo,evidencePath).Replace('\\','/')+"|PASS");
