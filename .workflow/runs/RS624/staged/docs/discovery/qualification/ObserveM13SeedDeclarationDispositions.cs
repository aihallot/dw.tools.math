#:property PublishAot=false
using System.Security.Cryptography;
using System.Text.Json;

const string Frontier="build/artifacts/m13-rs623-classification-ecdc285e209249abb0f47db5cc58d4ac/declaration-classification.json";
const string FrontierSha="a8e76ffc86df6e0a43c08219cf576fdda00044e21d4a9583171a686ee04d9bad";
const string Projection="build/artifacts/m13-rs605-provider-3532d1968727/observation/math-inventory-projection.json";
const string ProjectionSha="79524580db006fb9069438d8db28b0813f7a7744e2e1e365c2911339cd3c8fd3";
const string Snapshot="build/artifacts/m13-rs604-da06fffc9636/source-snapshot.json";
const string SnapshotSha="feee4600024b6340f8eef973ebc8d8265c596e75d720007226980e002408405c";
const string Contract="docs/discovery/qualification/m13-semantic-registry-red-contract-rs612.json";
const string Seed="docs/discovery/agent-surface-candidates.json";
const string Receipt=".aura/workflow/reports/RS623/attempt-001.json";
const string Composition="dw.tools.math.composition",Numerics="dw.tools.math.numerics";
const string CompositionNs="Dw.Tools.Math.Composition",NumericsNs="Dw.Tools.Math.Numerics";
const string CatalogSource="src/projects/dw.tools.math.composition/MathCapabilityCatalog.cs";
const string PipelineSource="src/projects/dw.tools.math.composition/ExactQuantityPipeline.cs";
const string MatrixSource="src/projects/dw.tools.math.numerics/NumericalMatrices.cs";

static void Need(bool condition,string detail)
{
    if(!condition)throw new InvalidDataException("MATH-RS624: "+detail);
}
static string S(JsonElement item,string name)=>item.GetProperty(name).GetString()??throw new InvalidDataException("Missing "+name);
static int I(JsonElement item,string name)=>item.GetProperty(name).GetInt32();
static bool B(JsonElement item,string name)=>item.GetProperty(name).GetBoolean();
static string Sha(byte[] data)=>Convert.ToHexStringLower(SHA256.HashData(data));
static bool Hex(string value,int length)=>value.Length==length&&value.All(char.IsAsciiHexDigit);
static byte[] Read(string path,int maximum,string? expected=null)
{
    var info=new FileInfo(path);
    Need(info.Exists&&info.Length>0&&info.Length<=maximum,"bounded input "+path);
    var bytes=File.ReadAllBytes(path);
    if(expected is not null)Need(Sha(bytes)==expected,"digest "+path);
    return bytes;
}
static void Refuse(Action action,string reason)
{
    try{action();}catch(InvalidDataException e) when(e.Message=="MATH-RS624: "+reason){return;}
    throw new InvalidDataException("MATH-RS624: negative control not refused: "+reason);
}
static (string Assembly,string Policy,string Key) Identity(JsonElement method)=>(S(method,"Assembly"),S(method,"Policy"),S(method,"Key"));

Need(args is ["--observe"],"Expected --observe.");
using var receipt=JsonDocument.Parse(Read(Receipt,1048576));
var rr=receipt.RootElement;
Need(S(rr,"runId")=="RS623"&&S(rr,"outcome")=="succeeded"&&I(rr,"attempt")==1&&
    B(rr.GetProperty("priorInvocationFailures"),"firstPassSucceeded")&&rr.GetProperty("boundaryViolations").GetArrayLength()==0,"prior receipt");
var validation=rr.GetProperty("validations").EnumerateArray().Single(x=>S(x,"Id")=="math-rs623-declaration-classification");
Need(I(validation,"ExitCode")==0&&S(validation,"StandardOutput").Split('\n').Select(x=>x.TrimEnd('\r')).Count(x=>
    x=="MATH-RS623-FRONTIER|assemblies=13|observations=26|public=2537|publicAndProtected=2566|historical=8|pending=5095|unboundSeed=7|unboundDeferred=3|sha256="+FrontierSha+"|artifact="+Frontier+
    "|attributeExtractionQualified=false|fullRegistry=false|semanticUseAuthorized=false|runtimeAdmission=false|publication=false|PASS")==1,"exact prior marker");
