using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json.Nodes;

if (args is not []) throw new ArgumentException("Expected no arguments.");
// This run-owned helper reads and generates NuGet product lock files only.
// Workflow state, reports, plan and preparation identities are not its authority.
// Lock generation is an intended payload mutation, never a preparation validation mutation.
// Re-entry accepts already retained exact locks only; restore must not change them.
string repository=Path.GetFullPath(Directory.GetCurrentDirectory());
string Full(string path)=>Path.Combine(repository,path);
string Hash(string path)=>Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(Full(path))));
string[] protectedLocks=["src/projects/dw.quantities/packages.lock.json","src/projects/dw.tools.math.temporal/packages.lock.json","tests/projects/dw.tools.math.temporal.tests/packages.lock.json"];
var previousLocks=protectedLocks.ToDictionary(path=>path,Hash,StringComparer.Ordinal);
string[] newLocks=["src/projects/dw.tools.math.temporal.zones/packages.lock.json","tests/projects/dw.tools.math.temporal.zones.tests/packages.lock.json"];
var retainedLocks=newLocks.Where(path=>File.Exists(Full(path))).ToDictionary(path=>path,Hash,StringComparer.Ordinal);
void Restore(string project,bool locked)
{
    using var process=new Process{StartInfo=new ProcessStartInfo
    {
        FileName="dotnet",WorkingDirectory=repository,UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true
    }};
    foreach(var arg in new[]{"restore",project,"--configfile","NuGet.config",locked?"--locked-mode":"--use-lock-file",
        locked?"-p:RestoreLockedMode=true":"-p:RestoreLockedMode=false",
        "-p:NuGetAudit=true","-p:NuGetAuditMode=all","-p:NuGetAuditLevel=low","-warnaserror"})
        process.StartInfo.ArgumentList.Add(arg);
    if(!process.Start())throw new InvalidOperationException("Restore unavailable.");
    var stdout=process.StandardOutput.ReadToEndAsync();var stderr=process.StandardError.ReadToEndAsync();
    if(!process.WaitForExit(240000)){process.Kill(entireProcessTree:true);throw new TimeoutException("Temporal restore timed out.");}
    var output=stdout.GetAwaiter().GetResult()+"\n"+stderr.GetAwaiter().GetResult();
    Console.WriteLine(output);
    if(process.ExitCode!=0)throw new InvalidOperationException("Temporal restore failed: "+output);
}
if(!File.Exists(Full(newLocks[0])))Restore("src/projects/dw.tools.math.temporal.zones/dw.tools.math.temporal.zones.csproj",false);
if(!File.Exists(Full(newLocks[1])))Restore("tests/projects/dw.tools.math.temporal.zones.tests/dw.tools.math.temporal.zones.tests.csproj",false);
if(newLocks.Any(path=>!File.Exists(Full(path))))throw new InvalidOperationException("Missing generated temporal lock.");
JsonObject LockRows(string path)
{
    var root=JsonNode.Parse(File.ReadAllText(Full(path)))?.AsObject()??throw new InvalidOperationException("Invalid lock: "+path);
    if((int?)root["version"]!=2||root["dependencies"] is not JsonObject frameworks||frameworks.Count!=1||frameworks["net11.0"] is not JsonObject rows)
        throw new InvalidOperationException("Unexpected lock format: "+path);
    return rows;
}
var production=LockRows(newLocks[0]);
var testing=LockRows(newLocks[1]);
var reference=LockRows(protectedLocks[2]);
static bool ProjectRow(JsonNode? row)=>(string?)row?["type"]=="Project";
if(production.Count!=2||
    !JsonNode.DeepEquals(production["dw.quantities"],reference["dw.quantities"])||
    !JsonNode.DeepEquals(production["dw.tools.math.temporal"],reference["dw.tools.math.temporal"]))
    throw new InvalidOperationException("Unexpected zone production lock graph.");
if(!ProjectRow(testing["dw.quantities"])||!ProjectRow(testing["dw.tools.math.temporal"])||
    !ProjectRow(testing["dw.tools.math.temporal.zones"])||
    testing.Count(pair=>ProjectRow(pair.Value))!=3||
    !JsonNode.DeepEquals(testing["dw.quantities"],reference["dw.quantities"])||
    !JsonNode.DeepEquals(testing["dw.tools.math.temporal"],reference["dw.tools.math.temporal"]))
    throw new InvalidOperationException("Unexpected zone test project graph.");
var zoneDependencies=testing["dw.tools.math.temporal.zones"]?["dependencies"] as JsonObject;
if(zoneDependencies is null||zoneDependencies.Count!=2||
    (string?)zoneDependencies["dw.quantities"]!="[0.2.0-preview.1, )"||
    (string?)zoneDependencies["dw.tools.math.temporal"]!="[0.1.0-preview.1, )")
    throw new InvalidOperationException("Unexpected zone project dependencies.");
var expectedPackages=reference.Where(pair=>!ProjectRow(pair.Value)).ToDictionary(pair=>pair.Key,pair=>pair.Value,StringComparer.Ordinal);
var actualPackages=testing.Where(pair=>!ProjectRow(pair.Value)).ToDictionary(pair=>pair.Key,pair=>pair.Value,StringComparer.Ordinal);
if(expectedPackages.Count!=actualPackages.Count||expectedPackages.Any(pair=>!actualPackages.TryGetValue(pair.Key,out var row)||!JsonNode.DeepEquals(pair.Value,row)))
    throw new InvalidOperationException("Temporal test package graph differs from retained audited test packages.");
var newHashes=newLocks.ToDictionary(path=>path,Hash,StringComparer.Ordinal);
if(retainedLocks.Any(pair=>Hash(pair.Key)!=pair.Value)||previousLocks.Any(pair=>Hash(pair.Key)!=pair.Value))
    throw new InvalidOperationException("Lock mutation outside new-lock creation.");
Restore("tests/projects/dw.tools.math.temporal.zones.tests/dw.tools.math.temporal.zones.tests.csproj",true);
if(newHashes.Any(pair=>Hash(pair.Key)!=pair.Value)||previousLocks.Any(pair=>Hash(pair.Key)!=pair.Value))
    throw new InvalidOperationException("Locked replay changed lock bytes.");
foreach(var pair in newHashes)Console.WriteLine("MATH-RS846-LOCK|path="+pair.Key+"|sha256="+pair.Value);
Console.WriteLine("MATH-RS846-LOCKS|productionProjects=2|testProjects=3|testPackageRows="+actualPackages.Count+"|lockedReplay=true|existingLocksPreserved=true|PASS");
