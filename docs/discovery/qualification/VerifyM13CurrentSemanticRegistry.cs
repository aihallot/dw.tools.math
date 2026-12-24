#:property PublishAot=false
using System.Diagnostics;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using System.Xml.Linq;

// Independent local verification of the known internal tooling pair only.
// BCL PE inspection checks visibility and dependency boundaries; it does not
// recreate the shared CLR inventory reader or load or invoke any provider.
const string Pin="90ff0ee618969955651163c63621b3a5394aba97";
const string ProductionPin="3a255de5d1ff0ddf019d02fc36ff2e526c54525c";
const string ToolProject="tools/dw.tools.math.semantic-registry/dw.tools.math.semantic-registry.csproj";
const string ConsumerProject="tests/consumers/m13-semantic-registry/m13-semantic-registry.csproj";
const string Receipt=".aura/workflow/reports/RS616/attempt-001.json";
const string ToolName="dw.tools.math.semantic-registry";
const string ConsumerName="dw.tools.math.semantic-registry.tests";
static void Need(bool condition,string message)
{
    if(!condition)throw new InvalidDataException("MATH-RS618: "+message);
}
static (int Code,string Out,string Err) Run(string root,int timeout,string executable,params string[] args)
{
    using var p=new Process{StartInfo=new ProcessStartInfo
    {
        FileName=executable,WorkingDirectory=root,UseShellExecute=false,
        RedirectStandardOutput=true,RedirectStandardError=true,
        StandardOutputEncoding=Encoding.UTF8,StandardErrorEncoding=Encoding.UTF8
    }};
    foreach(var arg in args)p.StartInfo.ArgumentList.Add(arg);
    Need(p.Start(),"Process start "+executable);
    var stdout=p.StandardOutput.ReadToEndAsync();var stderr=p.StandardError.ReadToEndAsync();
    if(!p.WaitForExit(timeout)){p.Kill(entireProcessTree:true);throw new TimeoutException(executable+" timed out.");}
    return(p.ExitCode,stdout.GetAwaiter().GetResult(),stderr.GetAwaiter().GetResult());
}
static string Git(string root,params string[] args)
{
    var r=Run(root,30000,"git",args);Need(r.Code==0,"Pinned Git read: "+r.Err);return r.Out;
}
static string Norm(string text)=>text.Replace("\r\n","\n",StringComparison.Ordinal);
static string S(JsonNode node,string name)=>node[name]?.GetValue<string>()??throw new InvalidDataException("Missing "+name);
static JsonNode[] Rows(JsonNode node,string name)=>node[name]!.AsArray().Select(x=>x!).ToArray();
static string[] Markers(string output)=>output.Split('\n').Select(x=>x.TrimEnd('\r')).Where(x=>x.StartsWith("MATH-",StringComparison.Ordinal)).ToArray();
static string Hash(string path)=>Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(path)));

Need(args is ["--verify"],"Expected --verify.");
var root=Directory.GetCurrentDirectory();
var sourcePaths=new[]{"tools/dw.tools.math.semantic-registry/LegacyDescriptorAdapter.cs","tools/dw.tools.math.semantic-registry/SemanticRegistry.cs","tools/dw.tools.math.semantic-registry/dw.tools.math.semantic-registry.csproj","tests/consumers/m13-semantic-registry/LegacyFixtureChecks.cs","tests/consumers/m13-semantic-registry/Program.cs","tests/consumers/m13-semantic-registry/m13-semantic-registry.csproj"};
foreach(var path in sourcePaths.Append(Receipt).Concat(new[]{
    "docs/discovery/qualification/m13-semantic-registry-red-contract-rs612.json",
    "docs/discovery/qualification/m13-semantic-registry-red-fixtures-rs611.json",
    "docs/discovery/qualification/m8-discovery-manifest.json",
    ".agents/skills/dw-tools-math/references/manifest.json",
    "docs/discovery/qualification/m8-selected-clr-bindings.json",
    "docs/discovery/agent-surface-candidates.json",
    "docs/engineering/m13-metadata-green-qualified-rs607.json",
    "tools/dw.tools.math.discovery-bindings/Program.cs"}))
    Need(Norm(Git(root,"show",Pin+":"+path))==Norm(File.ReadAllText(path)),"Source or authority drift "+path);