using var baseline=JsonDocument.Parse(Read(Frontier,8388608,FrontierSha));
using var projection=JsonDocument.Parse(Read(Projection,28023409,ProjectionSha));
using var snapshot=JsonDocument.Parse(Read(Snapshot,262144,SnapshotSha));
using var contract=JsonDocument.Parse(Read(Contract,1048576));
using var seed=JsonDocument.Parse(Read(Seed,1048576));
var front=baseline.RootElement;
Need(I(front,"schemaVersion")==1&&S(front,"kind")=="math-bounded-declaration-classification-frontier"&&
    S(front,"projectionSha256")==ProjectionSha&&S(front,"sourceCommit")=="6a7b3251e3b22eee00008ff6f633daab5cca6c31"&&
    new[]{"isComplete","fullRegistry","attributeExtractionQualified","semanticUseAuthorized","runtimeAdmission","publication"}.All(x=>!B(front,x)),"frontier boundary");
var previous=front.GetProperty("rows").EnumerateArray().ToArray();
Need(previous.Length==5103&&previous.Count(x=>S(x,"Disposition")=="historical-only")==8&&
    previous.Count(x=>S(x,"Disposition")=="pending-classification")==5095&&
    previous.All(x=>!B(x,"SemanticUseAuthorized")&&!B(x,"RuntimeAdmission")),"frontier roster");
var previousByKey=previous.ToDictionary(x=>Identity(x.GetProperty("Method")));
var nonselected=contract.RootElement.GetProperty("notSelected").EnumerateArray().ToDictionary(x=>S(x,"member"),StringComparer.Ordinal);
var seedRows=seed.RootElement.GetProperty("not_selected").EnumerateArray().ToDictionary(x=>S(x,"member"),StringComparer.Ordinal);
var previousUnbound=front.GetProperty("unboundSeedDispositions").EnumerateArray().ToArray();
Need(nonselected.Count==7&&seedRows.Count==7&&previousUnbound.Length==7&&
    previousUnbound.Select(x=>S(x,"member")).ToHashSet(StringComparer.Ordinal).SetEquals(nonselected.Keys)&&
    previousUnbound.All(x=>nonselected.TryGetValue(S(x,"member"),out var row)&&JsonElement.DeepEquals(x,row))&&
    nonselected.All(x=>seedRows.TryGetValue(x.Key,out var source)&&S(x.Value,"seedReason")==S(source,"reason")&&
        x.Value.GetProperty("capabilityId").ValueKind==JsonValueKind.Null&&!B(x.Value,"exposed")),"seed authority");
var deferred=front.GetProperty("unboundDeferredOperations").EnumerateArray().ToArray();
Need(deferred.Length==3&&deferred.All(x=>!B(x,"exposed")),"deferred boundary");

