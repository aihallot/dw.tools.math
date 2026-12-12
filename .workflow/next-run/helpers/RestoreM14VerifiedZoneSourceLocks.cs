using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json.Nodes;

if (args is not []) throw new ArgumentException("Expected no arguments.");
string root=Directory.GetCurrentDirectory();
string prod="src/projects/dw.tools.math.temporal.zones/packages.lock.json";
string test="tests/projects/dw.tools.math.temporal.zones.tests/packages.lock.json";
string testProject="tests/projects/dw.tools.math.temporal.zones.tests/dw.tools.math.temporal.zones.tests.csproj";
string[] protectedPaths=["src/projects/dw.quantities/packages.lock.json","src/projects/dw.tools.math.temporal/packages.lock.json","tests/projects/dw.tools.math.temporal.tests/packages.lock.json"];
string Hash(string path)=>Convert.ToHexStringLower(SHA256.HashData(File.ReadAllBytes(Path.Combine(root,path))));
var protectedHashes=protectedPaths.ToDictionary(path=>path,Hash,StringComparer.Ordinal);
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
JsonObject Rows(string path)
{
    var j=JsonNode.Parse(File.ReadAllText(Path.Combine(root,path)))!.AsObject();
    Need((int?)j["version"]==2&&j["dependencies"] is JsonObject fs&&fs.Count==1,"lock schema "+path);
    return j["dependencies"]!["net11.0"]!.AsObject();
}
void Restore(string project,bool locked)
{
    using var p=new Process{StartInfo=new ProcessStartInfo{FileName="dotnet",WorkingDirectory=root,UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true}};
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
// One graph restore updates the two affected locks together; the test uses NodaTime directly.
if(!beforeProd.ContainsKey("NodaTime")||!beforeTest.ContainsKey("NodaTime"))Restore(testProject,false);
var production=Rows(prod);var testing=Rows(test);var reference=Rows(protectedPaths[2]);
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
string a=Hash(prod),b=Hash(test);
Restore(testProject,true);
Need(Hash(prod)==a&&Hash(test)==b&&protectedHashes.All(pair=>Hash(pair.Key)==pair.Value),"locked replay or retained lock bytes changed");
Console.WriteLine("MATH-RS848-LOCKS|exactNodaTime=3.3.7|production="+a+"|test="+b+"|lockedReplay=true|PASS");