var scopes=new[]{"tools/dw.tools.math.semantic-registry","tests/consumers/m13-semantic-registry"};
var tracked=Git(root,"ls-tree","-r","--name-only",Pin,"--",scopes[0],scopes[1])
    .Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(x=>x.TrimEnd('\r')).Order(StringComparer.Ordinal).ToArray();
Need(tracked.SequenceEqual(sourcePaths.Order(StringComparer.Ordinal),StringComparer.Ordinal),"Pinned tool/consumer roster.");
var actual=scopes.SelectMany(scope=>Directory.EnumerateFiles(scope,"*",SearchOption.AllDirectories))
    .Select(path=>path.Replace('\\','/'))
    .Where(path=>!path.Split('/').Any(part=>part is "bin" or "obj" or "build" or ".git"))
    .Order(StringComparer.Ordinal).ToArray();
Need(actual.SequenceEqual(tracked,StringComparer.Ordinal),"Current tool/consumer roster.");
var productionScopes=new[]{"src","tests/projects","global.json","Directory.Build.props","Directory.Packages.props","NuGet.config"};
var productionRoster=Git(root,new[]{"ls-tree","-r","--name-only",ProductionPin,"--"}.Concat(productionScopes).ToArray())
    .Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(x=>x.TrimEnd('\r')).ToArray();
Need(productionRoster.Length==301,"Pinned production/test/config roster.");
Need(Run(root,30000,"git",new[]{"diff","--quiet",ProductionPin,"--"}.Concat(productionScopes).ToArray()).Code==0,
    "Production/test/config drift since C02 closure.");
Need(string.IsNullOrEmpty(Git(root,new[]{"ls-files","--others","--exclude-standard","--"}.Concat(productionScopes).ToArray())),
    "Untracked production/test/config input.");
var toolXml=XDocument.Load(ToolProject);
var consumerXml=XDocument.Load(ConsumerProject);
foreach(var xml in new[]{toolXml,consumerXml})
    Need(xml.Descendants("IsPackable").Single().Value=="false"&&xml.Descendants("TargetFramework").Single().Value=="net11.0"&&
        !xml.Descendants("PackageReference").Any(),"Non-packable net11 tooling boundary.");
Need(!toolXml.Descendants("ProjectReference").Any()&&
    consumerXml.Descendants("ProjectReference").Single().Attribute("Include")?.Value=="../../../"+ToolProject,
    "Exact project dependency boundary.");
var red=JsonNode.Parse(File.ReadAllText("docs/engineering/m13-metadata-green-qualified-rs607.json"))!["limits"]!;
Need((int?)red["gapWitnesses"]==2332&&(int?)red["gapGroups"]==18&&(int?)red["brokerReady"]==0&&
    new[]{"completeInventory","semanticUseAuthorized","runtimeAdmission","downstreamDiscoveryAdmitted","publication"}.All(x=>(bool?)red[x]==false),
    "Unchanged C02 limits.");
var report=JsonNode.Parse(File.ReadAllText(Receipt))!;
Need(S(report,"runId")=="RS616"&&S(report,"outcome")=="succeeded"&&(int?)report["attempt"]==1&&
    Rows(report,"boundaryViolations").Length==0,"Pinned successful fixture receipt.");
var modes=new[]{"--verify","--legacy","--provenance"};
var expectedIds=new[]{"math-rs616-core-regression","math-rs616-original-red-adapter","math-rs616-retained-provenance"};
var expected=Rows(report,"validations");
Need(expected.Length==3&&expected.Select(x=>S(x,"Id")).SequenceEqual(expectedIds,StringComparer.Ordinal)&&
    expected.All(x=>(int?)x["ExitCode"]==0),"Exact prior focused roster.");
var expectedMarkers=expected.Select(x=>Markers(S(x,"StandardOutput"))).ToArray();
Need(expectedMarkers.Select(x=>x.Length).SequenceEqual(new[]{34,28,15})&&
    expectedMarkers[0].Count(x=>x.StartsWith("MATH-RS614-CORE-CASE|",StringComparison.Ordinal))==31&&
    expectedMarkers[1].Count(x=>x.StartsWith("MATH-RS615-LEGACY-CASE|",StringComparison.Ordinal))==18&&
    expectedMarkers[1].Count(x=>x.StartsWith("MATH-RS615-ADDITIONAL-CASE|",StringComparison.Ordinal))==9&&
    expectedMarkers[2].Count(x=>x.StartsWith("MATH-RS616-PROVENANCE-NEGATIVE|",StringComparison.Ordinal))==10,
    "Exact prior case markers.");