var specs=new SeedSpec[]
{
    new(Composition,CompositionNs,"MathCapabilityCatalog","Discover","Dw.Tools.Math.Composition.MathCapabilityCatalog.Discover","documented-only",CatalogSource,
        "public static ImmutableArray<MathOperationCapability> Discover()",[]),
    new(Composition,CompositionNs,"MathCapabilityCatalog","Find","Dw.Tools.Math.Composition.MathCapabilityCatalog.Find","documented-only",CatalogSource,
        "public static MathOperationCapability? Find(string? operationId)",["operationId"]),
    new(Composition,CompositionNs,"ExactPipelineStep","Start","Dw.Tools.Math.Composition.ExactPipelineStep.Start/Convert/Divide/Add","documented-only",PipelineSource,
        "public static ExactPipelineStep Start(ExactRational amount, UnitDefinition unit)",["amount","unit"]),
    new(Composition,CompositionNs,"ExactPipelineStep","Convert","Dw.Tools.Math.Composition.ExactPipelineStep.Start/Convert/Divide/Add","documented-only",PipelineSource,
        "public static ExactPipelineStep Convert(UnitDefinition unit)",["unit"]),
    new(Composition,CompositionNs,"ExactPipelineStep","Divide","Dw.Tools.Math.Composition.ExactPipelineStep.Start/Convert/Divide/Add","documented-only",PipelineSource,
        "public static ExactPipelineStep Divide(ExactRational amount, UnitDefinition unit)",["amount","unit"]),
    new(Composition,CompositionNs,"ExactPipelineStep","Add","Dw.Tools.Math.Composition.ExactPipelineStep.Start/Convert/Divide/Add","documented-only",PipelineSource,
        "public static ExactPipelineStep Add(ExactRational amount, UnitDefinition unit)",["amount","unit"]),
    new(Numerics,NumericsNs,"NumericalMatrixTransport","ToApproximateIr","Dw.Tools.Math.Numerics.NumericalMatrixTransport.ToApproximateIr","excluded",MatrixSource,
        "public static IrMatrix ToApproximateIr(FiniteMatrix64 matrix)",["matrix"]),
    new(Numerics,NumericsNs,"NumericalMatrixTransport","FromApproximateIr","Dw.Tools.Math.Numerics.NumericalMatrixTransport.FromApproximateIr","excluded",MatrixSource,
        "public static FiniteMatrix64 FromApproximateIr(IrMatrix matrix)",["matrix"]),
    new(Numerics,NumericsNs,"FiniteMatrix64","Create","Dw.Tools.Math.Numerics.FiniteMatrix64.Create","excluded",MatrixSource,
        "public static FiniteMatrix64 Create(int rows, int columns, IEnumerable<double> values)",["rows","columns","values"]),
    new(Numerics,NumericsNs,"SparseMatrix64","Create","Dw.Tools.Math.Numerics.SparseMatrix64.Create","excluded",MatrixSource,
        "public static SparseMatrix64 Create(int rows, int columns, IEnumerable<SparseEntry64> entries)",["rows","columns","entries"])
};
Need(specs.Length==10&&specs.Select(x=>x.SeedMember).ToHashSet(StringComparer.Ordinal).SetEquals(nonselected.Keys)&&
    specs.All(x=>S(nonselected[x.SeedMember],"fixtureDisposition")==x.Disposition),"exact curated roster");
var sourceDigests=new Dictionary<string,string>(StringComparer.Ordinal);
var sources=new Dictionary<string,string>(StringComparer.Ordinal);
foreach(var reviewedSourcePath in specs.Select(x=>x.Source).Distinct(StringComparer.Ordinal))
{
    var digest=S(snapshot.RootElement.GetProperty("inputs"),reviewedSourcePath);
    Need(Hex(digest,64),"source snapshot identity");
    var bytes=Read(reviewedSourcePath,65536,digest);
    sourceDigests.Add(reviewedSourcePath,digest);
    sources.Add(reviewedSourcePath,System.Text.Encoding.UTF8.GetString(bytes));
}
Need(specs.All(x=>sources[x.Source].Split(x.SourceSignature,StringSplitOptions.None).Length==2),"reviewed source signature cardinality");
var invEntries=projection.RootElement.GetProperty("entries").EnumerateArray()
    .ToDictionary(x=>(S(x,"assemblyName"),S(x,"policy")));
Need(invEntries.Count==26&&!B(projection.RootElement,"isComplete"),"inventory roster");

