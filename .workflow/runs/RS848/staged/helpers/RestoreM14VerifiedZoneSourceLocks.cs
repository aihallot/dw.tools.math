using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json.Nodes;

if (args is not []) throw new ArgumentException("Expected no arguments.");
string root=Directory.GetCurrentDirectory();
string prod="src/projects/dw.tools.math.temporal.zones/packages.lock.json";
string test="tests/projects/dw.tools.math.temporal.zones.tests/packages.lock.json";
string testProject="tests/projects/dw.tools.math.temporal.zones.tests/dw.tools.math.temporal.zones.tests.csproj";
string[] protectedPaths=["src/projects/dw.quantities/packages.lock.json","src/projects/dw.tools.math.temporal/packages.lock.json","tests/projects/dw.tools.math.temporal.tests/packages.lock.json"];
string HashBytes(byte[] bytes)=>Convert.ToHexStringLower(SHA256.HashData(bytes));
byte[] Read(string workspace,string path)=>File.ReadAllBytes(Path.Combine(workspace,path));
string Hash(string path)=>HashBytes(Read(root,path));
var protectedBytes=protectedPaths.ToDictionary(path=>path,path=>Read(root,path),StringComparer.Ordinal);
var protectedHashes=protectedBytes.ToDictionary(pair=>pair.Key,pair=>HashBytes(pair.Value),StringComparer.Ordinal);
const string contentHash="4Rc3zup1sZqtlcgkWZOsjoVbhm+RkDvxrFDJfIxi7nr32ZgzVW+zCTBr827+KG/4r5owpchUjqx8tO4K2ZtpOw==";
const string baselineProd="b7d0536ac633ff354aecbe8b327e1220f8dc4fe9002dbaa9ad4200f3352c34cf";
const string baselineTest="efb4ea44f9b3bf5a2ba579ce9aa020770f25f83373c7b3108066f99bd3be3c6f";
void Need(bool ok,string message)
{
    if(!ok)
    {
        Console.Error.WriteLine("MATH-RS848: "+message);
        throw new InvalidDataException("MATH-RS848: "+message);
    }
}
JsonObject RowsAt(string workspace,string path)
{
    var j=JsonNode.Parse(Read(workspace,path))!.AsObject();
    Need((int?)j["version"]==2&&j["dependencies"] is JsonObject fs&&fs.Count==1,"lock schema "+path);
    return j["dependencies"]!["net11.0"]!.AsObject();
}
JsonObject Rows(string path)=>RowsAt(root,path);
void Restore(string workspace,string project,bool locked)
{
    using var p=new Process{StartInfo=new ProcessStartInfo{FileName="dotnet",WorkingDirectory=workspace,UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true}};
    foreach(var a in new[]{"restore",project,"--configfile","NuGet.config",locked?"--locked-mode":"--force-evaluate",locked?"-p:RestoreLockedMode=true":"-p:RestoreLockedMode=false","-p:NuGetAudit=true","-p:NuGetAuditMode=all","-p:NuGetAuditLevel=low","-warnaserror"})p.StartInfo.ArgumentList.Add(a);
    Need(p.Start(),"restore unavailable");
    var stdout=p.StandardOutput.ReadToEndAsync();var stderr=p.StandardError.ReadToEndAsync();
    if(!p.WaitForExit(240000)){p.Kill(entireProcessTree:true);throw new TimeoutException("restore timed out");}
    var output=stdout.GetAwaiter().GetResult()+"\n"+stderr.GetAwaiter().GetResult();
    if(p.ExitCode!=0)
    {
        Console.Error.WriteLine("MATH-RS848: restore failed "+project+" exit="+p.ExitCode);
        Console.Error.WriteLine(output);
        throw new InvalidDataException("Restore failed: "+project);
    }
}
var beforeProd=Rows(prod);var beforeTest=Rows(test);
Need(Hash(prod)==baselineProd||beforeProd.ContainsKey("NodaTime"),"unexpected production baseline");
Need(Hash(test)==baselineTest||beforeTest.ContainsKey("NodaTime"),"unexpected test baseline");
// Force-evaluate only a disposable copy of the exact four-project restore graph.
// NuGet may reserialize unchanged upstream locks during a forced evaluation.
// Such bytes must never be copied into the product tree.
string workspace=root;
bool regenerate=!beforeProd.ContainsKey("NodaTime")||!beforeTest.ContainsKey("NodaTime");
if(regenerate)
{
    workspace=Path.Combine(root,"build","artifacts","m14-rs848-lock-graph-"+Guid.NewGuid().ToString("N"));
    string[] graphFiles=["global.json","Directory.Build.props","Directory.Packages.props","NuGet.config",
        "src/projects/dw.quantities/dw.quantities.csproj","src/projects/dw.tools.math.temporal/dw.tools.math.temporal.csproj",
        "src/projects/dw.tools.math.temporal.zones/dw.tools.math.temporal.zones.csproj",testProject,
        protectedPaths[0],protectedPaths[1],prod,test];
    foreach(var path in graphFiles)
    {
        var destination=Path.Combine(workspace,path);
        Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
        File.Copy(Path.Combine(root,path),destination);
        Need(HashBytes(Read(workspace,path))==Hash(path),"graph copy differs "+path);
    }
    Restore(workspace,testProject,false);
    foreach(var path in protectedPaths.Take(2))
    {
        var observed=Read(workspace,path);
        Need(JsonNode.DeepEquals(JsonNode.Parse(observed),JsonNode.Parse(protectedBytes[path])),
            "upstream graph changed semantically "+path);
        Console.WriteLine("MATH-RS848-UPSTREAM|path="+path+"|original="+protectedHashes[path]+"|isolated="+HashBytes(observed)+"|semanticUnchanged=true");
        // Restore the exact input representation in the isolated copy only.
        if(HashBytes(observed)!=protectedHashes[path])
            File.WriteAllBytes(Path.Combine(workspace,path),protectedBytes[path]);
    }
}
var production=RowsAt(workspace,prod);var testing=RowsAt(workspace,test);var reference=Rows(protectedPaths[2]);
void Noda(JsonObject rows,string kind)
{
    var n=rows["NodaTime"];
    Need(n is not null,"missing NodaTime row "+kind);
    Need((string?)n!["type"]==kind&&(string?)n["resolved"]=="3.3.7"&&(string?)n["contentHash"]==contentHash&&
        (n["dependencies"] is null||n["dependencies"] is JsonObject deps&&deps.Count==0),"exact NodaTime lock row expected "+kind+" actual="+n!.ToJsonString());
}
Noda(production,"Direct");Noda(testing,"Direct");
foreach(var rows in new[]{production,testing})
    Need((string?)rows["NodaTime"]!["requested"] is "[3.3.7, 3.3.7]" or "[3.3.7]","exact package range: "+rows["NodaTime"]!.ToJsonString());