var workspace=Path.Combine(root,"build","artifacts","m13-rs618-current-registry-"+Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(workspace);
for(var build=1;build<=2;build++)
{
    var output=Path.Combine(workspace,"build-"+build.ToString(System.Globalization.CultureInfo.InvariantCulture));
    Directory.CreateDirectory(output);
    var built=Run(root,180000,"dotnet","build",ConsumerProject,"--configuration","Release","--no-incremental","--output",output);
    Need(built.Code==0,"Fresh build "+build+": "+built.Out+"\n"+built.Err);
    var dll=Path.Combine(output,ToolName+".dll");
    var consumer=Path.Combine(output,ConsumerName+".dll");
    Need(File.Exists(dll)&&File.Exists(consumer),"Fresh binary pair.");
    using(var stream=File.OpenRead(dll))
    using(var pe=new PEReader(stream))
    {
        Need(pe.HasMetadata,"Internal tool PE metadata.");
        var metadata=pe.GetMetadataReader();
        Need(metadata.IsAssembly&&metadata.GetString(metadata.GetAssemblyDefinition().Name)==ToolName,"Exact tool identity.");
        var publicTypes=metadata.TypeDefinitions.Count(handle=>
        {
            var visibility=metadata.GetTypeDefinition(handle).Attributes&TypeAttributes.VisibilityMask;
            return visibility is TypeAttributes.Public or TypeAttributes.NestedPublic;
        });
        Need(publicTypes==0&&metadata.ExportedTypes.Count==0,"No exported registry types.");
        var refs=metadata.AssemblyReferences.Select(handle=>metadata.GetString(metadata.GetAssemblyReference(handle).Name)).ToArray();
        Need(refs.Length>0&&refs.All(name=>name=="netstandard"||name=="mscorlib"||name.StartsWith("System.",StringComparison.Ordinal)),
            "No production, third-party or host dependency in actual tool binary.");
    }
    var deps=JsonNode.Parse(File.ReadAllText(Path.Combine(output,ConsumerName+".deps.json")))!;
    var libraries=deps["libraries"]!.AsObject();
    Need(libraries.Count==2&&libraries.All(x=>S(x.Value!,"type")=="project")&&
        libraries.Select(x=>x.Key.Split('/')[0]).ToHashSet(StringComparer.Ordinal).SetEquals(new[]{ToolName,ConsumerName}),
        "Actual consumer dependency closure.");
    Console.WriteLine("MATH-RS618-BINARY|build="+build+"|publicTypes=0|projectLibraries=2|toolSha256="+Hash(dll)+
        "|consumerSha256="+Hash(consumer)+"|PASS");
    for(var i=0;i<modes.Length;i++)
    {
        var result=Run(root,120000,"dotnet",consumer,modes[i]);
        Need(result.Code==0&&string.IsNullOrWhiteSpace(result.Err),"Fresh consumer "+modes[i]+": "+result.Out+"\n"+result.Err);
        var markers=Markers(result.Out);
        Need(markers.SequenceEqual(expectedMarkers[i],StringComparer.Ordinal),"Exact current fixture output "+modes[i]);
        Console.WriteLine("MATH-RS618-FRESH-FIXTURES|build="+build+"|mode="+modes[i]+"|markers="+markers.Length+"|exact=true|PASS");
    }
}
foreach(var path in sourcePaths)
    Need(Norm(Git(root,"show",Pin+":"+path))==Norm(File.ReadAllText(path)),"Post-verification source drift "+path);
Console.WriteLine("MATH-RS618-CURRENT-REGISTRY|builds=2|suiteExecutions=6|coreCases=31|originalCases=27|provenanceNegatives=10|sourceAssertions=20|sourceInputs=6|productionInputs=301|publicTypes=0|productionDependency=false|historical=4|gapWitnesses=2332|attributeExtractionQualified=false|fullRegistry=false|runtimeAdmission=false|publication=false|PASS");