JsonElement Resolve(IEnumerable<JsonElement> candidates,SeedSpec spec,int owner)
{
    var matches=candidates.Where(x=>I(x,"OwnerToken")==owner&&S(x,"Name")==spec.Member).ToArray();
    Need(matches.Length==1,"unique declaration");
    var method=matches[0];
    int flags=I(method,"RawAttributes");
    Need((flags&7)==6&&(flags&16)!=0&&I(method,"GenericArity")==0&&Hex(S(method,"CanonicalKey"),64),"reviewed method shape");
    return method;
}
void CheckParameters(IEnumerable<JsonElement> slots,SeedSpec spec,int token)
{
    var selected=slots.Where(x=>I(x,"OwnerToken")==token&&I(x,"Sequence")>0).OrderBy(x=>I(x,"Sequence")).ToArray();
    Need(selected.Select(x=>I(x,"Sequence")).SequenceEqual(Enumerable.Range(1,spec.Parameters.Length))&&
        selected.Select(x=>S(x,"Name")).SequenceEqual(spec.Parameters,StringComparer.Ordinal),"reviewed parameter roster");
}
var bindings=new List<SeedBinding>();
var decisions=new Dictionary<(string Assembly,string Policy,string Key),SeedBinding>();
int controls=0;
foreach(var spec in specs)
{
    SeedBinding? first=null;
    foreach(var policy in new[]{"PublicOnly","PublicAndProtected"})
    {
        var inv=invEntries[(spec.Assembly,policy)].GetProperty("inventory");
        var owners=inv.GetProperty("Types").EnumerateArray().Where(x=>S(x,"Namespace")==spec.Namespace&&S(x,"Name")==spec.Type&&
            x.GetProperty("OwnerToken").ValueKind==JsonValueKind.Null).ToArray();
        Need(owners.Length==1,"unique top-level owner");
        var owner=owners[0];
        int ownerToken=I(owner,"MetadataToken");
        var methods=inv.GetProperty("Methods").EnumerateArray().ToArray();
        var method=Resolve(methods,spec,ownerToken);
        var slots=inv.GetProperty("ParameterSlots").EnumerateArray().ToArray();
        int token=I(method,"MetadataToken");
        CheckParameters(slots,spec,token);
        if(controls==0)
        {
            Refuse(()=>Resolve(methods.Where(x=>I(x,"MetadataToken")!=token),spec,ownerToken),"unique declaration");
            Refuse(()=>Resolve(methods.Append(method),spec,ownerToken),"unique declaration");
            Refuse(()=>Resolve(methods,spec,-1),"unique declaration");
            Refuse(()=>CheckParameters(slots,spec with {Parameters=["wrong-parameter"]},token),"reviewed parameter roster");
            controls=4;
        }
        var key=S(method,"CanonicalKey");
        var identity=(spec.Assembly,policy,key);
        Need(previousByKey.TryGetValue(identity,out var old)&&S(old,"Disposition")=="pending-classification"&&
            old.GetProperty("CapabilityId").ValueKind==JsonValueKind.Null,"pending source declaration");
        var fact=previousByKey[identity].GetProperty("Method");
        Need(I(fact,"Token")==token&&I(fact,"OwnerToken")==ownerToken&&S(fact,"OwnerKey")==S(owner,"CanonicalKey")&&
            S(method,"DeclaringTypeKey")==S(owner,"CanonicalKey")&&S(fact,"Name")==spec.Member&&
            S(fact,"Signature")==S(method,"SignatureHex")&&S(fact,"SourceSha256")==S(inv,"SourceSha256")&&S(fact,"Mvid")==S(inv,"ModuleVersionId"),"exact frontier identity");
        var binding=new SeedBinding(spec.SeedMember,spec.Disposition,spec.Source,sourceDigests[spec.Source],
            spec.SourceSignature,spec.Assembly,policy,spec.Namespace+"."+spec.Type,spec.Member,token,ownerToken,key,
            S(method,"SignatureHex"),S(inv,"SourceSha256"),S(inv,"ModuleVersionId"),S(nonselected[spec.SeedMember],"seedReason"));
        if(first is null)first=binding;
        else Need(binding==(first with {Policy=policy}),"cross-policy identity");
        Need(decisions.TryAdd(identity,binding),"duplicate curated identity");
        bindings.Add(binding);
    }
}
Need(bindings.Count==20&&decisions.Count==20&&bindings.Count(x=>x.Disposition=="documented-only")==12&&bindings.Count(x=>x.Disposition=="excluded")==8,"curated observations");
OverlayRow[] Apply(IEnumerable<JsonElement> rows)
{
    var result=new List<OverlayRow>();
    var consumed=new HashSet<(string Assembly,string Policy,string Key)>();
    foreach(var row in rows)
    {
        var method=row.GetProperty("Method");
        var key=Identity(method);
        if(decisions.TryGetValue(key,out var decision))
        {
            Need(consumed.Add(key)&&S(row,"Disposition")=="pending-classification"&&
                row.GetProperty("CapabilityId").ValueKind==JsonValueKind.Null,"overlay admission boundary");
            result.Add(new(method,decision.Disposition,null,"exact-source-reviewed-seed-disposition",false,false));
        }
        else result.Add(new(method,S(row,"Disposition"),row.GetProperty("CapabilityId").GetString(),S(row,"Reason"),
            B(row,"SemanticUseAuthorized"),B(row,"RuntimeAdmission")));
    }
    Need(consumed.Count==20&&result.Count==5103,"overlay roster");
    return result.OrderBy(x=>S(x.Method,"Assembly"),StringComparer.Ordinal).ThenBy(x=>S(x.Method,"Policy"),StringComparer.Ordinal)
        .ThenBy(x=>S(x.Method,"Key"),StringComparer.Ordinal).ToArray();
}
var overlay=Apply(previous);
var replay=Apply(previous.Reverse());
Need(JsonSerializer.SerializeToUtf8Bytes(overlay).AsSpan().SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(replay)),"deterministic overlay");
Need(overlay.Count(x=>x.Disposition=="historical-only")==8&&overlay.Count(x=>x.Disposition=="documented-only")==12&&
    overlay.Count(x=>x.Disposition=="excluded")==8&&overlay.Count(x=>x.Disposition=="pending-classification")==5075&&
    overlay.All(x=>!x.SemanticUseAuthorized&&!x.RuntimeAdmission),"overlay totals");
