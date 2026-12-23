using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Dw.Tools.NuGet;
if(args.Length!=3) throw new InvalidDataException("Expected fixture, provider hash, output.");
string Hash(byte[] b)=>Convert.ToHexStringLower(SHA256.HashData(b));
if(Hash(File.ReadAllBytes(typeof(DotNetAssemblyMetadataReader).Assembly.Location))!=args[1]) throw new InvalidDataException("Provider identity.");
var bytes=File.ReadAllBytes(args[0]);
var results=new JsonObject();
foreach(var visibility in new[]{DotNetApiVisibility.PublicOnly,DotNetApiVisibility.PublicAndProtected})
{
    var policy=DotNetApiAccountingPolicy.Default with {Visibility=visibility};
    var result=DotNetAssemblyMetadataReader.ReadApiAccounting(bytes,policy,CancellationToken.None) as DotNetApiAccountingOutcome.Success ?? throw new InvalidDataException("Legacy refusal.");
    var node=JsonSerializer.SerializeToNode(result.Inventory)!.AsObject();
    // Only the additive null projection is outside the historical contract.
    if(node.TryGetPropertyValue("MethodAttributeFacts",out var added) && added is not null) throw new InvalidDataException("Unexpected legacy selection.");
    node.Remove("MethodAttributeFacts");
    results[visibility.ToString()]=node;
}
File.WriteAllText(args[2],results.ToJsonString());
Console.WriteLine("MATH-RS1041-LEGACY|fixture="+Hash(bytes)+"|provider="+args[1]+"|PASS");