Need(production.Count==3&&JsonNode.DeepEquals(production["dw.quantities"],reference["dw.quantities"])&&
    JsonNode.DeepEquals(production["dw.tools.math.temporal"],reference["dw.tools.math.temporal"]),"production graph");
Need(testing.Count==reference.Count+2&&reference.All(pair=>JsonNode.DeepEquals(testing[pair.Key],pair.Value)),"retained test graph");
var zone=testing["dw.tools.math.temporal.zones"]!;
var zd=zone["dependencies"]!.AsObject();
Need((string?)zone["type"]=="Project"&&zd.Count==3&&(string?)zd["dw.quantities"]=="[0.2.0-preview.1, )"&&
    (string?)zd["dw.tools.math.temporal"]=="[0.1.0-preview.1, )"&&
    ((string?)zd["NodaTime"] is "[3.3.7, 3.3.7]" or "[3.3.7]"),"zone project graph: "+zone.ToJsonString());
string a=HashBytes(Read(workspace,prod)),b=HashBytes(Read(workspace,test));
if(regenerate)
{
    Restore(workspace,testProject,true);
    Need(HashBytes(Read(workspace,prod))==a,"isolated locked production replay changed "+prod);
    Need(HashBytes(Read(workspace,test))==b,"isolated locked test replay changed "+test);
    foreach(var path in protectedPaths.Take(2))
    {
        var actual=Read(workspace,path);
        Need(JsonNode.DeepEquals(JsonNode.Parse(actual),JsonNode.Parse(protectedBytes[path])),
            "isolated locked upstream graph changed "+path);
    }
    foreach(var path in new[]{prod,test})
    {
        bool alreadyRetained=Rows(path).ContainsKey("NodaTime");
        if(alreadyRetained)
            Need(Hash(path)==HashBytes(Read(workspace,path)),"retained target lock differs "+path);
        else
            File.Copy(Path.Combine(workspace,path),Path.Combine(root,path),overwrite:true);
    }
}
foreach(var pair in protectedHashes)
    Need(Hash(pair.Key)==pair.Value,"protected input changed before real locked restore "+pair.Key);
Need(Hash(prod)==a&&Hash(test)==b,"copied target bytes differ");
// Replay the actual graph with locked audit, not the scratch graph alone.
Restore(root,testProject,true);
Need(Hash(prod)==a,"actual locked production replay changed "+prod);
Need(Hash(test)==b,"actual locked test replay changed "+test);
foreach(var pair in protectedBytes)
{
    var actual=Read(root,pair.Key);
    if(HashBytes(actual)==protectedHashes[pair.Key])continue;
    Need(JsonNode.DeepEquals(JsonNode.Parse(actual),JsonNode.Parse(pair.Value)),
        "actual locked upstream graph changed semantically "+pair.Key);
    // Cold restore may normalize representation only. Preserve the committed bytes,
    // then require a second actual locked restore to leave every byte untouched.
    Console.WriteLine("MATH-RS848-UPSTREAM-REPRESENTATION|path="+pair.Key+"|original="+protectedHashes[pair.Key]+"|observed="+HashBytes(actual));
    File.WriteAllBytes(Path.Combine(root,pair.Key),pair.Value);
}
Restore(root,testProject,true);
Need(Hash(prod)==a,"second actual locked production replay changed "+prod);
Need(Hash(test)==b,"second actual locked test replay changed "+test);
foreach(var pair in protectedHashes)
    Need(Hash(pair.Key)==pair.Value,"second actual locked replay changed protected bytes "+pair.Key+" expected="+pair.Value+" actual="+Hash(pair.Key));
Console.WriteLine("MATH-RS848-LOCKS|exactNodaTime=3.3.7|production="+a+"|test="+b+"|isolatedGeneration="+regenerate+"|lockedReplay=true|protectedBytesUnchanged=true|PASS");