Need(overlay.Select(x=>Identity(x.Method)).ToHashSet().SetEquals(previousByKey.Keys),"unchanged declaration roster");
foreach(var row in overlay.Where(x=>!decisions.ContainsKey(Identity(x.Method))))
{
    var old=previousByKey[Identity(row.Method)];
    Need(row.Method.GetRawText()==old.GetProperty("Method").GetRawText()&&row.Disposition==S(old,"Disposition")&&
        row.CapabilityId==old.GetProperty("CapabilityId").GetString()&&row.Reason==S(old,"Reason"),"unaffected row drift");
}
var data=JsonSerializer.SerializeToUtf8Bytes(new
{
    schemaVersion=1,kind="math-bounded-seed-declaration-classification",priorFrontierSha256=FrontierSha,projectionSha256=ProjectionSha,
    sourceCommit="6a7b3251e3b22eee00008ff6f633daab5cca6c31",isComplete=false,fullRegistry=false,
    attributeExtractionQualified=false,semanticUseAuthorized=false,runtimeAdmission=false,publication=false,
    seedBindings=bindings,unboundSeedDispositions=Array.Empty<object>(),unboundDeferredOperations=deferred,rows=overlay
});
Need(data.Length<=8388608,"output budget");
var directory=Path.Combine("build","artifacts","m13-rs624-seed-dispositions-"+Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(directory);
var outputArtifactPath=Path.Combine(directory,"declaration-classification.json");
using(var stream=new FileStream(outputArtifactPath,FileMode.CreateNew,FileAccess.Write,FileShare.None))stream.Write(data);
Need(Sha(File.ReadAllBytes(outputArtifactPath))==Sha(data),"output digest");
foreach(var binding in bindings)Console.WriteLine("MATH-RS624-SEED|"+JsonSerializer.Serialize(binding));
Console.WriteLine("MATH-RS624-CONTROLS|missing=refused|duplicate=refused|wrongOwner=refused|parameterDrift=refused|reverseOrder=identical|PASS");
Console.WriteLine("MATH-RS624-FRONTIER|seedEntries=7|declarations=10|policies=2|historical=8|documentedOnly=12|excluded=8|pending=5075|unboundDeferred=3|sha256="+Sha(data)+"|artifact="+outputArtifactPath.Replace('\\','/')+
    "|attributeExtractionQualified=false|fullRegistry=false|semanticUseAuthorized=false|runtimeAdmission=false|publication=false|PASS");

internal sealed record SeedSpec(string Assembly,string Namespace,string Type,string Member,string SeedMember,string Disposition,string Source,string SourceSignature,string[] Parameters);
internal sealed record SeedBinding(string SeedMember,string Disposition,string Source,string SourceSha256,string SourceSignature,string Assembly,string Policy,string Type,string Member,int Token,int OwnerToken,string Key,string Signature,string AssemblySha256,string Mvid,string Reason);
internal sealed record OverlayRow(JsonElement Method,string Disposition,string? CapabilityId,string Reason,bool SemanticUseAuthorized,bool RuntimeAdmission);
