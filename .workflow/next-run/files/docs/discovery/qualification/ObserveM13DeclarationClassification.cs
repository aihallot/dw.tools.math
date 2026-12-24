#:property PublishAot=false
using System.Security.Cryptography;
using System.Text.Json;

const string Projection="build/artifacts/m13-rs605-provider-3532d1968727/observation/math-inventory-projection.json";
const string ProjectionSha="79524580db006fb9069438d8db28b0813f7a7744e2e1e365c2911339cd3c8fd3";
const string Contract="docs/discovery/qualification/m13-semantic-registry-red-contract-rs612.json";
const string Receipt605=".aura/workflow/reports/RS605/attempt-001.json";
const string Receipt608=".aura/workflow/reports/RS608/attempt-001.json";
static void Need(bool condition,string detail)
{
    if(!condition)throw new InvalidDataException("MATH-RS623: "+detail);
}
static string S(JsonElement item,string name)=>item.GetProperty(name).GetString()??throw new InvalidDataException("Missing "+name);
static int I(JsonElement item,string name)=>item.GetProperty(name).GetInt32();
static bool B(JsonElement item,string name)=>item.GetProperty(name).GetBoolean();
static string Sha(byte[] data)=>Convert.ToHexStringLower(SHA256.HashData(data));
static bool Hex(string value,int length)=>value.Length==length&&value.All(char.IsAsciiHexDigit);
static JsonDocument Read(string path,int maximum)
{
    var info=new FileInfo(path);
    Need(info.Exists&&info.Length>0&&info.Length<=maximum,"bounded input "+path);
    return JsonDocument.Parse(File.ReadAllBytes(path));
}
static string[] ReceiptLines(JsonElement receipt,string run,string validation)
{
    Need(S(receipt,"runId")==run&&S(receipt,"outcome")=="succeeded"&&I(receipt,"attempt")==1&&
        receipt.GetProperty("boundaryViolations").GetArrayLength()==0,"receipt "+run);
    var result=receipt.GetProperty("validations").EnumerateArray().Single(x=>S(x,"Id")==validation);
    Need(I(result,"ExitCode")==0,"receipt validation "+validation);
    return S(result,"StandardOutput").Split('\n').Select(x=>x.TrimEnd('\r')).ToArray();
}
static JsonElement[] Records(string[] lines,string prefix)=>lines.Where(x=>x.StartsWith(prefix,StringComparison.Ordinal))
    .Select(x=>JsonSerializer.Deserialize<JsonElement>(x[prefix.Length..])).ToArray();
static void Refuse(Action action,string reason)
{
    try{action();}catch(InvalidDataException e) when(e.Message=="MATH-RS623: "+reason){return;}
    throw new InvalidDataException("MATH-RS623: negative control not refused: "+reason);
}

Need(args is ["--observe"],"Expected --observe.");
using var receipt605=Read(Receipt605,1048576);
using var receipt608=Read(Receipt608,1048576);
using var contract=Read(Contract,1048576);
var reportRows=Records(ReceiptLines(receipt605.RootElement,"RS605","math-rs605-current-bounded-inventory-projection"),"MATH-RS605-ASSEMBLY|");
var counts=reportRows.ToDictionary(x=>(Assembly:S(x,"assemblyName"),Policy:S(x,"policy")),
    x=>I(x.GetProperty("details").GetProperty("declarationCounts"),"includedMethods"));
Need(counts.Count==26&&counts.Keys.Select(x=>x.Assembly).Distinct(StringComparer.Ordinal).Count()==13&&
    counts.Keys.All(x=>x.Policy is "PublicOnly" or "PublicAndProtected")&&
    counts.Where(x=>x.Key.Policy=="PublicOnly").Sum(x=>x.Value)==2537&&
    counts.Where(x=>x.Key.Policy=="PublicAndProtected").Sum(x=>x.Value)==2566,"receipt roster");
var historic=contract.RootElement.GetProperty("historical").EnumerateArray().ToArray();
Need(historic.Length==4&&historic.All(x=>S(x,"disposition")=="historical-only"&&!B(x,"normalizedAdmission")&&!B(x,"runtimeAdmission")),"historical contract");
var historicById=historic.ToDictionary(x=>S(x,"id"),StringComparer.Ordinal);
var historicByKey=historic.ToDictionary(x=>(S(x,"assembly"),S(x,"canonicalKey")));
var bindingRows=Records(ReceiptLines(receipt608.RootElement,"RS608","math-rs608-selected-binding-impact"),"MATH-RS599-BINDING|");
var witnesses=bindingRows.ToDictionary(x=>(S(x,"capabilityId"),S(x,"policy")));
Need(witnesses.Count==8&&historicById.Keys.All(id=>witnesses.ContainsKey((id,"PublicOnly"))&&witnesses.ContainsKey((id,"PublicAndProtected"))),"historical witnesses");

var info=new FileInfo(Projection);
Need(info.Exists&&info.Length==28023409,"retained RS605 projection size");
var bytes=File.ReadAllBytes(Projection);
Need(Sha(bytes)==ProjectionSha,"retained RS605 projection digest");
using var projection=JsonDocument.Parse(bytes);
var root=projection.RootElement;
Need(I(root,"schemaVersion")==1&&S(root,"kind")=="math-build-time-declaration-inventory"&&
    I(root,"assemblies")==13&&I(root,"observations")==26&&!B(root,"isComplete")&&
    !B(root,"semanticUseAuthorized")&&!B(root,"runtimeAdmission"),"projection boundary");
var entries=root.GetProperty("entries").EnumerateArray().ToArray();
Need(entries.Length==26&&entries.Select(x=>(S(x,"assemblyName"),S(x,"policy"))).ToHashSet().SetEquals(counts.Keys),"projection roster");
var methods=new List<MethodFact>();
foreach(var entry in entries)
{
    string assembly=S(entry,"assemblyName"),policy=S(entry,"policy");
    var inv=entry.GetProperty("inventory");
    Need(!B(inv,"IsComplete")&&!B(entry,"semanticUseAuthorized"),"inventory boundary");
    string sourceSha=S(inv,"SourceSha256"),mvid=S(inv,"ModuleVersionId");
    Need(Hex(sourceSha,64)&&Guid.TryParse(mvid,out var guid)&&guid!=Guid.Empty,"physical identity");
    var types=inv.GetProperty("Types").EnumerateArray().ToDictionary(x=>I(x,"MetadataToken"));
    var declared=inv.GetProperty("Methods").EnumerateArray().ToArray();
    var ledger=inv.GetProperty("Rows").EnumerateArray().Where(x=>S(x,"Table")=="MethodDef"&&I(x,"Disposition")==0)
        .Select(x=>I(x,"MetadataToken")).ToArray();
    Need(declared.Length==counts[(assembly,policy)]&&ledger.Length==declared.Length&&
        ledger.Distinct().Count()==ledger.Length&&ledger.ToHashSet().SetEquals(declared.Select(x=>I(x,"MetadataToken"))),"method ledger parity");
    foreach(var item in declared)
    {
        int token=I(item,"MetadataToken"),owner=I(item,"OwnerToken");
        string key=S(item,"CanonicalKey"),ownerKey=S(item,"DeclaringTypeKey"),signature=S(item,"SignatureHex"),name=S(item,"Name");
        Need((token&unchecked((int)0xff000000))==0x06000000&&types.TryGetValue(owner,out var type)&&
            S(type,"CanonicalKey")==ownerKey&&Hex(key,64)&&Hex(ownerKey,64)&&signature.Length>0&&signature.Length%2==0&&
            signature.All(char.IsAsciiHexDigit)&&name.Length>0,"method identity");
        methods.Add(new(assembly,policy,sourceSha,mvid,token,owner,key,ownerKey,name,signature));
    }
}
ClassificationRow[] Classify(IEnumerable<MethodFact> input)
{
    var data=input.ToArray();
    Need(data.Length==5103&&data.GroupBy(x=>(x.Assembly,x.Policy)).ToDictionary(g=>g.Key,g=>g.Count())
        .OrderBy(x=>x.Key).SequenceEqual(counts.OrderBy(x=>x.Key)),"method roster");
    Need(data.Select(x=>(x.Assembly,x.Policy,x.Key)).Distinct().Count()==data.Length&&
        data.Select(x=>(x.Assembly,x.Policy,x.Token)).Distinct().Count()==data.Length,"duplicate identity");
    var wide=data.Where(x=>x.Policy=="PublicAndProtected").ToDictionary(x=>(x.Assembly,x.Key));
    foreach(var narrow in data.Where(x=>x.Policy=="PublicOnly"))
        Need(wide.TryGetValue((narrow.Assembly,narrow.Key),out var corresponding)&&
            corresponding==(narrow with {Policy="PublicAndProtected"}),"cross-policy drift");
    var result=new List<ClassificationRow>();
    foreach(var method in data.OrderBy(x=>x.Assembly,StringComparer.Ordinal).ThenBy(x=>x.Policy,StringComparer.Ordinal).ThenBy(x=>x.Key,StringComparer.Ordinal))
    {
        if(historicByKey.TryGetValue((method.Assembly,method.Key),out var known))
        {
            string id=S(known,"id");
            var witness=witnesses[(id,method.Policy)];
            Need(S(known,"member")==method.Name&&S(known,"signatureHex")==method.Signature&&
                S(witness,"assembly")==method.Assembly&&S(witness,"canonicalKey")==method.Key&&I(witness,"methodToken")==method.Token&&
                S(witness,"signatureHex")==method.Signature&&S(witness,"legacyFingerprint")==S(known,"legacyFingerprint")&&
                !B(witness,"runtimeBindingQualified"),"historical identity drift");
            result.Add(new(method,"historical-only",id,"exact-retained-historical-declaration",false,false));
        }
        else result.Add(new(method,"pending-classification",null,"no-exact-curated-disposition-in-this-slice",false,false));
    }
    Need(result.Count(x=>x.Disposition=="historical-only")==8&&historicById.Keys.All(id=>result.Count(x=>x.CapabilityId==id)==2),"historical roster");
    return result.ToArray();
}
var classified=Classify(methods);
Refuse(()=>Classify(methods.Skip(1)),"method roster");
Refuse(()=>Classify(methods.Skip(1).Append(methods[1])),"duplicate identity");
var firstPublic=methods.FindIndex(x=>x.Policy=="PublicOnly");
var changed=methods.ToArray();
changed[firstPublic]=changed[firstPublic] with {Signature=changed[firstPublic].Signature+"00"};
Refuse(()=>Classify(changed),"cross-policy drift");
var changedHistorical=methods.Select(x=>historicByKey.ContainsKey((x.Assembly,x.Key))?x with {Signature=x.Signature+"00"}:x).ToArray();
Refuse(()=>Classify(changedHistorical),"historical identity drift");
Need(classified.SequenceEqual(Classify(methods.AsEnumerable().Reverse())),"deterministic order");
var notSelected=contract.RootElement.GetProperty("notSelected").EnumerateArray().ToArray();
var deferred=contract.RootElement.GetProperty("pending").EnumerateArray().ToArray();
Need(notSelected.Length==7&&deferred.Length==3&&notSelected.Concat(deferred).All(x=>!B(x,"exposed")),"unbound seed boundary");
var output=JsonSerializer.SerializeToUtf8Bytes(new
{
    schemaVersion=1,kind="math-bounded-declaration-classification-frontier",projectionSha256=ProjectionSha,
    sourceCommit="6a7b3251e3b22eee00008ff6f633daab5cca6c31",isComplete=false,fullRegistry=false,
    attributeExtractionQualified=false,semanticUseAuthorized=false,runtimeAdmission=false,publication=false,
    unboundSeedDispositions=notSelected,unboundDeferredOperations=deferred,rows=classified
});
Need(output.Length<=8388608,"classification output budget");
var directory=Path.Combine("build","artifacts","m13-rs623-classification-"+Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(directory);
var path=Path.Combine(directory,"declaration-classification.json");
using(var stream=new FileStream(path,FileMode.CreateNew,FileAccess.Write,FileShare.None))stream.Write(output);
Need(Sha(File.ReadAllBytes(path))==Sha(output),"output digest");
foreach(var group in classified.GroupBy(x=>(x.Method.Assembly,x.Method.Policy)))
    Console.WriteLine("MATH-RS623-ASSEMBLY|assembly="+group.Key.Assembly+"|policy="+group.Key.Policy+
        "|methods="+group.Count()+"|historical="+group.Count(x=>x.Disposition=="historical-only")+
        "|pending="+group.Count(x=>x.Disposition=="pending-classification")+"|PASS");
Console.WriteLine("MATH-RS623-CONTROLS|omission=refused|duplicate=refused|policyDrift=refused|historicalDrift=refused|reverseOrder=identical|PASS");
Console.WriteLine("MATH-RS623-FRONTIER|assemblies=13|observations=26|public=2537|publicAndProtected=2566|historical=8|pending=5095|unboundSeed=7|unboundDeferred=3|sha256="+Sha(output)+"|artifact="+path.Replace('\\','/')+
    "|attributeExtractionQualified=false|fullRegistry=false|semanticUseAuthorized=false|runtimeAdmission=false|publication=false|PASS");

internal sealed record MethodFact(string Assembly,string Policy,string SourceSha256,string Mvid,int Token,int OwnerToken,string Key,string OwnerKey,string Name,string Signature);
internal sealed record ClassificationRow(MethodFact Method,string Disposition,string? CapabilityId,string Reason,bool SemanticUseAuthorized,bool RuntimeAdmission);
